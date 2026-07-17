using UnityEngine;

namespace Ludum.Gameplay.VoxelSandbox
{
	public sealed class VoxelSandboxHud : MonoBehaviour
	{
		private const float SLOT_SIZE = 48f;
		private const float SLOT_GAP = 4f;
		private Texture2D _atlas;
		private int _selectedIndex;
		private GUIStyle _centeredStyle;
		private GUIStyle _hintStyle;

		public void Initialize(Texture2D atlas)
		{
			_atlas = atlas;
		}

		public void SetSelectedIndex(int index)
		{
			_selectedIndex = index;
		}

		private void OnGUI()
		{
			EnsureStyles();
			DrawCrosshair();
			DrawHotbar();
		}

		private void DrawCrosshair()
		{
			var centerX = Screen.width * 0.5f;
			var centerY = Screen.height * 0.5f;
			var previousColor = GUI.color;
			GUI.color = new(0f, 0f, 0f, 0.8f);
			GUI.DrawTexture(new(centerX - 1.5f, centerY - 10f, 3f, 20f), Texture2D.whiteTexture);
			GUI.DrawTexture(new(centerX - 10f, centerY - 1.5f, 20f, 3f), Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUI.DrawTexture(new(centerX - 0.5f, centerY - 8f, 1f, 16f), Texture2D.whiteTexture);
			GUI.DrawTexture(new(centerX - 8f, centerY - 0.5f, 16f, 1f), Texture2D.whiteTexture);
			GUI.color = previousColor;
		}

		private void DrawHotbar()
		{
			var count = BlockCatalog.PLACEABLE_BLOCKS.Count;
			var width = count * SLOT_SIZE + (count - 1) * SLOT_GAP;
			var startX = (Screen.width - width) * 0.5f;
			var y = Screen.height - SLOT_SIZE - 22f;
			var previousColor = GUI.color;

			for (var i = 0; i < count; i++)
			{
				var slot = new Rect(startX + i * (SLOT_SIZE + SLOT_GAP), y, SLOT_SIZE, SLOT_SIZE);
				GUI.color = i == _selectedIndex ? new(1f, 0.82f, 0.22f, 0.96f) : new(0.08f, 0.1f, 0.12f, 0.82f);
				GUI.DrawTexture(slot, Texture2D.whiteTexture);
				var inner = new Rect(slot.x + 4f, slot.y + 4f, slot.width - 8f, slot.height - 8f);
				var block = BlockCatalog.PLACEABLE_BLOCKS[i];
				var tile = BlockCatalog.GetTileIndex(block, block == BlockType.Grass ? BlockFace.North : BlockFace.Up);
				GUI.color = Color.white;
				if (_atlas != null) GUI.DrawTextureWithTexCoords(inner, _atlas, BlockCatalog.GetTileUv(tile), false);
				GUI.Label(new(slot.x + 2f, slot.y + 1f, 18f, 18f), i == 9 ? "0" : (i + 1).ToString(), _centeredStyle);
			}

			var selected = BlockCatalog.PLACEABLE_BLOCKS[_selectedIndex];
			GUI.color = Color.white;
			GUI.Label(new(0f, y - 30f, Screen.width, 24f), BlockCatalog.GetDisplayName(selected), _centeredStyle);
			GUI.Label(new(12f, 10f, Screen.width - 24f, 48f), "WASD 移动  空格跳跃  左键挖掘  右键放置  滚轮/1-0 选择  Esc 释放鼠标", _hintStyle);
			GUI.color = previousColor;
		}

		private void EnsureStyles()
		{
			if (_centeredStyle != null) return;
			var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			_centeredStyle = new GUIStyle(GUI.skin.label)
			{
				alignment = TextAnchor.MiddleCenter,
				font = font,
				fontSize = 16,
				fontStyle = FontStyle.Bold,
			};
			_centeredStyle.normal.textColor = Color.white;
			_hintStyle = new GUIStyle(_centeredStyle)
			{
				alignment = TextAnchor.UpperLeft,
				fontSize = 14,
				fontStyle = FontStyle.Normal,
			};
		}
	}
}
