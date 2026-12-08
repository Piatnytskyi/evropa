namespace Evropa.Mathematics;

using Evropa.Mathematics.Projection;
using Evropa.Mathematics.Sampling;
using Evropa.Mathematics.Sampling.Regions;
using Evropa.Mathematics.Sampling.Strategies;
using Evropa.Mathematics.Sampling.Surfaces;
using Evropa.Mathematics.Smoothing;
using Evropa.Mathematics.Tessellation;
using Evropa.Mathematics.Triangulation;
using MathNet.Numerics.Random;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddMathematics(this IServiceCollection services)
    {
        services.AddTransient<RandomSource, MersenneTwister>();

        services.AddTransient<IPlaneSamplingStrategy<CircleSamplingRegion>, UniformPoissonPlaneSamplingStrategy<CircleSamplingRegion>>();
        services.AddTransient<IPlaneSamplingStrategy<RectangleSamplingRegion>, UniformPoissonPlaneSamplingStrategy<RectangleSamplingRegion>>();
        services.AddTransient<IPlaneSamplingStrategy<HexagonSamplingRegion>, UniformPoissonPlaneSamplingStrategy<HexagonSamplingRegion>>();
        services.AddTransient<IPlaneSamplingStrategy<PolygonSamplingRegion>, UniformPoissonPlaneSamplingStrategy<PolygonSamplingRegion>>();

        services.AddTransient<IVolumeSamplingStrategy<BallSamplingRegion>, UniformPoissonVolumeSamplingStrategy<BallSamplingRegion>>();
        services.AddTransient<IVolumeSamplingStrategy<BoxSamplingRegion>, UniformPoissonVolumeSamplingStrategy<BoxSamplingRegion>>();

        services.AddTransient<ISurfaceSamplingStrategy<SphereSamplingSurface>, FibonacciSphereSamplingStrategy>();

        services.AddTransient(typeof(IPlaneSampler<>), typeof(PlaneSampler<>));
        services.AddTransient(typeof(IVolumeSampler<>), typeof(VolumeSampler<>));
        services.AddTransient(typeof(ISurfaceSampler<>), typeof(SurfaceSampler<>));

        services.AddTransient<ITriangulator, DelaunayTriangulator>();
        services.AddTransient<IQuadConverter, QuadConverter>();
        services.AddTransient<IVoronoiCalculator, PseudoVoronoiCalculator>();
        services.AddTransient<IStereographicProjector, StereographicProjector>();
        services.AddTransient<IFaceSmoother, LaplacianSmoother>();

        return services;
    }
}
