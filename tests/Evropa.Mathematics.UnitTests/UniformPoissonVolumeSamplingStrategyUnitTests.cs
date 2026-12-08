namespace Evropa.Mathematics.UnitTests;

using System.Numerics;
using Evropa.Mathematics.Sampling;
using Evropa.Mathematics.Sampling.Regions;
using Evropa.Mathematics.Sampling.Strategies;
using Evropa.Mathematics.UnitTests.Data;
using MathNet.Numerics.Random;

public class UniformPoissonVolumeSamplingStrategyUnitTests
{
    [Theory]
    [ClassData(typeof(UniformPoissonVolumeSamplingStrategyPositiveData))]
    public void SampleBall_WithVariousParameters_ReturnsValidPoints(
        Vector3 center, float radius, float minimumDistance, int pointsPerIteration)
    {
        var region = new BallSamplingRegion(center, radius);
        var result = CreateSampler<BallSamplingRegion>(pointsPerIteration)
            .Sample(new VolumeSamplingParameters<BallSamplingRegion>(region, minimumDistance));

        Assert.NotNull(result);
        Assert.All(result, point =>
        {
            var distance = Vector3.Distance(center, point);
            Assert.True(distance <= radius,
                $"Point ({point.X}, {point.Y}, {point.Z}) is outside ball radius {radius} at distance {distance}");
        });

        for (int i = 0; i < result.Length; i++)
        {
            for (int j = i + 1; j < result.Length; j++)
            {
                var distance = Vector3.Distance(result[i], result[j]);
                Assert.True(distance >= minimumDistance,
                    $"Points at index {i} and {j} are closer than minimum distance: {distance} < {minimumDistance}");
            }
        }
    }

    [Fact]
    public void SampleBox_WithStandardParameters_ReturnsValidPoints()
    {
        var min = new Vector3(0, 0, 0);
        var max = new Vector3(50, 50, 50);
        var minimumDistance = 10.0f;
        var region = new BoxSamplingRegion(min, max);

        var result = CreateSampler<BoxSamplingRegion>(pointsPerIteration: 30)
            .Sample(new VolumeSamplingParameters<BoxSamplingRegion>(region, minimumDistance));

        Assert.NotNull(result);
        Assert.All(result, point =>
        {
            Assert.True(region.Contains(point),
                $"Point ({point.X}, {point.Y}, {point.Z}) is outside box");
        });

        for (int i = 0; i < result.Length; i++)
        {
            for (int j = i + 1; j < result.Length; j++)
            {
                var distance = Vector3.Distance(result[i], result[j]);
                Assert.True(distance >= minimumDistance,
                    $"Points at index {i} and {j} are closer than minimum distance: {distance} < {minimumDistance}");
            }
        }
    }

    private static IVolumeSampler<TRegion> CreateSampler<TRegion>(int pointsPerIteration)
        where TRegion : ISamplingRegion<Vector3> =>
        new VolumeSampler<TRegion>(
            new UniformPoissonVolumeSamplingStrategy<TRegion>(
                new MersenneTwister(),
                pointsPerIteration));
}


