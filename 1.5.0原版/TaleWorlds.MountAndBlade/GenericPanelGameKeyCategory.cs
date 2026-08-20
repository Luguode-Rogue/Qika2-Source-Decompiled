using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000231 RID: 561
	public class GenericPanelGameKeyCategory : GameKeyContext
	{
		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x00075769 File Offset: 0x00073969
		// (set) Token: 0x06002127 RID: 8487 RVA: 0x00075770 File Offset: 0x00073970
		public static GenericPanelGameKeyCategory Current { get; private set; }

		// Token: 0x06002128 RID: 8488 RVA: 0x00075778 File Offset: 0x00073978
		public GenericPanelGameKeyCategory(string categoryId = "GenericPanelGameKeyCategory") : base(categoryId, 116, GameKeyContext.GameKeyContextType.Default)
		{
			GenericPanelGameKeyCategory.Current = this;
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x0007579C File Offset: 0x0007399C
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.Escape),
				new Key(InputKey.ControllerRRight)
			};
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.Enter),
				new Key(InputKey.NumpadEnter),
				new Key(InputKey.ControllerRLeft)
			};
			List<Key> keys3 = new List<Key>
			{
				new Key(InputKey.ControllerRUp)
			};
			List<Key> keys4 = new List<Key>
			{
				new Key(InputKey.Escape),
				new Key(InputKey.ControllerROption)
			};
			List<Key> keys5 = new List<Key>
			{
				new Key(InputKey.Q),
				new Key(InputKey.ControllerLBumper)
			};
			List<Key> keys6 = new List<Key>
			{
				new Key(InputKey.E),
				new Key(InputKey.ControllerRBumper)
			};
			List<Key> keys7 = new List<Key>
			{
				new Key(InputKey.D),
				new Key(InputKey.ControllerRTrigger)
			};
			List<Key> keys8 = new List<Key>
			{
				new Key(InputKey.A),
				new Key(InputKey.ControllerLTrigger)
			};
			List<Key> keys9 = new List<Key>
			{
				new Key(InputKey.R),
				new Key(InputKey.ControllerRUp)
			};
			List<Key> keys10 = new List<Key>
			{
				new Key(InputKey.ControllerROption)
			};
			List<Key> keys11 = new List<Key>
			{
				new Key(InputKey.Delete),
				new Key(InputKey.ControllerRUp)
			};
			List<Key> keys12 = new List<Key>
			{
				new Key(InputKey.Escape),
				new Key(InputKey.ControllerRUp)
			};
			List<Key> keys13 = new List<Key>
			{
				new Key(InputKey.Enter),
				new Key(InputKey.NumpadEnter),
				new Key(InputKey.ControllerRDown)
			};
			base.RegisterHotKey(new HotKey("Exit", "GenericPanelGameKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Confirm", "GenericPanelGameKeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Reset", "GenericPanelGameKeyCategory", keys3, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("ToggleEscapeMenu", "GenericPanelGameKeyCategory", keys4, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("SwitchToPreviousTab", "GenericPanelGameKeyCategory", keys5, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("SwitchToNextTab", "GenericPanelGameKeyCategory", keys6, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("GiveAll", "GenericPanelGameKeyCategory", keys7, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("TakeAll", "GenericPanelGameKeyCategory", keys8, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Randomize", "GenericPanelGameKeyCategory", keys9, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Start", "GenericPanelGameKeyCategory", keys10, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Delete", "GenericPanelGameKeyCategory", keys11, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("SelectProfile", "GenericPanelGameKeyCategory", keys12, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("Play", "GenericPanelGameKeyCategory", keys13, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x00075ACD File Offset: 0x00073CCD
		private void RegisterGameKeys()
		{
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x00075ACF File Offset: 0x00073CCF
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000C47 RID: 3143
		public const string CategoryId = "GenericPanelGameKeyCategory";

		// Token: 0x04000C48 RID: 3144
		public const string Exit = "Exit";

		// Token: 0x04000C49 RID: 3145
		public const string Confirm = "Confirm";

		// Token: 0x04000C4A RID: 3146
		public const string ResetChanges = "Reset";

		// Token: 0x04000C4B RID: 3147
		public const string ToggleEscapeMenu = "ToggleEscapeMenu";

		// Token: 0x04000C4C RID: 3148
		public const string SwitchToPreviousTab = "SwitchToPreviousTab";

		// Token: 0x04000C4D RID: 3149
		public const string SwitchToNextTab = "SwitchToNextTab";

		// Token: 0x04000C4E RID: 3150
		public const string GiveAll = "GiveAll";

		// Token: 0x04000C4F RID: 3151
		public const string TakeAll = "TakeAll";

		// Token: 0x04000C50 RID: 3152
		public const string Randomize = "Randomize";

		// Token: 0x04000C51 RID: 3153
		public const string Start = "Start";

		// Token: 0x04000C52 RID: 3154
		public const string Delete = "Delete";

		// Token: 0x04000C53 RID: 3155
		public const string SelectProfile = "SelectProfile";

		// Token: 0x04000C54 RID: 3156
		public const string Play = "Play";
	}
}
