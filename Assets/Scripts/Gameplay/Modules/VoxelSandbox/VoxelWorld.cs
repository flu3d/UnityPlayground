using System.Collections.Generic;
using UnityEngine;

namespace Ludum.Gameplay.VoxelSandbox
{
	public sealed class VoxelWorld : MonoBehaviour
	{
		private readonly Dictionary<Vector2Int, VoxelChunk> _chunks = new();
		private VoxelWorldData _data;

		public VoxelWorldData Data => _data;

		public void Initialize(Material material)
		{
			_data = new VoxelWorldData();
			for (var chunkZ = 0; chunkZ < VoxelWorldData.CHUNK_COUNT_Z; chunkZ++)
			{
				for (var chunkX = 0; chunkX < VoxelWorldData.CHUNK_COUNT_X; chunkX++)
				{
					var coordinate = new Vector2Int(chunkX, chunkZ);
					var chunkObject = new GameObject($"Chunk {chunkX},{chunkZ}");
					chunkObject.transform.SetParent(transform, false);
					chunkObject.transform.localPosition = new(chunkX * VoxelWorldData.CHUNK_SIZE, 0f, chunkZ * VoxelWorldData.CHUNK_SIZE);
					var chunk = chunkObject.AddComponent<VoxelChunk>();
					chunk.Initialize(_data, coordinate, material);
					_chunks.Add(coordinate, chunk);
				}
			}
		}

		public bool TryRemoveBlock(Vector3Int position)
		{
			if (!_data.IsInBounds(position) || _data.GetBlock(position) == BlockType.Air) return false;
			return TrySetBlock(position, BlockType.Air);
		}

		public bool TryPlaceBlock(Vector3Int position, BlockType block)
		{
			if (block == BlockType.Air || !_data.IsInBounds(position) || _data.GetBlock(position) != BlockType.Air) return false;
			return TrySetBlock(position, block);
		}

		private bool TrySetBlock(Vector3Int position, BlockType block)
		{
			if (!_data.TrySetBlock(position, block)) return false;
			var affectedChunks = VoxelWorldData.GetAffectedChunks(position);
			foreach (var coordinate in affectedChunks)
			{
				if (_chunks.TryGetValue(coordinate, out var chunk)) chunk.Rebuild();
			}
			return true;
		}
	}
}
