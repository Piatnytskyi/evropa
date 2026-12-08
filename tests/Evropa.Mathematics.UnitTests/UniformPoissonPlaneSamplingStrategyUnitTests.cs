namespace Evropa.Mathematics.UnitTests;

using System.Numerics;
using Evropa.Mathematics.Sampling;
using Evropa.Mathematics.Sampling.Regions;
using Evropa.Mathematics.Sampling.Strategies;
using Evropa.Mathematics.UnitTests.Data;
using MathNet.Numerics.Random;

public class UniformPoissonPlaneSamplingStrategyUnitTests
{
    [Theory]
    [ClassData(typeof(UniformPoissonPlaneSamplingStrategyPositiveData))]
    public void SampleCircle_WithVariousParameters_ReturnsValidPoints(
        Vector2 center, float radius, float minimumDistance, int pointsPerIteration)
    {
        var region = new CircleSamplingRegion(center, radius);
        var result = CreateSampler<CircleSamplingRegion>(pointsPerIteration)
            .Sample(new PlaneSamplingParameters<CircleSamplingRegion>(region, minimumDistance));

        Assert.NotNull(result);
        Assert.All(result, point =>
        {
            var distance = Vector2.Distance(center, point);
            Assert.True(distance <= radius,
                $"Point ({point.X}, {point.Y}) is outside circle radius {radius} at distance {distance} from center ({center.X}, {center.Y})");
        });

        for (int i = 0; i < result.Length; i++)
        {
            for (int j = i + 1; j < result.Length; j++)
            {
                var distance = Vector2.Distance(result[i], result[j]);
                Assert.True(distance >= minimumDistance,
                    $"Points at index {i} and {j} are closer than minimum distance: {distance} < {minimumDistance}");
                Assert.False(result[i] == result[j],
                    $"Points at index {i} and {j} are identical: ({result[i].X}, {result[i].Y})");
            }
        }
    }

    [Fact]
    public void SampleHexagon_WithStandardParameters_ReturnsValidPoints()
    {
        var center = new Vector2(100, 100);
        var radius = 50.0f;
        var minimumDistance = 10.0f;
        var region = new HexagonSamplingRegion(center, radius, HexagonOrientation.PointyTop);

        var result = CreateSampler<HexagonSamplingRegion>(pointsPerIteration: 30)
            .Sample(new PlaneSamplingParameters<HexagonSamplingRegion>(region, minimumDistance));

        Assert.NotNull(result);
        Assert.All(result, point =>
        {
            Assert.True(region.Contains(point),
                $"Point ({point.X}, {point.Y}) is outside hexagon");
        });

        for (int i = 0; i < result.Length; i++)
        {
            for (int j = i + 1; j < result.Length; j++)
            {
                var distance = Vector2.Distance(result[i], result[j]);
                Assert.True(distance >= minimumDistance,
                    $"Points at index {i} and {j} are closer than minimum distance: {distance} < {minimumDistance}");
            }
        }
    }

    [Fact]
    public void SampleHexagon_FlatTop_ReturnsValidPoints()
    {
        var center = new Vector2(100, 100);
        var radius = 50.0f;
        var minimumDistance = 10.0f;
        var region = new HexagonSamplingRegion(center, radius, HexagonOrientation.FlatTop);

        var result = CreateSampler<HexagonSamplingRegion>(pointsPerIteration: 30)
            .Sample(new PlaneSamplingParameters<HexagonSamplingRegion>(region, minimumDistance));

        Assert.NotNull(result);
        Assert.All(result, point =>
        {
            Assert.True(region.Contains(point),
                $"Point ({point.X}, {point.Y}) is outside hexagon");
        });

        for (int i = 0; i < result.Length; i++)
        {
            for (int j = i + 1; j < result.Length; j++)
            {
                var distance = Vector2.Distance(result[i], result[j]);
                Assert.True(distance >= minimumDistance,
                    $"Points at index {i} and {j} are closer than minimum distance: {distance} < {minimumDistance}");
            }
        }
    }

    private static IPlaneSampler<TRegion> CreateSampler<TRegion>(int pointsPerIteration)
        where TRegion : ISamplingRegion<Vector2> =>
        new PlaneSampler<TRegion>(
            new UniformPoissonPlaneSamplingStrategy<TRegion>(
                new MersenneTwister(),
                pointsPerIteration));
}


