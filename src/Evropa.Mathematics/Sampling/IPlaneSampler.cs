namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;

public interface IPlaneSampler<TRegion> : ISampler<PlaneSamplingParameters<TRegion>, Vector2>
    where TRegion : ISamplingRegion<Vector2>;
