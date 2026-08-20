using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000237 RID: 567
	public sealed class PartyHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600213E RID: 8510 RVA: 0x00076466 File Offset: 0x00074666
		public PartyHotKeyCategory() : base("PartyHotKeyCategory", 116, GameKeyContext.GameKeyContextType.Default)
		{
			this.RegisterHotKeys();
			this.RegisterGameKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x00076488 File Offset: 0x00074688
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.Q),
				new Key(InputKey.ControllerLTrigger)
			};
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.E),
				new Key(InputKey.ControllerRTrigger)
			};
			List<Key> keys3 = new List<Key>
			{
				new Key(InputKey.A),
				new Key(InputKey.ControllerLBumper)
			};
			List<Key> keys4 = new List<Key>
			{
				new Key(InputKey.D),
				new Key(InputKey.ControllerRBumper)
			};
			List<Key> keys5 = new List<Key>
			{
				new Key(InputKey.ControllerLBumper)
			};
			List<Key> keys6 = new List<Key>
			{
				new Key(InputKey.ControllerRBumper)
			};
			List<Key> keys7 = new List<Key>
			{
				new Key(InputKey.ControllerLThumb)
			};
			List<Key> keys8 = new List<Key>
			{
				new Key(InputKey.ControllerRThumb)
			};
			base.RegisterHotKey(new HotKey("TakeAllTroops", "PartyHotKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("GiveAllTroops", "PartyHotKeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("TakeAllPrisoners", "PartyHotKeyCategory", keys3, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("GiveAllPrisoners", "PartyHotKeyCategory", keys4, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("OpenUpgradePopup", "PartyHotKeyCategory", keys7, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("OpenRecruitPopup", "PartyHotKeyCategory", keys8, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("PopupItemPrimaryAction", "PartyHotKeyCategory", keys5, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("PopupItemSecondaryAction", "PartyHotKeyCategory", keys6, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x00076649 File Offset: 0x00074849
		private void RegisterGameKeys()
		{
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x0007664B File Offset: 0x0007484B
		private void RegisterGameAxisKeys()
		{
		}

		// Token: 0x04000CA9 RID: 3241
		public const string CategoryId = "PartyHotKeyCategory";

		// Token: 0x04000CAA RID: 3242
		public const string TakeAllTroops = "TakeAllTroops";

		// Token: 0x04000CAB RID: 3243
		public const string GiveAllTroops = "GiveAllTroops";

		// Token: 0x04000CAC RID: 3244
		public const string TakeAllPrisoners = "TakeAllPrisoners";

		// Token: 0x04000CAD RID: 3245
		public const string GiveAllPrisoners = "GiveAllPrisoners";

		// Token: 0x04000CAE RID: 3246
		public const string PopupItemPrimaryAction = "PopupItemPrimaryAction";

		// Token: 0x04000CAF RID: 3247
		public const string PopupItemSecondaryAction = "PopupItemSecondaryAction";

		// Token: 0x04000CB0 RID: 3248
		public const string OpenUpgradePopup = "OpenUpgradePopup";

		// Token: 0x04000CB1 RID: 3249
		public const string OpenRecruitPopup = "OpenRecruitPopup";
	}
}
