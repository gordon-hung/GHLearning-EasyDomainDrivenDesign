namespace GHLearning.DomainDrivenDesignSample.Domain.SeedWork;

public interface IUnitOfWork
{
	Task<int> SaveEntitiesAsync(CancellationToken cancellationToken = default);
}