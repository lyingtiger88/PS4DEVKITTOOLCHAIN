namespace Studio.Application.Builds.Models;

public enum BuildExecutionStatus
{
    Queued,
    Configuring,
    Building,
    Succeeded,
    Failed,
    Cancelled
}
