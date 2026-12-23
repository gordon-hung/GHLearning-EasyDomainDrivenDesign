using CorrelationId;
using CorrelationId.Abstractions;
using GHLearning.DomainDrivenDesignSample.Domain.Announcement;
using GHLearning.DomainDrivenDesignSample.Domain.SeedWork;
using GHLearning.DomainDrivenDesignSample.Infrastructure;
using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace GHLearning.DomainDrivenDesignSample.IntegrationTests.Infrastructure;

/// <summary>
/// 以 EF Core InMemory 取代 MongoDB，並以替身取代 RabbitMQ 的 publish endpoint。
/// </summary>
public sealed class InfrastructureTests : IDisposable
{
	private static readonly DateTimeOffset _Now = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

	private readonly IPublishEndpoint _publishEndpoint = Substitute.For<IPublishEndpoint>();
	private readonly ServiceProvider _provider;

	public InfrastructureTests()
	{
		var databaseName = Guid.NewGuid().ToString();
		_provider = new ServiceCollection()
			.AddLogging()
			.AddSingleton(_publishEndpoint)
			.AddInfrastructure((_, options) => options.UseInMemoryDatabase(databaseName))
			.BuildServiceProvider();
	}

	public void Dispose() => _provider.Dispose();

	private static AnnouncementEntity Create(AnnouncementStatus status, DateTimeOffset publishAt, DateTimeOffset? expireAt = null)
		=> new(Guid.NewGuid(), "title", "content", status, publishAt, expireAt, _Now, _Now);

	// 每次使用新的 scope，確保資料真的寫入而不是取自變更追蹤
	private async Task InScopeAsync<TRepository>(Func<TRepository, Task> action) where TRepository : IRepository
	{
		using var scope = _provider.CreateScope();
		var repository = scope.ServiceProvider.GetRequiredService<TRepository>();
		await action(repository).ConfigureAwait(true);
		await repository.UnitOfWork.SaveEntitiesAsync().ConfigureAwait(true);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Announcement_RoundTrips(bool expires)
	{
		var entity = Create(AnnouncementStatus.Pending, _Now, expires ? _Now.AddDays(1) : null);
		await InScopeAsync<IAnnouncementRepository>(x => x.AddAsync(entity));

		AnnouncementEntity? actual = null;
		await InScopeAsync<IAnnouncementRepository>(async x => actual = await x.GetAsync(entity.Id).ConfigureAwait(true));

		Assert.Equivalent(entity, actual, strict: true);
	}

	[Fact]
	public async Task Announcement_IsNull_WhenMissing()
		=> await InScopeAsync<IAnnouncementRepository>(async x => Assert.Null(await x.GetAsync(Guid.NewGuid()).ConfigureAwait(true)));

	[Fact]
	public async Task Announcement_UpdateIsPersisted()
	{
		var entity = Create(AnnouncementStatus.Pending, _Now);
		await InScopeAsync<IAnnouncementRepository>(x => x.AddAsync(entity));
		entity.SetPublish();

		await InScopeAsync<IAnnouncementRepository>(x => x.UpdateAsync(entity));

		await InScopeAsync<IAnnouncementRepository>(async x =>
			Assert.Equal(AnnouncementStatus.Published, (await x.GetAsync(entity.Id).ConfigureAwait(true))!.Status));
	}

	[Fact]
	public async Task GetPendingToPublish_ReturnsOnlyDuePendingAnnouncements()
	{
		var due = Create(AnnouncementStatus.Pending, _Now);
		await InScopeAsync<IAnnouncementRepository>(async x =>
		{
			await x.AddAsync(due).ConfigureAwait(true);
			await x.AddAsync(Create(AnnouncementStatus.Pending, _Now.AddMinutes(1))).ConfigureAwait(true);
			await x.AddAsync(Create(AnnouncementStatus.Draft, _Now)).ConfigureAwait(true);
		});

		var actual = new List<Guid>();
		await InScopeAsync<IAnnouncementRepository>(async x =>
		{
			await foreach (var entity in x.GetPendingToPublishAsync(_Now).ConfigureAwait(true))
			{
				actual.Add(entity.Id);
			}
		});

		Assert.Equal([due.Id], actual);
	}

	[Fact]
	public async Task Logs_AreReadByIdAndQueriedInOrder()
	{
		var announcementId = Guid.NewGuid();
		var later = new AnnouncementLogEntity(Guid.NewGuid(), announcementId, AnnouncementStatus.Pending, _Now.AddMinutes(1));
		var earlier = new AnnouncementLogEntity(Guid.NewGuid(), announcementId, AnnouncementStatus.Draft, _Now);
		await InScopeAsync<IAnnouncementLogRepository>(async x =>
		{
			await x.AddAsync(later).ConfigureAwait(true);
			await x.AddAsync(earlier).ConfigureAwait(true);
			await x.AddAsync(new AnnouncementLogEntity(Guid.NewGuid(), Guid.NewGuid(), AnnouncementStatus.Draft, _Now)).ConfigureAwait(true);
		});

		await InScopeAsync<IAnnouncementLogRepository>(async x =>
		{
			Assert.Equivalent(later, await x.GetAsync(later.Id).ConfigureAwait(true), strict: true);
			Assert.Null(await x.GetAsync(Guid.NewGuid()).ConfigureAwait(true));
			var logs = new List<Guid>();
			await foreach (var log in x.QueryAsync(announcementId).ConfigureAwait(true))
			{
				logs.Add(log.Id);
			}

			Assert.Equal([earlier.Id, later.Id], logs);
		});
	}

	[Fact]
	public async Task Dispatcher_PublishesEachKnownEvent()
	{
		var published = new AnnouncementPublishedDomainEvent(Guid.NewGuid(), "title");
		var log = new AnnouncementLogDomainEvent(Guid.NewGuid(), Guid.NewGuid(), "Draft", _Now);

		await _provider.GetRequiredService<IAnnouncementDomainEventDispatcher>()
			.DispatchAsync([published, Substitute.For<IDomainEvent>(), log]);

		await _publishEndpoint.Received(1).Publish(
			Arg.Is<AnnouncementPublishedDomainEvent>(x => x.AnnouncementId == published.AnnouncementId && x.Title == "title"),
			Arg.Any<CancellationToken>());
		await _publishEndpoint.Received(1).Publish(
			Arg.Is<AnnouncementLogDomainEvent>(x => x.Id == log.Id && x.AnnouncementId == log.AnnouncementId && x.Status == "Draft" && x.LogAt == _Now),
			Arg.Any<CancellationToken>());
		Assert.Equal(2, _publishEndpoint.ReceivedCalls().Count());
	}

	[Fact]
	public void CorrelationId_PrefersTheHeaderThenTheItemThenANewId()
	{
		var provider = _provider.GetRequiredService<ICorrelationIdProvider>();
		var context = new DefaultHttpContext();

		Assert.True(Guid.TryParse(provider.GenerateCorrelationId(context), out _));
		context.Items[CorrelationIdOptions.DefaultHeader] = "from-item";
		Assert.Equal("from-item", provider.GenerateCorrelationId(context));
		context.Request.Headers[CorrelationIdOptions.DefaultHeader] = "from-header";
		Assert.Equal("from-header", provider.GenerateCorrelationId(context));
	}
}
