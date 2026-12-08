namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;

public interface IVolumeSampler<TRegion> : ISampler<VolumeSamplingParameters<TRegion>, Vector3>
    where TRegion : ISamplingRegion<Vector3>;
