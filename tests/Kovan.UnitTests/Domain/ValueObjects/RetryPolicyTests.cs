using Kovan.Domain.ValueObjects;

namespace Kovan.UnitTests.Domain.ValueObjects;

public sealed class RetryPolicyTests
{
    [Fact]
    public void CreateDefault_ShouldUseExpectedValues()
    {
        // Act
        var policy = RetryPolicy.CreateDefault();

        // Assert
        Assert.Equal(3, policy.MaxAttempts);
        Assert.Equal(TimeSpan.FromSeconds(5), policy.InitialDelay);
        Assert.Equal(2m, policy.BackoffMultiplier);
        Assert.Equal(TimeSpan.FromSeconds(300), policy.MaximumDelay);
        Assert.Equal(0.20m, policy.JitterRatio);
    }

    [Fact]
    public void RetryPolicies_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var first = RetryPolicy.CreateDefault();
        var second = RetryPolicy.CreateDefault();

        // Assert
        Assert.Equal(first, second);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void CreateDefault_WithInvalidMaxAttempts_ShouldThrow(
        int maxAttempts)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RetryPolicy.CreateDefault(maxAttempts));
    }
}