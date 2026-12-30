using Kovan.Domain.Entities;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class ClientApplicationTests
{
    [Fact]
    public void Register_ShouldCreateActiveApplication()
    {
        // Arrange
        var createdAtUtc = new DateTimeOffset(
            2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

        // Act
        var application = ClientApplication.Register(
            "CRM",
            "CRM application",
            true,
            true,
            createdAtUtc);

        // Assert
        Assert.NotEqual(Guid.Empty, application.Id);
        Assert.Equal("CRM", application.Name);
        Assert.True(application.IsActive);
        Assert.True(application.AllowsJobSubmission());
        Assert.True(application.AllowsJobReading());
        Assert.Equal(createdAtUtc, application.CreatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Register_WithEmptyName_ShouldThrow(string name)
    {
        Assert.Throws<ArgumentException>(() =>
            ClientApplication.Register(
                name,
                null,
                true,
                true,
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Deactivate_ShouldDenyAllJobOperations()
    {
        // Arrange
        var application = ClientApplication.Register(
            "ERP",
            null,
            true,
            true,
            DateTimeOffset.UtcNow);

        // Act
        application.Deactivate();

        // Assert
        Assert.False(application.IsActive);
        Assert.False(application.AllowsJobSubmission());
        Assert.False(application.AllowsJobReading());
    }

    [Fact]
    public void Application_WithoutSubmitPermission_ShouldDenySubmission()
    {
        // Arrange
        var application = ClientApplication.Register(
            "ERP",
            null,
            false,
            true,
            DateTimeOffset.UtcNow);

        // Assert
        Assert.False(application.AllowsJobSubmission());
        Assert.True(application.AllowsJobReading());
    }
}