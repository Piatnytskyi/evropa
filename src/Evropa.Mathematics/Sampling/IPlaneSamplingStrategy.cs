namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;

public interface IPlaneSamplingStrategy<TRegion> : ISamplingStrategy<PlaneSamplingParameters<TRegion>, Vector2>
    where TRegion : ISamplingRegion<Vector2>;
