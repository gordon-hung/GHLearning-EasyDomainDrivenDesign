using GHLearning.DomainDrivenDesignSample.Domain.Announcement;

namespace GHLearning.DomainDrivenDesignSample.ApplicationTests.Announcement;

public class AnnouncementEntityTests
{
	private static readonly DateTimeOffset _Now = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

	private static AnnouncementEntity Create(AnnouncementStatus status, DateTimeOffset? expireAt = null)
		=> new(Guid.NewGuid(), "title", "content", status, _Now, expireAt, _Now, _Now);

	private static void AssertLogged(AnnouncementEntity entity, AnnouncementStatus status)
	{
		Assert.Equal(status, entity.Status);
		var log = Assert.Single(entity.DomainEvents.OfType<AnnouncementLogDomainEvent>());
		Assert.Equal(entity.Id, log.AnnouncementId);
		Assert.Equal(status.Name, log.Status);
		Assert.Equal(entity.UpdatedAt, log.LogAt);
		Assert.True(entity.UpdatedAt > _Now);
	}

	[Fact]
	public void New_StartsAsALoggedDraft()
	{
		var entity = new AnnouncementEntity("title", "content", _Now, _Now.AddDays(1));

		Assert.NotEqual(Guid.Empty, entity.Id);
		AssertLogged(entity, AnnouncementStatus.Draft);
	}

	[Fact]
	public void SetDraft_ReplacesTheContentOfADraft()
	{
		var entity = Create(AnnouncementStatus.Draft);

		entity.SetDraft("new title", "new content", _Now.AddDays(1), _Now.AddDays(2));

		Assert.Equal("new title", entity.Title);
		Assert.Equal("new content", entity.Content);
		Assert.Equal(_Now.AddDays(1), entity.PublishAt);
		Assert.Equal(_Now.AddDays(2), entity.ExpireAt);
		AssertLogged(entity, AnnouncementStatus.Draft);
	}

	[Fact]
	public void SetPending_MovesADraftToPending()
	{
		var entity = Create(AnnouncementStatus.Draft);
		var updated = Create(AnnouncementStatus.Draft);

		entity.SetPending();
		updated.SetPending("new title", "new content", _Now, null);

		AssertLogged(entity, AnnouncementStatus.Pending);
		AssertLogged(updated, AnnouncementStatus.Pending);
		Assert.Equal("new title", updated.Title);
	}

	[Fact]
	public void SetPublish_RaisesThePublishedEvent()
	{
		var entity = Create(AnnouncementStatus.Pending);

		entity.SetPublish();

		AssertLogged(entity, AnnouncementStatus.Published);
		var published = Assert.Single(entity.DomainEvents.OfType<AnnouncementPublishedDomainEvent>());
		Assert.Equal(entity.Id, published.AnnouncementId);
		Assert.Equal("title", published.Title);
	}

	[Fact]
	public void SetArchiveAndSetDelete_AreLogged()
	{
		var archived = Create(AnnouncementStatus.Published);
		var deleted = Create(AnnouncementStatus.Archived);

		archived.SetArchive();
		deleted.SetDelete();

		AssertLogged(archived, AnnouncementStatus.Archived);
		AssertLogged(deleted, AnnouncementStatus.Deleted);
	}

	[Fact]
	public void InvalidTransitions_AreRejectedWithoutChanges()
	{
		var draft = Create(AnnouncementStatus.Draft);
		var published = Create(AnnouncementStatus.Published);

		Assert.Throws<InvalidOperationException>(() => published.SetDraft("x", "x", _Now, null));
		Assert.Throws<InvalidOperationException>(() => published.SetPending("x", "x", _Now, null));
		Assert.Throws<InvalidOperationException>(published.SetPending);
		Assert.Throws<InvalidOperationException>(draft.SetPublish);
		Assert.Throws<InvalidOperationException>(draft.SetArchive);

		Assert.Equal(AnnouncementStatus.Draft, draft.Status);
		Assert.Equal(AnnouncementStatus.Published, published.Status);
		Assert.Equal("title", published.Title);
		Assert.Empty(draft.DomainEvents);
		Assert.Empty(published.DomainEvents);
	}

	[Fact]
	public void UpdateStatusByDate_ArchivesOnlyExpiredPublishedAnnouncements()
	{
		var expired = Create(AnnouncementStatus.Published, _Now);
		var active = Create(AnnouncementStatus.Published, _Now.AddDays(1));
		var endless = Create(AnnouncementStatus.Published);
		var draft = Create(AnnouncementStatus.Draft, _Now);

		Assert.All([expired, active, endless, draft], x => x.UpdateStatusByDate(_Now));

		AssertLogged(expired, AnnouncementStatus.Archived);
		Assert.Equal(AnnouncementStatus.Published, active.Status);
		Assert.Equal(AnnouncementStatus.Published, endless.Status);
		Assert.Equal(AnnouncementStatus.Draft, draft.Status);
	}
}
