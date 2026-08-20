using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001F5 RID: 501
	public abstract class PrisonerRecruitmentCalculationModel : MBGameModel<PrisonerRecruitmentCalculationModel>
	{
		// Token: 0x06001FB8 RID: 8120
		public abstract int GetConformityNeededToRecruitPrisoner(CharacterObject character);

		// Token: 0x06001FB9 RID: 8121
		public abstract ExplainedNumber GetConformityChangePerHour(PartyBase party, CharacterObject character);

		// Token: 0x06001FBA RID: 8122
		public abstract float GetPrisonerRecruitmentMoraleEffect(PartyBase party, CharacterObject character, int num);

		// Token: 0x06001FBB RID: 8123
		public abstract bool IsPrisonerRecruitable(PartyBase party, CharacterObject character, out int conformityNeeded);

		// Token: 0x06001FBC RID: 8124
		public abstract bool ShouldPartyRecruitPrisoners(PartyBase party);

		// Token: 0x06001FBD RID: 8125
		public abstract int CalculateRecruitableNumber(PartyBase party, CharacterObject character);
	}
}
