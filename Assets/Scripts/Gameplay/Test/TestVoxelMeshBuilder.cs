using System;
using Ludum.Gameplay.VoxelSandbox;
using NUnit.Framework;
using UnityEngine;

namespace Ludum.Gameplay.Test
{
	public class TestVoxelMeshBuilder
	{
		[Test]
		public void Build_RejectsInvalidInput()
		{
			Assert.Throws<ArgumentNullException>(() => VoxelMeshBuilder.Build(null, Vector2Int.zero));
			Assert.Throws<ArgumentOutOfRangeException>(() => VoxelMeshBuilder.Build(new VoxelWorldData(false), new(-1, 0)));
		}

		[Test]
		public void Build_EmptyChunkHasNoGeometry()
		{
			var data = VoxelMeshBuilder.Build(new VoxelWorldData(false), Vector2Int.zero);
			Assert.AreEqual(0, data.VERTICES.Count);
			Assert.AreEqual(0, data.TRIANGLES.Count);
		}

		[Test]
		public void Build_SingleBlockCreatesSixFaces()
		{
			var world = new VoxelWorldData(false);
			Assert.IsTrue(world.TrySetBlock(new(1, 1, 1), BlockType.Grass));
			var data = VoxelMeshBuilder.Build(world, Vector2Int.zero);
			Assert.AreEqual(24, data.VERTICES.Count);
			Assert.AreEqual(24, data.NORMALS.Count);
			Assert.AreEqual(24, data.UVS.Count);
			Assert.AreEqual(36, data.TRIANGLES.Count);
			AssertTriangleWinding(data);
		}

		[Test]
		public void Build_AdjacentBlocksCullSharedFaces()
		{
			var world = new VoxelWorldData(false);
			world.TrySetBlock(new(1, 1, 1), BlockType.Stone);
			world.TrySetBlock(new(2, 1, 1), BlockType.Stone);
			var data = VoxelMeshBuilder.Build(world, Vector2Int.zero);
			Assert.AreEqual(40, data.VERTICES.Count);
			Assert.AreEqual(60, data.TRIANGLES.Count);
		}

		[Test]
		public void Build_CullsFacesAcrossChunkBoundary()
		{
			var world = new VoxelWorldData(false);
			world.TrySetBlock(new(15, 1, 2), BlockType.Stone);
			world.TrySetBlock(new(16, 1, 2), BlockType.Stone);
			var left = VoxelMeshBuilder.Build(world, new(0, 0));
			var right = VoxelMeshBuilder.Build(world, new(1, 0));
			Assert.AreEqual(20, left.VERTICES.Count);
			Assert.AreEqual(20, right.VERTICES.Count);
			Assert.AreEqual(30, left.TRIANGLES.Count);
			Assert.AreEqual(30, right.TRIANGLES.Count);
		}

		[Test]
		public void Build_UvsStayInsideAtlas()
		{
			var world = new VoxelWorldData(false);
			world.TrySetBlock(new(1, 1, 1), BlockType.DiamondOre);
			var data = VoxelMeshBuilder.Build(world, Vector2Int.zero);
			foreach (var uv in data.UVS)
			{
				Assert.That(uv.x, Is.InRange(0f, 1f));
				Assert.That(uv.y, Is.InRange(0f, 1f));
			}
		}

		private static void AssertTriangleWinding(VoxelMeshData data)
		{
			for (var index = 0; index < data.TRIANGLES.Count; index += 3)
			{
				var a = data.TRIANGLES[index];
				var b = data.TRIANGLES[index + 1];
				var c = data.TRIANGLES[index + 2];
				Assert.That(a, Is.InRange(0, data.VERTICES.Count - 1));
				Assert.That(b, Is.InRange(0, data.VERTICES.Count - 1));
				Assert.That(c, Is.InRange(0, data.VERTICES.Count - 1));
				var geometricNormal = Vector3.Cross(data.VERTICES[b] - data.VERTICES[a], data.VERTICES[c] - data.VERTICES[a]);
				Assert.Greater(Vector3.Dot(geometricNormal, data.NORMALS[a]), 0f);
			}
		}
	}
}
