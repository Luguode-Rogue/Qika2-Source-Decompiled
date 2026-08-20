using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001D8 RID: 472
	public abstract class SettlementTaxModel : MBGameModel<SettlementTaxModel>
	{
		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001EF2 RID: 7922
		public abstract float SettlementCommissionRateTown { get; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001EF3 RID: 7923
		public abstract float SettlementCommissionRateVillage { get; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001EF4 RID: 7924
		public abstract int SettlementCommissionDecreaseSecurityThreshold { get; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001EF5 RID: 7925
		public abstract int MaximumDecreaseBasedOnSecuritySecurity { get; }

		// Token: 0x06001EF6 RID: 7926
		public abstract float GetTownTaxRatio(Town town);

		// Token: 0x06001EF7 RID: 7927
		public abstract float GetVillageTaxRatio(Village village);

		// Token: 0x06001EF8 RID: 7928
		public abstract float GetTownCommissionChangeBasedOnSecurity(Town town, float commission);

		// Token: 0x06001EF9 RID: 7929
		public abstract ExplainedNumber CalculateTownTax(Town town, bool includeDescriptions = false);

		// Token: 0x06001EFA RID: 7930
		public abstract int CalculateVillageTaxFromIncome(Village village, int marketIncome);
	}
}
