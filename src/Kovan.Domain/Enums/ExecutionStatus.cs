namespace Kovan.Domain.Enums;

public enum ExecutionStatus
{
    Scheduled = 1,
    Queued = 2,
    Running = 3,
    RetryScheduled = 4,
    RecoveryRequired = 5,
    Succeeded = 6,
    Failed = 7,
    Skipped = 8
}