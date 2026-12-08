namespace Evropa.Mathematics.Sampling.Surfaces;

using System;
using System.Numerics;

public readonly struct SphereSamplingSurface : ISamplingSurface
{
    public Vector3 Center { get; }
    public float Radius { get; }

    public Vector3 Min => Center - new Vector3(Radius);
    public Vector3 Max => Center + new Vector3(Radius);

    public SphereSamplingSurface(Vector3 center, float radius)
    {
        Center = center;
        Radius = radius;
    }

    public bool Contains(Vector3 point, float tolerance) =>
        MathF.Abs(Vector3.Distance(Center, point) - Radius) <= tolerance;
}
