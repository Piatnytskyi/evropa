namespace Evropa.World.Domain.Worlds;

using System.Numerics;

public sealed class World
{
    public Vector3[][] Grid { get; }

    public World(Vector3[][] grid)
    {
        Grid = grid ?? throw new ArgumentNullException(nameof(grid));
    }
}
