using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.Encyclopedia.Pages;
using TaleWorlds.Localization;

namespace NavalDLC.Encyclopedia.Pages
{
	// Token: 0x0200014B RID: 331
	[OverrideEncyclopediaModel(new Type[]
	{
		typeof(CharacterObject)
	})]
	public class NavalEncyclopediaUnityPage : DefaultEncyclopediaUnitPage
	{
		// Token: 0x060015F5 RID: 5621 RVA: 0x00099857 File Offset: 0x00097A57
		protected override List<EncyclopediaFilterItem> GetTypeFilterItems()
		{
			List<EncyclopediaFilterItem> typeFilterItems = base.GetTypeFilterItems();
			typeFilterItems.Add(new EncyclopediaFilterItem(new TextObject("{=bOhiqquf}Mariner", null), (object s) => ((CharacterObject)s).IsMariner));
			return typeFilterItems;
		}
	}
}
