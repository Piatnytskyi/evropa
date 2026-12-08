namespace Evropa.Mathematics.Projection;

using System;
using System.Numerics;
using Evropa.Mathematics.Sampling.Surfaces;

// See: https://en.wikipedia.org/wiki/Stereographic_projection
public class StereographicProjector : IStereographicProjector
{
    public Vector2 ProjectToPlane(Vector3 spherePoint, SphereSamplingSurface surface)
    {
        var q = (spherePoint - surface.Center) / surface.Radius;    
        float denominator = 1f + q.Z;

        if (Math.Abs(denominator) < float.Epsilon)
        {
            return new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        }

        return new Vector2(
            q.X / denominator,
            q.Y / denominator
        );
    }

    public Vector2[] ProjectToPlane(Vector3[] spherePoints, SphereSamplingSurface surface)
    {
        var result = new Vector2[spherePoints.Length];
        for (int i = 0; i < spherePoints.Length; i++)
        {
            result[i] = ProjectToPlane(spherePoints[i], surface);
        }
        return result;
    }

    public Vector3 ProjectToSphere(Vector2 planePoint, SphereSamplingSurface surface)
    {
        float x = planePoint.X;
        float y = planePoint.Y;
        float rSquared = x * x + y * y;

        if (float.IsInfinity(rSquared) || float.IsNaN(rSquared))
        {
            return surface.Center + new Vector3(0f, 0f, -surface.Radius);
        }

        float denominator = 1f + rSquared;

        var unit = new Vector3(
            2f * x / denominator,
            2f * y / denominator,
            (1f - rSquared) / denominator
        );

        return surface.Center + surface.Radius * unit;
    }

    public Vector3[] ProjectToSphere(Vector2[] planePoints, SphereSamplingSurface surface)
    {
        var result = new Vector3[planePoints.Length];
        for (int i = 0; i < planePoints.Length; i++)
        {
            result[i] = ProjectToSphere(planePoints[i], surface);
        }
        return result;
    }
}
