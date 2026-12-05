namespace Evropa.World.Application.Worlds;

using Evropa.World.Domain.Worlds;

public interface IWorldBuilder
{
    IWorldBuilder WithGrid(int pointCount, float jitter);

    World Build();
}
