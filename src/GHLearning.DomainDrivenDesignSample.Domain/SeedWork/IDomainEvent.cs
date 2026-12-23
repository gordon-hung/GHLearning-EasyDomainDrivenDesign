namespace GHLearning.DomainDrivenDesignSample.Domain.SeedWork;

public interface IDomainEvent
{
	DateTimeOffset PublishAt { get; }
}