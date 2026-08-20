using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000431 RID: 1073
	public interface IWorkshopWarehouseCampaignBehavior
	{
		// Token: 0x060043FF RID: 17407
		bool IsGettingInputsFromWarehouse(Workshop workshop);

		// Token: 0x06004400 RID: 17408
		void SetIsGettingInputsFromWarehouse(Workshop workshop, bool isActive);

		// Token: 0x06004401 RID: 17409
		float GetStockProductionInWarehouseRatio(Workshop workshop);

		// Token: 0x06004402 RID: 17410
		void SetStockProductionInWarehouseRatio(Workshop workshop, float percentage);

		// Token: 0x06004403 RID: 17411
		float GetWarehouseItemRosterWeight(Settlement settlement);

		// Token: 0x06004404 RID: 17412
		bool IsRawMaterialsSufficientInTownMarket(Workshop workshop);

		// Token: 0x06004405 RID: 17413
		int GetInputCount(Workshop workshop);

		// Token: 0x06004406 RID: 17414
		int GetOutputCount(Workshop workshop);

		// Token: 0x06004407 RID: 17415
		ExplainedNumber GetInputDailyChange(Workshop workshop);

		// Token: 0x06004408 RID: 17416
		ExplainedNumber GetOutputDailyChange(Workshop workshop);
	}
}
