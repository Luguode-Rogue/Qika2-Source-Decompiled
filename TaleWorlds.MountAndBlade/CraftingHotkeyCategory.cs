using System;
using System.Linq;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200022A RID: 554
	public sealed class CraftingHotkeyCategory : GameKeyContext
	{
		// Token: 0x0600210F RID: 8463 RVA: 0x00075041 File Offset: 0x00073241
		public CraftingHotkeyCategory() : base("CraftingHotkeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x00075064 File Offset: 0x00073264
		private void RegisterHotKeys()
		{
			base.RegisterHotKey(new HotKey("Ascend", "CraftingHotkeyCategory", InputKey.MiddleMouseButton, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Rotate", "CraftingHotkeyCategory", InputKey.LeftMouseButton, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Zoom", "CraftingHotkeyCategory", InputKey.RightMouseButton, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Copy", "CraftingHotkeyCategory", InputKey.C, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Paste", "CraftingHotkeyCategory", InputKey.V, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x000750FC File Offset: 0x000732FC
		private void RegisterGameKeys()
		{
			base.RegisterGameKey(new GameKey(56, "ControllerZoomIn", "CraftingHotkeyCategory", InputKey.Invalid, InputKey.ControllerRTrigger, ""), true);
			base.RegisterGameKey(new GameKey(57, "ControllerZoomOut", "CraftingHotkeyCategory", InputKey.Invalid, InputKey.ControllerLTrigger, ""), true);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x00075150 File Offset: 0x00073350
		private void RegisterGameAxisKeys()
		{
			GameAxisKey gameKey = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisX"));
			GameAxisKey gameKey2 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisY"));
			base.RegisterGameAxisKey(gameKey, true);
			base.RegisterGameAxisKey(gameKey2, true);
		}

		// Token: 0x04000B9A RID: 2970
		public const string CategoryId = "CraftingHotkeyCategory";

		// Token: 0x04000B9B RID: 2971
		public const string Zoom = "Zoom";

		// Token: 0x04000B9C RID: 2972
		public const string Rotate = "Rotate";

		// Token: 0x04000B9D RID: 2973
		public const string Ascend = "Ascend";

		// Token: 0x04000B9E RID: 2974
		public const string ResetCamera = "ResetCamera";

		// Token: 0x04000B9F RID: 2975
		public const string Copy = "Copy";

		// Token: 0x04000BA0 RID: 2976
		public const string Paste = "Paste";

		// Token: 0x04000BA1 RID: 2977
		public const string ControllerRotationAxisX = "CameraAxisX";

		// Token: 0x04000BA2 RID: 2978
		public const string ControllerRotationAxisY = "CameraAxisY";

		// Token: 0x04000BA3 RID: 2979
		public const int ControllerZoomIn = 56;

		// Token: 0x04000BA4 RID: 2980
		public const int ControllerZoomOut = 57;
	}
}
