using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001CF RID: 463
	public abstract class SettlementEconomyModel : MBGameModel<SettlementEconomyModel>
	{
		// Token: 0x06001E9F RID: 7839
		public abstract float GetEstimatedDemandForCategory(Town town, ItemData itemData, ItemCategory category);

		// Token: 0x06001EA0 RID: 7840
		public abstract float GetDailyDemandForCategory(Town town, ItemCategory category, int extraProsperity = 0);

		// Token: 0x06001EA1 RID: 7841
		public abstract float GetDemandChangeFromValue(float purchaseValue);

		// Token: 0x06001EA2 RID: 7842
		public abstract ValueTuple<float, float> GetSupplyDemandForCategory(Town town, ItemCategory category, float dailySupply, float dailyDemand, float oldSupply, float oldDemand);

		// Token: 0x06001EA3 RID: 7843
		public abstract int GetTownGoldChange(Town town);

		// Token: 0x06001EA4 RID: 7844
		public abstract float CalculateDailySettlementBudgetForItemCategory(Town town, float demand, ItemCategory category);
	}
}
