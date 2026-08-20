using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000236 RID: 566
	public sealed class MultiplayerHotkeyCategory : GameKeyContext
	{
		// Token: 0x0600213A RID: 8506 RVA: 0x000762C5 File Offset: 0x000744C5
		public MultiplayerHotkeyCategory() : base("MultiplayerHotkeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x000762E8 File Offset: 0x000744E8
		private void RegisterHotKeys()
		{
			for (int i = 1; i <= 9; i++)
			{
				base.RegisterHotKey(new HotKey("StoreCameraPosition" + i.ToString(), "MultiplayerHotkeyCategory", InputKey.D0 + i, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			}
			for (int j = 1; j <= 9; j++)
			{
				base.RegisterHotKey(new HotKey("SpectateCameraPosition" + j.ToString(), "MultiplayerHotkeyCategory", InputKey.D0 + j, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			}
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.RightMouseButton),
				new Key(InputKey.ControllerRUp)
			};
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.LeftMouseButton),
				new Key(InputKey.ControllerRDown)
			};
			List<Key> keys3 = new List<Key>
			{
				new Key(InputKey.RightMouseButton),
				new Key(InputKey.ControllerRUp)
			};
			List<Key> keys4 = new List<Key>
			{
				new Key(InputKey.F),
				new Key(InputKey.ControllerRLeft)
			};
			base.RegisterHotKey(new HotKey("PerformActionOnCosmeticItem", "MultiplayerHotkeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("PreviewCosmeticItem", "MultiplayerHotkeyCategory", keys3, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("InspectBadgeProgression", "MultiplayerHotkeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("ToggleFriendsList", "MultiplayerHotkeyCategory", keys4, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x00076462 File Offset: 0x00074662
		private void RegisterGameKeys()
		{
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x00076464 File Offset: 0x00074664
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000C90 RID: 3216
		public const string CategoryId = "MultiplayerHotkeyCategory";

		// Token: 0x04000C91 RID: 3217
		private const string _storeCameraPositionBase = "StoreCameraPosition";

		// Token: 0x04000C92 RID: 3218
		public const string StoreCameraPosition1 = "StoreCameraPosition1";

		// Token: 0x04000C93 RID: 3219
		public const string StoreCameraPosition2 = "StoreCameraPosition2";

		// Token: 0x04000C94 RID: 3220
		public const string StoreCameraPosition3 = "StoreCameraPosition3";

		// Token: 0x04000C95 RID: 3221
		public const string StoreCameraPosition4 = "StoreCameraPosition4";

		// Token: 0x04000C96 RID: 3222
		public const string StoreCameraPosition5 = "StoreCameraPosition5";

		// Token: 0x04000C97 RID: 3223
		public const string StoreCameraPosition6 = "StoreCameraPosition6";

		// Token: 0x04000C98 RID: 3224
		public const string StoreCameraPosition7 = "StoreCameraPosition7";

		// Token: 0x04000C99 RID: 3225
		public const string StoreCameraPosition8 = "StoreCameraPosition8";

		// Token: 0x04000C9A RID: 3226
		public const string StoreCameraPosition9 = "StoreCameraPosition9";

		// Token: 0x04000C9B RID: 3227
		private const string _spectateCameraPositionBase = "SpectateCameraPosition";

		// Token: 0x04000C9C RID: 3228
		public const string SpectateCameraPosition1 = "SpectateCameraPosition1";

		// Token: 0x04000C9D RID: 3229
		public const string SpectateCameraPosition2 = "SpectateCameraPosition2";

		// Token: 0x04000C9E RID: 3230
		public const string SpectateCameraPosition3 = "SpectateCameraPosition3";

		// Token: 0x04000C9F RID: 3231
		public const string SpectateCameraPosition4 = "SpectateCameraPosition4";

		// Token: 0x04000CA0 RID: 3232
		public const string SpectateCameraPosition5 = "SpectateCameraPosition5";

		// Token: 0x04000CA1 RID: 3233
		public const string SpectateCameraPosition6 = "SpectateCameraPosition6";

		// Token: 0x04000CA2 RID: 3234
		public const string SpectateCameraPosition7 = "SpectateCameraPosition7";

		// Token: 0x04000CA3 RID: 3235
		public const string SpectateCameraPosition8 = "SpectateCameraPosition8";

		// Token: 0x04000CA4 RID: 3236
		public const string SpectateCameraPosition9 = "SpectateCameraPosition9";

		// Token: 0x04000CA5 RID: 3237
		public const string InspectBadgeProgression = "InspectBadgeProgression";

		// Token: 0x04000CA6 RID: 3238
		public const string PerformActionOnCosmeticItem = "PerformActionOnCosmeticItem";

		// Token: 0x04000CA7 RID: 3239
		public const string PreviewCosmeticItem = "PreviewCosmeticItem";

		// Token: 0x04000CA8 RID: 3240
		public const string ToggleFriendsList = "ToggleFriendsList";
	}
}
