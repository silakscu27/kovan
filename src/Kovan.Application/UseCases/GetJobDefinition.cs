using Kovan.Application.Jobs.Contracts;

namespace Kovan.Application.Jobs.UseCases;

public enum GetJobDefinitionStatus
{
    Found,
    NotFound,
    Forbidden
}

public sealed record GetJobDefinitionResult(
    GetJobDefinitionStatus Status,
    JobDefinitionDetails? Job = null);