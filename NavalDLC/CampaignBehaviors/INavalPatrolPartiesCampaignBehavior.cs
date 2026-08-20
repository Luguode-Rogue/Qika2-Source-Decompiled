using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000167 RID: 359
	public interface INavalPatrolPartiesCampaignBehavior
	{
		// Token: 0x06001772 RID: 6002
		TextObject GetSettlementPatrolStatus(Settlement settlement);

		// Token: 0x06001773 RID: 6003
		MobileParty GetNavalPatrolParty(Settlement settlement);
	}
}
