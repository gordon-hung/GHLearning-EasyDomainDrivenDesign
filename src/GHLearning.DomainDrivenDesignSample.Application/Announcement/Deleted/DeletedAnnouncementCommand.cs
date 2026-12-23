using MediatR;

namespace GHLearning.DomainDrivenDesignSample.Application.Announcement.Deleted;

public record DeletedAnnouncementCommand(
	Guid Id
) : IRequest;