using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ludum.Gameplay.VoxelSandbox
{
	public sealed class VoxelWorldData
	{
		public const int WORLD_SIZE_X = 64;
		public const int WORLD_SIZE_Y = 32;
		public const int WORLD_SIZE_Z = 64;
		public const int CHUNK_SIZE = 16;
		public const int CHUNK_COUNT_X = WORLD_SIZE_X / CHUNK_SIZE;
		public const int CHUNK_COUNT_Z = WORLD_SIZE_Z / CHUNK_SIZE;

		private readonly BlockType[] _blocks = new BlockType[WORLD_SIZE_X * WORLD_SIZE_Y * WORLD_SIZE_Z];

		public VoxelWorldData(bool generateTerrain = true, int seed = 1337)
		{
			if (generateTerrain)
			{
				GenerateTerrain(seed);
			}
		}

		public bool IsInBounds(Vector3Int position)
		{
			return position.x >= 0 && position.x < WORLD_SIZE_X
				&& position.y >= 0 && position.y < WORLD_SIZE_Y
				&& position.z >= 0 && position.z < WORLD_SIZE_Z;
		}

		public BlockType GetBlock(Vector3Int position)
		{
			if (!IsInBounds(position))
			{
				throw new ArgumentOutOfRangeException(nameof(position), position, "方块坐标超出世界范围。");
			}

			return _blocks[GetIndex(position.x, position.y, position.z)];
		}

		public BlockType GetBlockOrAir(Vector3Int position)
		{
			return IsInBounds(position) ? _blocks[GetIndex(position.x, position.y, position.z)] : BlockType.Air;
		}

		public bool TrySetBlock(Vector3Int position, BlockType block)
		{
			if (!IsInBounds(position) || position.y == 0)
			{
				return false;
			}

			var index = GetIndex(position.x, position.y, position.z);
			if (_blocks[index] == block)
			{
				return false;
			}

			_blocks[index] = block;
			return true;
		}

		public int GetSurfaceHeight(int x, int z)
		{
			if (x < 0 || x >= WORLD_SIZE_X || z < 0 || z >= WORLD_SIZE_Z)
			{
				throw new ArgumentOutOfRangeException();
			}

			for (var y = WORLD_SIZE_Y - 1; y >= 0; y--)
			{
				if (_blocks[GetIndex(x, y, z)] != BlockType.Air)
				{
					return y;
				}
			}

			return 0;
		}

		public static Vector2Int GetChunkCoordinate(Vector3Int position)
		{
			return new(position.x / CHUNK_SIZE, position.z / CHUNK_SIZE);
		}

		public static bool IsValidChunk(Vector2Int chunkCoordinate)
		{
			return chunkCoordinate.x >= 0 && chunkCoordinate.x < CHUNK_COUNT_X
				&& chunkCoordinate.y >= 0 && chunkCoordinate.y < CHUNK_COUNT_Z;
		}

		public static List<Vector2Int> GetAffectedChunks(Vector3Int position)
		{
			var chunks = new List<Vector2Int>(3);
			if (position.x < 0 || position.x >= WORLD_SIZE_X || position.z < 0 || position.z >= WORLD_SIZE_Z)
			{
				return chunks;
			}

			var own = GetChunkCoordinate(position);
			chunks.Add(own);
			var localX = position.x % CHUNK_SIZE;
			var localZ = position.z % CHUNK_SIZE;

			if (localX == 0) AddIfValid(chunks, own + Vector2Int.left);
			if (localX == CHUNK_SIZE - 1) AddIfValid(chunks, own + Vector2Int.right);
			if (localZ == 0) AddIfValid(chunks, own + Vector2Int.down);
			if (localZ == CHUNK_SIZE - 1) AddIfValid(chunks, own + Vector2Int.up);
			return chunks;
		}

		private void GenerateTerrain(int seed)
		{
			var offsetX = 1000f + seed * 0.173f;
			var offsetZ = 2000f - seed * 0.119f;
			for (var z = 0; z < WORLD_SIZE_Z; z++)
			{
				for (var x = 0; x < WORLD_SIZE_X; x++)
				{
					var broad = Mathf.PerlinNoise(offsetX + x * 0.035f, offsetZ + z * 0.035f);
					var detail = Mathf.PerlinNoise(offsetX * 0.37f + x * 0.085f, offsetZ * 0.37f + z * 0.085f);
					var height = Mathf.Clamp(7 + Mathf.FloorToInt(broad * 8f + detail * 3f), 7, 18);
					var sandy = height <= 10;

					for (var y = 0; y <= height; y++)
					{
						BlockType block;
						if (y == height) block = sandy ? BlockType.Sand : BlockType.Grass;
						else if (y >= height - 3) block = sandy ? BlockType.Sand : BlockType.Dirt;
						else block = GetStoneLayerBlock(x, y, z, seed);
						_blocks[GetIndex(x, y, z)] = block;
					}
				}
			}
		}

		private static BlockType GetStoneLayerBlock(int x, int y, int z, int seed)
		{
			var hash = Hash(x, y, z, seed);
			if (y <= 6 && hash % 97 == 0) return BlockType.DiamondOre;
			if (y <= 14 && hash % 31 == 0) return BlockType.IronOre;
			return BlockType.Stone;
		}

		private static int Hash(int x, int y, int z, int seed)
		{
			unchecked
			{
				var value = seed;
				value = value * 397 ^ x;
				value = value * 397 ^ y;
				value = value * 397 ^ z;
				value ^= value >> 16;
				return value & int.MaxValue;
			}
		}

		private static void AddIfValid(List<Vector2Int> chunks, Vector2Int chunk)
		{
			if (IsValidChunk(chunk)) chunks.Add(chunk);
		}

		private static int GetIndex(int x, int y, int z)
		{
			return x + WORLD_SIZE_X * (z + WORLD_SIZE_Z * y);
		}
	}
}
