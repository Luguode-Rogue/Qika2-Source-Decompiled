using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001D7 RID: 471
	public abstract class SettlementGarrisonModel : MBGameModel<SettlementGarrisonModel>
	{
		// Token: 0x06001EED RID: 7917
		public abstract ExplainedNumber GetMaximumDailyAutoRecruitmentCount(Town town, bool includeDescriptions = false);

		// Token: 0x06001EEE RID: 7918
		public abstract ExplainedNumber CalculateBaseGarrisonChange(Settlement settlement, bool includeDescriptions = false);

		// Token: 0x06001EEF RID: 7919
		public abstract int FindNumberOfTroopsToTakeFromGarrison(MobileParty mobileParty, Settlement settlement, float idealGarrisonStrengthPerWalledCenter = 0f);

		// Token: 0x06001EF0 RID: 7920
		public abstract float GetMaximumDailyRepairAmount(Settlement settlement);
	}
}
