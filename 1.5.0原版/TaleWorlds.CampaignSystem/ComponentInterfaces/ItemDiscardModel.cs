using System;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000194 RID: 404
	public abstract class ItemDiscardModel : MBGameModel<ItemDiscardModel>
	{
		// Token: 0x06001CBD RID: 7357
		public abstract int GetXpBonusForDiscardingItems(ItemRoster itemRoster);

		// Token: 0x06001CBE RID: 7358
		public abstract int GetXpBonusForDiscardingItem(ItemObject item, int amount = 1);

		// Token: 0x06001CBF RID: 7359
		public abstract bool PlayerCanDonateItem(ItemObject item);
	}
}
