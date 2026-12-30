namespace Kovan.UnitTests;

public sealed class TestRunnerSmokeTests
{
    [Fact]
    public void TestRunner_ShouldExecuteAssertions()
    {
        // Arrange
        var numbers = new[] { 2, 3 };

        // Act
        var result = numbers.Sum();

        // Assert
        Assert.Equal(5, result);
    }
}