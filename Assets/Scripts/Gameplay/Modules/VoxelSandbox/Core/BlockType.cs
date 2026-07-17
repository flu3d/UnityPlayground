using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ludum.Gameplay.VoxelSandbox
{
	public enum BlockType : byte
	{
		Air,
		Grass,
		Dirt,
		Stone,
		Cobblestone,
		Sand,
		OakLog,
		OakPlanks,
		Bricks,
		IronOre,
		DiamondOre,
	}

	public enum BlockFace
	{
		Up,
		Down,
		North,
		South,
		East,
		West,
	}

	public static class BlockCatalog
	{
		public const int ATLAS_SIZE = 72;
		public const int ATLAS_COLUMNS = 4;
		public const int TILE_SIZE = 16;
		public const int TILE_STRIDE = 18;
		public const int TILE_GUTTER = 1;

		public static readonly IReadOnlyList<BlockType> PLACEABLE_BLOCKS = Array.AsReadOnly(new[]
		{
			BlockType.Grass,
			BlockType.Dirt,
			BlockType.Stone,
			BlockType.Cobblestone,
			BlockType.Sand,
			BlockType.OakLog,
			BlockType.OakPlanks,
			BlockType.Bricks,
			BlockType.IronOre,
			BlockType.DiamondOre,
		});

		public static bool IsSolid(BlockType block)
		{
			return block != BlockType.Air;
		}

		public static string GetDisplayName(BlockType block)
		{
			switch (block)
			{
				case BlockType.Grass: return "草方块";
				case BlockType.Dirt: return "泥土";
				case BlockType.Stone: return "石头";
				case BlockType.Cobblestone: return "圆石";
				case BlockType.Sand: return "沙子";
				case BlockType.OakLog: return "橡木原木";
				case BlockType.OakPlanks: return "橡木木板";
				case BlockType.Bricks: return "砖块";
				case BlockType.IronOre: return "铁矿石";
				case BlockType.DiamondOre: return "钻石矿石";
				default: return "空气";
			}
		}

		public static int GetTileIndex(BlockType block, BlockFace face)
		{
			switch (block)
			{
				case BlockType.Grass:
					if (face == BlockFace.Up) return 0;
					if (face == BlockFace.Down) return 2;
					return 1;
				case BlockType.Dirt: return 2;
				case BlockType.Stone: return 3;
				case BlockType.Cobblestone: return 4;
				case BlockType.Sand: return 5;
				case BlockType.OakLog: return 6;
				case BlockType.OakPlanks: return 7;
				case BlockType.Bricks: return 8;
				case BlockType.IronOre: return 9;
				case BlockType.DiamondOre: return 10;
				default: return 3;
			}
		}

		public static Rect GetTileUv(int tileIndex)
		{
			var column = tileIndex % ATLAS_COLUMNS;
			var row = tileIndex / ATLAS_COLUMNS;
			var minX = (column * TILE_STRIDE + TILE_GUTTER) / (float)ATLAS_SIZE;
			var minY = (row * TILE_STRIDE + TILE_GUTTER) / (float)ATLAS_SIZE;
			var size = TILE_SIZE / (float)ATLAS_SIZE;
			return new(minX, minY, size, size);
		}
	}
}
