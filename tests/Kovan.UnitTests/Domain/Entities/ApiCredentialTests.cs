using Kovan.Domain.Entities;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class ApiCredentialTests
{
    [Fact]
    public void Register_ShouldCreateActiveCredential()
    {
        // Arrange
        var applicationId = Guid.NewGuid();
        var hash = new byte[32];

        // Act
        var credential = ApiCredential.Register(
            applicationId,
            "key_123",
            hash,
            DateTimeOffset.UtcNow);

        // Assert
        Assert.NotEqual(Guid.Empty, credential.Id);
        Assert.Equal(applicationId, credential.ClientApplicationId);
        Assert.Equal("key_123", credential.KeyIdentifier);
        Assert.True(credential.IsActive);
        Assert.Equal(hash, credential.KeyHash);
    }

    [Theory]
    [InlineData(31)]
    [InlineData(33)]
    public void Register_WithInvalidHashLength_ShouldThrow(int length)
    {
        Assert.Throws<ArgumentException>(() =>
            ApiCredential.Register(
                Guid.NewGuid(),
                "key_123",
                new byte[length],
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public void KeyHash_ShouldBeProtectedFromExternalChanges()
    {
        // Arrange
        var hash = new byte[32];
        hash[0] = 1;

        var credential = ApiCredential.Register(
            Guid.NewGuid(),
            "key_123",
            hash,
            DateTimeOffset.UtcNow);

        // Act
        hash[0] = 100;

        var copiedHash = credential.KeyHash;
        copiedHash[0] = 200;

        // Assert
        Assert.Equal((byte)1, credential.KeyHash[0]);
    }
}