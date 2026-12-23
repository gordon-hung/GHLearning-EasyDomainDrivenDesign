using GHLearning.DomainDrivenDesignSample.Domain.Announcement;
using MediatR;

namespace GHLearning.DomainDrivenDesignSample.Application.Announcement.Get;

internal class GetAnnouncementHandler(
	IAnnouncementRepository repository) : IRequestHandler<GetAnnouncementQuery, AnnouncementEntity?>
{
	public Task<AnnouncementEntity?> Handle(GetAnnouncementQuery request, CancellationToken cancellationToken)
		=> repository.GetAsync(request.Id, cancellationToken);
}