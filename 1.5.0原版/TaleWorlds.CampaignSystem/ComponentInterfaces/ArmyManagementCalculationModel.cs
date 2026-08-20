using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001BF RID: 447
	public abstract class ArmyManagementCalculationModel : MBGameModel<ArmyManagementCalculationModel>
	{
		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001E19 RID: 7705
		public abstract float AIMobilePartySizeRatioToCallToArmy { get; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001E1A RID: 7706
		public abstract float PlayerMobilePartySizeRatioToCallToArmy { get; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001E1B RID: 7707
		public abstract float MinimumNeededFoodInDaysToCallToArmy { get; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001E1C RID: 7708
		public abstract float MaximumDistanceToCallToArmy { get; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001E1D RID: 7709
		public abstract int InfluenceValuePerGold { get; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001E1E RID: 7710
		public abstract int AverageCallToArmyCost { get; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001E1F RID: 7711
		public abstract int CohesionThresholdForDispersion { get; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001E20 RID: 7712
		public abstract float MaximumWaitTime { get; }

		// Token: 0x06001E21 RID: 7713
		public abstract bool CanPlayerCreateArmy(out TextObject disabledReason);

		// Token: 0x06001E22 RID: 7714
		public abstract int CalculatePartyInfluenceCost(MobileParty armyLeaderParty, MobileParty party);

		// Token: 0x06001E23 RID: 7715
		public abstract float DailyBeingAtArmyInfluenceAward(MobileParty armyMemberParty);

		// Token: 0x06001E24 RID: 7716
		public abstract bool CanLordCreateArmy(MobileParty leaderParty, out MBList<MobileParty> possibleArmyMembers);

		// Token: 0x06001E25 RID: 7717
		public abstract int CalculateTotalInfluenceCost(Army army, float percentage);

		// Token: 0x06001E26 RID: 7718
		public abstract float GetPartySizeScore(MobileParty party);

		// Token: 0x06001E27 RID: 7719
		public abstract bool CheckPartyEligibility(MobileParty party, out TextObject explanation);

		// Token: 0x06001E28 RID: 7720
		public abstract int GetPartyRelation(Hero hero);

		// Token: 0x06001E29 RID: 7721
		public abstract ExplainedNumber CalculateDailyCohesionChange(Army army, bool includeDescriptions = false);

		// Token: 0x06001E2A RID: 7722
		public abstract int CalculateNewCohesion(Army army, PartyBase newParty, int calculatedCohesion, int sign);

		// Token: 0x06001E2B RID: 7723
		public abstract int GetCohesionBoostInfluenceCost(Army army, int percentageToBoost = 100);
	}
}
