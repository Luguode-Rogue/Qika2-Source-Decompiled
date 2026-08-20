using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000190 RID: 400
	public abstract class SettlementPatrolModel : MBGameModel<SettlementPatrolModel>
	{
		// Token: 0x06001C84 RID: 7300
		public abstract CampaignTime GetPatrolPartySpawnDuration(Settlement settlement, bool naval);

		// Token: 0x06001C85 RID: 7301
		public abstract bool CanSettlementHavePatrolParties(Settlement settlement, bool naval);

		// Token: 0x06001C86 RID: 7302
		public abstract PartyTemplateObject GetPartyTemplateForPatrolParty(Settlement settlement, bool naval);
	}
}
