using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ludum.Gameplay.VoxelSandbox
{
	public sealed class VoxelMeshData
	{
		public readonly List<Vector3> VERTICES = new();
		public readonly List<Vector3> NORMALS = new();
		public readonly List<Vector2> UVS = new();
		public readonly List<int> TRIANGLES = new();
	}

	public static class VoxelMeshBuilder
	{
		private static readonly Vector3Int[] FACE_DIRECTIONS =
		{
			Vector3Int.up,
			Vector3Int.down,
			new(0, 0, 1),
			new(0, 0, -1),
			Vector3Int.right,
			Vector3Int.left,
		};

		private static readonly Vector3[][] FACE_VERTICES =
		{
			new[] { new Vector3(0, 1, 0), new Vector3(0, 1, 1), new Vector3(1, 1, 1), new Vector3(1, 1, 0) },
			new[] { new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(1, 0, 1), new Vector3(0, 0, 1) },
			new[] { new Vector3(0, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 1, 1), new Vector3(0, 1, 1) },
			new[] { new Vector3(1, 0, 0), new Vector3(0, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0) },
			new[] { new Vector3(1, 0, 1), new Vector3(1, 0, 0), new Vector3(1, 1, 0), new Vector3(1, 1, 1) },
			new[] { new Vector3(0, 0, 0), new Vector3(0, 0, 1), new Vector3(0, 1, 1), new Vector3(0, 1, 0) },
		};

		public static VoxelMeshData Build(VoxelWorldData world, Vector2Int chunkCoordinate)
		{
			if (world == null) throw new ArgumentNullException(nameof(world));
			if (!VoxelWorldData.IsValidChunk(chunkCoordinate))
			{
				throw new ArgumentOutOfRangeException(nameof(chunkCoordinate));
			}

			var data = new VoxelMeshData();
			var originX = chunkCoordinate.x * VoxelWorldData.CHUNK_SIZE;
			var originZ = chunkCoordinate.y * VoxelWorldData.CHUNK_SIZE;

			for (var y = 0; y < VoxelWorldData.WORLD_SIZE_Y; y++)
			{
				for (var localZ = 0; localZ < VoxelWorldData.CHUNK_SIZE; localZ++)
				{
					for (var localX = 0; localX < VoxelWorldData.CHUNK_SIZE; localX++)
					{
						var worldPosition = new Vector3Int(originX + localX, y, originZ + localZ);
						var block = world.GetBlock(worldPosition);
						if (!BlockCatalog.IsSolid(block)) continue;

						for (var faceIndex = 0; faceIndex < FACE_DIRECTIONS.Length; faceIndex++)
						{
							if (BlockCatalog.IsSolid(world.GetBlockOrAir(worldPosition + FACE_DIRECTIONS[faceIndex]))) continue;
							AddFace(data, new(localX, y, localZ), block, (BlockFace)faceIndex, faceIndex);
						}
					}
				}
			}

			return data;
		}

		private static void AddFace(VoxelMeshData data, Vector3 blockPosition, BlockType block, BlockFace face, int faceIndex)
		{
			var firstVertex = data.VERTICES.Count;
			var normal = (Vector3)FACE_DIRECTIONS[faceIndex];
			var vertices = FACE_VERTICES[faceIndex];
			for (var i = 0; i < 4; i++)
			{
				data.VERTICES.Add(blockPosition + vertices[i]);
				data.NORMALS.Add(normal);
			}

			var uv = BlockCatalog.GetTileUv(BlockCatalog.GetTileIndex(block, face));
			data.UVS.Add(new(uv.xMin, uv.yMin));
			data.UVS.Add(new(uv.xMax, uv.yMin));
			data.UVS.Add(new(uv.xMax, uv.yMax));
			data.UVS.Add(new(uv.xMin, uv.yMax));

			data.TRIANGLES.Add(firstVertex);
			data.TRIANGLES.Add(firstVertex + 1);
			data.TRIANGLES.Add(firstVertex + 2);
			data.TRIANGLES.Add(firstVertex);
			data.TRIANGLES.Add(firstVertex + 2);
			data.TRIANGLES.Add(firstVertex + 3);
		}
	}
}
