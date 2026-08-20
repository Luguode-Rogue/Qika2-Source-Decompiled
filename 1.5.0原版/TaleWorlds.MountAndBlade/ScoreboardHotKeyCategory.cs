using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000239 RID: 569
	public sealed class ScoreboardHotKeyCategory : GameKeyContext
	{
		// Token: 0x06002144 RID: 8516 RVA: 0x000766B9 File Offset: 0x000748B9
		public ScoreboardHotKeyCategory() : base("ScoreboardHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x000766DC File Offset: 0x000748DC
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.F),
				new Key(InputKey.ControllerRUp)
			};
			base.RegisterHotKey(new HotKey("ToggleFastForward", "ScoreboardHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.Escape),
				new Key(InputKey.ControllerROption)
			};
			base.RegisterHotKey(new HotKey("TogglePause", "ScoreboardHotKeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("MenuShowContextMenu", "ScoreboardHotKeyCategory", InputKey.RightMouseButton, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			List<Key> keys3 = new List<Key>
			{
				new Key(InputKey.Tab),
				new Key(InputKey.ControllerRRight)
			};
			base.RegisterHotKey(new HotKey("HoldShow", "ScoreboardHotKeyCategory", keys3, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x000767B9 File Offset: 0x000749B9
		private void RegisterGameKeys()
		{
			base.RegisterGameKey(new GameKey(35, "ShowMouse", "ScoreboardHotKeyCategory", InputKey.MiddleMouseButton, InputKey.ControllerLThumb, GameKeyMainCategories.ActionCategory), true);
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x000767E2 File Offset: 0x000749E2
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000CB5 RID: 3253
		public const string CategoryId = "ScoreboardHotKeyCategory";

		// Token: 0x04000CB6 RID: 3254
		public const int ShowMouse = 35;

		// Token: 0x04000CB7 RID: 3255
		public const string HoldShow = "HoldShow";

		// Token: 0x04000CB8 RID: 3256
		public const string ToggleFastForward = "ToggleFastForward";

		// Token: 0x04000CB9 RID: 3257
		public const string TogglePause = "TogglePause";

		// Token: 0x04000CBA RID: 3258
		public const string MenuShowContextMenu = "MenuShowContextMenu";
	}
}
