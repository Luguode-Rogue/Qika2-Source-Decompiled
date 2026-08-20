using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C7 RID: 455
	public abstract class PartySizeLimitModel : MBGameModel<PartySizeLimitModel>
	{
		// Token: 0x06001E6F RID: 7791
		public abstract ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false);

		// Token: 0x06001E70 RID: 7792
		public abstract ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false);

		// Token: 0x06001E71 RID: 7793
		public abstract ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false);

		// Token: 0x06001E72 RID: 7794
		public abstract int GetClanTierPartySizeEffectForHero(Hero hero);

		// Token: 0x06001E73 RID: 7795
		public abstract int GetNextClanTierPartySizeEffectChangeForHero(Hero hero);

		// Token: 0x06001E74 RID: 7796
		public abstract int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan);

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001E75 RID: 7797
		public abstract int MinimumNumberOfVillagersAtVillagerParty { get; }

		// Token: 0x06001E76 RID: 7798
		public abstract int GetIdealVillagerPartySize(Village village);

		// Token: 0x06001E77 RID: 7799
		public abstract TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate);

		// Token: 0x06001E78 RID: 7800
		public abstract List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate);
	}
}
