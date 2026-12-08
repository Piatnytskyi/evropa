namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;

public class VolumeSampler<TRegion> : Sampler<VolumeSamplingParameters<TRegion>, Vector3>, IVolumeSampler<TRegion>
    where TRegion : ISamplingRegion<Vector3>
{
    public VolumeSampler(IVolumeSamplingStrategy<TRegion> strategy)
        : base(strategy)
    {
    }
}
