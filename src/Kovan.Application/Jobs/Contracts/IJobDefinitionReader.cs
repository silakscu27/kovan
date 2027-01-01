namespace Kovan.Application.Jobs.Contracts;

public interface IJobDefinitionReader
{
    Task<JobDefinitionDetails?> GetByIdAsync(
        Guid clientApplicationId,
        Guid jobDefinitionId,
        CancellationToken cancellationToken = default);
}