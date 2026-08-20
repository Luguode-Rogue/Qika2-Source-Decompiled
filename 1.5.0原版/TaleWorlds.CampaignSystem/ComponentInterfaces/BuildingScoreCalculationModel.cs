using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001F3 RID: 499
	public abstract class BuildingScoreCalculationModel : MBGameModel<BuildingScoreCalculationModel>
	{
		// Token: 0x06001FA9 RID: 8105
		public abstract Building GetNextBuilding(Town town);

		// Token: 0x06001FAA RID: 8106
		public abstract Building GetNextDailyBuilding(Town town);
	}
}
