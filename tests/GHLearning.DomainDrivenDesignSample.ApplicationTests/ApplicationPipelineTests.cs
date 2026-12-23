using System.Diagnostics;
using GHLearning.DomainDrivenDesignSample.Application;
using GHLearning.DomainDrivenDesignSample.Application.Announcement.Get;
using GHLearning.DomainDrivenDesignSample.Domain.Announcement;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace GHLearning.DomainDrivenDesignSample.ApplicationTests;

public class ApplicationPipelineTests
{
	[Fact]
	public async Task Send_RunsTheHandlerInsideATracedActivity()
	{
		var entity = new AnnouncementEntity("title", "content", DateTimeOffset.UtcNow, null);
		var repository = Substitute.For<IAnnouncementRepository>();
		repository.GetAsync(entity.Id, Arg.Any<CancellationToken>()).Returns(entity);
		using var activitySource = new ActivitySource($"{nameof(ApplicationPipelineTests)}.{Guid.NewGuid()}");
		var activities = new List<Activity>();
		using var listener = new ActivityListener
		{
			ShouldListenTo = source => source.Name == activitySource.Name,
			Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
			ActivityStopped = activities.Add
		};
		ActivitySource.AddActivityListener(listener);
		using var provider = new ServiceCollection()
			.AddLogging()
			.AddSingleton(activitySource)
			.AddSingleton(repository)
			.AddSingleton(Substitute.For<IAnnouncementLogRepository>())
			.AddSingleton(Substitute.For<IAnnouncementDomainEventDispatcher>())
			.AddApplication()
			.BuildServiceProvider();

		var actual = await provider.GetRequiredService<IMediator>().Send(new GetAnnouncementQuery(entity.Id));

		Assert.Same(entity, actual);
		Assert.Equal(nameof(GetAnnouncementQuery), Assert.Single(activities).GetTagItem("mediatr.request.name"));
	}
}
