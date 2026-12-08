namespace Evropa.Mathematics.UnitTests;

using System;
using System.Numerics;
using Evropa.Mathematics.Projection;
using Evropa.Mathematics.UnitTests.Data;
using Evropa.Mathematics.Sampling.Surfaces;

public class StereographicProjectorUnitTests
{
    private const float Tolerance = 1e-4f;

    private readonly StereographicProjector _projector = new StereographicProjector();

    [Fact]
    public void ProjectToPlane_SouthPole_ReturnsPositiveInfinity()
    {
        var result = _projector.ProjectToPlane(new Vector3(0f, 0f, -1f), new SphereSamplingSurface(Vector3.Zero, 1f));

        Assert.Equal(float.PositiveInfinity, result.X);
        Assert.Equal(float.PositiveInfinity, result.Y);
    }

    [Fact]
    public void ProjectToSphere_PositiveInfinity_ReturnsSouthPole()
    {
        var result = _projector.ProjectToSphere(
            new Vector2(float.PositiveInfinity, float.PositiveInfinity), new SphereSamplingSurface(Vector3.Zero, 1f));

        Assert.Equal(new Vector3(0f, 0f, -1f), result);
    }

    [Fact]
    public void ProjectToSphere_NaN_ReturnsSouthPole()
    {
        var result = _projector.ProjectToSphere(new Vector2(float.NaN, float.NaN), new SphereSamplingSurface(Vector3.Zero, 1f));

        Assert.Equal(new Vector3(0f, 0f, -1f), result);
    }

    [Theory]
    [ClassData(typeof(StereographicProjectorPositiveData))]
    public void ProjectToPlane_MapsSpherePointToExpectedPlanePoint(
        Vector3 spherePoint, Vector2 expectedPlanePoint)
    {
        var result = _projector.ProjectToPlane(spherePoint, new SphereSamplingSurface(Vector3.Zero, 1f));

        AssertApproxEqual(expectedPlanePoint.X, result.X);
        AssertApproxEqual(expectedPlanePoint.Y, result.Y);
    }

    [Theory]
    [ClassData(typeof(StereographicProjectorPositiveData))]
    public void ProjectToSphere_MapsPlanePointToExpectedSpherePoint(
        Vector3 expectedSpherePoint, Vector2 planePoint)
    {
        var result = _projector.ProjectToSphere(planePoint, new SphereSamplingSurface(Vector3.Zero, 1f));

        AssertApproxEqual(expectedSpherePoint.X, result.X);
        AssertApproxEqual(expectedSpherePoint.Y, result.Y);
        AssertApproxEqual(expectedSpherePoint.Z, result.Z);
    }

    [Theory]
    [ClassData(typeof(StereographicProjectorPositiveData))]
    public void ProjectToPlane_ThenProjectToSphere_ReturnsOriginalPoint(
        Vector3 spherePoint, Vector2 planePoint)
    {
        _ = planePoint;

        var recovered = _projector.ProjectToSphere(
            _projector.ProjectToPlane(spherePoint, new SphereSamplingSurface(Vector3.Zero, 1f)), new SphereSamplingSurface(Vector3.Zero, 1f));

        AssertApproxEqual(spherePoint.X, recovered.X);
        AssertApproxEqual(spherePoint.Y, recovered.Y);
        AssertApproxEqual(spherePoint.Z, recovered.Z);
    }

    [Theory]
    [ClassData(typeof(StereographicProjectorPositiveData))]
    public void ProjectToSphere_ThenProjectToPlane_ReturnsOriginalPoint(
        Vector3 spherePoint, Vector2 planePoint)
    {
        _ = spherePoint;

        var recovered = _projector.ProjectToPlane(
            _projector.ProjectToSphere(planePoint, new SphereSamplingSurface(Vector3.Zero, 1f)), new SphereSamplingSurface(Vector3.Zero, 1f));

        AssertApproxEqual(planePoint.X, recovered.X);
        AssertApproxEqual(planePoint.Y, recovered.Y);
    }

    [Theory]
    [ClassData(typeof(StereographicProjectorPositiveData))]
    public void ProjectToSphere_OutputHasUnitLength(Vector3 spherePoint, Vector2 planePoint)
    {
        _ = spherePoint;

        var result = _projector.ProjectToSphere(planePoint, new SphereSamplingSurface(Vector3.Zero, 1f));

        AssertApproxEqual(1f, result.Length());
    }

    [Fact]
    public void ProjectToPlane_ThenProjectToSphere_WithOffsetSphere_ReturnsOriginalPoint()
    {
        var center = new Vector3(10f, -5f, 3f);
        const float radius = 2.5f;
        var spherePoint = center + radius * Vector3.Normalize(new Vector3(1f, 2f, 3f));

        var recovered = _projector.ProjectToSphere(
            _projector.ProjectToPlane(spherePoint, new SphereSamplingSurface(center, radius)), new SphereSamplingSurface(center, radius));

        AssertApproxEqual(spherePoint.X, recovered.X);
        AssertApproxEqual(spherePoint.Y, recovered.Y);
        AssertApproxEqual(spherePoint.Z, recovered.Z);
        AssertApproxEqual(radius, Vector3.Distance(center, recovered));
    }

    [Fact]
    public void ProjectToSphere_WithOffsetSphere_LiesOnSurface()
    {
        var center = new Vector3(2f, 4f, -1f);
        const float radius = 3f;

        var result = _projector.ProjectToSphere(new Vector2(0.5f, -0.25f), new SphereSamplingSurface(center, radius));

        AssertApproxEqual(radius, Vector3.Distance(center, result));
    }

    [Fact]
    public void ProjectToPlane_NullArray_ThrowsNullReferenceException()
    {
        Assert.Throws<NullReferenceException>(
            () => _projector.ProjectToPlane((Vector3[])null!, new SphereSamplingSurface(Vector3.Zero, 1f)));
    }

    [Fact]
    public void ProjectToSphere_NullArray_ThrowsNullReferenceException()
    {
        Assert.Throws<NullReferenceException>(
            () => _projector.ProjectToSphere((Vector2[])null!, new SphereSamplingSurface(Vector3.Zero, 1f)));
    }

    [Fact]
    public void ProjectToPlane_EmptyArray_ReturnsEmptyArray()
    {
        var result = _projector.ProjectToPlane(Array.Empty<Vector3>(), new SphereSamplingSurface(Vector3.Zero, 1f));

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void ProjectToSphere_EmptyArray_ReturnsEmptyArray()
    {
        var result = _projector.ProjectToSphere(Array.Empty<Vector2>(), new SphereSamplingSurface(Vector3.Zero, 1f));

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    private static void AssertApproxEqual(float expected, float actual)
    {
        Assert.True(
            MathF.Abs(expected - actual) < Tolerance,
            $"Expected {expected} ± {Tolerance}, got {actual}.");
    }
}
