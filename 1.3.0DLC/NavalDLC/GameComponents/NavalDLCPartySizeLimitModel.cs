using System;
using System.Collections.Generic;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000129 RID: 297
	public class NavalDLCPartySizeLimitModel : PartySizeLimitModel
	{
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00094893 File Offset: 0x00092A93
		public override int MinimumNumberOfVillagersAtVillagerParty
		{
			get
			{
				return base.BaseModel.MinimumNumberOfVillagersAtVillagerParty;
			}
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x000948A0 File Offset: 0x00092AA0
		public override ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateGarrisonPartySizeLimit(settlement, includeDescriptions);
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x000948AF File Offset: 0x00092AAF
		public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			return base.BaseModel.FindAppropriateInitialRosterForMobileParty(party, partyTemplate);
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x000948BE File Offset: 0x00092ABE
		public override List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			return base.BaseModel.FindAppropriateInitialShipsForMobileParty(party, partyTemplate);
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x000948CD File Offset: 0x00092ACD
		public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan)
		{
			return base.BaseModel.GetAssumedPartySizeForLordParty(leaderHero, partyMapFaction, actualClan);
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x000948DD File Offset: 0x00092ADD
		public override int GetClanTierPartySizeEffectForHero(Hero hero)
		{
			return base.BaseModel.GetClanTierPartySizeEffectForHero(hero);
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x000948EB File Offset: 0x00092AEB
		public override int GetIdealVillagerPartySize(Village village)
		{
			return base.BaseModel.GetIdealVillagerPartySize(village);
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x000948F9 File Offset: 0x00092AF9
		public override int GetNextClanTierPartySizeEffectChangeForHero(Hero hero)
		{
			return base.BaseModel.GetNextClanTierPartySizeEffectChangeForHero(hero);
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x00094908 File Offset: 0x00092B08
		public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			if (party.IsNavalStorylineQuestParty(out navalStorylinePartyData) && navalStorylinePartyData.IsQuestParty)
			{
				return new ExplainedNumber((float)navalStorylinePartyData.PartySize, false, null);
			}
			if (party.IsMobile && party.MobileParty.ActualClan != null && party.MobileParty.ActualClan.IsBanditFaction && !party.MobileParty.IsCurrentlyUsedByAQuest && party.MobileParty.HasNavalNavigationCapability)
			{
				return new ExplainedNumber((float)party.MobileParty.ActualClan.DefaultPartyTemplate.GetUpperTroopLimit(), false, null);
			}
			if (party.IsMobile && party.MobileParty.IsPatrolParty && party.MobileParty.PatrolPartyComponent.IsNaval)
			{
				return this.CalculatePatrolPartySizeLimit(party.MobileParty, includeDescriptions);
			}
			return base.BaseModel.GetPartyMemberSizeLimit(party, includeDescriptions);
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x000949D7 File Offset: 0x00092BD7
		private ExplainedNumber CalculatePatrolPartySizeLimit(MobileParty mobileParty, bool includeDescriptions)
		{
			return new ExplainedNumber((float)mobileParty.HomeSettlement.Culture.SettlementPatrolPartyTemplateNaval.GetUpperTroopLimit(), includeDescriptions, null);
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x000949F6 File Offset: 0x00092BF6
		public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			return base.BaseModel.GetPartyPrisonerSizeLimit(party, includeDescriptions);
		}
	}
}
