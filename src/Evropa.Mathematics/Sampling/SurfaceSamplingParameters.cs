namespace Evropa.Mathematics.Sampling;

using Evropa.Mathematics.Sampling.Surfaces;

public readonly record struct SurfaceSamplingParameters<TSurface>(TSurface Surface, int Count, float Jitter = 0f)
    where TSurface : ISamplingSurface;
