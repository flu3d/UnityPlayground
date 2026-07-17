using UnityEngine;
using UnityEngine.Rendering;

namespace Ludum.Gameplay.VoxelSandbox
{
	[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
	public sealed class VoxelChunk : MonoBehaviour
	{
		private MeshFilter _meshFilter;
		private MeshRenderer _meshRenderer;
		private MeshCollider _meshCollider;
		private Mesh _mesh;
		private VoxelWorldData _world;
		private Vector2Int _chunkCoordinate;

		public void Initialize(VoxelWorldData world, Vector2Int chunkCoordinate, Material material)
		{
			_world = world;
			_chunkCoordinate = chunkCoordinate;
			_meshFilter = GetComponent<MeshFilter>();
			_meshRenderer = GetComponent<MeshRenderer>();
			_meshCollider = GetComponent<MeshCollider>();
			_meshRenderer.sharedMaterial = material;
			_meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			_meshRenderer.receiveShadows = false;
			_mesh = new Mesh
			{
				name = $"Chunk Mesh {chunkCoordinate.x},{chunkCoordinate.y}",
				indexFormat = IndexFormat.UInt32,
			};
			_meshFilter.sharedMesh = _mesh;
			Rebuild();
		}

		public void Rebuild()
		{
			var data = VoxelMeshBuilder.Build(_world, _chunkCoordinate);
			_mesh.Clear();
			_mesh.SetVertices(data.VERTICES);
			_mesh.SetNormals(data.NORMALS);
			_mesh.SetUVs(0, data.UVS);
			_mesh.SetTriangles(data.TRIANGLES, 0, true);
			_meshCollider.sharedMesh = null;
			_meshCollider.sharedMesh = _mesh;
		}

		private void OnDestroy()
		{
			if (_mesh == null) return;
			if (Application.isPlaying) Destroy(_mesh);
			else DestroyImmediate(_mesh);
		}
	}
}
