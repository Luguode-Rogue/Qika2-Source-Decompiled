using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001FA RID: 506
	public abstract class PrisonBreakModel : MBGameModel<PrisonBreakModel>
	{
		// Token: 0x06001FE3 RID: 8163
		public abstract int GetNumberOfGuardsToSpawn(Settlement settlement);

		// Token: 0x06001FE4 RID: 8164
		public abstract bool CanPlayerStagePrisonBreak(Settlement settlement);

		// Token: 0x06001FE5 RID: 8165
		public abstract int GetPrisonBreakStartCost(Hero prisonerHero);

		// Token: 0x06001FE6 RID: 8166
		public abstract int GetRelationRewardOnPrisonBreak(Hero prisonerHero);

		// Token: 0x06001FE7 RID: 8167
		public abstract float GetRogueryRewardOnPrisonBreak(Hero prisonerHero, bool isSuccess);
	}
}
