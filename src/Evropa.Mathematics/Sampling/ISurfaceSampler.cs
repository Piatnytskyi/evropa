namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Surfaces;

public interface ISurfaceSampler<TSurface> : ISampler<SurfaceSamplingParameters<TSurface>, Vector3>
    where TSurface : ISamplingSurface;
