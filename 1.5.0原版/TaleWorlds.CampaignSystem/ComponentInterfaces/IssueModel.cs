using System;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001F4 RID: 500
	public abstract class IssueModel : MBGameModel<IssueModel>
	{
		// Token: 0x06001FAC RID: 8108
		public abstract float GetIssueDifficultyMultiplier();

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001FAD RID: 8109
		public abstract int IssueOwnerCoolDownInDays { get; }

		// Token: 0x06001FAE RID: 8110
		public abstract void GetIssueEffectsOfSettlement(IssueEffect issueEffect, Settlement settlement, ref ExplainedNumber explainedNumber);

		// Token: 0x06001FAF RID: 8111
		public abstract void GetIssueEffectOfHero(IssueEffect issueEffect, Hero hero, ref ExplainedNumber explainedNumber);

		// Token: 0x06001FB0 RID: 8112
		public abstract void GetIssueEffectOfClan(IssueEffect issueEffect, Clan clan, ref ExplainedNumber explainedNumber);

		// Token: 0x06001FB1 RID: 8113
		public abstract ValueTuple<int, int> GetCausalityForHero(Hero alternativeSolutionHero, IssueBase issue);

		// Token: 0x06001FB2 RID: 8114
		public abstract float GetFailureRiskForHero(Hero alternativeSolutionHero, IssueBase issue);

		// Token: 0x06001FB3 RID: 8115
		public abstract CampaignTime GetDurationOfResolutionForHero(Hero alternativeSolutionHero, IssueBase issue);

		// Token: 0x06001FB4 RID: 8116
		public abstract int GetTroopsRequiredForHero(Hero alternativeSolutionHero, IssueBase issue);

		// Token: 0x06001FB5 RID: 8117
		public abstract bool CanTroopsReturnFromAlternativeSolution();

		// Token: 0x06001FB6 RID: 8118
		public abstract ValueTuple<SkillObject, int> GetIssueAlternativeSolutionSkill(Hero hero, IssueBase issue);
	}
}
