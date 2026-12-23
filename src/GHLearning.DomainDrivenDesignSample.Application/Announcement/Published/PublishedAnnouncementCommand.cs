using MediatR;

namespace GHLearning.DomainDrivenDesignSample.Application.Announcement.Published;

public record PublishedAnnouncementCommand(
	Guid Id
) : IRequest;