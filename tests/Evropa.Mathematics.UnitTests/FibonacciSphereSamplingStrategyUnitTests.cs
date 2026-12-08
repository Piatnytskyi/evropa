namespace Evropa.Mathematics.UnitTests;

using System;
using System.Collections.Generic;
using System.Numerics;
using Evropa.Mathematics.Sampling;
using Evropa.Mathematics.Sampling.Strategies;
using Evropa.Mathematics.Sampling.Surfaces;
using Evropa.Mathematics.UnitTests.Data;
using MathNet.Numerics.Random;

public class FibonacciSphereSamplingStrategyUnitTests
{
    private const float UnitSphereTolerance = 1e-4f;

    [Fact]
    public void Constructor_WithNullRandomSource_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new FibonacciSphereSamplingStrategy(null!));
    }

    [Fact]
    public void Sampler_WithNullStrategy_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new SurfaceSampler<SphereSamplingSurface>(null!));
    }

    [Theory]
    [ClassData(typeof(FibonacciSphereSamplingStrategyPositiveData))]
    public void Sample_ReturnsRequestedNumberOfPoints(int count, float jitter)
    {
        var result = CreateSampler(seed: 42).Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count, jitter));

        Assert.NotNull(result);
        Assert.Equal(count, result.Length);
    }

    [Theory]
    [ClassData(typeof(FibonacciSphereSamplingStrategyPositiveData))]
    public void Sample_AllPointsLieOnUnitSphere(int count, float jitter)
    {
        var result = CreateSampler(seed: 42).Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count, jitter));

        Assert.All(result, point =>
        {
            float length = point.Length();
            Assert.True(
                MathF.Abs(length - 1f) < UnitSphereTolerance,
                $"Point ({point.X}, {point.Y}, {point.Z}) has length {length}, expected 1.");
        });
    }

    [Fact]
    public void Sample_WithOffsetSphere_AllPointsLieOnSurface()
    {
        var center = new Vector3(10f, -5f, 3f);
        const float radius = 2.5f;
        var surface = new SphereSamplingSurface(center, radius);

        var result = CreateSampler(seed: 42).Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(surface, 200));

        Assert.All(result, point =>
        {
            Assert.True(
                surface.Contains(point, UnitSphereTolerance),
                $"Point ({point.X}, {point.Y}, {point.Z}) is not on sphere surface.");
        });
    }

    [Theory]
    [ClassData(typeof(FibonacciSphereSamplingStrategyPositiveData))]
    public void Sample_WithoutJitter_IsDeterministic(int count, float jitter)
    {
        _ = jitter;

        var samplerA = CreateSampler(seed: 1);
        var samplerB = CreateSampler(seed: 2);

        var resultA = samplerA.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count));
        var resultB = samplerB.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count));

        Assert.Equal(resultA, resultB);
    }

    [Theory]
    [ClassData(typeof(FibonacciSphereSamplingStrategyPositiveData))]
    public void Sample_WithSameSeedAndJitter_IsDeterministic(int count, float jitter)
    {
        _ = jitter;

        var samplerA = CreateSampler(seed: 123);
        var samplerB = CreateSampler(seed: 123);

        var resultA = samplerA.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count, 0.5f));
        var resultB = samplerB.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count, 0.5f));

        Assert.Equal(resultA, resultB);
    }

    [Theory]
    [ClassData(typeof(FibonacciSphereSamplingStrategyPositiveData))]
    public void Sample_WithJitter_DiffersFromUnJittered(int count, float jitter)
    {
        _ = jitter;

        var sampler = CreateSampler(seed: 7);
        var unjittered = sampler.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count));
        var jittered = sampler.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count, 0.5f));

        Assert.NotEqual(unjittered, jittered);
    }

    [Theory]
    [ClassData(typeof(FibonacciSphereSamplingStrategyPositiveData))]
    public void Sample_PointsAreUnique(int count, float jitter)
    {
        var result = CreateSampler(seed: 42).Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), count, jitter));

        var unique = new HashSet<Vector3>(result);
        Assert.Equal(count, unique.Count);
    }

    [Fact]
    public void Sample_CalledMultipleTimes_ReusesRandomBuffersWithoutError()
    {
        var sampler = CreateSampler(seed: 42);

        var result1 = sampler.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), 50, 0.5f));
        var result2 = sampler.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), 100, 0.5f));
        var result3 = sampler.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), 25, 0.5f));

        Assert.Equal(50, result1.Length);
        Assert.Equal(100, result2.Length);
        Assert.Equal(25, result3.Length);
    }

    [Fact]
    public void Sample_WithZeroCount_ReturnsEmptyArray()
    {
        var result = CreateSampler(seed: 42).Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(new SphereSamplingSurface(Vector3.Zero, 1f), 0));

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    private static ISurfaceSampler<SphereSamplingSurface> CreateSampler(int seed) =>
        new SurfaceSampler<SphereSamplingSurface>(
            new FibonacciSphereSamplingStrategy(new MersenneTwister(seed: seed)));
}
