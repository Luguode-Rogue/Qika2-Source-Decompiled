using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001B5 RID: 437
	public abstract class PartyFoodBuyingModel : MBGameModel<PartyFoodBuyingModel>
	{
		// Token: 0x06001DCD RID: 7629
		public abstract void FindItemToBuy(MobileParty mobileParty, Settlement settlement, out ItemRosterElement itemRosterElement, out float itemElementsPrice);

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001DCE RID: 7630
		public abstract float MinimumDaysFoodToLastWhileBuyingFoodFromTown { get; }

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001DCF RID: 7631
		public abstract float MinimumDaysFoodToLastWhileBuyingFoodFromVillage { get; }

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001DD0 RID: 7632
		public abstract float LowCostFoodPriceAverage { get; }
	}
}
