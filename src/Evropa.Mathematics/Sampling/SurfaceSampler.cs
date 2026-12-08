namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Surfaces;

public class SurfaceSampler<TSurface> : Sampler<SurfaceSamplingParameters<TSurface>, Vector3>, ISurfaceSampler<TSurface>
    where TSurface : ISamplingSurface
{
    public SurfaceSampler(ISurfaceSamplingStrategy<TSurface> strategy)
        : base(strategy)
    {
    }
}
