namespace Evropa.World.Application.Worlds;

using System;
using System.Numerics;
using Evropa.Mathematics.Projection;
using Evropa.Mathematics.Sampling;
using Evropa.Mathematics.Tessellation;
using Evropa.Mathematics.Triangulation;
using Evropa.World.Domain.Worlds;

public class WorldBuilder : IWorldBuilder
{
    private readonly ISampler<(int Count, float Jitter), Vector3> _sphereSampler;
    private readonly IStereographicProjector _projector;
    private readonly ITriangulator _triangulator;
    private readonly IVoronoiCalculator _voronoiCalculator;

    private Vector3[][]? _grid;

    public WorldBuilder(
        ISampler<(int Count, float Jitter), Vector3> sphereSampler,
        IStereographicProjector projector,
        ITriangulator triangulator,
        IVoronoiCalculator voronoiCalculator)
    {
        _sphereSampler = sphereSampler ?? throw new ArgumentNullException(nameof(sphereSampler));
        _projector = projector ?? throw new ArgumentNullException(nameof(projector));
        _triangulator = triangulator ?? throw new ArgumentNullException(nameof(triangulator));
        _voronoiCalculator = voronoiCalculator ?? throw new ArgumentNullException(nameof(voronoiCalculator));
    }

    public IWorldBuilder WithGrid(int pointCount, float jitter)
    {
        _grid = BuildGrid(pointCount, jitter);
        return this;
    }

    public World Build()
    {
        if (_grid is null)
        {
            throw new InvalidOperationException("Grid must be configured before building a world.");
        }

        return new World(_grid);
    }

    private Vector3[][] BuildGrid(int pointCount, float jitter)
    {
        var spherePoints = _sphereSampler.Sample((pointCount, jitter));
        var planePoints = _projector.ProjectToPlane(spherePoints);

        var triangles = _triangulator.Triangulate(planePoints);
        var planeCells = _voronoiCalculator.Calculate(triangles);

        var sphereCells = new Vector3[planeCells.Length][];
        for (int i = 0; i < planeCells.Length; i++)
        {
            sphereCells[i] = _projector.ProjectToSphere(planeCells[i]);
        }

        return sphereCells;
    }
}
