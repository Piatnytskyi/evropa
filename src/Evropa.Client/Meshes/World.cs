namespace Evropa.Client.Meshes;

using System;
using Evropa.Mathematics.Sampling.Surfaces;
using Evropa.World.Application.Worlds;
using Godot;
using Microsoft.Extensions.DependencyInjection;

public partial class World : MeshInstance3D
{
	private Random _random = new Random();
	private const int SpherePointCount = 5000;
	private const float SphereRadius = 5f;
	private const float Jitter = 0.5f;

	public override void _Ready()
	{
		var surface = new SphereSamplingSurface(System.Numerics.Vector3.Zero, SphereRadius);
		var world = ServiceProviderFactory.ServiceProvider.GetRequiredService<IWorldBuilder>()
			.WithGrid(surface, SpherePointCount, Jitter)
			.Build();
		var cells = world.Grid;

		var surfaceTool = new SurfaceTool();
		surfaceTool.Begin(Mesh.PrimitiveType.Triangles);

		foreach (var cell in cells)
		{
			if (cell.Length < 3)
			{
				continue;
			}

			var vertices = new Vector3[cell.Length];
			var faceCenter = Vector3.Zero;
			for (int i = 0; i < cell.Length; i++)
			{
				vertices[i] = new Vector3(cell[i].X, cell[i].Y, cell[i].Z);
				faceCenter += vertices[i];
			}
			faceCenter /= cell.Length;

			var normal = (vertices[1] - vertices[0]).Cross(vertices[2] - vertices[0]);
			if (normal.Dot(faceCenter) > 0)
			{
				Array.Reverse(vertices);
			}

			var color = new Color(
				(float)_random.NextDouble(),
				(float)_random.NextDouble(),
				(float)_random.NextDouble()
			);

			for (int i = 1; i < vertices.Length - 1; i++)
			{
				surfaceTool.SetColor(color);
				surfaceTool.AddVertex(vertices[0]);

				surfaceTool.SetColor(color);
				surfaceTool.AddVertex(vertices[i]);

				surfaceTool.SetColor(color);
				surfaceTool.AddVertex(vertices[i + 1]);
			}
		}

		surfaceTool.GenerateNormals();

		var arrayMesh = new ArrayMesh();
		surfaceTool.Commit(arrayMesh);
		Mesh = arrayMesh;

		var material = new StandardMaterial3D
		{
			VertexColorUseAsAlbedo = true,
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
		};
		arrayMesh.SurfaceSetMaterial(0, material);
	}
}
