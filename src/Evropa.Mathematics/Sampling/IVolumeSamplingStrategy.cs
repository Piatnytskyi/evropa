namespace Evropa.Mathematics.Sampling;

using System.Numerics;
using Evropa.Mathematics.Sampling.Regions;

public interface IVolumeSamplingStrategy<TRegion> : ISamplingStrategy<VolumeSamplingParameters<TRegion>, Vector3>
    where TRegion : ISamplingRegion<Vector3>;
