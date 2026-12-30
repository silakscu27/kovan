namespace Kovan.Domain.Entities;

public sealed class ApiCredential
{
    private byte[] _keyHash = [];

    public Guid Id { get; private set; }

    public Guid ClientApplicationId { get; private set; }

    public string KeyIdentifier { get; private set; } = string.Empty;

    public byte[] KeyHash
    {
        get => _keyHash.ToArray();
        private set => _keyHash = value.ToArray();
    }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    private ApiCredential()
    {
    }

    public static ApiCredential Register(
        Guid clientApplicationId,
        string keyIdentifier,
        byte[] keyHash,
        DateTimeOffset createdAtUtc)
    {
        if (clientApplicationId == Guid.Empty)
            throw new ArgumentException(
                "Client application ID is required.",
                nameof(clientApplicationId));

        ArgumentException.ThrowIfNullOrWhiteSpace(keyIdentifier);
        ArgumentNullException.ThrowIfNull(keyHash);

        if (keyIdentifier.Length > 100 ||
            keyIdentifier.Any(char.IsWhiteSpace))
            throw new ArgumentException(
                "Invalid key identifier.",
                nameof(keyIdentifier));

        if (keyHash.Length != 32)
            throw new ArgumentException(
                "Key hash must contain 32 bytes.",
                nameof(keyHash));

        return new ApiCredential
        {
            Id = Guid.NewGuid(),
            ClientApplicationId = clientApplicationId,
            KeyIdentifier = keyIdentifier,
            KeyHash = keyHash,
            IsActive = true,
            CreatedAtUtc = createdAtUtc.ToUniversalTime()
        };
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}