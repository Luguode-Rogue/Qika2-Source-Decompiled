using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001B7 RID: 439
	public abstract class VillageProductionCalculatorModel : MBGameModel<VillageProductionCalculatorModel>
	{
		// Token: 0x06001DD7 RID: 7639
		public abstract float CalculateProductionSpeedOfItemCategory(ItemCategory item);

		// Token: 0x06001DD8 RID: 7640
		public abstract ExplainedNumber CalculateDailyProductionAmount(Village village, ItemObject item);

		// Token: 0x06001DD9 RID: 7641
		public abstract float CalculateDailyFoodProductionAmount(Village village);
	}
}
