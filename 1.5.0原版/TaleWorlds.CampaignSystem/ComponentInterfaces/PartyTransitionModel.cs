using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001B0 RID: 432
	public abstract class PartyTransitionModel : MBGameModel<PartyTransitionModel>
	{
		// Token: 0x06001D6F RID: 7535
		public abstract CampaignTime GetTransitionTimeForEmbarking(MobileParty mobileParty);

		// Token: 0x06001D70 RID: 7536
		public abstract CampaignTime GetTransitionTimeDisembarking(MobileParty mobileParty);

		// Token: 0x06001D71 RID: 7537
		public abstract CampaignTime GetFleetTravelTimeToSettlement(MobileParty mobileParty, Settlement targetSettlement);
	}
}
