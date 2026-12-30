namespace Kovan.Domain.Entities;

public sealed class ApplicationHandler
{
    public Guid ClientApplicationId { get; private set; }

    public string HandlerKey { get; private set; } = string.Empty;

    private ApplicationHandler()
    {
    }

    public static ApplicationHandler Allow(
        Guid clientApplicationId,
        string handlerKey)
    {
        if (clientApplicationId == Guid.Empty)
            throw new ArgumentException(
                "Client application ID is required.",
                nameof(clientApplicationId));

        ArgumentException.ThrowIfNullOrWhiteSpace(handlerKey);

        if (handlerKey.Length > 100 ||
            handlerKey.Any(char.IsWhiteSpace))
            throw new ArgumentException(
                "Invalid handler key.",
                nameof(handlerKey));

        return new ApplicationHandler
        {
            ClientApplicationId = clientApplicationId,
            HandlerKey = handlerKey
        };
    }
} 