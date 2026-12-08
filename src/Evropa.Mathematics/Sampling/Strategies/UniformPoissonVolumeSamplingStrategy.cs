namespace Evropa.Mathematics.Sampling.Strategies;

using System;
using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;
using MathNet.Numerics.Random;

// Adapted from java source by Herman Tulleken
// http://www.luma.co.za/labs/2008/02/27/poisson-disk-sampling/

// The algorithm is from the "Fast Poisson Disk Sampling in Arbitrary Dimensions" paper by Robert Bridson
// http://www.cs.ubc.ca/~rbridson/docs/bridson-siggraph07-poissondisk.pdf

public class UniformPoissonVolumeSamplingStrategy<TRegion> : IVolumeSamplingStrategy<TRegion>
    where TRegion : ISamplingRegion<Vector3>
{
    private const int InitialCapacity = 64;

    private readonly RandomSource _randomSource;
    private readonly int _pointsPerIteration;

    public UniformPoissonVolumeSamplingStrategy(RandomSource randomSource, int pointsPerIteration = 30)
    {
        _randomSource = randomSource ?? throw new ArgumentNullException(nameof(randomSource));
        _pointsPerIteration = pointsPerIteration;
    }

    public Vector3[] Sample(VolumeSamplingParameters<TRegion> param)
    {
        var region = param.Region;
        var minimumDistance = param.MinimumDistance;

        var min = region.Min;
        var max = region.Max;
        var dimensions = max - min;
        var cellSize = minimumDistance / MathConstants.SquareRootThree;

        var settings = new VolumeSettings
        {
            Min = min,
            Dimensions = dimensions,
            CellSize = cellSize,
            MinimumDistance = minimumDistance,
            GridWidth = (int)(dimensions.X / cellSize) + 1,
            GridHeight = (int)(dimensions.Y / cellSize) + 1,
            GridDepth = (int)(dimensions.Z / cellSize) + 1
        };

        var state = new VolumeState
        {
            Grid = new Vector3?[settings.GridWidth, settings.GridHeight, settings.GridDepth],
            ActivePoints = new Vector3[InitialCapacity],
            ActivePointsCount = 0,
            Points = new Vector3[InitialCapacity],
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

    private void AddFirstPoint(TRegion region, ref VolumeSettings settings, ref VolumeState state)
    {
        while (true)
        {
            var p = new Vector3(
                (float)(settings.Min.X + settings.Dimensions.X * _randomSource.NextDouble()),
                (float)(settings.Min.Y + settings.Dimensions.Y * _randomSource.NextDouble()),
                (float)(settings.Min.Z + settings.Dimensions.Z * _randomSource.NextDouble()));

            if (!region.Contains(p))
                continue;

            var index = Denormalize(p, settings.Min, settings.CellSize);
            state.Grid[(int)index.X, (int)index.Y, (int)index.Z] = p;
            Append(ref state.ActivePoints, ref state.ActivePointsCount, p);
            Append(ref state.Points, ref state.PointsCount, p);
            return;
        }
    }

    private bool AddNextPoint(TRegion region, Vector3 point, ref VolumeSettings settings, ref VolumeState state)
    {
        var q = GenerateRandomAround(point, settings.MinimumDistance);
        if (!region.Contains(q))
            return false;

        var qIndex = Denormalize(q, settings.Min, settings.CellSize);

        for (var i = (int)Math.Max(0, qIndex.X - 2); i < Math.Min(settings.GridWidth, qIndex.X + 3); i++)
            for (var j = (int)Math.Max(0, qIndex.Y - 2); j < Math.Min(settings.GridHeight, qIndex.Y + 3); j++)
                for (var k = (int)Math.Max(0, qIndex.Z - 2); k < Math.Min(settings.GridDepth, qIndex.Z + 3); k++)
                    if (state.Grid[i, j, k].HasValue && Vector3.Distance(state.Grid[i, j, k]!.Value, q) < settings.MinimumDistance)
                        return false;

        Append(ref state.ActivePoints, ref state.ActivePointsCount, q);
        Append(ref state.Points, ref state.PointsCount, q);
        state.Grid[(int)qIndex.X, (int)qIndex.Y, (int)qIndex.Z] = q;
        return true;
    }

    private Vector3 GenerateRandomAround(Vector3 center, float minimumDistance)
    {
        var radius = minimumDistance + minimumDistance * _randomSource.NextDouble();
        var theta = MathConstants.TwoPi * _randomSource.NextDouble();
        var phi = Math.Acos(2.0 * _randomSource.NextDouble() - 1.0);
        var sinPhi = Math.Sin(phi);

        return center + new Vector3(
            (float)(radius * sinPhi * Math.Cos(theta)),
            (float)(radius * sinPhi * Math.Sin(theta)),
            (float)(radius * Math.Cos(phi)));
    }

    private static Vector3 Denormalize(Vector3 point, Vector3 origin, double cellSize) =>
        new(
            (int)((point.X - origin.X) / cellSize),
            (int)((point.Y - origin.Y) / cellSize),
            (int)((point.Z - origin.Z) / cellSize));

    private static void Append(ref Vector3[] array, ref int count, Vector3 value)
    {
        if (count == array.Length)
            Array.Resize(ref array, array.Length * 2);
        array[count++] = value;
    }

    private static Vector3[] Trim(Vector3[] array, int count)
    {
        if (count == array.Length)
            return array;

        var result = new Vector3[count];
        Array.Copy(array, result, count);
        return result;
    }

    private struct VolumeSettings
    {
        public Vector3 Min;
        public Vector3 Dimensions;
        public float MinimumDistance;
        public float CellSize;
        public int GridWidth, GridHeight, GridDepth;
    }

    private struct VolumeState
    {
        public Vector3?[,,] Grid;
        public Vector3[] ActivePoints;
        public int ActivePointsCount;
        public Vector3[] Points;
        public int PointsCount;
    }
}
