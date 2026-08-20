using System;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Inventory
{
	// Token: 0x0200009E RID: 158
	public class InventoryCharacterSelectorItemVM : SelectorItemVM
	{
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x0003E225 File Offset: 0x0003C425
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x0003E22D File Offset: 0x0003C42D
		public string CharacterID { get; private set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0003E236 File Offset: 0x0003C436
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x0003E23E File Offset: 0x0003C43E
		public Hero Hero { get; private set; }

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0003E247 File Offset: 0x0003C447
		public InventoryCharacterSelectorItemVM(string characterID, Hero hero, TextObject characterName) : base(characterName)
		{
			this.Hero = hero;
			this.CharacterID = characterID;
		}
	}
}
