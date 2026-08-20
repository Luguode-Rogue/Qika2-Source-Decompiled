using System;
using System.Collections.Generic;
using StoryMode.StoryModePhases;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace StoryMode.GameComponents
{
	// Token: 0x0200003E RID: 62
	public class StoryModeBattleRewardModel : BattleRewardModel
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x00018FFE File Offset: 0x000171FE
		public override int CalculateGoldLossAfterDefeat(Hero partyLeaderHero)
		{
			return base.BaseModel.CalculateGoldLossAfterDefeat(partyLeaderHero);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001900C File Offset: 0x0001720C
		public override ExplainedNumber CalculateInfluenceGain(PartyBase winnerParty, float influenceValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, float influenceMultiplierForWinnerSide, bool includeDescriptions)
		{
			return base.BaseModel.CalculateInfluenceGain(winnerParty, influenceValueOfBattleForWinnerSide, contributionShareOfWinnerParty, influenceMultiplierForWinnerSide, includeDescriptions);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00019020 File Offset: 0x00017220
		public override float CalculateMoraleChangeOnRoundVictory(PartyBase party, MapEventSide partySide, BattleSideEnum roundWinner)
		{
			return base.BaseModel.CalculateMoraleChangeOnRoundVictory(party, partySide, roundWinner);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00019030 File Offset: 0x00017230
		public override ExplainedNumber CalculateMoraleGainVictory(PartyBase winnerParty, float renownValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, bool includeDescriptions)
		{
			return base.BaseModel.CalculateMoraleGainVictory(winnerParty, renownValueOfBattleForWinnerSide, contributionShareOfWinnerParty, includeDescriptions);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00019042 File Offset: 0x00017242
		public override int CalculatePlunderedGoldAmountFromDefeatedParty(PartyBase defeatedParty)
		{
			return base.BaseModel.CalculatePlunderedGoldAmountFromDefeatedParty(defeatedParty);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00019050 File Offset: 0x00017250
		public override ExplainedNumber CalculateRenownGain(PartyBase winnerParty, float renownValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, float renownMultiplierForWinnerSide, bool includeDescriptions)
		{
			if (TutorialPhase.Instance != null && !TutorialPhase.Instance.IsCompleted && winnerParty == PartyBase.MainParty)
			{
				return default(ExplainedNumber);
			}
			return base.BaseModel.CalculateRenownGain(winnerParty, renownValueOfBattleForWinnerSide, contributionShareOfWinnerParty, renownMultiplierForWinnerSide, includeDescriptions);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00019094 File Offset: 0x00017294
		public override float CalculateShipDamageAfterDefeat(Ship ship)
		{
			return 0f;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001909B File Offset: 0x0001729B
		public override MBReadOnlyList<KeyValuePair<Ship, MapEventParty>> DistributeDefeatedPartyShipsAmongWinners(MapEvent mapEvent, MBReadOnlyList<Ship> shipsToLoot, MBReadOnlyList<MapEventParty> winnerParties)
		{
			return new MBReadOnlyList<KeyValuePair<Ship, MapEventParty>>();
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000190A2 File Offset: 0x000172A2
		public override float GetAITradePenalty()
		{
			return base.BaseModel.GetAITradePenalty();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000190AF File Offset: 0x000172AF
		public override float GetBannerLootChanceFromDefeatedHero(Hero defeatedHero)
		{
			return base.BaseModel.GetBannerLootChanceFromDefeatedHero(defeatedHero);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000190BD File Offset: 0x000172BD
		public override ItemObject GetBannerRewardForWinningMapEvent(MapEvent mapEvent)
		{
			return base.BaseModel.GetBannerRewardForWinningMapEvent(mapEvent);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000190CB File Offset: 0x000172CB
		public override float GetExpectedLootedItemValueFromCasualty(Hero winnerPartyLeaderHero, CharacterObject casualtyCharacter)
		{
			return base.BaseModel.GetExpectedLootedItemValueFromCasualty(winnerPartyLeaderHero, casualtyCharacter);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000190DA File Offset: 0x000172DA
		public override Figurehead GetFigureheadLoot(MBReadOnlyList<MapEventParty> defeatedParties, PartyBase defeatedSideLeaderParty)
		{
			return base.BaseModel.GetFigureheadLoot(defeatedParties, defeatedSideLeaderParty);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000190E9 File Offset: 0x000172E9
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootCasualtyChances(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty)
		{
			return base.BaseModel.GetLootCasualtyChances(winnerParties, defeatedParty);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000190F8 File Offset: 0x000172F8
		public override EquipmentElement GetLootedItemFromTroop(CharacterObject character, float targetValue)
		{
			return base.BaseModel.GetLootedItemFromTroop(character, targetValue);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00019107 File Offset: 0x00017307
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootGoldChances(MBReadOnlyList<MapEventParty> winnerParties)
		{
			return base.BaseModel.GetLootGoldChances(winnerParties);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00019115 File Offset: 0x00017315
		public override MBList<KeyValuePair<MapEventParty, float>> GetLootItemChancesForWinnerParties(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty)
		{
			return base.BaseModel.GetLootItemChancesForWinnerParties(winnerParties, defeatedParty);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00019124 File Offset: 0x00017324
		public override void GetCaptureMemberChancesForWinnerParties(MapEvent endedMapEvent, MBReadOnlyList<MapEventParty> winnerParties, out MBList<KeyValuePair<MapEventParty, float>> woundedMemberChances, out MBList<KeyValuePair<MapEventParty, float>> healthyMemberChances)
		{
			base.BaseModel.GetCaptureMemberChancesForWinnerParties(endedMapEvent, winnerParties, out woundedMemberChances, out healthyMemberChances);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00019138 File Offset: 0x00017338
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootPrisonerChances(MBReadOnlyList<MapEventParty> winnerParties, TroopRosterElement prisonerElement)
		{
			if (StoryModeData.IsConspiracyTroop(prisonerElement.Character))
			{
				MBList<KeyValuePair<MapEventParty, float>> mblist = new MBList<KeyValuePair<MapEventParty, float>>();
				foreach (MapEventParty key in winnerParties)
				{
					mblist.Add(new KeyValuePair<MapEventParty, float>(key, 0f));
				}
				return mblist;
			}
			return base.BaseModel.GetLootPrisonerChances(winnerParties, prisonerElement);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x000191B4 File Offset: 0x000173B4
		public override float GetMainPartyMemberScatterChance()
		{
			return base.BaseModel.GetMainPartyMemberScatterChance();
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000191C1 File Offset: 0x000173C1
		public override int GetPlayerGainedRelationAmount(MapEvent mapEvent, Hero hero)
		{
			return base.BaseModel.GetPlayerGainedRelationAmount(mapEvent, hero);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000191D0 File Offset: 0x000173D0
		public override float GetShipSiegeEngineHitMoraleEffect(Ship ship, SiegeEngineType siegeEngineType)
		{
			return base.BaseModel.GetShipSiegeEngineHitMoraleEffect(ship, siegeEngineType);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x000191DF File Offset: 0x000173DF
		public override float GetSunkenShipMoraleEffect(PartyBase shipOwner, Ship ship)
		{
			return base.BaseModel.GetSunkenShipMoraleEffect(shipOwner, ship);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000191EE File Offset: 0x000173EE
		public override MBReadOnlyList<MapEventParty> GetWinnerPartiesThatCanPlunderGoldFromShips(MBReadOnlyList<MapEventParty> winnerParties)
		{
			return base.BaseModel.GetWinnerPartiesThatCanPlunderGoldFromShips(winnerParties);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000191FC File Offset: 0x000173FC
		public override bool CanTroopBeTakenPrisoner(CharacterObject troop)
		{
			return !StoryModeData.IsConspiracyTroop(troop) && base.BaseModel.CanTroopBeTakenPrisoner(troop);
		}
	}
}
