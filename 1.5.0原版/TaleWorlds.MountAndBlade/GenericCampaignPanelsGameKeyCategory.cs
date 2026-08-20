using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200022F RID: 559
	public sealed class GenericCampaignPanelsGameKeyCategory : GameKeyContext
	{
		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x000753E6 File Offset: 0x000735E6
		// (set) Token: 0x0600211C RID: 8476 RVA: 0x000753ED File Offset: 0x000735ED
		public static GenericCampaignPanelsGameKeyCategory Current { get; private set; }

		// Token: 0x0600211D RID: 8477 RVA: 0x000753F5 File Offset: 0x000735F5
		public GenericCampaignPanelsGameKeyCategory(string categoryId = "GenericCampaignPanelsGameKeyCategory") : base(categoryId, 116, GameKeyContext.GameKeyContextType.Default)
		{
			GenericCampaignPanelsGameKeyCategory.Current = this;
			this.RegisterHotKeys();
			this.RegisterGameKeys();
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x00075414 File Offset: 0x00073614
		private void RegisterHotKeys()
		{
			List<Key> keys = new List<Key>
			{
				new Key(InputKey.LeftShift),
				new Key(InputKey.RightShift)
			};
			base.RegisterHotKey(new HotKey("FiveStackModifier", "GenericCampaignPanelsGameKeyCategory", keys, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
			List<Key> keys2 = new List<Key>
			{
				new Key(InputKey.LeftControl),
				new Key(InputKey.RightControl)
			};
			base.RegisterHotKey(new HotKey("EntireStackModifier", "GenericCampaignPanelsGameKeyCategory", keys2, HotKey.Modifiers.None, HotKey.Modifiers.None), true);
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x00075498 File Offset: 0x00073698
		private void RegisterGameKeys()
		{
			base.RegisterGameKey(new GameKey(36, "BannerWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.B, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(37, "CharacterWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.C, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(38, "InventoryWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.I, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(39, "EncyclopediaWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.N, InputKey.ControllerLOption, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(40, "KingdomWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.K, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(41, "ClanWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.L, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(42, "QuestsWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.J, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(43, "PartyWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.P, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(44, "FacegenWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.V, GameKeyMainCategories.MenuShortcutCategory), true);
			base.RegisterGameKey(new GameKey(45, "ManageFleetWindow", "GenericCampaignPanelsGameKeyCategory", InputKey.U, GameKeyMainCategories.MenuShortcutCategory), true);
		}

		// Token: 0x04000C2D RID: 3117
		public const string CategoryId = "GenericCampaignPanelsGameKeyCategory";

		// Token: 0x04000C2E RID: 3118
		public const string FiveStackModifier = "FiveStackModifier";

		// Token: 0x04000C2F RID: 3119
		public const string EntireStackModifier = "EntireStackModifier";

		// Token: 0x04000C30 RID: 3120
		public const int BannerWindow = 36;

		// Token: 0x04000C31 RID: 3121
		public const int CharacterWindow = 37;

		// Token: 0x04000C32 RID: 3122
		public const int InventoryWindow = 38;

		// Token: 0x04000C33 RID: 3123
		public const int EncyclopediaWindow = 39;

		// Token: 0x04000C34 RID: 3124
		public const int PartyWindow = 43;

		// Token: 0x04000C35 RID: 3125
		public const int KingdomWindow = 40;

		// Token: 0x04000C36 RID: 3126
		public const int ClanWindow = 41;

		// Token: 0x04000C37 RID: 3127
		public const int QuestsWindow = 42;

		// Token: 0x04000C38 RID: 3128
		public const int FacegenWindow = 44;

		// Token: 0x04000C39 RID: 3129
		public const int ManageFleetWindow = 45;
	}
}
