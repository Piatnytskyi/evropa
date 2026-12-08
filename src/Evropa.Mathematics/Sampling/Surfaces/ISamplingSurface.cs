namespace Evropa.Mathematics.Sampling.Surfaces;

using System.Numerics;

public interface ISamplingSurface
{
    Vector3 Min { get; }
    Vector3 Max { get; }
    bool Contains(Vector3 point, float tolerance);
}
