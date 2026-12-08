namespace Evropa.World.Application.Worlds;

using System;
using System.Numerics;
using Evropa.Mathematics.Projection;
using Evropa.Mathematics.Sampling;
using Evropa.Mathematics.Sampling.Surfaces;
using Evropa.Mathematics.Tessellation;
using Evropa.Mathematics.Triangulation;
using Evropa.World.Domain.Worlds;

public class WorldBuilder : IWorldBuilder
{
    private readonly ISurfaceSampler<SphereSamplingSurface> _sphereSampler;
    private readonly IStereographicProjector _projector;
    private readonly ITriangulator _triangulator;
    private readonly IVoronoiCalculator _voronoiCalculator;

    private Vector3[][]? _grid;

    public WorldBuilder(
        ISurfaceSampler<SphereSamplingSurface> sphereSampler,
        IStereographicProjector projector,
        ITriangulator triangulator,
        IVoronoiCalculator voronoiCalculator)
    {
        _sphereSampler = sphereSampler ?? throw new ArgumentNullException(nameof(sphereSampler));
        _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        _triangulator = triangulator ?? throw new ArgumentNullException(nameof(triangulator));
        _voronoiCalculator = voronoiCalculator ?? throw new ArgumentNullException(nameof(voronoiCalculator));
    }

    public IWorldBuilder WithGrid(SphereSamplingSurface surface, int pointCount, float jitter = 0f)
    {
        _grid = BuildGrid(surface, pointCount, jitter);
        return this;
    }

    public World Build()
    {
        if (_grid is null)
        {
            throw new InvalidOperationException(nameof(_grid));
        }

        return new World(_grid);
    }

    private Vector3[][] BuildGrid(SphereSamplingSurface surface, int pointCount, float jitter)
    {
        var spherePoints = _sphereSampler.Sample(
            new SurfaceSamplingParameters<SphereSamplingSurface>(surface, pointCount, jitter));
        var planePoints = _projector.ProjectToPlane(spherePoints, surface);

        var triangles = _triangulator.Triangulate(planePoints);
        var planeCells = _voronoiCalculator.Calculate(triangles);

        var sphereCells = planeCells.Select(cell => _projector.ProjectToSphere(cell, surface)).ToArray();

        return sphereCells;
    }
}
