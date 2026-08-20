using System;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001DD RID: 477
	public abstract class ClanPoliticsModel : MBGameModel<ClanPoliticsModel>
	{
		// Token: 0x06001F16 RID: 7958
		public abstract ExplainedNumber CalculateInfluenceChange(Clan clan, bool includeDescriptions = false);

		// Token: 0x06001F17 RID: 7959
		public abstract float CalculateSupportForPolicyInClan(Clan clan, PolicyObject policy);

		// Token: 0x06001F18 RID: 7960
		public abstract float CalculateRelationshipChangeWithSponsor(Clan clan, Clan sponsorClan);

		// Token: 0x06001F19 RID: 7961
		public abstract int GetInfluenceRequiredToOverrideKingdomDecision(DecisionOutcome popularOption, DecisionOutcome overridingOption, KingdomDecision decision);

		// Token: 0x06001F1A RID: 7962
		public abstract bool CanHeroBeGovernor(Hero hero);
	}
}
