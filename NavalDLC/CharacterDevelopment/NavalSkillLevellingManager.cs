using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000161 RID: 353
	public class NavalSkillLevellingManager : ISkillLevelingManager
	{
		// Token: 0x06001705 RID: 5893 RVA: 0x0009E2B0 File Offset: 0x0009C4B0
		public void OnCombatHit(CharacterObject affectorCharacter, CharacterObject affectedCharacter, CharacterObject captain, Hero commander, float speedBonusFromMovement, float shotDifficulty, WeaponComponentData affectorWeapon, float hitPointRatio, CombatXpModel.MissionTypeEnum missionType, bool isAffectorMounted, bool isTeamKill, bool isAffectorUnderCommand, float damageAmount, bool isFatal, bool isSiegeEngineHit, bool isHorseCharge, bool isSneakAttack)
		{
			if (Mission.Current.IsNavalBattle && affectorCharacter.IsHero && !isTeamKill)
			{
				Hero heroObject = affectorCharacter.HeroObject;
				CombatXpModel combatXpModel = Campaign.Current.Models.CombatXpModel;
				CharacterObject characterObject = heroObject.CharacterObject;
				MobileParty partyBelongedTo = heroObject.PartyBelongedTo;
				float f = (float)combatXpModel.GetXpFromHit(characterObject, captain, affectedCharacter, (partyBelongedTo != null) ? partyBelongedTo.Party : null, (int)damageAmount, isFatal, missionType).RoundedResultNumber;
				heroObject.AddSkillXp(NavalSkills.Mariner, (float)MBRandom.RoundRandomized(f));
			}
			this._defaultSkillLevelingManager.OnCombatHit(affectorCharacter, affectedCharacter, captain, commander, speedBonusFromMovement, shotDifficulty, affectorWeapon, hitPointRatio, missionType, isAffectorMounted, isTeamKill, isAffectorUnderCommand, damageAmount, isFatal, isSiegeEngineHit, isHorseCharge, isSneakAttack);
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x0009E357 File Offset: 0x0009C557
		public void OnSiegeEngineDestroyed(MobileParty party, SiegeEngineType destroyedSiegeEngine)
		{
			this._defaultSkillLevelingManager.OnSiegeEngineDestroyed(party, destroyedSiegeEngine);
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x0009E368 File Offset: 0x0009C568
		public void OnSimulationCombatKill(CharacterObject affectorCharacter, CharacterObject affectedCharacter, PartyBase affectorParty, PartyBase commanderParty)
		{
			this._defaultSkillLevelingManager.OnSimulationCombatKill(affectorCharacter, affectedCharacter, affectorParty, commanderParty);
			int xpReward = Campaign.Current.Models.PartyTrainingModel.GetXpReward(affectedCharacter);
			if (commanderParty != null && commanderParty.IsMobile && commanderParty.MapEvent.IsNavalMapEvent && commanderParty.LeaderHero != null && commanderParty.LeaderHero != affectedCharacter.HeroObject)
			{
				NavalSkillLevellingManager.OnPartySkillExercised(commanderParty.MobileParty, NavalSkills.Mariner, (float)xpReward * 0.02f, PartyRole.PartyLeader);
			}
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x0009E3E8 File Offset: 0x0009C5E8
		public void OnTradeProfitMade(PartyBase party, int tradeProfit)
		{
			this._defaultSkillLevelingManager.OnTradeProfitMade(party, tradeProfit);
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x0009E3F7 File Offset: 0x0009C5F7
		public void OnTradeProfitMade(Hero hero, int tradeProfit)
		{
			this._defaultSkillLevelingManager.OnTradeProfitMade(hero, tradeProfit);
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0009E406 File Offset: 0x0009C606
		public void OnSettlementProjectFinished(Settlement settlement)
		{
			this._defaultSkillLevelingManager.OnSettlementProjectFinished(settlement);
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x0009E414 File Offset: 0x0009C614
		public void OnSettlementGoverned(Hero governor, Settlement settlement)
		{
			this._defaultSkillLevelingManager.OnSettlementGoverned(governor, settlement);
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0009E423 File Offset: 0x0009C623
		public void OnInfluenceSpent(Hero hero, float amountSpent)
		{
			this._defaultSkillLevelingManager.OnInfluenceSpent(hero, amountSpent);
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0009E432 File Offset: 0x0009C632
		public void OnGainRelation(Hero hero, Hero gainedRelationWith, float relationChange, ChangeRelationAction.ChangeRelationDetail detail = ChangeRelationAction.ChangeRelationDetail.Default)
		{
			this._defaultSkillLevelingManager.OnGainRelation(hero, gainedRelationWith, relationChange, detail);
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x0009E444 File Offset: 0x0009C644
		public void OnTroopRecruited(Hero hero, int amount, int tier)
		{
			this._defaultSkillLevelingManager.OnTroopRecruited(hero, amount, tier);
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0009E454 File Offset: 0x0009C654
		public void OnBribeGiven(int amount)
		{
			this._defaultSkillLevelingManager.OnBribeGiven(amount);
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0009E462 File Offset: 0x0009C662
		public void OnWarehouseProduction(EquipmentElement production)
		{
			this._defaultSkillLevelingManager.OnWarehouseProduction(production);
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x0009E470 File Offset: 0x0009C670
		public void OnAIPartyLootCasualties(int goldAmount, Hero winnerPartyLeader, PartyBase defeatedParty)
		{
			this._defaultSkillLevelingManager.OnAIPartyLootCasualties(goldAmount, winnerPartyLeader, defeatedParty);
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x0009E480 File Offset: 0x0009C680
		public void OnBanditsRecruited(MobileParty mobileParty, CharacterObject bandit, int count)
		{
			this._defaultSkillLevelingManager.OnBanditsRecruited(mobileParty, bandit, count);
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x0009E490 File Offset: 0x0009C690
		public void OnMainHeroReleasedFromCaptivity(float captivityTime)
		{
			this._defaultSkillLevelingManager.OnMainHeroReleasedFromCaptivity(captivityTime);
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x0009E49E File Offset: 0x0009C69E
		public void OnMainHeroTortured()
		{
			this._defaultSkillLevelingManager.OnMainHeroTortured();
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x0009E4AB File Offset: 0x0009C6AB
		public void OnMainHeroDisguised(bool isNotCaught)
		{
			this._defaultSkillLevelingManager.OnMainHeroDisguised(isNotCaught);
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x0009E4B9 File Offset: 0x0009C6B9
		public void OnRaid(MobileParty attackerParty, ItemRoster lootedItems)
		{
			this._defaultSkillLevelingManager.OnRaid(attackerParty, lootedItems);
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x0009E4C8 File Offset: 0x0009C6C8
		public void OnLoot(MobileParty attackerParty, MobileParty forcedParty, ItemRoster lootedItems, bool attacked)
		{
			this._defaultSkillLevelingManager.OnLoot(attackerParty, forcedParty, lootedItems, attacked);
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x0009E4DA File Offset: 0x0009C6DA
		public void OnPrisonerSell(MobileParty mobileParty, in TroopRoster prisonerRoster)
		{
			this._defaultSkillLevelingManager.OnPrisonerSell(mobileParty, prisonerRoster);
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0009E4E9 File Offset: 0x0009C6E9
		public void OnSurgeryApplied(MobileParty party, bool surgerySuccess, int troopTier)
		{
			this._defaultSkillLevelingManager.OnSurgeryApplied(party, surgerySuccess, troopTier);
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x0009E4F9 File Offset: 0x0009C6F9
		public void OnTacticsUsed(MobileParty party, float xp)
		{
			this._defaultSkillLevelingManager.OnTacticsUsed(party, xp);
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x0009E508 File Offset: 0x0009C708
		public void OnHideoutSpotted(MobileParty party, PartyBase spottedParty)
		{
			this._defaultSkillLevelingManager.OnHideoutSpotted(party, spottedParty);
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0009E517 File Offset: 0x0009C717
		public void OnTrackDetected(Track track)
		{
			this._defaultSkillLevelingManager.OnTrackDetected(track);
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x0009E525 File Offset: 0x0009C725
		public void OnTravelOnFoot(Hero hero, float speed)
		{
			this._defaultSkillLevelingManager.OnTravelOnFoot(hero, speed);
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x0009E534 File Offset: 0x0009C734
		public void OnTravelOnHorse(Hero hero, float speed)
		{
			this._defaultSkillLevelingManager.OnTravelOnHorse(hero, speed);
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x0009E543 File Offset: 0x0009C743
		public void OnHeroHealedWhileWaiting(Hero hero, int healingAmount)
		{
			this._defaultSkillLevelingManager.OnHeroHealedWhileWaiting(hero, healingAmount);
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x0009E552 File Offset: 0x0009C752
		public void OnRegularTroopHealedWhileWaiting(MobileParty mobileParty, int healedTroopCount, float averageTier)
		{
			this._defaultSkillLevelingManager.OnRegularTroopHealedWhileWaiting(mobileParty, healedTroopCount, averageTier);
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x0009E562 File Offset: 0x0009C762
		public void OnLeadingArmy(MobileParty mobileParty)
		{
			this._defaultSkillLevelingManager.OnLeadingArmy(mobileParty);
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x0009E570 File Offset: 0x0009C770
		public void OnSieging(MobileParty mobileParty)
		{
			this._defaultSkillLevelingManager.OnSieging(mobileParty);
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x0009E57E File Offset: 0x0009C77E
		public void OnSiegeEngineBuilt(MobileParty mobileParty, SiegeEngineType siegeEngine)
		{
			this._defaultSkillLevelingManager.OnSiegeEngineBuilt(mobileParty, siegeEngine);
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x0009E58D File Offset: 0x0009C78D
		public void OnUpgradeTroops(PartyBase party, CharacterObject troop, CharacterObject upgrade, int numberOfTroops)
		{
			this._defaultSkillLevelingManager.OnUpgradeTroops(party, troop, upgrade, numberOfTroops);
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x0009E59F File Offset: 0x0009C79F
		public void OnPersuasionSucceeded(Hero targetHero, SkillObject skill, PersuasionDifficulty difficulty, int argumentDifficultyBonusCoefficient)
		{
			this._defaultSkillLevelingManager.OnPersuasionSucceeded(targetHero, skill, difficulty, argumentDifficultyBonusCoefficient);
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x0009E5B1 File Offset: 0x0009C7B1
		public void OnPrisonBreakEnd(Hero prisonerHero, bool isSucceeded)
		{
			this._defaultSkillLevelingManager.OnPrisonBreakEnd(prisonerHero, isSucceeded);
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x0009E5C0 File Offset: 0x0009C7C0
		public void OnWallBreached(MobileParty party)
		{
			this._defaultSkillLevelingManager.OnWallBreached(party);
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x0009E5CE File Offset: 0x0009C7CE
		public void OnForceVolunteers(MobileParty attackerParty, PartyBase forcedParty)
		{
			this._defaultSkillLevelingManager.OnForceVolunteers(attackerParty, forcedParty);
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x0009E5DD File Offset: 0x0009C7DD
		public void OnForceSupplies(MobileParty attackerParty, ItemRoster lootedItems, bool attacked)
		{
			this._defaultSkillLevelingManager.OnForceSupplies(attackerParty, lootedItems, attacked);
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x0009E5ED File Offset: 0x0009C7ED
		public void OnAIPartiesTravel(Hero hero, bool isCaravanParty, TerrainType currentTerrainType)
		{
			this._defaultSkillLevelingManager.OnAIPartiesTravel(hero, isCaravanParty, currentTerrainType);
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x0009E5FD File Offset: 0x0009C7FD
		public void OnTraverseTerrain(MobileParty mobileParty, TerrainType currentTerrainType)
		{
			this._defaultSkillLevelingManager.OnTraverseTerrain(mobileParty, currentTerrainType);
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x0009E60C File Offset: 0x0009C80C
		public void OnBattleEnded(PartyBase party, CharacterObject troop, int excessXp)
		{
			this._defaultSkillLevelingManager.OnBattleEnded(party, troop, excessXp);
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x0009E61C File Offset: 0x0009C81C
		public void OnFoodConsumed(MobileParty mobileParty, bool wasStarving)
		{
			this._defaultSkillLevelingManager.OnFoodConsumed(mobileParty, wasStarving);
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x0009E62B File Offset: 0x0009C82B
		public void OnAlleyCleared(Alley alley)
		{
			this._defaultSkillLevelingManager.OnAlleyCleared(alley);
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x0009E639 File Offset: 0x0009C839
		public void OnDailyAlleyTick(Alley alley, Hero alleyLeader)
		{
			this._defaultSkillLevelingManager.OnDailyAlleyTick(alley, alleyLeader);
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x0009E648 File Offset: 0x0009C848
		public void OnBoardGameWonAgainstLord(Hero lord, BoardGameHelper.AIDifficulty difficulty, bool extraXpGain)
		{
			this._defaultSkillLevelingManager.OnBoardGameWonAgainstLord(lord, difficulty, extraXpGain);
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x0009E658 File Offset: 0x0009C858
		public void OnShipDamaged(Ship ship, float rawDamage, float finalDamage)
		{
			this._defaultSkillLevelingManager.OnShipDamaged(ship, rawDamage, finalDamage);
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0009E668 File Offset: 0x0009C868
		public void OnShipRepaired(Ship ship, float repairedHitPoints)
		{
			float num = repairedHitPoints * 0.2f;
			if (ship.Owner != null && ship.Owner.IsMobile && num > 0f)
			{
				NavalSkillLevellingManager.OnPartySkillExercised(ship.Owner.MobileParty, NavalSkills.Boatswain, num, PartyRole.FirstMate);
			}
			this._defaultSkillLevelingManager.OnShipRepaired(ship, repairedHitPoints);
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x0009E6C0 File Offset: 0x0009C8C0
		public void OnHighMorale(MobileParty mobileParty)
		{
			if (mobileParty.IsCurrentlyAtSea && !mobileParty.IsInNavalAutoTravel)
			{
				float skillXp = (mobileParty.Morale - Campaign.Current.Models.PartyMoraleModel.HighMoraleValue + 1f) * (float)mobileParty.MemberRoster.TotalManCount * 0.01f;
				NavalSkillLevellingManager.OnPartySkillExercised(mobileParty, NavalSkills.Boatswain, skillXp, PartyRole.FirstMate);
			}
			this._defaultSkillLevelingManager.OnHighMorale(mobileParty);
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x0009E72C File Offset: 0x0009C92C
		public void OnHideoutMissionEnd(bool isSucceeded)
		{
			this._defaultSkillLevelingManager.OnHideoutMissionEnd(isSucceeded);
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x0009E73A File Offset: 0x0009C93A
		public void OnHideoutClearedAsGhost()
		{
			this._defaultSkillLevelingManager.OnHideoutClearedAsGhost();
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x0009E747 File Offset: 0x0009C947
		public void OnTravelOnWater(MobileParty party, float speed)
		{
			NavalSkillLevellingManager.OnPartySkillExercised(party, NavalSkills.Shipmaster, (float)MBRandom.RoundRandomized(1.4f * speed), PartyRole.Navigator);
			this._defaultSkillLevelingManager.OnTravelOnWater(party, speed);
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x0009E770 File Offset: 0x0009C970
		private static void OnPartySkillExercised(MobileParty party, SkillObject skill, float skillXp, PartyRole partyRole = PartyRole.PartyLeader)
		{
			Hero effectiveRoleHolder = party.GetEffectiveRoleHolder(partyRole);
			if (effectiveRoleHolder == null)
			{
				return;
			}
			effectiveRoleHolder.AddSkillXp(skill, skillXp);
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x0009E798 File Offset: 0x0009C998
		void ISkillLevelingManager.OnPrisonerSell(MobileParty mobileParty, in TroopRoster prisonerRoster)
		{
			this.OnPrisonerSell(mobileParty, prisonerRoster);
		}

		// Token: 0x04000C14 RID: 3092
		private readonly DefaultSkillLevelingManager _defaultSkillLevelingManager = new DefaultSkillLevelingManager();

		// Token: 0x04000C15 RID: 3093
		private const float NavalAutoBattleXpCoefficient = 0.02f;
	}
}
