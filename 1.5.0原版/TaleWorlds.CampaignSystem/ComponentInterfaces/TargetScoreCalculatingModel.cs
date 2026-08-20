using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001B8 RID: 440
	public abstract class TargetScoreCalculatingModel : MBGameModel<TargetScoreCalculatingModel>
	{
		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001DDB RID: 7643
		public abstract float TravelingToAssignmentFactor { get; }

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001DDC RID: 7644
		public abstract float BesiegingFactor { get; }

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001DDD RID: 7645
		public abstract float AssaultingTownFactor { get; }

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001DDE RID: 7646
		public abstract float RaidingFactor { get; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001DDF RID: 7647
		public abstract float DefendingFactor { get; }

		// Token: 0x06001DE0 RID: 7648
		public abstract float GetDefensivePatrollingFactor(bool isNavalPatrolling);

		// Token: 0x06001DE1 RID: 7649
		public abstract float GetOffensivePatrollingFactor(bool isNavalPatrolling);

		// Token: 0x06001DE2 RID: 7650
		public abstract float GetTargetScoreForFaction(Settlement targetSettlement, Army.ArmyTypes missionType, MobileParty mobileParty, float ourStrength);

		// Token: 0x06001DE3 RID: 7651
		public abstract float CalculateDefensivePatrollingScoreForSettlement(Settlement settlement, bool isTargetingPort, MobileParty mobileParty);

		// Token: 0x06001DE4 RID: 7652
		public abstract float CalculateOffensivePatrollingScoreForSettlement(Settlement settlement, bool isTargetingPort, MobileParty mobileParty);

		// Token: 0x06001DE5 RID: 7653
		public abstract float CurrentObjectiveValue(MobileParty mobileParty);
	}
}
