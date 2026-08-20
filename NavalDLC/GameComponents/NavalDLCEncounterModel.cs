using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011B RID: 283
	public class NavalDLCEncounterModel : EncounterModel
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0009229D File Offset: 0x0009049D
		public override float NeededMaximumLandDistanceForEncounteringMobileParty
		{
			get
			{
				return base.BaseModel.NeededMaximumLandDistanceForEncounteringMobileParty;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x000922AA File Offset: 0x000904AA
		public override float NeededMaximumNavalDistanceForEncounteringMobileParty
		{
			get
			{
				return 1.5f;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x000922B1 File Offset: 0x000904B1
		public override float MaximumAllowedLandDistanceForEncounteringMobilePartyInArmy
		{
			get
			{
				return base.BaseModel.MaximumAllowedLandDistanceForEncounteringMobilePartyInArmy;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x000922BE File Offset: 0x000904BE
		public override float MaximumAllowedNavalDistanceForEncounteringMobilePartyInArmy
		{
			get
			{
				return 2.5f;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x000922C5 File Offset: 0x000904C5
		public override float NeededMaximumDistanceForEncounteringTown
		{
			get
			{
				return base.BaseModel.NeededMaximumDistanceForEncounteringTown;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x000922D2 File Offset: 0x000904D2
		public override float NeededMaximumDistanceForEncounteringBlockade
		{
			get
			{
				return base.BaseModel.NeededMaximumDistanceForEncounteringBlockade;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x000922DF File Offset: 0x000904DF
		public override float NeededMaximumDistanceForEncounteringVillage
		{
			get
			{
				return base.BaseModel.NeededMaximumDistanceForEncounteringVillage;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x000922EC File Offset: 0x000904EC
		public override float GetEncounterJoiningRadius
		{
			get
			{
				return base.BaseModel.GetEncounterJoiningRadius;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x000922F9 File Offset: 0x000904F9
		public override float GetSettlementBeingNearFieldBattleRadius
		{
			get
			{
				return base.BaseModel.GetSettlementBeingNearFieldBattleRadius;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x00092306 File Offset: 0x00090506
		public override float PlayerParleyDistance
		{
			get
			{
				return base.BaseModel.PlayerParleyDistance;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x00092313 File Offset: 0x00090513
		public override int MinimumNumberOfMenForAttackingVillageViaScene
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x00092318 File Offset: 0x00090518
		public override bool CanMainHeroDoParleyWithParty(PartyBase partyBase, out TextObject explanation)
		{
			bool flag = base.BaseModel.CanMainHeroDoParleyWithParty(partyBase, out explanation);
			if (flag)
			{
				if (MobileParty.MainParty.IsCurrentlyAtSea)
				{
					explanation = new TextObject("{=eWxpOYAe}You can't start parley while at sea.", null);
					flag = false;
				}
				else if (MobileParty.MainParty.IsTransitionInProgress)
				{
					explanation = new TextObject("{=boWTBYUF}You can't start parley while embarking.", null);
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0009236F File Offset: 0x0009056F
		public override MapEventComponent CreateMapEventComponentForEncounter(PartyBase attackerParty, PartyBase defenderParty, MapEvent.BattleTypes battleType)
		{
			return base.BaseModel.CreateMapEventComponentForEncounter(attackerParty, defenderParty, battleType);
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x00092380 File Offset: 0x00090580
		public override void FindNonAttachedNpcPartiesWhoWillJoinPlayerEncounter(List<MobileParty> partiesToJoinPlayerSide, List<MobileParty> partiesToJoinEnemySide)
		{
			base.BaseModel.FindNonAttachedNpcPartiesWhoWillJoinPlayerEncounter(partiesToJoinPlayerSide, partiesToJoinEnemySide);
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				for (int i = partiesToJoinPlayerSide.Count - 1; i >= 0; i--)
				{
					if (!partiesToJoinPlayerSide[i].IsNavalStorylineQuestParty())
					{
						partiesToJoinPlayerSide.RemoveAt(i);
					}
				}
				for (int j = partiesToJoinEnemySide.Count - 1; j >= 0; j--)
				{
					if (!partiesToJoinEnemySide[j].IsNavalStorylineQuestParty())
					{
						partiesToJoinEnemySide.RemoveAt(j);
					}
				}
			}
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x000923F4 File Offset: 0x000905F4
		public override bool CanPlayerForceBanditsToJoin(out TextObject explanation)
		{
			if (MobileParty.MainParty.IsCurrentlyAtSea)
			{
				bool perkValue = Hero.MainHero.GetPerkValue(NavalPerks.Mariner.Arr);
				explanation = (perkValue ? null : new TextObject("{=MaetSSa1}You need '{PERK}' perk to make this party join you.", null).SetTextVariable("PERK", NavalPerks.Mariner.Arr.Name));
				return perkValue;
			}
			return base.BaseModel.CanPlayerForceBanditsToJoin(out explanation);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00092452 File Offset: 0x00090652
		public override float GetMapEventSideRunAwayChance(MapEventSide mapEventSide)
		{
			return base.BaseModel.GetMapEventSideRunAwayChance(mapEventSide);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00092460 File Offset: 0x00090660
		public override ExplainedNumber GetBribeChance(MobileParty defenderParty, MobileParty attackerParty)
		{
			ExplainedNumber bribeChance = base.BaseModel.GetBribeChance(defenderParty, attackerParty);
			if (defenderParty.IsBandit && defenderParty.HasNavalNavigationCapability)
			{
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.Arr, attackerParty.CurrentBattleEnvironment, attackerParty.LeaderHero.CharacterObject, true, ref bribeChance);
			}
			return bribeChance;
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000924AB File Offset: 0x000906AB
		public override int GetCharacterSergeantScore(Hero hero)
		{
			return base.BaseModel.GetCharacterSergeantScore(hero);
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000924B9 File Offset: 0x000906B9
		public override IEnumerable<PartyBase> GetDefenderPartiesOfSettlement(Settlement settlement, MapEvent.BattleTypes mapEventType)
		{
			return base.BaseModel.GetDefenderPartiesOfSettlement(settlement, mapEventType);
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000924C8 File Offset: 0x000906C8
		public override Hero GetLeaderOfMapEvent(MapEvent mapEvent, BattleSideEnum side)
		{
			return base.BaseModel.GetLeaderOfMapEvent(mapEvent, side);
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000924D7 File Offset: 0x000906D7
		public override Hero GetLeaderOfSiegeEvent(SiegeEvent siegeEvent, BattleSideEnum side)
		{
			return base.BaseModel.GetLeaderOfSiegeEvent(siegeEvent, side);
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x000924E6 File Offset: 0x000906E6
		public override PartyBase GetNextDefenderPartyOfSettlement(Settlement settlement, ref int partyIndex, MapEvent.BattleTypes mapEventType)
		{
			return base.BaseModel.GetNextDefenderPartyOfSettlement(settlement, ref partyIndex, mapEventType);
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x000924F6 File Offset: 0x000906F6
		public override float GetSurrenderChance(MobileParty defenderParty, MobileParty attackerParty)
		{
			return base.BaseModel.GetSurrenderChance(defenderParty, attackerParty);
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00092505 File Offset: 0x00090705
		public override bool IsEncounterExemptFromHostileActions(PartyBase side1, PartyBase side2)
		{
			return base.BaseModel.IsEncounterExemptFromHostileActions(side1, side2);
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00092514 File Offset: 0x00090714
		public override bool IsPartyUnderPlayerCommand(PartyBase party)
		{
			return (!party.IsMobile || party.MobileParty.IsMainParty || !party.MobileParty.IsCurrentlyUsedByAQuest || !NavalStorylineData.IsNavalStoryLineActive() || NavalStorylineData.GetStorylineStage() != NavalStorylineData.NavalStorylineStage.Act2) && base.BaseModel.IsPartyUnderPlayerCommand(party);
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x00092560 File Offset: 0x00090760
		public override MBReadOnlyList<MobileParty> GetPartiesToTeleportOnMapEventFinalize(MapEvent mapEvent)
		{
			List<MobileParty> partiesToTeleportOnMapEventFinalize = base.BaseModel.GetPartiesToTeleportOnMapEventFinalize(mapEvent);
			MBList<MobileParty> mblist = new MBList<MobileParty>();
			foreach (MobileParty mobileParty in partiesToTeleportOnMapEventFinalize)
			{
				if (!mobileParty.IsCurrentlyAtSea || mobileParty.HasNavalNavigationCapability)
				{
					mblist.Add(mobileParty);
				}
			}
			return mblist;
		}
	}
}
