using MediatR;

namespace GHLearning.DomainDrivenDesignSample.Application.Announcement.Archived;

public record ArchivedAnnouncementCommand(
	Guid Id
) : IRequest;