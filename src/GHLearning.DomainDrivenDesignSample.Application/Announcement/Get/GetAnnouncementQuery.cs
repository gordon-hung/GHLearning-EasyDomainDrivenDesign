using GHLearning.DomainDrivenDesignSample.Domain.Announcement;
using MediatR;

namespace GHLearning.DomainDrivenDesignSample.Application.Announcement.Get;

public record GetAnnouncementQuery(
	Guid Id) : IRequest<AnnouncementEntity?>;