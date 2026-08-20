using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000143 RID: 323
	public class DefaultPartyTransitionModel : PartyTransitionModel
	{
		// Token: 0x06001A0D RID: 6669 RVA: 0x00082AFD File Offset: 0x00080CFD
		public override CampaignTime GetFleetTravelTimeToSettlement(MobileParty mobileParty, Settlement targetSettlement)
		{
			return CampaignTime.Never;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x00082B04 File Offset: 0x00080D04
		public override CampaignTime GetTransitionTimeDisembarking(MobileParty mobileParty)
		{
			return CampaignTime.Never;
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00082B0B File Offset: 0x00080D0B
		public override CampaignTime GetTransitionTimeForEmbarking(MobileParty mobileParty)
		{
			return CampaignTime.Never;
		}
	}
}
