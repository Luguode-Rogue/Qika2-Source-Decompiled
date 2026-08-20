using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.Missions
{
	// Token: 0x02000084 RID: 132
	public class NavalMissionManager : CampaignMission.ICampaignMissionManager
	{
		// Token: 0x0600099A RID: 2458 RVA: 0x00044E36 File Offset: 0x00043036
		public NavalMissionManager(CampaignMission.ICampaignMissionManager baseMissionManager)
		{
			this._baseMissionManager = baseMissionManager;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00044E45 File Offset: 0x00043045
		public IMission OpenNavalRaidMission(TroopRoster navalRaidTroops, BattleSideEnum navalSide, List<Ship> allShips)
		{
			return NavalMissions.OpenNavalRaidMission(navalRaidTroops, navalSide, allShips);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00044E4F File Offset: 0x0004304F
		public IMission OpenNavalBattleMission(MissionInitializerRecord rec)
		{
			return NavalMissions.OpenNavalBattleMission(rec);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00044E57 File Offset: 0x00043057
		public IMission OpenNavalSetPieceBattleMission(MissionInitializerRecord rec, MBList<IShipOrigin> playerShips, MBList<IShipOrigin> playerAllyShips, MBList<IShipOrigin> enemyShips)
		{
			return NavalMissions.OpenNavalSetPieceBattleMission(rec, playerShips, playerAllyShips, enemyShips);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00044E63 File Offset: 0x00043063
		public IMission OpenAlleyFightMission(string scene, int upgradeLevel, Location location, TroopRoster playerSideTroops, TroopRoster rivalSideTroops)
		{
			return this._baseMissionManager.OpenAlleyFightMission(scene, upgradeLevel, location, playerSideTroops, rivalSideTroops);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00044E77 File Offset: 0x00043077
		public IMission OpenArenaDuelMission(string scene, Location location, CharacterObject duelCharacter, bool requireCivilianEquipment, bool spawnBOthSidesWithHorse, Action<CharacterObject> onDuelEndAction, float customAgentHealth)
		{
			return this._baseMissionManager.OpenArenaDuelMission(scene, location, duelCharacter, requireCivilianEquipment, spawnBOthSidesWithHorse, onDuelEndAction, customAgentHealth);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00044E8F File Offset: 0x0004308F
		public IMission OpenArenaStartMission(string scene, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenArenaStartMission(scene, location, talkToChar);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00044E9F File Offset: 0x0004309F
		public IMission OpenBattleMission(MissionInitializerRecord rec)
		{
			return this._baseMissionManager.OpenBattleMission(rec);
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00044EAD File Offset: 0x000430AD
		public IMission OpenBattleMission(string scene, bool usesTownDecalAtlas, string sceneLevels)
		{
			return this._baseMissionManager.OpenBattleMission(scene, usesTownDecalAtlas, sceneLevels);
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00044EBD File Offset: 0x000430BD
		public IMission OpenBattleMissionWhileEnteringSettlement(string scene, int upgradeLevel, int numberOfMaxTroopToBeSpawnedForPlayer, int numberOfMaxTroopToBeSpawnedForOpponent)
		{
			return this._baseMissionManager.OpenBattleMissionWhileEnteringSettlement(scene, upgradeLevel, numberOfMaxTroopToBeSpawnedForPlayer, numberOfMaxTroopToBeSpawnedForOpponent);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00044ECF File Offset: 0x000430CF
		public IMission OpenCaravanBattleMission(MissionInitializerRecord rec, bool isCaravan)
		{
			return this._baseMissionManager.OpenCaravanBattleMission(rec, isCaravan);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00044EDE File Offset: 0x000430DE
		public IMission OpenCastleCourtyardMission(string scene, int castleUpgradeLevel, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenCastleCourtyardMission(scene, castleUpgradeLevel, location, talkToChar);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00044EF0 File Offset: 0x000430F0
		public IMission OpenCombatMissionWithDialogue(string scene, CharacterObject characterToTalkTo, int upgradeLevel)
		{
			return this._baseMissionManager.OpenCombatMissionWithDialogue(scene, characterToTalkTo, upgradeLevel);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00044F00 File Offset: 0x00043100
		public IMission OpenConversationMission(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData, string specialScene = "", string sceneLevels = "", bool isMultiAgentConversation = false)
		{
			return this._baseMissionManager.OpenConversationMission(playerCharacterData, conversationPartnerData, specialScene, sceneLevels, isMultiAgentConversation);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00044F14 File Offset: 0x00043114
		public IMission OpenHideoutBattleMission(string scene, FlattenedTroopRoster playerTroops, bool isTutorial)
		{
			return this._baseMissionManager.OpenHideoutBattleMission(scene, playerTroops, isTutorial);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00044F24 File Offset: 0x00043124
		public IMission OpenIndoorMission(string scene, int upgradeLevel, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenIndoorMission(scene, upgradeLevel, location, talkToChar);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00044F36 File Offset: 0x00043136
		public IMission OpenMeetingMission(string scene, CharacterObject character)
		{
			return this._baseMissionManager.OpenMeetingMission(scene, character);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00044F45 File Offset: 0x00043145
		public IMission OpenPrisonBreakMission(string scene, Location location, CharacterObject prisonerCharacter)
		{
			return this._baseMissionManager.OpenPrisonBreakMission(scene, location, prisonerCharacter);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00044F55 File Offset: 0x00043155
		public IMission OpenRetirementMission(string scene, Location location, CharacterObject talkToChar = null, string sceneLevels = null, string unconsciousMenuId = "")
		{
			return this._baseMissionManager.OpenRetirementMission(scene, location, talkToChar, sceneLevels, "");
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00044F6C File Offset: 0x0004316C
		public IMission OpenSiegeLordsHallFightMission(string scene, FlattenedTroopRoster attackerPriorityList)
		{
			return this._baseMissionManager.OpenSiegeLordsHallFightMission(scene, attackerPriorityList);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00044F7B File Offset: 0x0004317B
		public IMission OpenSiegeMissionNoDeployment(string scene, bool isSallyOut = false, bool isReliefForceAttack = false)
		{
			return this._baseMissionManager.OpenSiegeMissionNoDeployment(scene, isSallyOut, isReliefForceAttack);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00044F8C File Offset: 0x0004318C
		public IMission OpenSiegeMissionWithDeployment(string scene, float[] wallHitPointsPercentages, bool hasAnySiegeTower, List<MissionSiegeWeapon> siegeWeaponsOfAttackers, List<MissionSiegeWeapon> siegeWeaponsOfDefenders, bool isPlayerAttacker, int upgradeLevel = 0, bool isSallyOut = false, bool isReliefForceAttack = false)
		{
			return this._baseMissionManager.OpenSiegeMissionWithDeployment(scene, wallHitPointsPercentages, hasAnySiegeTower, siegeWeaponsOfAttackers, siegeWeaponsOfDefenders, isPlayerAttacker, upgradeLevel, isSallyOut, isReliefForceAttack);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00044FB3 File Offset: 0x000431B3
		public IMission OpenTownCenterMission(string scene, int townUpgradeLevel, Location location, CharacterObject talkToChar, string playerSpawnTag)
		{
			return this._baseMissionManager.OpenTownCenterMission(scene, townUpgradeLevel, location, talkToChar, playerSpawnTag);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00044FC7 File Offset: 0x000431C7
		public IMission OpenVillageMission(string scene, Location location, CharacterObject talkToChar)
		{
			return this._baseMissionManager.OpenVillageMission(scene, location, talkToChar);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00044FD7 File Offset: 0x000431D7
		public IMission OpenHideoutAmbushMission(string sceneName, FlattenedTroopRoster playerTroops, Location location)
		{
			return this._baseMissionManager.OpenHideoutAmbushMission(sceneName, playerTroops, location);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00044FE7 File Offset: 0x000431E7
		public IMission OpenDisguiseMission(string scene, bool willSetUpContact, string sceneLevels, Location fromLocation)
		{
			return this._baseMissionManager.OpenDisguiseMission(scene, willSetUpContact, sceneLevels, fromLocation);
		}

		// Token: 0x04000591 RID: 1425
		private readonly CampaignMission.ICampaignMissionManager _baseMissionManager;
	}
}
