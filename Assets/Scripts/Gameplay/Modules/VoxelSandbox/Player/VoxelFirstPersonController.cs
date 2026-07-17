using UnityEngine;

namespace Ludum.Gameplay.VoxelSandbox
{
	[DefaultExecutionOrder(-100)]
	[RequireComponent(typeof(CharacterController))]
	public sealed class VoxelFirstPersonController : MonoBehaviour
	{
		private const float MOVE_SPEED = 5.5f;
		private const float MOUSE_SENSITIVITY = 2.2f;
		private const float JUMP_HEIGHT = 1.25f;
		private const float GRAVITY = -25f;

		private CharacterController _characterController;
		private Camera _camera;
		private float _verticalVelocity;
		private float _pitch;
		private bool _capturedCursorThisFrame;

		public bool CanInteract => Cursor.lockState == CursorLockMode.Locked && !_capturedCursorThisFrame;

		public void Initialize(Camera playerCamera)
		{
			_characterController = GetComponent<CharacterController>();
			_camera = playerCamera;
			LockCursor();
		}

		private void Update()
		{
			_capturedCursorThisFrame = false;
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
			else if (Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0))
			{
				LockCursor();
				_capturedCursorThisFrame = true;
			}

			if (Cursor.lockState == CursorLockMode.Locked)
			{
				UpdateLook();
			}
			UpdateMovement();
		}

		private void UpdateLook()
		{
			var mouseX = Input.GetAxis("Mouse X") * MOUSE_SENSITIVITY;
			var mouseY = Input.GetAxis("Mouse Y") * MOUSE_SENSITIVITY;
			transform.Rotate(Vector3.up, mouseX, Space.World);
			_pitch = Mathf.Clamp(_pitch - mouseY, -89f, 89f);
			_camera.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
		}

		private void UpdateMovement()
		{
			var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
			input = Vector2.ClampMagnitude(input, 1f);
			var planarVelocity = (transform.right * input.x + transform.forward * input.y) * MOVE_SPEED;

			if (_characterController.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
			if (_characterController.isGrounded && Input.GetButtonDown("Jump"))
			{
				_verticalVelocity = Mathf.Sqrt(JUMP_HEIGHT * -2f * GRAVITY);
			}
			_verticalVelocity += GRAVITY * Time.deltaTime;
			_characterController.Move((planarVelocity + Vector3.up * _verticalVelocity) * Time.deltaTime);
		}

		private static void LockCursor()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
	}
}
