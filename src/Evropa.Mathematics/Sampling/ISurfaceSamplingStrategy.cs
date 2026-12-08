namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Surfaces;

public interface ISurfaceSamplingStrategy<TSurface> : ISamplingStrategy<SurfaceSamplingParameters<TSurface>, Vector3>
    where TSurface : ISamplingSurface;
