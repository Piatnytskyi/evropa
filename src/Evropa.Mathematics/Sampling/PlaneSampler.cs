namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;

public class PlaneSampler<TRegion> : Sampler<PlaneSamplingParameters<TRegion>, Vector2>, IPlaneSampler<TRegion>
    where TRegion : ISamplingRegion<Vector2>
{
    public PlaneSampler(IPlaneSamplingStrategy<TRegion> strategy)
        : base(strategy)
    {
    }
}
