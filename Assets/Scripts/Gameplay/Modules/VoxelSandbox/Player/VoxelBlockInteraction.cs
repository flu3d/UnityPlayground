using UnityEngine;

namespace Ludum.Gameplay.VoxelSandbox
{
	[RequireComponent(typeof(CharacterController), typeof(VoxelFirstPersonController))]
	public sealed class VoxelBlockInteraction : MonoBehaviour
	{
		private const float INTERACTION_DISTANCE = 6f;
		private const float HIT_EPSILON = 0.01f;

		private Camera _camera;
		private CharacterController _characterController;
		private VoxelFirstPersonController _playerController;
		private VoxelWorld _world;
		private VoxelSandboxHud _hud;
		private int _selectedIndex;

		public void Initialize(Camera playerCamera, VoxelWorld world, VoxelSandboxHud hud)
		{
			_camera = playerCamera;
			_world = world;
			_hud = hud;
			_characterController = GetComponent<CharacterController>();
			_playerController = GetComponent<VoxelFirstPersonController>();
			_hud.SetSelectedIndex(_selectedIndex);
		}

		private void Update()
		{
			UpdateSelection();
			if (!_playerController.CanInteract) return;

			if (Input.GetMouseButtonDown(0)) Interact(false);
			else if (Input.GetMouseButtonDown(1)) Interact(true);
		}

		private void UpdateSelection()
		{
			var nextIndex = _selectedIndex;
			for (var i = 0; i < 9; i++)
			{
				if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i))) nextIndex = i;
			}
			if (Input.GetKeyDown(KeyCode.Alpha0)) nextIndex = 9;

			var scroll = Input.GetAxis("Mouse ScrollWheel");
			if (scroll > 0.01f) nextIndex = WrapIndex(nextIndex - 1);
			else if (scroll < -0.01f) nextIndex = WrapIndex(nextIndex + 1);

			if (nextIndex == _selectedIndex) return;
			_selectedIndex = nextIndex;
			_hud.SetSelectedIndex(_selectedIndex);
		}

		private void Interact(bool place)
		{
			var ray = new Ray(_camera.transform.position, _camera.transform.forward);
			if (!Physics.Raycast(ray, out var hit, INTERACTION_DISTANCE, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return;
			if (hit.collider.GetComponentInParent<VoxelChunk>() == null) return;

			if (!place)
			{
				var removePosition = Vector3Int.FloorToInt(hit.point - hit.normal * HIT_EPSILON);
				_world.TryRemoveBlock(removePosition);
				return;
			}

			var placePosition = Vector3Int.FloorToInt(hit.point + hit.normal * HIT_EPSILON);
			var blockBounds = new Bounds((Vector3)placePosition + Vector3.one * 0.5f, Vector3.one * 0.98f);
			if (_characterController.bounds.Intersects(blockBounds)) return;
			_world.TryPlaceBlock(placePosition, BlockCatalog.PLACEABLE_BLOCKS[_selectedIndex]);
		}

		private static int WrapIndex(int index)
		{
			var count = BlockCatalog.PLACEABLE_BLOCKS.Count;
			return (index % count + count) % count;
		}
	}
}
