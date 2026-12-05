namespace Evropa.Mathematics.Tessellation;

using System.Numerics;

public interface IVoronoiCalculator
{
    Vector2[][] Calculate((Vector2, Vector2, Vector2)[] triangles);
}
