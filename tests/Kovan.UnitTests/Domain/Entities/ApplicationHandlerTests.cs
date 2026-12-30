using Kovan.Domain.Entities;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class ApplicationHandlerTests
{
    [Fact]
    public void Allow_ShouldCreateHandlerPermission()
    {
        // Arrange
        var applicationId = Guid.NewGuid();

        // Act
        var permission = ApplicationHandler.Allow(
            applicationId,
            "send-email");

        // Assert
        Assert.Equal(applicationId, permission.ClientApplicationId);
        Assert.Equal("send-email", permission.HandlerKey);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("send email")]
    public void Allow_WithInvalidHandlerKey_ShouldThrow(
        string handlerKey)
    {
        Assert.Throws<ArgumentException>(() =>
            ApplicationHandler.Allow(
                Guid.NewGuid(),
                handlerKey));
    }
}