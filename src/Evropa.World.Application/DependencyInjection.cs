namespace Evropa.World.Application;

using Evropa.World.Application.Worlds;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddWorldApplication(this IServiceCollection services)
    {
        services.AddTransient<IWorldBuilder, WorldBuilder>();

        return services;
    }
}
