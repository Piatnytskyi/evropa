namespace Evropa.World.UnitTests;

using System;
using System.Numerics;
using Evropa.Mathematics.Projection;
using Evropa.Mathematics.Sampling;
using Evropa.Mathematics.Sampling.Strategies;
using Evropa.Mathematics.Sampling.Surfaces;
using Evropa.Mathematics.Tessellation;
using Evropa.Mathematics.Triangulation;
using Evropa.World.Application.Worlds;
using MathNet.Numerics.Random;

public class WorldBuilderUnitTests
{
    private const float SphereTolerance = 1e-3f;

    [Fact]
    public void Build_WithGrid_AllCellVerticesLieOnSurface()
    {
        var surface = new SphereSamplingSurface(Vector3.Zero, radius: 5f);
        var world = CreateBuilder()
            .WithGrid(surface, pointCount: 100, jitter: 0.5f)
            .Build();

        Assert.NotNull(world.Grid);
        Assert.NotEmpty(world.Grid);

        Assert.All(world.Grid, cell =>
        {
            Assert.All(cell, point =>
            {
                Assert.True(
                    surface.Contains(point, SphereTolerance),
                    $"Point ({point.X}, {point.Y}, {point.Z}) is not on sphere surface.");
            });
        });
    }

    [Fact]
    public void Build_WithoutGrid_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => CreateBuilder().Build());
    }

    private static IWorldBuilder CreateBuilder()
    {
        var sampler = new SurfaceSampler<SphereSamplingSurface>(
            new FibonacciSphereSamplingStrategy(new MersenneTwister(seed: 42)));

        return new WorldBuilder(
            sampler,
            new StereographicProjector(),
            new DelaunayTriangulator(),
            new PseudoVoronoiCalculator());
    }
}
