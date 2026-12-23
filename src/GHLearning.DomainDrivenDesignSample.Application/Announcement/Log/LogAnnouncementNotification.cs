using GHLearning.DomainDrivenDesignSample.Domain.Announcement;
using MediatR;

namespace GHLearning.DomainDrivenDesignSample.Application.Announcement.Log;

public record LogAnnouncementNotification(
	Guid Id,
	Guid AnnouncementId,
	AnnouncementStatus Status,
	DateTimeOffset LogdAt) : INotification;