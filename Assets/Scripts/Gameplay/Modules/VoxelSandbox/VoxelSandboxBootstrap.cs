using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ludum.Gameplay.VoxelSandbox
{
	public sealed class VoxelSandboxBootstrap : MonoBehaviour
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void CreateInMinecraftScene()
		{
			if (SceneManager.GetActiveScene().name != "MinecraftScene") return;
			if (FindObjectOfType<VoxelSandboxBootstrap>() != null) return;
			new GameObject("Voxel Sandbox Bootstrap").AddComponent<VoxelSandboxBootstrap>();
		}

		private void Awake()
		{
			var material = Resources.Load<Material>("VoxelSandbox/BlockAtlas");
			if (material == null) throw new InvalidOperationException("缺少 Resources/VoxelSandbox/BlockAtlas 材质。");

			ConfigureEnvironment();
			var worldObject = new GameObject("Voxel World");
			var world = worldObject.AddComponent<VoxelWorld>();
			world.Initialize(material);

			var playerCamera = ConfigureCamera();
			var player = new GameObject("Player");
			var characterController = player.AddComponent<CharacterController>();
			characterController.height = 1.8f;
			characterController.radius = 0.35f;
			characterController.center = new(0f, 0.9f, 0f);
			characterController.skinWidth = 0.05f;
			characterController.stepOffset = 0.4f;
			characterController.slopeLimit = 50f;

			playerCamera.transform.SetParent(player.transform, false);
			playerCamera.transform.localPosition = new(0f, 1.62f, 0f);
			playerCamera.transform.localRotation = Quaternion.identity;
			var spawnX = VoxelWorldData.WORLD_SIZE_X / 2;
			var spawnZ = VoxelWorldData.WORLD_SIZE_Z / 2;
			player.transform.position = new(spawnX + 0.5f, world.Data.GetSurfaceHeight(spawnX, spawnZ) + 1.05f, spawnZ + 0.5f);

			var hud = gameObject.AddComponent<VoxelSandboxHud>();
			hud.Initialize(material.mainTexture as Texture2D);
			var controller = player.AddComponent<VoxelFirstPersonController>();
			controller.Initialize(playerCamera);
			var interaction = player.AddComponent<VoxelBlockInteraction>();
			interaction.Initialize(playerCamera, world, hud);
		}

		private static Camera ConfigureCamera()
		{
			var playerCamera = Camera.main;
			if (playerCamera == null)
			{
				var cameraObject = new GameObject("Main Camera");
				cameraObject.tag = "MainCamera";
				playerCamera = cameraObject.AddComponent<Camera>();
				cameraObject.AddComponent<AudioListener>();
			}

			playerCamera.nearClipPlane = 0.05f;
			playerCamera.farClipPlane = 180f;
			playerCamera.fieldOfView = 72f;
			playerCamera.clearFlags = CameraClearFlags.SolidColor;
			playerCamera.backgroundColor = new(0.42f, 0.68f, 0.92f, 1f);
			return playerCamera;
		}

		private static void ConfigureEnvironment()
		{
			RenderSettings.fog = true;
			RenderSettings.fogMode = FogMode.Linear;
			RenderSettings.fogColor = new(0.42f, 0.68f, 0.92f, 1f);
			RenderSettings.fogStartDistance = 55f;
			RenderSettings.fogEndDistance = 115f;
			RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
			RenderSettings.ambientSkyColor = new(0.65f, 0.78f, 0.95f, 1f);
			RenderSettings.ambientEquatorColor = new(0.42f, 0.48f, 0.52f, 1f);
			RenderSettings.ambientGroundColor = new(0.2f, 0.22f, 0.18f, 1f);

			var light = FindObjectOfType<Light>();
			if (light == null)
			{
				light = new GameObject("Directional Light").AddComponent<Light>();
				light.type = LightType.Directional;
			}
			light.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
			light.color = new(1f, 0.95f, 0.82f, 1f);
			light.intensity = 1.25f;
			light.shadows = LightShadows.None;
		}

		private void OnDestroy()
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}
}
