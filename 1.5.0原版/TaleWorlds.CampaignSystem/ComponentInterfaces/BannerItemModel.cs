using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001FC RID: 508
	public abstract class BannerItemModel : MBGameModel<BannerItemModel>
	{
		// Token: 0x06001FEB RID: 8171
		public abstract IEnumerable<ItemObject> GetPossibleRewardBannerItems();

		// Token: 0x06001FEC RID: 8172
		public abstract IEnumerable<ItemObject> GetPossibleRewardBannerItemsForHero(Hero hero);

		// Token: 0x06001FED RID: 8173
		public abstract int GetBannerItemLevelForHero(Hero hero);

		// Token: 0x06001FEE RID: 8174
		public abstract bool CanBannerBeUpdated(ItemObject item);
	}
}
