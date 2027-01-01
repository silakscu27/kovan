namespace Kovan.Application.Common.Security;

public sealed record ClientApplicationScope(
    Guid ClientApplicationId,
    bool CanReadJobs);