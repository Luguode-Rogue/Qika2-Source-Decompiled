using System;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CharacterDevelopment
{
	// Token: 0x020003C5 RID: 965
	public static class SkillLevelingManager
	{
		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x060038A8 RID: 14504 RVA: 0x000EA591 File Offset: 0x000E8791
		private static ISkillLevelingManager Instance
		{
			get
			{
				return Campaign.Current.SkillLevelingManager;
			}
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000EA5A0 File Offset: 0x000E87A0
		public static void OnCombatHit(CharacterObject affectorCharacter, CharacterObject affectedCharacter, CharacterObject captain, Hero commander, float speedBonusFromMovement, float shotDifficulty, WeaponComponentData affectorWeapon, float hitPointRatio, CombatXpModel.MissionTypeEnum missionType, bool isAffectorMounted, bool isTeamKill, bool isAffectorUnderCommand, float damageAmount, bool isFatal, bool isSiegeEngineHit, bool isHorseCharge, bool isSneakAttack)
		{
			SkillLevelingManager.Instance.OnCombatHit(affectorCharacter, affectedCharacter, captain, commander, speedBonusFromMovement, shotDifficulty, affectorWeapon, hitPointRatio, missionType, isAffectorMounted, isTeamKill, isAffectorUnderCommand, damageAmount, isFatal, isSiegeEngineHit, isHorseCharge, isSneakAttack);
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000EA5D5 File Offset: 0x000E87D5
		public static void OnSiegeEngineDestroyed(MobileParty party, SiegeEngineType destroyedSiegeEngine)
		{
			SkillLevelingManager.Instance.OnSiegeEngineDestroyed(party, destroyedSiegeEngine);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x000EA5E3 File Offset: 0x000E87E3
		public static void OnWallBreached(MobileParty party)
		{
			SkillLevelingManager.Instance.OnWallBreached(party);
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x000EA5F0 File Offset: 0x000E87F0
		public static void OnSimulationCombatKill(CharacterObject affectorCharacter, CharacterObject affectedCharacter, PartyBase affectorParty, PartyBase commanderParty)
		{
			SkillLevelingManager.Instance.OnSimulationCombatKill(affectorCharacter, affectedCharacter, affectorParty, commanderParty);
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x000EA600 File Offset: 0x000E8800
		public static void OnTradeProfitMade(PartyBase party, int tradeProfit)
		{
			SkillLevelingManager.Instance.OnTradeProfitMade(party, tradeProfit);
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x000EA60E File Offset: 0x000E880E
		public static void OnTradeProfitMade(Hero hero, int tradeProfit)
		{
			SkillLevelingManager.Instance.OnTradeProfitMade(hero, tradeProfit);
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x000EA61C File Offset: 0x000E881C
		public static void OnSettlementProjectFinished(Settlement settlement)
		{
			SkillLevelingManager.Instance.OnSettlementProjectFinished(settlement);
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x000EA629 File Offset: 0x000E8829
		public static void OnSettlementGoverned(Hero governor, Settlement settlement)
		{
			SkillLevelingManager.Instance.OnSettlementGoverned(governor, settlement);
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x000EA637 File Offset: 0x000E8837
		public static void OnInfluenceSpent(Hero hero, float amountSpent)
		{
			SkillLevelingManager.Instance.OnInfluenceSpent(hero, amountSpent);
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x000EA645 File Offset: 0x000E8845
		public static void OnGainRelation(Hero hero, Hero gainedRelationWith, float relationChange, ChangeRelationAction.ChangeRelationDetail detail = ChangeRelationAction.ChangeRelationDetail.Default)
		{
			SkillLevelingManager.Instance.OnGainRelation(hero, gainedRelationWith, relationChange, detail);
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x000EA655 File Offset: 0x000E8855
		public static void OnTroopRecruited(Hero hero, int amount, int tier)
		{
			SkillLevelingManager.Instance.OnTroopRecruited(hero, amount, tier);
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x000EA664 File Offset: 0x000E8864
		public static void OnBribeGiven(int amount)
		{
			SkillLevelingManager.Instance.OnBribeGiven(amount);
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x000EA671 File Offset: 0x000E8871
		public static void OnBanditsRecruited(MobileParty mobileParty, CharacterObject bandit, int count)
		{
			SkillLevelingManager.Instance.OnBanditsRecruited(mobileParty, bandit, count);
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x000EA680 File Offset: 0x000E8880
		public static void OnMainHeroReleasedFromCaptivity(float captivityTime)
		{
			SkillLevelingManager.Instance.OnMainHeroReleasedFromCaptivity(captivityTime);
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x000EA68D File Offset: 0x000E888D
		public static void OnMainHeroTortured()
		{
			SkillLevelingManager.Instance.OnMainHeroTortured();
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x000EA699 File Offset: 0x000E8899
		public static void OnMainHeroDisguised(bool isNotCaught)
		{
			SkillLevelingManager.Instance.OnMainHeroDisguised(isNotCaught);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x000EA6A6 File Offset: 0x000E88A6
		public static void OnRaid(MobileParty attackerParty, ItemRoster lootedItems)
		{
			SkillLevelingManager.Instance.OnRaid(attackerParty, lootedItems);
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x000EA6B4 File Offset: 0x000E88B4
		public static void OnLoot(MobileParty attackerParty, MobileParty forcedParty, ItemRoster lootedItems, bool attacked)
		{
			SkillLevelingManager.Instance.OnLoot(attackerParty, forcedParty, lootedItems, attacked);
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x000EA6C4 File Offset: 0x000E88C4
		public static void OnForceVolunteers(MobileParty attackerParty, PartyBase forcedParty)
		{
			SkillLevelingManager.Instance.OnForceVolunteers(attackerParty, forcedParty);
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x000EA6D2 File Offset: 0x000E88D2
		public static void OnForceSupplies(MobileParty attackerParty, ItemRoster lootedItems, bool attacked)
		{
			SkillLevelingManager.Instance.OnForceSupplies(attackerParty, lootedItems, attacked);
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x000EA6E1 File Offset: 0x000E88E1
		public static void OnPrisonerSell(MobileParty mobileParty, in TroopRoster prisonerRoster)
		{
			SkillLevelingManager.Instance.OnPrisonerSell(mobileParty, prisonerRoster);
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x000EA6EF File Offset: 0x000E88EF
		public static void OnSurgeryApplied(MobileParty party, bool surgerySuccess, int troopTier)
		{
			SkillLevelingManager.Instance.OnSurgeryApplied(party, surgerySuccess, troopTier);
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000EA6FE File Offset: 0x000E88FE
		public static void OnTacticsUsed(MobileParty party, float xp)
		{
			SkillLevelingManager.Instance.OnTacticsUsed(party, xp);
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x000EA70C File Offset: 0x000E890C
		public static void OnHideoutSpotted(MobileParty party, PartyBase spottedParty)
		{
			SkillLevelingManager.Instance.OnHideoutSpotted(party, spottedParty);
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x000EA71A File Offset: 0x000E891A
		public static void OnTrackDetected(Track track)
		{
			SkillLevelingManager.Instance.OnTrackDetected(track);
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x000EA727 File Offset: 0x000E8927
		public static void OnTravelOnFoot(Hero hero, float speed)
		{
			SkillLevelingManager.Instance.OnTravelOnFoot(hero, speed);
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x000EA735 File Offset: 0x000E8935
		public static void OnTravelOnHorse(Hero hero, float speed)
		{
			SkillLevelingManager.Instance.OnTravelOnHorse(hero, speed);
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x000EA743 File Offset: 0x000E8943
		public static void OnTravelOnWater(MobileParty party, float speed)
		{
			SkillLevelingManager.Instance.OnTravelOnWater(party, speed);
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x000EA751 File Offset: 0x000E8951
		public static void OnAIPartiesTravel(Hero hero, bool isCaravanParty, TerrainType currentTerrainType)
		{
			SkillLevelingManager.Instance.OnAIPartiesTravel(hero, isCaravanParty, currentTerrainType);
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000EA760 File Offset: 0x000E8960
		public static void OnTraverseTerrain(MobileParty mobileParty, TerrainType currentTerrainType)
		{
			SkillLevelingManager.Instance.OnTraverseTerrain(mobileParty, currentTerrainType);
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x000EA76E File Offset: 0x000E896E
		public static void OnBattleEnded(PartyBase party, CharacterObject troop, int excessXp)
		{
			SkillLevelingManager.Instance.OnBattleEnded(party, troop, excessXp);
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x000EA77D File Offset: 0x000E897D
		public static void OnHeroHealedWhileWaiting(Hero hero, int healingAmount)
		{
			SkillLevelingManager.Instance.OnHeroHealedWhileWaiting(hero, healingAmount);
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x000EA78B File Offset: 0x000E898B
		public static void OnRegularTroopHealedWhileWaiting(MobileParty mobileParty, int healedTroopCount, float averageTier)
		{
			SkillLevelingManager.Instance.OnRegularTroopHealedWhileWaiting(mobileParty, healedTroopCount, averageTier);
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x000EA79A File Offset: 0x000E899A
		public static void OnLeadingArmy(MobileParty mobileParty)
		{
			SkillLevelingManager.Instance.OnLeadingArmy(mobileParty);
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x000EA7A7 File Offset: 0x000E89A7
		public static void OnSieging(MobileParty mobileParty)
		{
			SkillLevelingManager.Instance.OnSieging(mobileParty);
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x000EA7B4 File Offset: 0x000E89B4
		public static void OnSiegeEngineBuilt(MobileParty mobileParty, SiegeEngineType siegeEngine)
		{
			SkillLevelingManager.Instance.OnSiegeEngineBuilt(mobileParty, siegeEngine);
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x000EA7C2 File Offset: 0x000E89C2
		public static void OnUpgradeTroops(PartyBase party, CharacterObject troop, CharacterObject upgrade, int numberOfTroops)
		{
			SkillLevelingManager.Instance.OnUpgradeTroops(party, troop, upgrade, numberOfTroops);
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x000EA7D2 File Offset: 0x000E89D2
		public static void OnPersuasionSucceeded(Hero targetHero, SkillObject skill, PersuasionDifficulty difficulty, int argumentDifficultyBonusCoefficient)
		{
			SkillLevelingManager.Instance.OnPersuasionSucceeded(targetHero, skill, difficulty, argumentDifficultyBonusCoefficient);
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x000EA7E2 File Offset: 0x000E89E2
		public static void OnPrisonBreakEnd(Hero prisonerHero, bool isSucceeded)
		{
			SkillLevelingManager.Instance.OnPrisonBreakEnd(prisonerHero, isSucceeded);
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x000EA7F0 File Offset: 0x000E89F0
		public static void OnFoodConsumed(MobileParty mobileParty, bool wasStarving)
		{
			SkillLevelingManager.Instance.OnFoodConsumed(mobileParty, wasStarving);
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x000EA7FE File Offset: 0x000E89FE
		public static void OnAlleyCleared(Alley alley)
		{
			SkillLevelingManager.Instance.OnAlleyCleared(alley);
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x000EA80B File Offset: 0x000E8A0B
		public static void OnDailyAlleyTick(Alley alley, Hero alleyLeader)
		{
			SkillLevelingManager.Instance.OnDailyAlleyTick(alley, alleyLeader);
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x000EA819 File Offset: 0x000E8A19
		public static void OnBoardGameWonAgainstLord(Hero lord, BoardGameHelper.AIDifficulty difficulty, bool extraXpGain)
		{
			SkillLevelingManager.Instance.OnBoardGameWonAgainstLord(lord, difficulty, extraXpGain);
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000EA828 File Offset: 0x000E8A28
		public static void OnProductionProducedToWarehouse(EquipmentElement production)
		{
			SkillLevelingManager.Instance.OnWarehouseProduction(production);
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x000EA835 File Offset: 0x000E8A35
		public static void OnAIPartyLootCasualties(int goldAmount, Hero winnerPartyLeader, PartyBase defeatedParty)
		{
			SkillLevelingManager.Instance.OnAIPartyLootCasualties(goldAmount, winnerPartyLeader, defeatedParty);
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x000EA844 File Offset: 0x000E8A44
		public static void OnShipDamaged(Ship ship, float rawDamage, float finalDamage)
		{
			SkillLevelingManager.Instance.OnShipDamaged(ship, rawDamage, finalDamage);
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x000EA853 File Offset: 0x000E8A53
		public static void OnShipRepaired(Ship ship, float repairedHitPoints)
		{
			SkillLevelingManager.Instance.OnShipRepaired(ship, repairedHitPoints);
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x000EA861 File Offset: 0x000E8A61
		public static void OnHighMorale(MobileParty mobileParty)
		{
			SkillLevelingManager.Instance.OnHighMorale(mobileParty);
		}
	}
}
