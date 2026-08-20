using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001DE RID: 478
	public abstract class ClanFinanceModel : MBGameModel<ClanFinanceModel>
	{
		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001F1C RID: 7964
		public abstract int PartyGoldLowerThreshold { get; }

		// Token: 0x06001F1D RID: 7965
		public abstract ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false);

		// Token: 0x06001F1E RID: 7966
		public abstract ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false);

		// Token: 0x06001F1F RID: 7967
		public abstract ExplainedNumber CalculateClanExpenses(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false);

		// Token: 0x06001F20 RID: 7968
		public abstract ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town, bool applyWithdrawals = false);

		// Token: 0x06001F21 RID: 7969
		public abstract int CalculateTownIncomeFromProjects(Town town);

		// Token: 0x06001F22 RID: 7970
		public abstract int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals);

		// Token: 0x06001F23 RID: 7971
		public abstract int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false);

		// Token: 0x06001F24 RID: 7972
		public abstract int CalculateOwnerIncomeFromCaravan(MobileParty caravan);

		// Token: 0x06001F25 RID: 7973
		public abstract int CalculateOwnerIncomeFromWorkshop(Workshop workshop);

		// Token: 0x06001F26 RID: 7974
		public abstract float RevenueSmoothenFraction();
	}
}
