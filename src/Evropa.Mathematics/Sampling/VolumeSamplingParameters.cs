namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;

public readonly record struct VolumeSamplingParameters<TRegion>(TRegion Region, float MinimumDistance)
    where TRegion : ISamplingRegion<Vector3>;
