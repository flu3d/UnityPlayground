using System;
using System.Linq;
using Ludum.Gameplay.VoxelSandbox;
using NUnit.Framework;
using UnityEngine;

namespace Ludum.Gameplay.Test
{
	public class TestVoxelWorldData
	{
		[Test]
		public void PlaceableBlocks_ContainsTenUniqueSolidBlocks()
		{
			Assert.AreEqual(10, BlockCatalog.PLACEABLE_BLOCKS.Count);
			Assert.AreEqual(10, BlockCatalog.PLACEABLE_BLOCKS.Distinct().Count());
			CollectionAssert.DoesNotContain(BlockCatalog.PLACEABLE_BLOCKS, BlockType.Air);
		}

		[Test]
		public void GetBlock_UsesStrictBoundsWhileGetBlockOrAirIsSafe()
		{
			var world = new VoxelWorldData(false);
			Assert.AreEqual(BlockType.Air, world.GetBlock(Vector3Int.zero));
			Assert.AreEqual(BlockType.Air, world.GetBlock(new(VoxelWorldData.WORLD_SIZE_X - 1, VoxelWorldData.WORLD_SIZE_Y - 1, VoxelWorldData.WORLD_SIZE_Z - 1)));
			Assert.Throws<ArgumentOutOfRangeException>(() => world.GetBlock(new(-1, 0, 0)));
			Assert.AreEqual(BlockType.Air, world.GetBlockOrAir(new(-1, 0, 0)));
		}

		[Test]
		public void TrySetBlock_ProtectsBottomAndRejectsNoOpWrites()
		{
			var world = new VoxelWorldData(false);
			Assert.IsFalse(world.TrySetBlock(new(2, 0, 2), BlockType.Stone));
			Assert.IsFalse(world.TrySetBlock(new(-1, 2, 2), BlockType.Stone));
			Assert.IsTrue(world.TrySetBlock(new(2, 1, 2), BlockType.Stone));
			Assert.IsFalse(world.TrySetBlock(new(2, 1, 2), BlockType.Stone));
			Assert.AreEqual(BlockType.Stone, world.GetBlock(new(2, 1, 2)));
		}

		[Test]
		public void GenerateTerrain_IsDeterministicAndLayered()
		{
			var first = new VoxelWorldData(true, 1357);
			var second = new VoxelWorldData(true, 1357);
			for (var z = 0; z < VoxelWorldData.WORLD_SIZE_Z; z += 7)
			{
				for (var x = 0; x < VoxelWorldData.WORLD_SIZE_X; x += 7)
				{
					var surface = first.GetSurfaceHeight(x, z);
					Assert.That(surface, Is.InRange(7, 18));
					Assert.AreEqual(first.GetBlock(new(x, surface, z)), second.GetBlock(new(x, surface, z)));
					var surfaceBlock = first.GetBlock(new(x, surface, z));
					Assert.IsTrue(surfaceBlock == BlockType.Grass || surfaceBlock == BlockType.Sand);
					for (var depth = 1; depth <= 3; depth++)
					{
						var expected = surfaceBlock == BlockType.Sand ? BlockType.Sand : BlockType.Dirt;
						Assert.AreEqual(expected, first.GetBlock(new(x, surface - depth, z)));
					}
				}
			}
		}

		[Test]
		public void ChunkCoordinates_ChangeAtSixteenBlockBoundary()
		{
			Assert.AreEqual(new Vector2Int(0, 0), VoxelWorldData.GetChunkCoordinate(new(15, 2, 15)));
			Assert.AreEqual(new Vector2Int(1, 1), VoxelWorldData.GetChunkCoordinate(new(16, 2, 16)));
		}

		[Test]
		public void AffectedChunks_IncludeOnlyValidBoundaryNeighbours()
		{
			CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 0) }, VoxelWorldData.GetAffectedChunks(new(4, 2, 4)));
			CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 0), new Vector2Int(1, 0) }, VoxelWorldData.GetAffectedChunks(new(15, 2, 4)));
			CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) }, VoxelWorldData.GetAffectedChunks(new(15, 2, 15)));
			CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 0) }, VoxelWorldData.GetAffectedChunks(new(0, 2, 0)));
		}
	}
}
