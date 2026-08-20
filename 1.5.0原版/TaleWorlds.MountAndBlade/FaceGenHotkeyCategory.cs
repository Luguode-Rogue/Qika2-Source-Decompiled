using System;
using System.Linq;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200022B RID: 555
	public sealed class FaceGenHotkeyCategory : GameKeyContext
	{
		// Token: 0x06002113 RID: 8467 RVA: 0x000751CB File Offset: 0x000733CB
		public FaceGenHotkeyCategory() : base("FaceGenHotkeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x000751F0 File Offset: 0x000733F0
		private void RegisterHotKeys()
		{
			base.RegisterHotKey(new HotKey("Ascend", "FaceGenHotkeyCategory", InputKey.MiddleMouseButton, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Rotate", "FaceGenHotkeyCategory", InputKey.LeftMouseButton, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Zoom", "FaceGenHotkeyCategory", InputKey.RightMouseButton, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Copy", "FaceGenHotkeyCategory", InputKey.C, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Paste", "FaceGenHotkeyCategory", InputKey.V, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x00075288 File Offset: 0x00073488
		private void RegisterGameKeys()
		{
			base.RegisterGameKey(new GameKey(56, "ControllerZoomIn", "FaceGenHotkeyCategory", InputKey.Invalid, InputKey.ControllerRTrigger, ""), true);
			base.RegisterGameKey(new GameKey(57, "ControllerZoomOut", "FaceGenHotkeyCategory", InputKey.Invalid, InputKey.ControllerLTrigger, ""), true);
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x000752DC File Offset: 0x000734DC
		private void RegisterGameAxisKeys()
		{
			GameAxisKey gameKey = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisX"));
			GameAxisKey gameKey2 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisY"));
			base.RegisterGameAxisKey(gameKey, true);
			base.RegisterGameAxisKey(gameKey2, true);
		}

		// Token: 0x04000BA5 RID: 2981
		public const string CategoryId = "FaceGenHotkeyCategory";

		// Token: 0x04000BA6 RID: 2982
		public const string Zoom = "Zoom";

		// Token: 0x04000BA7 RID: 2983
		public const string Rotate = "Rotate";

		// Token: 0x04000BA8 RID: 2984
		public const string Ascend = "Ascend";

		// Token: 0x04000BA9 RID: 2985
		public const string ControllerRotationAxis = "CameraAxisX";

		// Token: 0x04000BAA RID: 2986
		public const string ControllerCameraUpDownAxis = "CameraAxisY";

		// Token: 0x04000BAB RID: 2987
		public const string Copy = "Copy";

		// Token: 0x04000BAC RID: 2988
		public const string Paste = "Paste";

		// Token: 0x04000BAD RID: 2989
		public const int ControllerZoomIn = 56;

		// Token: 0x04000BAE RID: 2990
		public const int ControllerZoomOut = 57;
	}
}
