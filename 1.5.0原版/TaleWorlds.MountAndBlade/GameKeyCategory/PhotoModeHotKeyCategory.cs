using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade.GameKeyCategory
{
	// Token: 0x020003F6 RID: 1014
	public sealed class PhotoModeHotKeyCategory : GameKeyContext
	{
		// Token: 0x060037C6 RID: 14278 RVA: 0x000E74C3 File Offset: 0x000E56C3
		public PhotoModeHotKeyCategory() : base("PhotoModeHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x000E74E8 File Offset: 0x000E56E8
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.LeftShift),
				new Key(InputKey.ControllerRTrigger)
			};
			base.RegisterHotKey(new HotKey("FasterCamera", "PhotoModeHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x000E7534 File Offset: 0x000E5734
		private void RegisterGameKeys()
		{
			base.RegisterGameKey(new GameKey(92, "HideUI", "PhotoModeHotKeyCategory", InputKey.H, InputKey.ControllerRUp, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(93, "CameraRollLeft", "PhotoModeHotKeyCategory", InputKey.Q, InputKey.ControllerLBumper, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(94, "CameraRollRight", "PhotoModeHotKeyCategory", InputKey.E, InputKey.ControllerRBumper, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(97, "ToggleCameraFollowMode", "PhotoModeHotKeyCategory", InputKey.V, InputKey.ControllerRLeft, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(95, "TakePicture", "PhotoModeHotKeyCategory", InputKey.Enter, InputKey.ControllerRDown, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(96, "TakePictureWithAdditionalPasses", "PhotoModeHotKeyCategory", InputKey.BackSpace, InputKey.ControllerRBumper, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(98, "ToggleMouse", "PhotoModeHotKeyCategory", InputKey.C, InputKey.ControllerLThumb, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(99, "ToggleVignette", "PhotoModeHotKeyCategory", InputKey.X, InputKey.ControllerRThumb, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(100, "ToggleCharacters", "PhotoModeHotKeyCategory", InputKey.B, InputKey.ControllerRRight, GameKeyMainCategories.PhotoModeCategory), true);
			base.RegisterGameKey(new GameKey(107, "Reset", "PhotoModeHotKeyCategory", InputKey.T, InputKey.ControllerLOption, GameKeyMainCategories.PhotoModeCategory), true);
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x000E76A9 File Offset: 0x000E58A9
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x040017F5 RID: 6133
		public const string CategoryId = "PhotoModeHotKeyCategory";

		// Token: 0x040017F6 RID: 6134
		public const int HideUI = 92;

		// Token: 0x040017F7 RID: 6135
		public const int CameraRollLeft = 93;

		// Token: 0x040017F8 RID: 6136
		public const int CameraRollRight = 94;

		// Token: 0x040017F9 RID: 6137
		public const int ToggleCameraFollowMode = 97;

		// Token: 0x040017FA RID: 6138
		public const int TakePicture = 95;

		// Token: 0x040017FB RID: 6139
		public const int TakePictureWithAdditionalPasses = 96;

		// Token: 0x040017FC RID: 6140
		public const int ToggleMouse = 98;

		// Token: 0x040017FD RID: 6141
		public const int ToggleVignette = 99;

		// Token: 0x040017FE RID: 6142
		public const int ToggleCharacters = 100;

		// Token: 0x040017FF RID: 6143
		public const int Reset = 107;

		// Token: 0x04001800 RID: 6144
		public const string FasterCamera = "FasterCamera";
	}
}
