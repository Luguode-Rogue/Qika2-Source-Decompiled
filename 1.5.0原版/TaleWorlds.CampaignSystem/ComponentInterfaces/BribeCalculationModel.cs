using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001A6 RID: 422
	public abstract class BribeCalculationModel : MBGameModel<BribeCalculationModel>
	{
		// Token: 0x06001D24 RID: 7460
		public abstract int GetBribeToEnterLordsHall(Settlement settlement);

		// Token: 0x06001D25 RID: 7461
		public abstract int GetBribeToEnterDungeon(Settlement settlement);

		// Token: 0x06001D26 RID: 7462
		public abstract bool IsBribeNotNeededToEnterKeep(Settlement settlement);

		// Token: 0x06001D27 RID: 7463
		public abstract bool IsBribeNotNeededToEnterDungeon(Settlement settlement);
	}
}
