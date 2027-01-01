using Kovan.Application.Common.Security;
using Kovan.Application.Jobs.Contracts;

namespace Kovan.Application.Jobs.UseCases;

public sealed class GetJobDefinition(
    IJobDefinitionReader reader)
{
    public async Task<GetJobDefinitionResult> ExecuteAsync(
        ClientApplicationScope scope,
        Guid jobDefinitionId,
        CancellationToken cancellationToken = default)
    {
        if (!scope.CanReadJobs)
        {
            return new GetJobDefinitionResult(
                GetJobDefinitionStatus.Forbidden);
        }

        var job = await reader.GetByIdAsync(
            scope.ClientApplicationId,
            jobDefinitionId,
            cancellationToken);

        if (job is null)
        {
            return new GetJobDefinitionResult(
                GetJobDefinitionStatus.NotFound);
        }

        return new GetJobDefinitionResult(
            GetJobDefinitionStatus.Found,
            job);
    }
}