using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000132 RID: 306
	public class NavalDLCSettlementGarrisonModel : SettlementGarrisonModel
	{
		// Token: 0x06001536 RID: 5430 RVA: 0x00095B9C File Offset: 0x00093D9C
		public override ExplainedNumber GetMaximumDailyAutoRecruitmentCount(Town town, bool includeDescriptions = false)
		{
			return base.BaseModel.GetMaximumDailyAutoRecruitmentCount(town, includeDescriptions);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x00095BAB File Offset: 0x00093DAB
		public override ExplainedNumber CalculateBaseGarrisonChange(Settlement settlement, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateBaseGarrisonChange(settlement, includeDescriptions);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x00095BBA File Offset: 0x00093DBA
		public override int FindNumberOfTroopsToTakeFromGarrison(MobileParty mobileParty, Settlement settlement, float idealGarrisonStrengthPerWalledCenter = 0f)
		{
			return base.BaseModel.FindNumberOfTroopsToTakeFromGarrison(mobileParty, settlement, idealGarrisonStrengthPerWalledCenter);
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x00095BCA File Offset: 0x00093DCA
		public override float GetMaximumDailyRepairAmount(Settlement settlement)
		{
			return base.BaseModel.GetMaximumDailyRepairAmount(settlement);
		}
	}
}
