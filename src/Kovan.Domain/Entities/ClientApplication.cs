namespace Kovan.Domain.Entities;

public sealed class ClientApplication
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public bool CanSubmitJobs { get; private set; }

    public bool CanReadJobs { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    private ClientApplication()
    {
    }

    public static ClientApplication Register(
        string name,
        string? description,
        bool canSubmitJobs,
        bool canReadJobs,
        DateTimeOffset createdAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        name = name.Trim();

        description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        if (name.Length > 100)
            throw new ArgumentException(
                "Application name cannot exceed 100 characters.",
                nameof(name));

        if (description is not null && description.Length > 500)
            throw new ArgumentException(
                "Description cannot exceed 500 characters.",
                nameof(description));

        return new ClientApplication
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            IsActive = true,
            CanSubmitJobs = canSubmitJobs,
            CanReadJobs = canReadJobs,
            CreatedAtUtc = createdAtUtc.ToUniversalTime()
        };
    }

    public bool AllowsJobSubmission()
    {
        return IsActive && CanSubmitJobs;
    }

    public bool AllowsJobReading()
    {
        return IsActive && CanReadJobs;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}