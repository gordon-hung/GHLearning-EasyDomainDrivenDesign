namespace GHLearning.DomainDrivenDesignSample.Domain.SeedWork;

public interface IRepository : IAggregateRoot
{
	IUnitOfWork UnitOfWork { get; }
}