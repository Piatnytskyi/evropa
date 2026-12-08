namespace Evropa.World.Application.Worlds;

using Evropa.Mathematics.Sampling.Surfaces;
using Evropa.World.Domain.Worlds;

public interface IWorldBuilder
{
    IWorldBuilder WithGrid(SphereSamplingSurface surface, int pointCount, float jitter = 0f);

    World Build();
}
