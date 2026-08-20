using System;
using System.Linq;
using Helpers;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000142 RID: 322
	public class NavalEncounterMenuModel : EncounterGameMenuModel
	{
		// Token: 0x060015BA RID: 5562 RVA: 0x00098724 File Offset: 0x00096924
		public override string GetEncounterMenu(PartyBase attackerParty, PartyBase defenderParty, out bool startBattle, out bool joinBattle)
		{
			PartyBase encounteredPartyBase = MapEventHelper.GetEncounteredPartyBase(attackerParty, defenderParty);
			if (NavalStorylineData.IsNavalStoryLineActive() && encounteredPartyBase.IsMobile && encounteredPartyBase.MobileParty.StringId == "free_the_sea_hounds_captives_initial_quest_party")
			{
				startBattle = false;
				joinBattle = false;
				return "act_3_quest_5_encounter_menu";
			}
			if (NavalStorylineData.IsNavalStoryLineActive() && defenderParty.IsSettlement && defenderParty.Settlement.IsTown && defenderParty.Settlement.HasPort)
			{
				startBattle = false;
				joinBattle = false;
				return "naval_storyline_virtualport";
			}
			if (NavalStorylineData.IsNavalStoryLineActive() && defenderParty.IsSettlement && defenderParty.Settlement.IsVillage && defenderParty.Settlement.HasPort)
			{
				startBattle = false;
				joinBattle = false;
				return "naval_storyline_encounter_blocking";
			}
			if (NavalStorylineData.IsNavalStoryLineActive() && Settlement.CurrentSettlement == null)
			{
				bool flag = attackerParty.IsMobile && attackerParty.MobileParty.IsBandit;
				bool flag2 = defenderParty.IsMobile && defenderParty.MobileParty.IsBandit;
				if (!flag && !flag2 && (!defenderParty.IsMobile || attackerParty != PartyBase.MainParty || !defenderParty.IsNavalStorylineQuestParty()) && (!attackerParty.IsMobile || defenderParty != PartyBase.MainParty || !attackerParty.IsNavalStorylineQuestParty()))
				{
					startBattle = false;
					joinBattle = false;
					return "naval_storyline_encounter_blocking";
				}
			}
			string encounterMenu = base.BaseModel.GetEncounterMenu(attackerParty, defenderParty, out startBattle, out joinBattle);
			PartyBase party = (attackerParty == PartyBase.MainParty) ? defenderParty : attackerParty;
			if (NavalStorylineData.IsNavalStoryLineActive() && party.IsNavalStorylineQuestParty())
			{
				if (encounterMenu == "encounter_meeting")
				{
					return "naval_storyline_encounter_meeting";
				}
				if (encounterMenu == "encounter")
				{
					return "naval_storyline_encounter";
				}
				if (encounterMenu == "join_encounter")
				{
					return "naval_storyline_join_encounter";
				}
			}
			return encounterMenu;
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x000988BC File Offset: 0x00096ABC
		public override string GetGenericStateMenu()
		{
			string genericStateMenu = base.BaseModel.GetGenericStateMenu();
			if (NavalStorylineData.IsNavalStoryLineActive() && genericStateMenu == "encounter")
			{
				MapEvent mapEvent = MobileParty.MainParty.MapEvent;
				if (mapEvent.PartiesOnSide(mapEvent.GetOtherSide(mapEvent.PlayerSide)).Any((MapEventParty x) => x.Party.IsNavalStorylineQuestParty()))
				{
					return "naval_storyline_encounter";
				}
			}
			return genericStateMenu;
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00098931 File Offset: 0x00096B31
		public override string GetNewPartyJoinMenu(MobileParty newParty)
		{
			return base.BaseModel.GetNewPartyJoinMenu(newParty);
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x0009893F File Offset: 0x00096B3F
		public override string GetRaidCompleteMenu()
		{
			return base.BaseModel.GetRaidCompleteMenu();
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x0009894C File Offset: 0x00096B4C
		public override bool IsPlunderMenu(string menuId)
		{
			return base.BaseModel.IsPlunderMenu(menuId);
		}
	}
}
