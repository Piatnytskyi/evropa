namespace Evropa.Mathematics.Projection;

using System.Numerics;
using Evropa.Mathematics.Sampling.Surfaces;

public interface IStereographicProjector
{
    Vector2 ProjectToPlane(Vector3 spherePoint, SphereSamplingSurface surface);
    Vector2[] ProjectToPlane(Vector3[] spherePoints, SphereSamplingSurface surface);

    Vector3 ProjectToSphere(Vector2 planePoint, SphereSamplingSurface surface);
    Vector3[] ProjectToSphere(Vector2[] planePoints, SphereSamplingSurface surface);
}
