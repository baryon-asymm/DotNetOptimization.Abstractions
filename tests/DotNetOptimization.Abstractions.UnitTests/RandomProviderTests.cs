using DotNetOptimization.Abstractions;

namespace DotNetOptimization.Abstractions.UnitTests;

/// <summary>
/// Contract tests for the default <see cref="RandomProvider"/>. These assert invariants that
/// must hold for every draw regardless of the (non-reproducible) underlying sequence.
/// </summary>
public class RandomProviderTests
{
    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(1000)]
    public void Next_AlwaysReturnsValueInRange(int maxValue)
    {
        var provider = new RandomProvider();

        for (var i = 0; i < 10_000; i++)
        {
            var value = provider.Next(maxValue);

            Assert.InRange(value, 0, maxValue - 1);
        }
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void NextDouble_AlwaysReturnsValueInUnitInterval()
    {
        var provider = new RandomProvider();

        for (var i = 0; i < 10_000; i++)
        {
            var value = provider.NextDouble();

            Assert.True(value >= 0.0 && value < 1.0, $"Value {value} was outside [0.0, 1.0).");
        }
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void RandomProvider_IsUsableThroughBaseAbstraction()
    {
        BaseRandomProvider provider = new RandomProvider();

        Assert.InRange(provider.Next(5), 0, 4);
        Assert.True(provider.NextDouble() is >= 0.0 and < 1.0);
    }
}
