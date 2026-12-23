using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Core.Tests.Recipes;

public class ParameterLimitsTests
{
    [Fact]
    public void Constructor_WithMinLessThanMax_SetsMinAndMax()
    {
        // Arrange + Act
        var limits = new ParameterLimits(20, 95);

        // Assert
        Assert.Equal(20m, limits.Min);
        Assert.Equal(95m, limits.Max);
    }

    [Theory]
    [InlineData(95, 20)]   // min greater than max
    [InlineData(50, 50)]   // min equal to max
    public void Constructor_WithMinNotLessThanMax_Throws(int min, int max)
    {
        Assert.Throws<ArgumentException>(() => new ParameterLimits(min, max));
    }

    [Theory]
    [InlineData(20, true)]    // lower edge counts as inside
    [InlineData(80, true)]
    [InlineData(95, true)]    // upper edge counts as inside
    [InlineData(19.9, false)]
    [InlineData(95.1, false)]
    public void Contains_ReturnsWhetherValueIsInsideLimits(double value, bool expected)
    {
        // Arrange
        var limits = new ParameterLimits(20, 95);

        // Act
        var result = limits.Contains((decimal)value);

        // Assert
        Assert.Equal(expected, result);
    }
}