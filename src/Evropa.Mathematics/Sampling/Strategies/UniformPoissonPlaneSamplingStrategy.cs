namespace Evropa.Mathematics.Sampling.Strategies;

using System;
using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;
using MathNet.Numerics.Random;

// Adapted from java source by Herman Tulleken
// http://www.luma.co.za/labs/2008/02/27/poisson-disk-sampling/

// The algorithm is from the "Fast Poisson Disk Sampling in Arbitrary Dimensions" paper by Robert Bridson
// http://www.cs.ubc.ca/~rbridson/docs/bridson-siggraph07-poissondisk.pdf

public class UniformPoissonPlaneSamplingStrategy<TRegion> : IPlaneSamplingStrategy<TRegion>
    where TRegion : ISamplingRegion<Vector2>
{
    private const int InitialCapacity = 64;

    private readonly RandomSource _randomSource;
    private readonly int _pointsPerIteration;

    public UniformPoissonPlaneSamplingStrategy(RandomSource randomSource, int pointsPerIteration = 30)
    {
        _randomSource = randomSource ?? throw new ArgumentNullException(nameof(randomSource));
        _pointsPerIteration = pointsPerIteration;
    }

    public Vector2[] Sample(PlaneSamplingParameters<TRegion> param)
    {
        var region = param.Region;
        var minimumDistance = param.MinimumDistance;

        var min = region.Min;
        var max = region.Max;
        var dimensions = max - min;
        var cellSize = minimumDistance / MathConstants.SquareRootTwo;

        var settings = new PlaneSettings
        {
            Min = min,
            Dimensions = dimensions,
            CellSize = cellSize,
            MinimumDistance = minimumDistance,
            GridWidth = (int)(dimensions.X / cellSize) + 1,
            GridHeight = (int)(dimensions.Y / cellSize) + 1
        };

        var state = new PlaneState
        {
            Grid = new Vector2?[settings.GridWidth, settings.GridHeight],
            ActivePoints = new Vector2[InitialCapacity],
            ActivePointsCount = 0,
            Points = new Vector2[InitialCapacity],
            PointsCount = 0
        };

        AddFirstPoint(region, ref settings, ref state);

        while (state.ActivePointsCount != 0)
        {
            var listIndex = _randomSource.Next(state.ActivePointsCount);
            var point = state.ActivePoints[listIndex];
            var found = false;

            for (var k = 0; k < _pointsPerIteration; k++)
                found |= AddNextPoint(region, point, ref settings, ref state);

            if (!found)
                state.ActivePoints[listIndex] = state.ActivePoints[--state.ActivePointsCount];
        }

        return Trim(state.Points, state.PointsCount);
    }

    private void AddFirstPoint(TRegion region, ref PlaneSettings settings, ref PlaneState state)
    {
        while (true)
        {
            var p = new Vector2(
                (float)(settings.Min.X + settings.Dimensions.X * _randomSource.NextDouble()),
                (float)(settings.Min.Y + settings.Dimensions.Y * _randomSource.NextDouble()));

            if (!region.Contains(p))
                continue;

            var index = Denormalize(p, settings.Min, settings.CellSize);
            state.Grid[(int)index.X, (int)index.Y] = p;
            Append(ref state.ActivePoints, ref state.ActivePointsCount, p);
            Append(ref state.Points, ref state.PointsCount, p);
            return;
        }
    }

    private bool AddNextPoint(TRegion region, Vector2 point, ref PlaneSettings settings, ref PlaneState state)
    {
        var q = GenerateRandomAround(point, settings.MinimumDistance);
        if (!region.Contains(q))
            return false;

        var qIndex = Denormalize(q, settings.Min, settings.CellSize);

        for (var i = (int)Math.Max(0, qIndex.X - 2); i < Math.Min(settings.GridWidth, qIndex.X + 3); i++)
            for (var j = (int)Math.Max(0, qIndex.Y - 2); j < Math.Min(settings.GridHeight, qIndex.Y + 3); j++)
                if (state.Grid[i, j].HasValue && Vector2.Distance(state.Grid[i, j]!.Value, q) < settings.MinimumDistance)
                    return false;

        Append(ref state.ActivePoints, ref state.ActivePointsCount, q);
        Append(ref state.Points, ref state.PointsCount, q);
        state.Grid[(int)qIndex.X, (int)qIndex.Y] = q;
        return true;
    }

    private Vector2 GenerateRandomAround(Vector2 center, float minimumDistance)
    {
        var radius = minimumDistance + minimumDistance * _randomSource.NextDouble();
        var angle = MathConstants.TwoPi * _randomSource.NextDouble();
        return new Vector2(
            (float)(center.X + radius * Math.Sin(angle)),
            (float)(center.Y + radius * Math.Cos(angle)));
    }

    private static Vector2 Denormalize(Vector2 point, Vector2 origin, double cellSize) =>
        new((int)((point.X - origin.X) / cellSize), (int)((point.Y - origin.Y) / cellSize));

    private static void Append(ref Vector2[] array, ref int count, Vector2 value)
    {
        if (count == array.Length)
            Array.Resize(ref array, array.Length * 2);
        array[count++] = value;
    }

    private static Vector2[] Trim(Vector2[] array, int count)
    {
        if (count == array.Length)
            return array;

        var result = new Vector2[count];
        Array.Copy(array, result, count);
        return result;
    }

    private struct PlaneSettings
    {
        public Vector2 Min;
        public Vector2 Dimensions;
        public float MinimumDistance;
        public float CellSize;
        public int GridWidth, GridHeight;
    }

    private struct PlaneState
    {
        public Vector2?[,] Grid;
        public Vector2[] ActivePoints;
        public int ActivePointsCount;
        public Vector2[] Points;
        public int PointsCount;
    }
}
