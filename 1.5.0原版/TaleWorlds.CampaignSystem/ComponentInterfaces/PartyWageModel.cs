using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001CA RID: 458
	public abstract class PartyWageModel : MBGameModel<PartyWageModel>
	{
		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001E83 RID: 7811
		public abstract int MaxWagePaymentLimit { get; }

		// Token: 0x06001E84 RID: 7812
		public abstract int GetCharacterWage(CharacterObject character);

		// Token: 0x06001E85 RID: 7813
		public abstract ExplainedNumber GetTotalWage(MobileParty mobileParty, TroopRoster troopRoster, bool includeDescriptions = false);

		// Token: 0x06001E86 RID: 7814
		public abstract ExplainedNumber GetTroopRecruitmentCost(CharacterObject troop, Hero buyerHero, bool withoutItemCost = false);
	}
}
