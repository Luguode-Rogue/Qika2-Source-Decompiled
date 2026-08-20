using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.MissionObjects;
using NavalDLC.Missions;
using NavalDLC.Missions.AI.Tactics;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using NavalDLC.Storyline.Objectives.Quest5;
using SandBox;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.AgentBehaviors;
using SandBox.Objects;
using SandBox.Objects.Usables;
using StoryMode.StoryModeObjects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.MountAndBlade.Missions.Objectives;
using TaleWorlds.MountAndBlade.Objects.Usables;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x02000070 RID: 112
	public class Quest5SetPieceBattleMissionController : MissionLogic, IMissionAgentSpawnLogic, IMissionBehavior
	{
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0002885C File Offset: 0x00026A5C
		private GameEntity JumpOffInitialPosition
		{
			get
			{
				if (this._jumpOffInitialPositionGameEntity == null)
				{
					this._jumpOffInitialPositionGameEntity = Mission.Current.Scene.FindEntityWithTag("gangradir_jump_off_initial");
				}
				return this._jumpOffInitialPositionGameEntity;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0002888C File Offset: 0x00026A8C
		private GameEntity JumpOffTargetPosition
		{
			get
			{
				if (this._jumpOffTargetPositionGameEntity == null)
				{
					this._jumpOffTargetPositionGameEntity = Mission.Current.Scene.FindEntityWithTag("gangradir_jump_off_target");
				}
				return this._jumpOffTargetPositionGameEntity;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x000288BC File Offset: 0x00026ABC
		private GameEntity HidingSpot1Position
		{
			get
			{
				if (this._hidingSpot1PositionGameEntity == null)
				{
					this._hidingSpot1PositionGameEntity = Mission.Current.Scene.FindEntityWithTag("sp_gangradir_hiding_spot");
				}
				return this._hidingSpot1PositionGameEntity;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x000288EC File Offset: 0x00026AEC
		private MatrixFrame GunnarShipUsePosition
		{
			get
			{
				return this.EscapeShip.GetCaptainSpawnGlobalFrame();
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x000288F9 File Offset: 0x00026AF9
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00028901 File Offset: 0x00026B01
		public GameEntity Phase1InteriorCameraSisterEntity { get; private set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0002890A File Offset: 0x00026B0A
		private MissionShip EscapeShip
		{
			get
			{
				return this._phase1EnemyShip3 ?? this._playerShip;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0002891C File Offset: 0x00026B1C
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00028924 File Offset: 0x00026B24
		public bool IsEscapeShipStuck { get; private set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0002892D File Offset: 0x00026B2D
		private int Phase2AllyShip1TroopCount
		{
			get
			{
				return this._phase2AllyShip1Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00028959 File Offset: 0x00026B59
		private int Phase2AllyShip2TroopCount
		{
			get
			{
				return this._phase2AllyShip2Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00028985 File Offset: 0x00026B85
		private int Phase2AllyShip3TroopCount
		{
			get
			{
				return this._phase2AllyShip3Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x000289B1 File Offset: 0x00026BB1
		private int Phase2AllyShip4TroopCount
		{
			get
			{
				return this._phase2AllyShip4Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x000289DD File Offset: 0x00026BDD
		private int Phase2AllyShip5TroopCount
		{
			get
			{
				return this._phase2AllyShip5Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00028A09 File Offset: 0x00026C09
		private int Phase2EnemyShip1TroopCount
		{
			get
			{
				return this._phase2EnemyShip1Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00028A35 File Offset: 0x00026C35
		private int Phase2EnemyShip2TroopCount
		{
			get
			{
				return this._phase2EnemyShip2Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00028A61 File Offset: 0x00026C61
		private int Phase2EnemyShip3TroopCount
		{
			get
			{
				return this._phase2EnemyShip3Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00028A8D File Offset: 0x00026C8D
		private int Phase2EnemyShip4TroopCount
		{
			get
			{
				return this._phase2EnemyShip4Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00028AB9 File Offset: 0x00026CB9
		private int Phase2EnemyShip5TroopCount
		{
			get
			{
				return this._phase2EnemyShip5Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00028AE5 File Offset: 0x00026CE5
		private int Phase2EnemyShipStationary1TroopCount
		{
			get
			{
				return this._phase2EnemyShipStationary1Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00028B11 File Offset: 0x00026D11
		private int Phase3PlayerShipTroopCount
		{
			get
			{
				return this._phase3PlayerShipTroops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00028B3D File Offset: 0x00026D3D
		private int Phase3EnemyShip1TroopCount
		{
			get
			{
				return this._phase3EnemyShip1Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00028B69 File Offset: 0x00026D69
		private int Phase3EnemyShip2TroopCount
		{
			get
			{
				return this._phase3EnemyShip2Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00028B95 File Offset: 0x00026D95
		private int Phase3EnemyShip3TroopCount
		{
			get
			{
				return this._phase3EnemyShip3Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00028BC1 File Offset: 0x00026DC1
		private int Phase3EnemyShip4TroopCount
		{
			get
			{
				return this._phase3EnemyShip4Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00028BED File Offset: 0x00026DED
		private int Phase3EnemyShip5TroopCount
		{
			get
			{
				return this._phase3EnemyShip5Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00028C19 File Offset: 0x00026E19
		private int Phase3EnemyReinforcementShip1TroopCount
		{
			get
			{
				return this._phase3EnemyReinforcementShip1Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00028C45 File Offset: 0x00026E45
		private int Phase3EnemyReinforcementShip2TroopCount
		{
			get
			{
				return this._phase3EnemyReinforcementShip2Troops.Sum((KeyValuePair<string, int> kvp) => kvp.Value);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00028C71 File Offset: 0x00026E71
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x00028C79 File Offset: 0x00026E79
		public Quest5SetPieceBattleMissionController.BossFightOutComeEnum BossFightOutCome { get; private set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00028C82 File Offset: 0x00026E82
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00028C8A File Offset: 0x00026E8A
		public GameEntity BossFightConversationCameraGameEntity { get; private set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00028C93 File Offset: 0x00026E93
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x00028C9B File Offset: 0x00026E9B
		public MissionShip Phase4PurigShip { get; private set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00028CA4 File Offset: 0x00026EA4
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x00028CAC File Offset: 0x00026EAC
		public Agent SisterAgent { get; private set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00028CB5 File Offset: 0x00026EB5
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00028CBD File Offset: 0x00026EBD
		public Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState LastHitCheckpoint { get; private set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00028CC6 File Offset: 0x00026EC6
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x00028CCE File Offset: 0x00026ECE
		public Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState State { get; private set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00028CD7 File Offset: 0x00026ED7
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00028CDF File Offset: 0x00026EDF
		public bool ShouldMissionContinueFromCheckpoint { get; private set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00028CE8 File Offset: 0x00026EE8
		public BattleSideEnum PlayerSide
		{
			get
			{
				return BattleSideEnum.None;
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00028CEC File Offset: 0x00026EEC
		public Quest5SetPieceBattleMissionController(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState lastHitCheckpoint, MobileParty enemyParty)
		{
			this.BossFightOutCome = Quest5SetPieceBattleMissionController.BossFightOutComeEnum.None;
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.None;
			this.LastHitCheckpoint = lastHitCheckpoint;
			this.ShouldMissionContinueFromCheckpoint = false;
			this._enemyParty = enemyParty;
			Hero.MainHero.HitPoints = Hero.MainHero.MaxHitPoints;
			NavalStorylineData.Gunnar.HitPoints = NavalStorylineData.Gunnar.MaxHitPoints;
			NavalStorylineData.Prusas.HitPoints = NavalStorylineData.Prusas.MaxHitPoints;
			NavalStorylineData.Purig.HitPoints = NavalStorylineData.Purig.MaxHitPoints;
			NavalStorylineData.Bjolgur.HitPoints = NavalStorylineData.Bjolgur.MaxHitPoints;
			NavalStorylineData.Lahar.HitPoints = NavalStorylineData.Lahar.MaxHitPoints;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00029E7C File Offset: 0x0002807C
		public override void AfterStart()
		{
			base.AfterStart();
			Mission.Current.Scene.SetAtmosphereWithName("TOD_02_00_SemiCloudy");
			this._slaveTraderCharacter = MBObjectManager.Instance.GetObject<CharacterObject>("sea_hounds");
			this.AddConversationSounds();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalTrajectoryPlanningLogic = base.Mission.GetMissionBehavior<NavalTrajectoryPlanningLogic>();
			this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
			this._lightScriptedFiresMissionController = base.Mission.GetMissionBehavior<LightScriptedFiresMissionController>();
			Team team = Mission.GetTeam(TeamSideEnum.PlayerTeam);
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.Infantry));
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.Ranged));
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.Cavalry));
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.HorseArcher));
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.NumberOfDefaultFormations));
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.HeavyInfantry));
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.LightCavalry));
			this.AddAvailableAllyFormation(team.GetFormation(FormationClass.HeavyCavalry));
			Team team2 = Mission.GetTeam(TeamSideEnum.EnemyTeam);
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.Infantry));
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.Ranged));
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.Cavalry));
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.HorseArcher));
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.NumberOfDefaultFormations));
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.HeavyInfantry));
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.LightCavalry));
			this.AddAvailableEnemyFormation(team2.GetFormation(FormationClass.HeavyCavalry));
			this._phase1InteriorToEnemyShip3ShipDoorEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_interior_to_enemy_ship_3_door_tag");
			this._phase1InteriorToEnemyShip3ShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(false);
			foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTagExpression("phase_2_escape_ship_target(_\\d+)*"))
			{
				this._phase2EscapeShipTargetPointEntities.Add(item);
			}
			GameEntity[] array = new GameEntity[this._phase2EscapeShipTargetPointEntities.Count];
			foreach (GameEntity gameEntity in this._phase2EscapeShipTargetPointEntities)
			{
				string[] array2 = gameEntity.Tags.FirstOrDefault<string>().Split(new char[]
				{
					'_'
				});
				int num = int.Parse(array2[array2.Length - 1]);
				array[num - 1] = gameEntity;
			}
			foreach (GameEntity item2 in array)
			{
				this._phase2EscapeShipTargetPoints.Enqueue(item2);
			}
			this._phase1EnemyShip1InitialSpawnEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_enemy_ship_1_sp_initial");
			this._phase1EnemyShip1TargetEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_enemy_ship_1_sp");
			this._phase3TriggerVolumeBox = Mission.Current.Scene.FindEntityWithTag("phase_3_trigger_volume_box_tag").GetFirstScriptOfType<VolumeBox>();
			this._phase4TriggerVolumeBox = Mission.Current.Scene.FindEntityWithTag("phase_4_purigs_entrance_trigger_box").GetFirstScriptOfType<VolumeBox>();
			this._approachPointEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_approach_point");
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetTeamShipDeploymentLimit(TeamSideEnum.PlayerTeam, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetTeamShipDeploymentLimit(TeamSideEnum.PlayerAllyTeam, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetTeamShipDeploymentLimit(TeamSideEnum.EnemyTeam, NavalShipDeploymentLimit.Max());
			this._navalShipsLogic.SetDeploymentMode(false);
			base.Mission.GetMissionBehavior<MissionConversationLogic>().DisableStartConversation(true);
			this._playerFormation = this.GetAvailableAllyFormation();
			Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
			NavalStorylineData.Gunnar.Heal(NavalStorylineData.Gunnar.MaxHitPoints, false);
			NavalStorylineData.Prusas.Heal(NavalStorylineData.Prusas.MaxHitPoints, false);
			StoryModeHeroes.LittleSister.Heal(StoryModeHeroes.LittleSister.MaxHitPoints, false);
			this._sisterWoundedAnimationActionIndexCache = ActionIndexCache.Create("act_conversation_weary2_loop");
			this._slaveTraderShipOarsmanActionIndexCache = ActionIndexCache.Create("act_sit_2");
			this._navalAgentsLogic.SetSpawnReinforcementsOnTick(false, true);
			this.State = this.LastHitCheckpoint;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0002A29C File Offset: 0x0002849C
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			if (this._navalShipsLogic == null)
			{
				this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			}
			this._navalShipsLogic.ShipAttachmentBrokenEvent += this.OnAttachmentBroken;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0002A2DC File Offset: 0x000284DC
		public override void OnFixedMissionTick(float fixedDt)
		{
			base.OnFixedMissionTick(fixedDt);
			Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState state = this.State;
			if (state == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress)
			{
				this.HandlePirateShipGettingCloseToEscapeShip(this._phase2EnemyShip1, this._phase2EscapeShipPirateTargetFrame1, 5f, fixedDt);
				this.HandlePirateShipGettingCloseToEscapeShip(this._phase2EnemyShip2, this._phase2EscapeShipPirateTargetFrame2, 5f, fixedDt);
				this.HandlePirateShipGettingCloseToEscapeShip(this._phase2EnemyShip3, this._phase2EscapeShipPirateTargetFrame3, 5f, fixedDt);
				this.HandlePirateShipGettingCloseToEscapeShip(this._phase2EnemyShip4, this._phase2EscapeShipPirateTargetFrame4, 5f, fixedDt);
				this.HandlePirateShipGettingCloseToEscapeShip(this._phase2EnemyShip5, this._phase2EscapeShipPirateTargetFrame5, 5f, fixedDt);
				this.MoveEscapeShipAlongTheTrack(fixedDt);
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0002A37C File Offset: 0x0002857C
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			this.HandleStealthShipsBridgeConnections();
			switch (this.State)
			{
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.None:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeOut:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeIn:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeOut:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeIn:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeOut:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeIn:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeOut:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeIn:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeOut:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeIn:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeOut:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeIn:
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Exit:
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase1Part1:
				this.InitializePhase1Part1();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase1Part2;
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase1Part2:
				this.InitializePhase1Part2();
				this.HandlePlayersBridgeAndControlPointUsagesForPhase1GoToEnemyShip();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip;
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip:
				if (this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.None)
				{
					this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.Approach;
				}
				this.AdjustWindDirectionAccordingToTargetFrame(this._approachPointEntity.GetGlobalFrame(), 2f, true);
				if (this._playerShip.GameEntity.GetGlobalFrame().origin.Distance(this._approachPointEntity.GetGlobalFrame().origin) <= 30f)
				{
					this.DisableSlaveTraderShipAgents();
					this.OnPlayerShipReachedApproachDistance();
					this.HandlePlayersBridgeAndControlPointUsagesForPhase1SwimmingAndStealthPhase();
				}
				this._phase1EnemyShip3.SetAnchor(true, false, 1f);
				this._phase1EnemyShip3.ShipOrder.SetShipStopOrder();
				this.HandleStealthShipsBridgeConnections();
				this.MovePhase1EnemyShip1ToItsTargetPoint();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1SwimmingPhase:
				if (this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForJump)
				{
					this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.Jump;
				}
				else if (this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForSwim && Agent.Main.IsInWater())
				{
					this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.Swim;
				}
				this._playerShip.ShipOrder.SetShipStopOrder();
				this._playerShip.ShipOrder.SetOrderOarsmenLevel(0);
				this.CheckAndPlayCrusasAndSlaveTraderConversationSound();
				if (this._phase1EnemyShip4.GetIsAgentOnShip(Agent.Main, false))
				{
					this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart1;
					this.SetLastCheckpoint(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart1);
					goto IL_BF2;
				}
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart1:
				this.InitializeStealthPhasePart1();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart2;
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart2:
				this.InitializeStealthPhasePart2();
				this.HealMainHero();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1StealthPhase;
				this.HandlePlayersBridgeAndControlPointUsagesForPhase1SwimmingAndStealthPhase();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1StealthPhase:
				this.HandleStealthShipsBridgeConnections();
				this.HandleEscapeShipInteriorDoorUsage();
				if (Agent.Main == null || !Agent.Main.IsActive())
				{
					this.EndMissionWithAutoContinueFromCheckpoint();
				}
				else
				{
					WorldPosition worldPosition;
					this._phase1EnemyShip2.GetWorldPositionOnDeck(out worldPosition);
					if (worldPosition.AsVec2.Distance(Agent.Main.Position.AsVec2) < 20f && this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForClearGuards)
					{
						this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.ClearGuards;
					}
					if (this._stealthAgents.IsEmpty<Agent>() && this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCheckInterior)
					{
						this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.CheckInterior;
					}
				}
				this._phase1EnemyShip3.SetAnchor(true, false, 1f);
				this._phase1EnemyShip3.ShipOrder.SetShipStopOrder();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1InitializeShipInteriorPhase:
				this.InitializeShipInteriorPhase();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ShipInteriorPhase:
				if (this._talkedWithSister)
				{
					this._phase1InteriorToEnemyShip3ShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(true);
				}
				else if (this.SisterAgent.Position.Distance(Agent.Main.Position) < 3f)
				{
					this.Phase1InteriorCameraSisterEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_interior_camera_sister");
				}
				this.SisterAgent.SetActionChannel(0, this._sisterWoundedAnimationActionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1InitializeGoBackToShip:
				this.InitializeGoBackToShip();
				if (this._stealthAgents.IsEmpty<Agent>())
				{
					this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCutLoose;
					goto IL_BF2;
				}
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1EscapePhase:
				if (this._talkedWithSister)
				{
					if (this._instructionState < Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCutLoose)
					{
						this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCutLoose;
					}
					bool isThereActiveBridgeTo = this._phase1EnemyShip3.GetIsThereActiveBridgeTo(this._phase1EnemyShip2);
					if (isThereActiveBridgeTo && this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCutLoose && this._stealthAgents.IsEmpty<Agent>())
					{
						this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.CutLoose;
						this._escapeShipCutLooseTimer = new MissionTimer(300f);
					}
					else if (!isThereActiveBridgeTo && this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForGunnarUsesShip && this._stealthAgents.IsEmpty<Agent>())
					{
						this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.GunnarUsesShip;
					}
					else if (!isThereActiveBridgeTo)
					{
						this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeOut;
					}
					this.HandleEscapeShipCutLoose();
					goto IL_BF2;
				}
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part1:
				this.InitializePhase2Part1();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part2;
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part2:
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part3;
				this.InitializePhase2Part2();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part3:
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part4;
				this.InitializePhase2Part3();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part4:
				this.InitializePhase2Part4();
				this.HealMainHero();
				this.SetLastCheckpoint(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part1);
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress:
				this.UpdatePhase2MovingShipParameters(dt);
				if (this._isCheckpointInitialize)
				{
					this._isCheckpointInitialize = false;
				}
				this.CheckForEscapeShipStuck();
				this.HandleEscapeShipSpeed();
				this.HandleEscapeShipMovement();
				this.HandlePirateShipMovement(this._phase2EnemyShip1, this._phase2EscapeShipPirateTargetFrame1);
				this.HandlePirateShipMovement(this._phase2EnemyShip2, this._phase2EscapeShipPirateTargetFrame2);
				this.HandlePirateShipMovement(this._phase2EnemyShip3, this._phase2EscapeShipPirateTargetFrame3);
				this.HandlePirateShipMovement(this._phase2EnemyShip4, this._phase2EscapeShipPirateTargetFrame4);
				this.HandlePirateShipMovement(this._phase2EnemyShip5, this._phase2EscapeShipPirateTargetFrame5);
				this.HandlePirateShipSailModeAccordingToTheGlobalWindVelocity(this._phase2EnemyShip1);
				this.HandlePirateShipSailModeAccordingToTheGlobalWindVelocity(this._phase2EnemyShip2);
				this.HandlePirateShipSailModeAccordingToTheGlobalWindVelocity(this._phase2EnemyShip3);
				this.HandlePirateShipSailModeAccordingToTheGlobalWindVelocity(this._phase2EnemyShip4);
				this.HandlePirateShipSailModeAccordingToTheGlobalWindVelocity(this._phase2EnemyShip5);
				this.HandleStationaryShipMovement(this._phase2EnemyShipStationary1);
				this.CheckIfMainAgentLeftTheEscapeShip();
				this.AutoCutLooseEmptyPirateShipIfPlayerDoesNotForALongTime(this._phase2EnemyShip1);
				this.AutoCutLooseEmptyPirateShipIfPlayerDoesNotForALongTime(this._phase2EnemyShip2);
				this.AutoCutLooseEmptyPirateShipIfPlayerDoesNotForALongTime(this._phase2EnemyShip3);
				this.AutoCutLooseEmptyPirateShipIfPlayerDoesNotForALongTime(this._phase2EnemyShip4);
				this.AutoCutLooseEmptyPirateShipIfPlayerDoesNotForALongTime(this._phase2EnemyShip5);
				this.AutoEstablishConnectionsForPirateShips(this._phase2EnemyShip1, this._phase2EscapeShipPirateTargetFrame1);
				this.AutoEstablishConnectionsForPirateShips(this._phase2EnemyShip2, this._phase2EscapeShipPirateTargetFrame2);
				this.AutoEstablishConnectionsForPirateShips(this._phase2EnemyShip3, this._phase2EscapeShipPirateTargetFrame3);
				this.AutoEstablishConnectionsForPirateShips(this._phase2EnemyShip4, this._phase2EscapeShipPirateTargetFrame4);
				this.AutoEstablishConnectionsForPirateShips(this._phase2EnemyShip5, this._phase2EscapeShipPirateTargetFrame5);
				this.HandleAllyShipMovementDuringPhase2(this._phase2AllyShip1);
				this.HandleAllyShipMovementDuringPhase2(this._phase2AllyShip2);
				this.HandleAllyShipMovementDuringPhase2(this._phase2AllyShip3);
				this.HandleAllyShipMovementDuringPhase2(this._phase2AllyShip4);
				this.HandleAllyShipMovementDuringPhase2(this._phase2AllyShip5);
				this.HandlePirateShipBridgeConnectionCount(this._phase2EnemyShip1);
				this.HandlePirateShipBridgeConnectionCount(this._phase2EnemyShip2);
				this.HandlePirateShipBridgeConnectionCount(this._phase2EnemyShip3);
				this.HandlePirateShipBridgeConnectionCount(this._phase2EnemyShip4);
				this.HandlePirateShipBridgeConnectionCount(this._phase2EnemyShip5);
				if (this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForReachAllies && this.AreAllPhase2PirateShipsEliminated())
				{
					this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.ReachAllies;
				}
				if (Agent.Main != null && this._phase3TriggerVolumeBox.IsPointIn(Agent.Main.Position))
				{
					this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeOut;
					goto IL_BF2;
				}
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part1:
				this.InitializePhase3Part1();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part2;
				this.SetLastCheckpoint(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part1);
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part2:
				this.InitializePhase3Part2();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part3;
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part3:
				this.InitializePhase3Part3();
				this.HealMainHero();
				using (List<MissionShip>.Enumerator enumerator = this._navalShipsLogic.AllShips.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MissionShip missionShip = enumerator.Current;
						if (missionShip != this._playerShip)
						{
							missionShip.ShipOrder.SetShipEngageOrder(true);
						}
					}
					goto IL_BF2;
				}
				break;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3InProgress:
				break;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase4Part1:
				this.InitializePhase4Part1();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase4Part2:
				this.InitializePhase4Part2();
				this.HealMainHero();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4InProgress:
				if (this._isCheckpointInitialize)
				{
					this._isCheckpointInitialize = false;
				}
				if (this._isPurigCutsceneStarted)
				{
					this.CheckAndPlayPurigCutsceneNotifications();
				}
				if (this._purigShipAgents.Count == 0)
				{
					this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeOut;
					this._playerShip.SetAnchor(true, false, 1f);
					this._playerShip.ShipOrder.SetShipStopOrder();
					this.Phase4PurigShip.SetAnchor(true, false, 1f);
					this.DisableAllShipOrderControllers();
					goto IL_BF2;
				}
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeBossFightPart1:
				this.InitializeNavalBossFightPart1();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeBossFightPart2;
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeBossFightPart2:
				this.InitializeNavalBossFightPart2();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeIn;
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.StartBossFightConversation:
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightConversationInProgress;
				this.StartBossFightConversation();
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightConversationInProgress:
				if (ActionIndexCache.act_conversation_naval_start == this._purigAgent.GetCurrentAction(0) || ActionIndexCache.act_conversation_naval_idle_loop == this._purigAgent.GetCurrentAction(0))
				{
					this._purigAgent.SetCurrentActionProgress(0, 1f);
					this._purigAgent.SetActionChannel(0, ActionIndexCache.act_conversation_normal_loop, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					goto IL_BF2;
				}
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightInProgressAsDuel:
				if (this._purigAgent == null || !this._purigAgent.IsActive())
				{
					this.OnDuelOver(base.Mission.PlayerTeam.Side);
					goto IL_BF2;
				}
				if (Agent.Main == null || !Agent.Main.IsActive())
				{
					this.OnDuelOver(base.Mission.PlayerEnemyTeam.Side);
					goto IL_BF2;
				}
				goto IL_BF2;
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightInProgressAsAll:
			{
				bool flag = false;
				for (int i = 0; i < this._duelPhaseEnemyAgents.Count; i++)
				{
					if (this._duelPhaseEnemyAgents[i].IsActive())
					{
						flag = true;
						break;
					}
				}
				if (!flag && (this._purigAgent == null || !this._purigAgent.IsActive()))
				{
					this.OnDuelOver(base.Mission.PlayerTeam.Side);
					goto IL_BF2;
				}
				bool flag2 = false;
				for (int j = 0; j < this._duelPhaseAllyAgents.Count; j++)
				{
					if (this._duelPhaseAllyAgents[j].IsActive())
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2 && (Agent.Main == null || !Agent.Main.IsActive()))
				{
					this.OnDuelOver(base.Mission.PlayerEnemyTeam.Side);
					goto IL_BF2;
				}
				goto IL_BF2;
			}
			case Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.End:
				if (this._endMissionTimer == null)
				{
					this._endMissionTimer = new MissionTimer(2f);
					goto IL_BF2;
				}
				if (this._endMissionTimer.Check(false) || this._isMissionFailPopUpTriggered)
				{
					foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
					{
						CampaignInformationManager.ClearDialogNotification(handle, true);
					}
					this._dialogNotificationHandleCache.Clear();
					if (this._winnerSide == base.Mission.PlayerTeam.Side && !this.ShouldMissionContinueFromCheckpoint)
					{
						this.TriggerPurigsDeadPopUp();
					}
					else
					{
						base.Mission.EndMission();
					}
					this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Exit;
					goto IL_BF2;
				}
				goto IL_BF2;
			default:
				goto IL_BF2;
			}
			if (this._isCheckpointInitialize)
			{
				this._isCheckpointInitialize = false;
			}
			if (this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatEnemies)
			{
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.DefeatEnemies;
			}
			int count = Mission.Current.PlayerEnemyTeam.ActiveAgents.Count;
			if (this._isReinforcementCalled && this._isReinforcementInitialized && this.CanProceedToPhase4())
			{
				if (Agent.Main.IsUsingGameObject && Agent.Main.CurrentlyUsedGameObject is StandingPoint && this._playerShip.ShipControllerMachine.PilotStandingPoint == Agent.Main.CurrentlyUsedGameObject)
				{
					this._isPlayerUsingShipAtTheStartOfThePurigCutscene = true;
					this._playerStandingPointAtTheStartOfThePurigCutscene = (Agent.Main.CurrentlyUsedGameObject as StandingPoint);
				}
				this._playerShip.ShipOrder.SetShipStopOrder();
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeOut;
			}
			else if ((float)count <= (float)this._phase3TotalEnemyCount * 0.5f)
			{
				if (!this._isReinforcementCalled && !this._isReinforcementInitialized)
				{
					this.CallReinforcement();
				}
				else if (this._isReinforcementCalled && !this._isReinforcementInitialized)
				{
					this.InitializeReinforcement();
				}
			}
			if (this._isReinforcementCalled && this._isReinforcementInitialized)
			{
				if (this._phase3EnemyReinforcementShip1.ShipOrder.MovementOrderEnum != ShipOrder.ShipMovementOrderEnum.Engage)
				{
					this._phase3EnemyReinforcementShip1.ShipOrder.SetShipEngageOrder(true);
				}
				if (this._phase3EnemyReinforcementShip2.ShipOrder.MovementOrderEnum != ShipOrder.ShipMovementOrderEnum.Engage)
				{
					this._phase3EnemyReinforcementShip2.ShipOrder.SetShipEngageOrder(true);
				}
			}
			this.CheckIfEnemyAgentFallIntoTheWater();
			IL_BF2:
			this.CheckAndPrintInstructionNotification();
			this.HandleGunnarMovement();
			this.HandleIfGunnarFallsIntoTheWater();
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0002AFAC File Offset: 0x000291AC
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalShipsLogic.ShipAttachmentBrokenEvent -= this.OnAttachmentBroken;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002AFCC File Offset: 0x000291CC
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			if (base.Mission.Mode == MissionMode.Stealth && this._stealthAgents.Contains(affectedAgent))
			{
				this._stealthAgents.Remove(affectedAgent);
			}
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				if (((missionShip != this._phase3EnemyReinforcementShip1 && missionShip != this._phase3EnemyReinforcementShip2) || this._isReinforcementInitialized) && missionShip != this._playerShip && this._navalAgentsLogic.GetActiveAgentCountOfShip(missionShip) <= 0 && missionShip.HasController)
				{
					this.DisableShipOrderController(missionShip);
				}
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0002B094 File Offset: 0x00029294
		public override void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			base.OnObjectUsed(userAgent, usedObject);
			if (userAgent.IsMainAgent && usedObject is ShipDoorUsePoint)
			{
				if (this.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1StealthPhase)
				{
					this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeOut;
					this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeOut;
					this._phase1EnemyShipToInteriorShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(false);
					return;
				}
				if (this.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ShipInteriorPhase)
				{
					this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeOut;
					this._phase1InteriorToEnemyShip3ShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(false);
				}
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0002B108 File Offset: 0x00029308
		public override void OnAgentTeamChanged(Team prevTeam, Team newTeam, Agent agent)
		{
			base.OnAgentTeamChanged(prevTeam, newTeam, agent);
			if (newTeam == base.Mission.PlayerEnemyTeam && this.State < Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeOut)
			{
				AgentFlag agentFlags = agent.GetAgentFlags();
				agent.SetAgentFlags(agentFlags | AgentFlag.CanGetAlarmed);
				agent.GetComponent<CampaignAgentComponent>().CreateAgentNavigator().AddBehaviorGroup<AlarmedBehaviorGroup>().AddBehavior<CautiousBehavior>();
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002B160 File Offset: 0x00029360
		public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent.IsMainAgent)
			{
				if (this.State <= Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightConversationInProgress)
				{
					Agent.Main.Health = Agent.Main.HealthLimit;
					this.EndMissionWithAutoContinueFromCheckpoint();
				}
				this.MakeGunnarStopUsingGameObjectBeforeMissionEnd();
			}
			if (this._purigShipAgents.Contains(affectedAgent))
			{
				this._purigShipAgents.Remove(affectedAgent);
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0002B1BA File Offset: 0x000293BA
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			this.MakeGunnarStopUsingGameObjectBeforeMissionEnd();
			return base.OnEndMissionRequest(out canLeave);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0002B1CC File Offset: 0x000293CC
		protected override void OnEndMission()
		{
			foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
			{
				CampaignInformationManager.ClearDialogNotification(handle, true);
			}
			this._dialogNotificationHandleCache.Clear();
			this.MakeGunnarStopUsingGameObjectBeforeMissionEnd();
			base.OnEndMission();
			MissionShip playerShip = this._playerShip;
			((Ship)((playerShip != null) ? playerShip.ShipOrigin : null)).Owner = null;
			if (this._phase2AllyShip1 != null)
			{
				((Ship)this._phase2AllyShip1.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip2 != null)
			{
				((Ship)this._phase2AllyShip2.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip3 != null)
			{
				((Ship)this._phase2AllyShip3.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip4 != null)
			{
				((Ship)this._phase2AllyShip4.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip5 != null)
			{
				((Ship)this._phase2AllyShip5.ShipOrigin).Owner = null;
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0002B2E8 File Offset: 0x000294E8
		public override void OnRetreatMission()
		{
			this.MakeGunnarStopUsingGameObjectBeforeMissionEnd();
			base.OnRetreatMission();
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0002B2F6 File Offset: 0x000294F6
		public override void OnSurrenderMission()
		{
			this.MakeGunnarStopUsingGameObjectBeforeMissionEnd();
			base.OnSurrenderMission();
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0002B304 File Offset: 0x00029504
		private void DeactivateObjectiveIfItIsActive(MissionObjective objective)
		{
			if (objective != null && objective.IsActive)
			{
				this._missionObjectiveLogic.CompleteCurrentObjective();
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002B31C File Offset: 0x0002951C
		private void CheckAndPrintInstructionNotification()
		{
			switch (this._instructionState)
			{
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.Approach:
				this.DisplayCurrentInstructionNotification();
				if (this._missionObjectiveLogic != null)
				{
					this._approachObjective = new Quest5ApproachObjective(Mission.Current, this._playerShip, this._approachPointEntity.GetGlobalFrame(), 30f);
					this._missionObjectiveLogic.StartObjective(this._approachObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForJump;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForJump:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForSwim:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForClearGuards:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCheckInterior:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForTalkSister:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForReturnToDeck:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCutLoose:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForGunnarUsesShip:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForEscapeQuietly:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForReachAllies:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatEnemies:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatPurigsShip:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatPurig:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForEnd:
				break;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.Jump:
				this.DisplayCurrentInstructionNotification();
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._approachObjective);
					this._jumpObjective = new Quest5JumpObjective(Mission.Current, this._gunnarAgent);
					this._missionObjectiveLogic.StartObjective(this._jumpObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForSwim;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.Swim:
				this.DisplayCurrentInstructionNotification();
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._jumpObjective);
					this._swimObjective = new Quest5SwimObjective(Mission.Current, this._gunnarAgent, this._phase1EnemyShip4);
					this._missionObjectiveLogic.StartObjective(this._swimObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForClearGuards;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.ClearGuards:
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCheckInterior;
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._talkWithYourSisterObjective);
					this._clearGuardsObjective = new Quest5ClearGuardsObjective(Mission.Current, this._stealthAgents);
					this._missionObjectiveLogic.StartObjective(this._clearGuardsObjective);
					return;
				}
				break;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.CheckInterior:
				this.DisplayCurrentInstructionNotification();
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._swimObjective);
					GameEntity interiorSpawnPointEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_interior_player_sp");
					this._checkInteriorObjective = new Quest5CheckInteriorObjective(Mission.Current, this._phase1EnemyShipToInteriorShipDoorEntity, interiorSpawnPointEntity);
					this._missionObjectiveLogic.StartObjective(this._checkInteriorObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForTalkSister;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.TalkSister:
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._checkInteriorObjective);
					this._talkWithYourSisterObjective = new Quest5TalkWithYourSisterObjective(Mission.Current, this.SisterAgent);
					this._missionObjectiveLogic.StartObjective(this._talkWithYourSisterObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForReturnToDeck;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.ReturnToDeck:
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._talkWithYourSisterObjective);
					this._returnToDeckObjective = new Quest5ReturnToDeckObjective(Mission.Current, this._phase1InteriorToEnemyShip3ShipDoorEntity, this._phase1EnemyShipToInteriorShipDoorEntity);
					this._missionObjectiveLogic.StartObjective(this._returnToDeckObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCutLoose;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.CutLoose:
				this.DisplayCurrentInstructionNotification();
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._returnToDeckObjective);
					this._cutLooseObjective = new Quest5CutLooseObjective(base.Mission, this._phase1EnemyShip3.AttachmentMachines, this._phase1EnemyShip3.AttachmentPointMachines);
					this._missionObjectiveLogic.StartObjective(this._cutLooseObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForGunnarUsesShip;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.GunnarUsesShip:
				if (this.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress)
				{
					this.DisplayCurrentInstructionNotification();
					if (this._missionObjectiveLogic != null)
					{
						this.DeactivateObjectiveIfItIsActive(this._cutLooseObjective);
						this._gunnarUsesShipObjective = new Quest5GunnarUsesShipObjective(Mission.Current);
						this._missionObjectiveLogic.StartObjective(this._gunnarUsesShipObjective);
					}
					this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForEscapeQuietly;
					return;
				}
				break;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.EscapeQuietly:
				this.DisplayCurrentInstructionNotification();
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._gunnarUsesShipObjective);
					this._escapeObjective = new Quest5EscapeObjective(Mission.Current, this.GetCurrentGunnarInstructionText(Quest5SetPieceBattleMissionController.Quest5InstructionState.EscapeQuietly));
					this._missionObjectiveLogic.StartObjective(this._escapeObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForReachAllies;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.ReachAllies:
				this.DisplayCurrentInstructionNotification();
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._escapeObjective);
					this._reachAlliesObjective = new Quest5ReachAlliesObjective(Mission.Current, this._phase3TriggerVolumeBox);
					this._missionObjectiveLogic.StartObjective(this._reachAlliesObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatEnemies;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.DefeatEnemies:
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._reachAlliesObjective);
					this._defeatEnemiesObjective = new Quest5DefeatEnemiesObjective(Mission.Current, this._phase3TotalEnemyCount);
					this._missionObjectiveLogic.StartObjective(this._defeatEnemiesObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatPurigsShip;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.DefeatPurigsShip:
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._defeatEnemiesObjective);
					this._defeatPurigsShipObjective = new Quest5DefeatPurigsShipObjective(Mission.Current, this._purigShipAgents, this.Phase4PurigShip);
					this._missionObjectiveLogic.StartObjective(this._defeatPurigsShipObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatPurig;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.DefeatPurig:
				if (this._missionObjectiveLogic != null)
				{
					this.DeactivateObjectiveIfItIsActive(this._defeatPurigsShipObjective);
					this._defeatPurigObjective = new Quest5DefeatPurigObjective(Mission.Current, this._purigAgent);
					this._missionObjectiveLogic.StartObjective(this._defeatPurigObjective);
				}
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForEnd;
				return;
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.End:
				this.DeactivateObjectiveIfItIsActive(this._defeatPurigObjective);
				break;
			default:
				return;
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0002B7E8 File Offset: 0x000299E8
		private TextObject GetCurrentGunnarInstructionText(Quest5SetPieceBattleMissionController.Quest5InstructionState instructionState)
		{
			switch (instructionState)
			{
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.Approach:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForJump:
				return new TextObject("{=Gap3mlD3}Do you see that big cluster of ships back there? That's got to be where they're holding the prisoners.", null);
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.Jump:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForSwim:
				return new TextObject("{=DQNbUvkL}Into the water! Let's go, while Purig's men are distracted. Swim fast, but keep your distance from any lookouts.", null);
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.ClearGuards:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCheckInterior:
				return new TextObject("{=uQjanqh7}Be careful of the guards! Try to take them out without raising an alarm.", null);
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.CheckInterior:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForCutLoose:
				return new TextObject("{=vOXiHDxu}Very good! Now, get to the hold.", null);
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.CutLoose:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForGunnarUsesShip:
				return new TextObject("{=Ju7ku4LZ}Well done! But your sister is still within, and we need to get her to safety. Cut the lines tying us to the other ship, and let's be away.", null);
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.GunnarUsesShip:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForEscapeQuietly:
				return new TextObject("{=P1nDlx4L}Good work! Now, let's get back to our people. The wind and current are in our favor. Even though it's just the two of us, I think we can rejoin Bjolgur and Lahar before they catch us. I'll look to the sails [and take the helm], and you can cut us loose.", null);
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.EscapeQuietly:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForReachAllies:
				return new TextObject("{=wnhaoGoW}Gods' blood! We can't get past them! They're going to board. Shoot those bastards, cut them down as they come over the side, whatever it takes!", null);
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.ReachAllies:
			case Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForDefeatEnemies:
				return new TextObject("{=igHojAHJ}Hah! We went through their net like a slippery old eel. Bjolgur and Lahar are right over there. Let's turn the tables on those bastards!", null);
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0002B8EC File Offset: 0x00029AEC
		private void DisplayCurrentInstructionNotification()
		{
			TextObject currentGunnarInstructionText = this.GetCurrentGunnarInstructionText(this._instructionState);
			if (!currentGunnarInstructionText.IsEmpty())
			{
				MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(currentGunnarInstructionText, NavalStorylineData.Gunnar.CharacterObject, null, 1000, MBInformationManager.NotificationPriority.High);
				this._dialogNotificationHandleCache.Add(item);
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0002B934 File Offset: 0x00029B34
		private void HandleGunnarMovement()
		{
			switch (this._gunnarMovementState)
			{
			case Quest5SetPieceBattleMissionController.GunnarMovementState.None:
			case Quest5SetPieceBattleMissionController.GunnarMovementState.End:
				break;
			case Quest5SetPieceBattleMissionController.GunnarMovementState.GoToInitialJumpingPosition:
			{
				Agent gunnarAgent = this._gunnarAgent;
				if (gunnarAgent != null && gunnarAgent.IsUsingGameObject)
				{
					this._gunnarAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				this.EnableRamp();
				this._gunnarAgent.ClearTargetFrame();
				new WorldPosition(base.Mission.Scene, this.JumpOffInitialPosition.GlobalPosition);
				Vec3 vec = this.JumpOffInitialPosition.GlobalPosition - this._gunnarAgent.Position;
				Agent gunnarAgent2 = this._gunnarAgent;
				Vec3 vec2 = this.JumpOffInitialPosition.GlobalPosition;
				Vec2 asVec = vec2.AsVec2;
				gunnarAgent2.SetTargetPositionAndDirection(asVec, vec);
				this._gunnarAgent.LookDirection = vec.NormalizedCopy();
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForReachingInitialJumpingPosition;
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForReachingInitialJumpingPosition:
			{
				Vec3 vec2 = this._gunnarAgent.Position;
				Vec3 vec3 = this.JumpOffInitialPosition.GlobalPosition;
				if (vec2.NearlyEquals(vec3, 1f))
				{
					this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.GoToJumpingTargetPosition;
					return;
				}
				Vec3 vec4 = this.JumpOffInitialPosition.GlobalPosition - this._gunnarAgent.Position;
				Agent gunnarAgent3 = this._gunnarAgent;
				vec3 = this.JumpOffInitialPosition.GlobalPosition;
				Vec2 asVec = vec3.AsVec2;
				gunnarAgent3.SetTargetPositionAndDirection(asVec, vec4);
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.GoToJumpingTargetPosition:
			{
				this._gunnarAgent.ClearTargetFrame();
				new WorldPosition(base.Mission.Scene, this.JumpOffTargetPosition.GlobalPosition);
				Vec3 vec5 = this.JumpOffTargetPosition.GlobalPosition - this._gunnarAgent.Position;
				Agent gunnarAgent4 = this._gunnarAgent;
				Vec3 vec3 = this.JumpOffTargetPosition.GlobalPosition;
				Vec2 asVec = vec3.AsVec2;
				gunnarAgent4.SetTargetPositionAndDirection(asVec, vec5);
				this._gunnarAgent.LookDirection = vec5.NormalizedCopy();
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForReachingJumpingTargetPosition;
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForReachingJumpingTargetPosition:
			{
				Vec3 vec3 = this._gunnarAgent.Position;
				Vec3 vec2 = this.JumpOffTargetPosition.GlobalPosition;
				if (vec3.NearlyEquals(vec2, 3f))
				{
					Agent main = Agent.Main;
					if (main != null && main.IsActive() && Agent.Main.IsInWater())
					{
						this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.SwimToTheHidingSpot;
					}
					else
					{
						Agent gunnarAgent5 = this._gunnarAgent;
						vec2 = this._gunnarAgent.Position;
						gunnarAgent5.SetTargetPosition(vec2.AsVec2);
					}
				}
				this._gunnarAgentNavalComponent.SetCanDrown(false);
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.SwimToTheHidingSpot:
			{
				Agent gunnarAgent6 = this._gunnarAgent;
				if (gunnarAgent6 != null && gunnarAgent6.IsUsingGameObject)
				{
					this._gunnarAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				this._gunnarAgent.ClearTargetFrame();
				Vec3 vec6 = this.HidingSpot1Position.GlobalPosition - this._gunnarAgent.Position;
				Agent gunnarAgent7 = this._gunnarAgent;
				Vec3 vec2 = this.HidingSpot1Position.GlobalPosition;
				Vec2 asVec = vec2.AsVec2;
				gunnarAgent7.SetTargetPositionAndDirection(asVec, vec6);
				this._gunnarAgent.LookDirection = vec6.NormalizedCopy();
				this._targetClimbingMachine = this._phase1EnemyShip4.ClimbingMachines.First<ClimbingMachine>();
				this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.Start;
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForTeleportingToTheHidingSpot;
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForTeleportingToTheHidingSpot:
				this.MakeGunnarClimbToDeck();
				if (this._gunnarMovementStateForClimbingShip == Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.End)
				{
					this._gunnarAgent.SetCrouchMode(true);
					this._gunnarAgent.Controller = AgentControllerType.None;
					this._gunnarAgent.SetActionChannel(0, ActionIndexCache.act_crouch_walk_idle_unarmed, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.WaitAtTheHidingSpot;
					return;
				}
				break;
			case Quest5SetPieceBattleMissionController.GunnarMovementState.TeleportToTargetPosition:
			{
				Vec3 globalPosition = this.HidingSpot1Position.GlobalPosition;
				this._gunnarAgent.TeleportToPosition(globalPosition);
				Agent gunnarAgent8 = this._gunnarAgent;
				Vec2 asVec = globalPosition.AsVec2;
				Vec3 vec2 = globalPosition - this._gunnarAgent.Position;
				gunnarAgent8.SetTargetPositionAndDirection(asVec, vec2);
				this._gunnarAgent.SetCrouchMode(true);
				this._gunnarAgent.Controller = AgentControllerType.None;
				this._gunnarAgent.SetActionChannel(0, ActionIndexCache.act_crouch_walk_idle_unarmed, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.WaitAtTheHidingSpot;
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.WaitAtTheHidingSpot:
			{
				this._gunnarAgent.SetCrouchMode(true);
				Agent gunnarAgent9 = this._gunnarAgent;
				Vec3 vec2 = this.HidingSpot1Position.GlobalPosition;
				gunnarAgent9.SetTargetPosition(vec2.AsVec2);
				this._gunnarAgent.SetActionChannel(0, ActionIndexCache.act_crouch_walk_idle_unarmed, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				if (this._stealthAgents.IsEmpty<Agent>())
				{
					this._gunnarAgent.ClearTargetFrame();
					this._gunnarAgent.SetCrouchMode(false);
					this._gunnarAgent.Controller = AgentControllerType.AI;
					this._gunnarAgent.SetActionChannel(0, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.GoToTheEscapeShip;
				}
				this.CheckIfAnEnemyIsAttackingGunnar();
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.GoToTheEscapeShip:
			{
				this._gunnarAgent.ClearTargetFrame();
				WorldPosition worldPosition = new WorldPosition(base.Mission.Scene, this.GunnarShipUsePosition.origin);
				Vec3 vec7 = this.GunnarShipUsePosition.origin - this._gunnarAgent.Position;
				this._gunnarAgent.SetScriptedPositionAndDirection(ref worldPosition, vec7.RotationX.ToRadians(), false, Agent.AIScriptedFrameFlags.None);
				this._gunnarAgent.LookDirection = vec7.NormalizedCopy();
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForReachingToTheEscapeShip;
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForReachingToTheEscapeShip:
				if ((this._phase1EnemyShip2 == null || !this.EscapeShip.GetIsThereActiveBridgeTo(this._phase1EnemyShip2)) && this.EscapeShip.Captain == this._gunnarAgent && this.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress && this._gunnarAgent.CurrentlyUsedGameObject == this.EscapeShip.ShipControllerMachine.PilotStandingPoint)
				{
					this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.UseTheEscapeShip;
					return;
				}
				break;
			case Quest5SetPieceBattleMissionController.GunnarMovementState.UseTheEscapeShip:
				this.HandleEscapeShipMovement();
				this.EscapeShip.Formation.SetControlledByAI(false, false);
				break;
			default:
				return;
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0002BF10 File Offset: 0x0002A110
		private void EnableRamp()
		{
			Mission.Current.Scene.FindEntityWithTag("ramp_holder").SetVisibilityExcludeParents(true);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0002BF2C File Offset: 0x0002A12C
		private void HandleIfGunnarFallsIntoTheWater()
		{
			if (this._gunnarAgent != null && this._gunnarAgent.IsActive())
			{
				Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState state = this.State;
				if (state != Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1StealthPhase)
				{
					if (state != Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1EscapePhase && state != Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress)
					{
						return;
					}
					if (this._gunnarFellIntoTheWaterTimer == null)
					{
						if (this._gunnarAgent.IsInWater())
						{
							this._gunnarFellIntoTheWaterTimer = new MissionTimer(10f);
							return;
						}
					}
					else if (this._gunnarFellIntoTheWaterTimer.Check(false))
					{
						Vec3 vec = this._gunnarAgent.Position - this.GunnarShipUsePosition.origin;
						if (vec.LengthSquared > 1f)
						{
							this._gunnarAgent.TeleportToPosition(this.GunnarShipUsePosition.origin);
						}
					}
				}
				else if (this._gunnarFellIntoTheWaterTimer == null)
				{
					if (this._gunnarAgent.IsInWater())
					{
						this._gunnarFellIntoTheWaterTimer = new MissionTimer(10f);
						return;
					}
				}
				else if (this._gunnarFellIntoTheWaterTimer.Check(false) && !this._stealthAgents.IsEmpty<Agent>())
				{
					Vec3 globalPosition = this.HidingSpot1Position.GlobalPosition;
					Vec3 vec = this._gunnarAgent.Position - globalPosition;
					if (vec.LengthSquared > 1f)
					{
						this._gunnarAgent.TeleportToPosition(globalPosition);
					}
					Agent gunnarAgent = this._gunnarAgent;
					Vec2 asVec = globalPosition.AsVec2;
					vec = this.GunnarShipUsePosition.origin - this._gunnarAgent.Position;
					vec = vec.NormalizedCopy();
					gunnarAgent.SetTargetPositionAndDirection(asVec, vec);
					this._gunnarAgent.SetCrouchMode(true);
					return;
				}
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0002C0B0 File Offset: 0x0002A2B0
		private void MakeGunnarClimbToDeck()
		{
			switch (this._gunnarMovementStateForClimbingShip)
			{
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.None:
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.End:
				break;
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.Start:
			{
				WorldPosition worldPosition = new WorldPosition(base.Mission.Scene, this._targetClimbingMachine.PilotStandingPoint.GameEntity.GlobalPosition);
				this._gunnarAgent.SetScriptedPosition(ref worldPosition, true, Agent.AIScriptedFrameFlags.None);
				this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.GoingToTheTargetClimbingMachine;
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.GoingToTheTargetClimbingMachine:
				if (this._gunnarAgent.Position.Distance(this._targetClimbingMachine.GameEntity.GlobalPosition) < 2.5f)
				{
					this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.TargetReached;
					return;
				}
				if (this._phase1EnemyShip4.GetIsAgentOnShip(this._gunnarAgent, false))
				{
					this._gunnarAgent.SetCrouchMode(true);
					this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.OnDeck;
					return;
				}
				this._gunnarAgent.SetTargetPosition(this._targetClimbingMachine.PilotStandingPoint.GameEntity.GlobalPosition.AsVec2);
				return;
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.TargetReached:
				if (!this._targetClimbingMachine.PilotStandingPoint.HasUser)
				{
					this._gunnarAgent.UseGameObject(this._targetClimbingMachine.PilotStandingPoint, -1);
					this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.UsingClimbingMachine;
					return;
				}
				break;
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.UsingClimbingMachine:
				if (this._gunnarAgent.Position.Distance(this._targetClimbingMachine.GameEntity.GlobalPosition) > 2.5f)
				{
					if (!this._gunnarAgent.IsUsingGameObject)
					{
						this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.GoingToTheTargetClimbingMachine;
						return;
					}
				}
				else if (this._phase1EnemyShip4.GetIsAgentOnShip(this._gunnarAgent, false))
				{
					this._gunnarAgent.SetCrouchMode(true);
					this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.OnDeck;
					return;
				}
				break;
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.OnDeck:
			{
				this._gunnarAgent.ClearTargetFrame();
				Vec3 vec = this.HidingSpot1Position.GlobalPosition - this._gunnarAgent.Position;
				Agent gunnarAgent = this._gunnarAgent;
				Vec2 asVec = this.HidingSpot1Position.GlobalPosition.AsVec2;
				gunnarAgent.SetTargetPositionAndDirection(asVec, vec);
				this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.GoToFinalTargetPoint;
				return;
			}
			case Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.GoToFinalTargetPoint:
			{
				Vec3 position = this._gunnarAgent.Position;
				Vec3 globalPosition = this.HidingSpot1Position.GlobalPosition;
				if (position.NearlyEquals(globalPosition, 1f))
				{
					this._gunnarMovementStateForClimbingShip = Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip.End;
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002C2E4 File Offset: 0x0002A4E4
		private void InitializePhase1Part1()
		{
			TeamAINavalComponent teamAI = new TeamAINavalComponent(base.Mission, base.Mission.AttackerTeam, 5f, 1f);
			base.Mission.AttackerTeam.AddTeamAI(teamAI, false);
			base.Mission.AttackerTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.AttackerTeam));
			TeamAINavalComponent teamAI2 = new TeamAINavalComponent(base.Mission, base.Mission.DefenderTeam, 5f, 1f);
			base.Mission.DefenderTeam.AddTeamAI(teamAI2, false);
			base.Mission.DefenderTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.DefenderTeam));
			this._playerShip = this.CreateShip("crusas_roundship_nested_q5", "phase_1_player_ship_sp", this._playerFormation, false, null, null, true);
			this._phase1EnemyShip1 = this.CreateShip("sturgia_heavy_ship", "phase_1_enemy_ship_1_sp_initial", this.GetAvailableEnemyFormation(), false, null, null, false);
			this._phase1EnemyShip2 = this.CreateShip("ship_lodya_storyline", "phase_1_enemy_ship_2_sp", this.GetAvailableEnemyFormation(), true, this._phase1EnemyShip2UpgradePieceList, null, false);
			this._phase1EnemyShip3 = this.CreateShip("ship_dromon_storyline", "phase_1_enemy_ship_3_sp", this.GetAvailableEnemyFormation(), true, this._escapeShipUpgradePieceList, null, false);
			this._phase1EnemyShip4 = this.CreateShip("ship_birlinn_storyline", "phase_1_enemy_ship_4_sp", this.GetAvailableEnemyFormation(), true, null, null, false);
			this._phase1EnemyShip1.SetCanBeTakenOver(false);
			this._phase1EnemyShip2.SetCanBeTakenOver(false);
			this._phase1EnemyShip3.SetCanBeTakenOver(false);
			this._phase1EnemyShip4.SetCanBeTakenOver(false);
			this._phase1EnemyShipToInteriorShipDoorEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_enemy_ship_3_to_interior_door_tag");
			this._phase1EnemyShipToInteriorShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(false);
			this.HandleStealthShipsBridgeConnections();
			base.Mission.SetMissionMode(MissionMode.Stealth, true);
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._phase1EnemyShip3.AttachmentMachines)
			{
				if (!shipAttachmentMachine.GameEntity.Parent.HasTag("bridge_a") && !shipAttachmentMachine.GameEntity.Parent.HasTag("bridge_b"))
				{
					foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
					{
						standingPoint.IsDisabledForPlayers = true;
					}
				}
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0002C578 File Offset: 0x0002A778
		private void CheckIfAnEnemyIsAttackingGunnar()
		{
			if (!this._isMissionFailPopUpTriggered)
			{
				bool flag = false;
				foreach (Agent agent in this._stealthAgents)
				{
					if (agent.IsAlarmed() && agent.Position.Distance(this._gunnarAgent.Position) < 2f)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					this.TriggerMissionFailPopup();
				}
			}
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0002C604 File Offset: 0x0002A804
		private void InitializePhase1Part2()
		{
			this._phase1PlayerShipSpawnPosition = this._playerShip.GlobalFrame.origin;
			this._phase1EnemyShip1.SetAnchor(true, false, 1f);
			this._phase1EnemyShip1.ShipOrder.SetShipStopOrder();
			this._phase1EnemyShip1.SetController(ShipControllerType.AI, true);
			this._phase1EnemyShip1.SetShipOrderActive(false);
			this._phase1EnemyShip2.SetAnchor(true, false, 1f);
			this._phase1EnemyShip2.ShipOrder.SetShipStopOrder();
			this._phase1EnemyShip2.SetController(ShipControllerType.AI, true);
			this._phase1EnemyShip2.SetShipOrderActive(false);
			this._phase1EnemyShip3.SetAnchor(true, false, 1f);
			this._phase1EnemyShip3.ShipOrder.SetShipStopOrder();
			this._phase1EnemyShip3.SetController(ShipControllerType.AI, true);
			this._phase1EnemyShip3.SetShipOrderActive(false);
			this._phase1EnemyShip4.SetAnchor(true, false, 1f);
			this._phase1EnemyShip4.ShipOrder.SetShipStopOrder();
			this._phase1EnemyShip4.SetController(ShipControllerType.AI, true);
			this._phase1EnemyShip4.SetShipOrderActive(false);
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._playerShip.AttachmentMachines)
			{
				foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
				{
					standingPoint.IsDisabledForPlayers = true;
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._phase1EnemyShip1.AttachmentMachines)
			{
				foreach (StandingPoint standingPoint2 in shipAttachmentMachine2.StandingPoints)
				{
					standingPoint2.IsDisabledForPlayers = true;
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine3 in this._phase1EnemyShip2.AttachmentMachines)
			{
				if (!shipAttachmentMachine3.GameEntity.Parent.HasTag("bridge_a") && !shipAttachmentMachine3.GameEntity.Parent.HasTag("bridge_b") && !shipAttachmentMachine3.GameEntity.Parent.HasTag("bridge_c"))
				{
					foreach (StandingPoint standingPoint3 in shipAttachmentMachine3.StandingPoints)
					{
						standingPoint3.IsDisabledForPlayers = true;
					}
				}
			}
			foreach (ClimbingMachine climbingMachine in this._phase1EnemyShip1.ClimbingMachines)
			{
				foreach (StandingPoint standingPoint4 in climbingMachine.StandingPoints)
				{
					standingPoint4.IsDisabledForPlayers = true;
				}
			}
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this.SpawnPhase1AllyTroops();
			this.SpawnPhase1EnemyTroops();
			base.Mission.PlayerTeam.SetPlayerRole(true, true);
			Agent.Main.SetClothingColor1(4279111698U);
			Agent.Main.SetClothingColor2(4279111698U);
			Agent.Main.UpdateSpawnEquipmentAndRefreshVisuals(this.GetScriptedStealthEquipment());
			this._gunnarAgent.UpdateSpawnEquipmentAndRefreshVisuals(this.GetScriptedStealthEquipment());
			this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(Agent.Main, this._playerShip, this._playerShip);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase1EnemyShip1);
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
			base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
			Mission.Current.Scene.FindEntityWithTag("phase_2_barricade").SetVisibilityExcludeParents(false);
			this.RemoveShipControlPointDescriptionOfAllEnemyShips();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0002CA58 File Offset: 0x0002AC58
		private void SpawnPhase1AllyTroops()
		{
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, Hero.MainHero.Culture.BasicTroop, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, Hero.MainHero.Culture.BasicTroop, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, Hero.MainHero.Culture.BasicTroop, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.PlayerTeam, false, null);
			this.SpawnGunnarOnShip(this._playerShip);
			this.SpawnCrusasOnShip(this._playerShip);
			this._crusasAgent.UpdateSpawnEquipmentAndRefreshVisuals(MBObjectManager.Instance.GetObject<MBEquipmentRoster>("npc_merchant_equipment_empire").DefaultEquipment);
			this._gunnarAgent.SetMortalityState(Agent.MortalityState.Immortal);
			this._playerShip.Formation.PlayerOwner = Agent.Main;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0002CBA0 File Offset: 0x0002ADA0
		private void SpawnPhase1EnemyTroops()
		{
			base.Mission.Scene.GetAllEntitiesWithScriptComponent<DynamicPatrolAreaParent>(ref this._dynamicPatrolAreas);
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("sea_hound_captivity");
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase1EnemyShip1, 7);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase1EnemyShip2, 6);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase1EnemyShip3, 100);
			Vec2 asVec;
			foreach (GameEntity gameEntity in this._dynamicPatrolAreas)
			{
				if (!gameEntity.GetFirstScriptOfType<DynamicPatrolAreaParent>().IsDisabled)
				{
					IEnumerable<GameEntity> children = gameEntity.GetChildren();
					bool flag = false;
					MissionShip shipOfDynamicPartolArea = this.GetShipOfDynamicPartolArea(gameEntity);
					foreach (GameEntity gameEntity2 in children)
					{
						PatrolPoint firstScriptOfType = gameEntity2.GetChild(0).GetFirstScriptOfType<PatrolPoint>();
						shipOfDynamicPartolArea.Formation.JoinDetachment(gameEntity2.GetFirstScriptOfType<UsablePlace>());
						if (firstScriptOfType != null && !flag && !firstScriptOfType.IsDisabled && !string.IsNullOrEmpty(firstScriptOfType.SpawnGroupTag))
						{
							Equipment equipment = @object.BattleEquipments.GetRandomElementInefficiently<Equipment>().Clone(false);
							for (int i = 0; i < 12; i++)
							{
								if ((i == 0 || i == 1 || i == 2 || i == 3 || i == 4) && !equipment[i].IsEmpty && equipment[i].Item.WeaponComponent != null && equipment[i].Item.WeaponComponent.PrimaryWeapon.IsShield)
								{
									equipment[i] = EquipmentElement.Invalid;
								}
							}
							AgentBuildData agentBuildData = new AgentBuildData(@object).TroopOrigin(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam).InitialPosition(gameEntity2.GetGlobalFrame().origin);
							asVec = gameEntity2.GetGlobalFrame().rotation.f.AsVec2;
							AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(asVec).NoHorses(true).NoWeapons(false).Equipment(equipment);
							Agent agent = base.Mission.SpawnAgent(agentBuildData2, false, null, null);
							MBActionSet actionSet = MBGlobals.GetActionSet("as_human_hideout_bandit");
							AnimationSystemData animationSystemData = agentBuildData2.AgentMonster.FillAnimationSystemData(actionSet, @object.GetStepSize(), false);
							agent.SetActionSet(ref animationSystemData);
							AgentFlag agentFlags = agent.GetAgentFlags();
							agent.SetAgentFlags(agentFlags | AgentFlag.CanGetAlarmed);
							AgentNavigator agentNavigator = agent.GetComponent<CampaignAgentComponent>().CreateAgentNavigator();
							agentNavigator.AddBehaviorGroup<AlarmedBehaviorGroup>().AddBehavior<CautiousBehavior>();
							agentNavigator.AddBehaviorGroup<DailyBehaviorGroup>().AddBehavior<PatrolAgentBehavior>().SetDynamicPatrolArea(gameEntity);
							this._stealthAgents.Add(agent);
							flag = true;
						}
					}
				}
			}
			MatrixFrame globalFrame = this._phase1EnemyShip1.ShipControllerMachine.PilotStandingPoint.GameEntity.GetGlobalFrame();
			AgentBuildData agentBuildData3 = new AgentBuildData(this._slaveTraderCharacter).TroopOrigin(new SimpleAgentOrigin(this._slaveTraderCharacter, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam).InitialPosition(globalFrame.origin);
			asVec = globalFrame.rotation.f.AsVec2;
			AgentBuildData agentBuildData4 = agentBuildData3.InitialDirection(asVec).NoHorses(true).NoWeapons(false);
			this._slaveTraderAgent = base.Mission.SpawnAgent(agentBuildData4, false, null, null);
			this._navalAgentsLogic.AddAgentToShip(this._slaveTraderAgent, this._phase1EnemyShip1);
			MBActionSet actionSet2 = MBGlobals.GetActionSet("as_human_hideout_bandit");
			AnimationSystemData animationSystemData2 = agentBuildData4.AgentMonster.FillAnimationSystemData(actionSet2, @object.GetStepSize(), false);
			this._slaveTraderAgent.SetActionSet(ref animationSystemData2);
			this._slaveTraderAgent.SetAgentFlags(this._slaveTraderAgent.GetAgentFlags() & ~(AgentFlag.CanAttack | AgentFlag.CanDefend | AgentFlag.CanGetAlarmed));
			Queue<MatrixFrame> queue = new Queue<MatrixFrame>();
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._phase1EnemyShip1.AttachmentPointMachines)
			{
				queue.Enqueue(shipAttachmentPointMachine.StandingPoints.First<StandingPoint>().GameEntity.GetGlobalFrame());
			}
			for (int j = 0; j < this._slaveTraderShipOarsmen.Length; j++)
			{
				MatrixFrame matrixFrame = queue.Dequeue();
				AgentBuildData agentBuildData5 = new AgentBuildData(this._slaveTraderCharacter).TroopOrigin(new SimpleAgentOrigin(this._slaveTraderCharacter, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam).InitialPosition(matrixFrame.origin);
				asVec = matrixFrame.rotation.f.AsVec2;
				AgentBuildData agentBuildData6 = agentBuildData5.InitialDirection(asVec).NoHorses(true).NoWeapons(false);
				Agent agent2 = base.Mission.SpawnAgent(agentBuildData6, false, null, null);
				this._slaveTraderShipOarsmen[j] = agent2;
				this._navalAgentsLogic.AddAgentToShip(agent2, this._phase1EnemyShip1);
				agent2.SetActionSet(ref animationSystemData2);
				agent2.SetAgentFlags(agent2.GetAgentFlags() & ~(AgentFlag.CanAttack | AgentFlag.CanDefend | AgentFlag.CanGetAlarmed));
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0002D110 File Offset: 0x0002B310
		private void DisableSlaveTraderShipAgents()
		{
			this._slaveTraderAgent.SetTeam(Team.Invalid, true);
			for (int i = 0; i < this._slaveTraderShipOarsmen.Length; i++)
			{
				this._slaveTraderShipOarsmen[i].SetTeam(Team.Invalid, true);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0002D154 File Offset: 0x0002B354
		private MissionShip GetShipOfDynamicPartolArea(GameEntity dynamicPatrolArea)
		{
			if (dynamicPatrolArea.Parent.Parent.Name.Equals(this._phase1EnemyShip2.MissionShipObject.Prefab))
			{
				return this._phase1EnemyShip2;
			}
			if (dynamicPatrolArea.Parent.Parent.Name.Equals(this._phase1EnemyShip3.MissionShipObject.Prefab))
			{
				return this._phase1EnemyShip3;
			}
			if (dynamicPatrolArea.Parent.Parent.Name.Equals(this._phase1EnemyShip4.MissionShipObject.Prefab))
			{
				return this._phase1EnemyShip4;
			}
			return null;
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0002D1EC File Offset: 0x0002B3EC
		private void HandleStealthShipsBridgeConnections()
		{
			if (this._phase1EnemyShip2 != null && this._phase1EnemyShip3 != null && this._phase1EnemyShip4 != null && !this._talkedWithSister)
			{
				this._phase1EnemyShip3.TryToMaintainConnectionToAnotherShip(this._phase1EnemyShip2, true, true);
				this._phase1EnemyShip4.TryToMaintainConnectionToAnotherShip(this._phase1EnemyShip2, true, true);
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0002D23F File Offset: 0x0002B43F
		private void HandleEscapeShipInteriorDoorUsage()
		{
			this._phase1EnemyShipToInteriorShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(this._stealthAgents.IsEmpty<Agent>());
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0002D25C File Offset: 0x0002B45C
		private void OnPlayerShipReachedApproachDistance()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1SwimmingPhase;
			this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.GoToInitialJumpingPosition;
			if (Agent.Main.IsUsingGameObject)
			{
				Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			Agent crusasAgent = this._crusasAgent;
			if (crusasAgent != null && crusasAgent.IsUsingGameObject)
			{
				this._crusasAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			Agent slaveTraderAgent = this._slaveTraderAgent;
			if (slaveTraderAgent != null && slaveTraderAgent.IsUsingGameObject)
			{
				this._slaveTraderAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			this._playerShip.SetCustomSailSetting(true, SailInput.Raised);
			this._playerShip.ShipOrder.SetShipStopOrder();
			this._playerShip.SetAnchor(true, false, 1f);
			this.CalculateBuySlaveConversationPoint();
			this._crusasAgent.ClearTargetFrame();
			this._slaveTraderAgent.ClearTargetFrame();
			WorldPosition worldPosition = new WorldPosition(base.Mission.Scene, this._crusasConversationPointFrame.GetGlobalFrame().origin);
			float scriptedDirection = (this._crusasConversationPointFrame.GetGlobalFrame().origin - this._crusasAgent.Position).RotationX.ToRadians();
			this._crusasAgent.SetScriptedPositionAndDirection(ref worldPosition, scriptedDirection, true, Agent.AIScriptedFrameFlags.None);
			WorldPosition worldPosition2 = new WorldPosition(base.Mission.Scene, this._slaveTraderConversationPointFrame.GetGlobalFrame().origin);
			float scriptedDirection2 = (this._slaveTraderConversationPointFrame.GetGlobalFrame().origin - this._slaveTraderAgent.Position).RotationX.ToRadians();
			this._slaveTraderAgent.SetScriptedPositionAndDirection(ref worldPosition2, scriptedDirection2, false, Agent.AIScriptedFrameFlags.None);
			this._crusasAgent.SetLookAgent(this._slaveTraderAgent);
			this._slaveTraderAgent.SetLookAgent(this._crusasAgent);
			this.MakeShipOarsInvisible(this._playerShip);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0002D40C File Offset: 0x0002B60C
		private void InitializeStealthPhasePart1()
		{
			if (this._playerShip == null)
			{
				this._isCheckpointInitialize = true;
				TeamAINavalComponent teamAI = new TeamAINavalComponent(base.Mission, base.Mission.AttackerTeam, 5f, 1f);
				base.Mission.AttackerTeam.AddTeamAI(teamAI, false);
				base.Mission.AttackerTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.AttackerTeam));
				TeamAINavalComponent teamAI2 = new TeamAINavalComponent(base.Mission, base.Mission.DefenderTeam, 5f, 1f);
				base.Mission.DefenderTeam.AddTeamAI(teamAI2, false);
				base.Mission.DefenderTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.DefenderTeam));
				this._playerShip = this.CreateShip("crusas_roundship_nested_q5", "phase_1_player_ship_sp", this._playerFormation, false, null, null, true);
				this._phase1EnemyShip1 = this.CreateShip("sturgia_heavy_ship", "phase_1_enemy_ship_1_sp", this.GetAvailableEnemyFormation(), true, null, null, false);
				this._phase1EnemyShip2 = this.CreateShip("ship_lodya_storyline", "phase_1_enemy_ship_2_sp", this.GetAvailableEnemyFormation(), true, this._phase1EnemyShip2UpgradePieceList, null, false);
				this._phase1EnemyShip3 = this.CreateShip("ship_dromon_storyline", "phase_1_enemy_ship_3_sp", this.GetAvailableEnemyFormation(), true, this._escapeShipUpgradePieceList, null, false);
				this._phase1EnemyShip4 = this.CreateShip("ship_birlinn_storyline", "phase_1_enemy_ship_4_sp", this.GetAvailableEnemyFormation(), true, null, null, false);
				this._phase1EnemyShip1.SetCanBeTakenOver(false);
				this._phase1EnemyShip2.SetCanBeTakenOver(false);
				this._phase1EnemyShip3.SetCanBeTakenOver(false);
				this._phase1EnemyShip4.SetCanBeTakenOver(false);
				this._phase1EnemyShipToInteriorShipDoorEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_enemy_ship_3_to_interior_door_tag");
				this._phase1EnemyShipToInteriorShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(false);
				this.HandleStealthShipsBridgeConnections();
				base.Mission.SetMissionMode(MissionMode.Stealth, true);
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0002D5EC File Offset: 0x0002B7EC
		private void InitializeStealthPhasePart2()
		{
			if (this._isCheckpointInitialize)
			{
				this._phase1EnemyShip1.SetAnchor(true, false, 1f);
				this._phase1EnemyShip1.ShipOrder.SetShipStopOrder();
				this._phase1EnemyShip1.SetController(ShipControllerType.AI, true);
				this._phase1EnemyShip1.SetShipOrderActive(false);
				this._phase1EnemyShip2.SetAnchor(true, false, 1f);
				this._phase1EnemyShip2.ShipOrder.SetShipStopOrder();
				this._phase1EnemyShip2.SetController(ShipControllerType.AI, true);
				this._phase1EnemyShip2.SetShipOrderActive(false);
				this._phase1EnemyShip3.SetAnchor(true, false, 1f);
				this._phase1EnemyShip3.ShipOrder.SetShipStopOrder();
				this._phase1EnemyShip3.SetController(ShipControllerType.AI, true);
				this._phase1EnemyShip3.SetShipOrderActive(false);
				this._phase1EnemyShip4.SetAnchor(true, false, 1f);
				this._phase1EnemyShip4.ShipOrder.SetShipStopOrder();
				this._phase1EnemyShip4.SetController(ShipControllerType.AI, true);
				this._phase1EnemyShip4.SetShipOrderActive(false);
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._phase1EnemyShip1.AttachmentMachines)
				{
					foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
					{
						standingPoint.IsDisabledForPlayers = true;
					}
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._phase1EnemyShip2.AttachmentMachines)
				{
					if (!shipAttachmentMachine2.GameEntity.Parent.HasTag("bridge_a") && !shipAttachmentMachine2.GameEntity.Parent.HasTag("bridge_b") && !shipAttachmentMachine2.GameEntity.Parent.HasTag("bridge_c"))
					{
						foreach (StandingPoint standingPoint2 in shipAttachmentMachine2.StandingPoints)
						{
							standingPoint2.IsDisabledForPlayers = true;
						}
					}
				}
				foreach (ClimbingMachine climbingMachine in this._phase1EnemyShip1.ClimbingMachines)
				{
					foreach (StandingPoint standingPoint3 in climbingMachine.StandingPoints)
					{
						standingPoint3.IsDisabledForPlayers = true;
					}
				}
				base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
				this.SpawnPhase1AllyTroops();
				this.SpawnPhase1EnemyTroops();
				base.Mission.PlayerTeam.SetPlayerRole(true, true);
				this._playerShip.Formation.PlayerOwner = Agent.Main;
				Agent.Main.SetClothingColor1(4279111698U);
				Agent.Main.SetClothingColor2(4279111698U);
				Agent.Main.UpdateSpawnEquipmentAndRefreshVisuals(this.GetScriptedStealthEquipment());
				this._gunnarAgent.UpdateSpawnEquipmentAndRefreshVisuals(this.GetScriptedStealthEquipment());
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.TeleportToTargetPosition;
				this.HandleGunnarMovement();
				GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("sp_player_stealth_checkpoint");
				Agent.Main.TeleportToPosition(gameEntity.GlobalPosition);
				Mission.Current.Scene.FindEntityWithTag("phase_2_barricade").SetVisibilityExcludeParents(false);
				this._isCheckpointInitialize = false;
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.ClearGuards;
				Agent.Main.SetCrouchMode(true);
				this.RemoveShipControlPointDescriptionOfAllEnemyShips();
			}
			foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
			{
				CampaignInformationManager.ClearDialogNotification(handle, true);
			}
			this._dialogNotificationHandleCache.Clear();
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0002DA0C File Offset: 0x0002BC0C
		private void MovePhase1EnemyShip1ToItsTargetPoint()
		{
			MatrixFrame globalFrame = this._phase1EnemyShip1TargetEntity.GetGlobalFrame();
			if (globalFrame.origin.Distance(this._phase1EnemyShip1.GlobalFrame.origin) <= 2f)
			{
				this._phase1EnemyShip1.ShipOrder.SetShipStopOrder();
				this._phase1EnemyShip1.SetAnchor(true, false, 1f);
				globalFrame = this._phase1EnemyShip1TargetEntity.GetGlobalFrame();
				Vec2 asVec = globalFrame.origin.AsVec2;
				Vec2 vec = (this._phase1EnemyShip1TargetEntity.GetGlobalFrame().origin - this._phase1EnemyShip1InitialSpawnEntity.GetGlobalFrame().origin).AsVec2.Normalized();
				this._phase1EnemyShip1.SetAnchorFrame(asVec, vec, 1f);
				this._phase1EnemyShip1.ShipOrder.SetOrderOarsmenLevel(0);
				return;
			}
			globalFrame = this._phase1EnemyShip1TargetEntity.GetGlobalFrame();
			Vec2 asVec2 = globalFrame.origin.AsVec2;
			Vec2 vec2 = (this._phase1EnemyShip1TargetEntity.GetGlobalFrame().origin - this._phase1EnemyShip1InitialSpawnEntity.GetGlobalFrame().origin).AsVec2.Normalized();
			this._phase1EnemyShip1.ShipOrder.SetShipMovementOrder(asVec2, vec2);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0002DB4C File Offset: 0x0002BD4C
		private void InitializeShipInteriorPhase()
		{
			Mission.Current.Scene.SetAtmosphereWithName("TOD_01_00_SemiCloudy");
			base.Mission.GetMissionBehavior<MissionConversationLogic>().DisableStartConversation(true);
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_interior_player_sp");
			GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("phase_1_interior_sister_sp");
			Agent.Main.TeleportToPosition(gameEntity.GlobalPosition);
			Vec3 globalPosition = gameEntity2.GlobalPosition;
			Vec2 asVec = gameEntity2.GetGlobalFrame().rotation.f.AsVec2;
			Equipment equipment = StoryModeHeroes.LittleSister.CivilianEquipment.Clone(false);
			for (int i = 0; i < 5; i++)
			{
				equipment[i] = EquipmentElement.Invalid;
			}
			equipment[5] = EquipmentElement.Invalid;
			equipment[9] = EquipmentElement.Invalid;
			StoryModeHeroes.LittleSister.HitPoints = StoryModeHeroes.LittleSister.WoundedHealthLimit - 1;
			AgentBuildData agentBuildData = new AgentBuildData(StoryModeHeroes.LittleSister.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, StoryModeHeroes.LittleSister.CharacterObject, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerTeam).InitialPosition(globalPosition).InitialDirection(asVec).Equipment(equipment).NoHorses(true).NoWeapons(false);
			this.SisterAgent = Mission.Current.SpawnAgent(agentBuildData, false, null, null);
			this.SisterAgent.SetMortalityState(Agent.MortalityState.Immortal);
			this._mainAgentEquipmentCopyForInteriorMission = Agent.Main.SpawnEquipment.Clone(false);
			Equipment equipment2 = Agent.Main.SpawnEquipment.Clone(false);
			for (int j = 0; j < 12; j++)
			{
				if (j == 0 || j == 1 || j == 2 || j == 3 || j == 4)
				{
					equipment2[j] = EquipmentElement.Invalid;
				}
			}
			Agent.Main.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.Instant);
			Agent.Main.UpdateSpawnEquipmentAndRefreshVisuals(equipment2);
			this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.TalkSister;
			Mission.Current.SetMissionMode(MissionMode.StartUp, false);
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeIn;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0002DD50 File Offset: 0x0002BF50
		private void InitializeGoBackToShip()
		{
			if (this._stealthAgents.IsEmpty<Agent>())
			{
				this._gunnarAgent.TeleportToPosition(this.GunnarShipUsePosition.origin);
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.WaitForReachingToTheEscapeShip;
			}
			Mission.Current.Scene.SetAtmosphereWithName("TOD_naval_03_00_sunset");
			base.Mission.GetMissionBehavior<MissionConversationLogic>().DisableStartConversation(true);
			this.SisterAgent.SetMortalityState(Agent.MortalityState.Mortal);
			this.SisterAgent.FadeOut(true, false);
			Agent.Main.TeleportToPosition(this._phase1EnemyShipToInteriorShipDoorEntity.GlobalPosition);
			Mission.Current.Scene.FindEntityWithTag("phase_2_barricade").SetVisibilityExcludeParents(true);
			base.Mission.SetMissionMode(MissionMode.Stealth, false);
			Agent.Main.UpdateSpawnEquipmentAndRefreshVisuals(this._mainAgentEquipmentCopyForInteriorMission);
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeIn;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0002DE1A File Offset: 0x0002C01A
		public void GetIntendedMainAgentDirectionForPhase1InteriorTeleport(out Vec3 mainAgentDirection)
		{
			mainAgentDirection = this.SisterAgent.Position - Agent.Main.Position;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0002DE3C File Offset: 0x0002C03C
		public void GetIntendedMainAgentDirectionForPhase1EscapeShipTeleport(out Vec3 mainAgentDirection)
		{
			mainAgentDirection = Agent.Main.Position - this._gunnarAgent.Position;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0002DE5E File Offset: 0x0002C05E
		public void TriggerPhase1InitializeShipInteriorPhase()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1InitializeShipInteriorPhase;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0002DE68 File Offset: 0x0002C068
		public void CompletePhase1GoToShipInteriorTransition()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ShipInteriorPhase;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0002DE72 File Offset: 0x0002C072
		public void TriggerPhase1InitializeGoBackToShipPhase()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1InitializeGoBackToShip;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0002DE7C File Offset: 0x0002C07C
		public void CompletePhase1InitializeGoBackToShipTransition()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1EscapePhase;
			this.HandlePlayersBridgeAndControlPointUsagesForPhase1EscapePhase();
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0002DE8C File Offset: 0x0002C08C
		public void SetTalkedWithSister()
		{
			this._talkedWithSister = true;
			this.DeactivateObjectiveIfItIsActive(this._talkWithYourSisterObjective);
			base.Mission.GetMissionBehavior<MissionConversationLogic>().DisableStartConversation(true);
			this.Phase1InteriorCameraSisterEntity = null;
			this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.ReturnToDeck;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0002DEC4 File Offset: 0x0002C0C4
		private void CalculateBuySlaveConversationPoint()
		{
			float num = float.MaxValue;
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._playerShip.AttachmentPointMachines)
			{
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in this._phase1EnemyShip1.AttachmentPointMachines)
				{
					float num2 = shipAttachmentPointMachine.GameEntity.GetGlobalFrame().origin.Distance(shipAttachmentPointMachine2.GameEntity.GetGlobalFrame().origin);
					if (num > num2)
					{
						this._crusasConversationPointFrame = shipAttachmentPointMachine.GameEntity;
						this._slaveTraderConversationPointFrame = shipAttachmentPointMachine2.GameEntity;
						num = num2;
					}
				}
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0002DFB8 File Offset: 0x0002C1B8
		private void AddConversationSounds()
		{
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=kAAkgKFB}Ahoy! Who approaches?", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=61hcBa4X}I am Crusas Salautas. I seek Purig of Agilting.", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Prusas.CharacterObject));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=JAtDE00L}This is his ship, but he's away. Should be back shortly, though - we signalled him. Keep your distance for now.", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=JPVD5sfc}I am one of Purig's longtime customers, and I am in a bit of a hurry. I made arrangements weeks ago to buy his merchandise. How long is Purig going to be? Can I come aboard?", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Prusas.CharacterObject));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=MNnk6LAa}You'll need to be patient, friend. Purig's instructions were to let no one aboard. But he won't be long. He's just offshore, out looking for prey.", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=wJZTakoT}How many do you have to sell?", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Prusas.CharacterObject));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=4Z7a0Kre}Several score, all in good health. We've been feeding them well, sparing no expense. We take pride in our work.", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=XEbbugis}That's fine, but I was expecting more.", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Prusas.CharacterObject));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=AXz58qHq}You're not the only buyer, my friend! Mines, buildings, repairs... Even on the mainland, mix a handful of our fellows in with some convicts or war captives, and who's to notice?", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=Zu3lj2s1}So... Can we talk price?", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Prusas.CharacterObject));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=aYmx5ODE}You'll need to wait for our master to return before you start bargaining. Don't push your friendship with Purig too much, though - he's got expensive tastes. He likes to see the envy in other men's eyes when the sun sparkles off his fine golden helm.", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=dndcy626}I don't like just to sit here idly. Maybe I can come aboard and inspect some of the captives? I can conclude the deal more quickly when your master arrives, and let him get back to his hunting.", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Prusas.CharacterObject));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=ediTKoqo}My instructions were clear. No one aboard the ship.", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=csvVz5f2}The air is stifling. I hope you've been letting the captives up on deck? No signs of disease?", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Prusas.CharacterObject));
			this._conversationSounds.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=aKq3AMpG}If you think they're sick you're welcome not to buy any.", null), MBInformationManager.NotificationPriority.Medium, this._slaveTraderCharacter));
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0002E1E0 File Offset: 0x0002C3E0
		private void CheckAndPlayCrusasAndSlaveTraderConversationSound()
		{
			if (this._crusasAndSeaHoundMovedToTheConversationPoints)
			{
				if (Agent.Main.Position.Distance(this._playerShip.GetCaptainSpawnGlobalFrame().origin) >= 30f)
				{
					foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
					{
						CampaignInformationManager.ClearDialogNotification(handle, true);
					}
					this._dialogNotificationHandleCache.Clear();
					return;
				}
				if (!this._conversationSounds.IsEmpty<Quest5SetPieceBattleMissionController.ConversationSound>())
				{
					Quest5SetPieceBattleMissionController.ConversationSound conversationSound = this._conversationSounds.Dequeue();
					MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(conversationSound.Line, conversationSound.Character, null, 0, conversationSound.Priority);
					this._dialogNotificationHandleCache.Add(item);
					return;
				}
			}
			else
			{
				Vec2 asVec = this._crusasAgent.Position.AsVec2;
				MatrixFrame globalFrame = this._crusasConversationPointFrame.GetGlobalFrame();
				if (asVec.NearlyEquals(globalFrame.origin.AsVec2, 3f))
				{
					asVec = this._slaveTraderAgent.Position.AsVec2;
					globalFrame = this._slaveTraderConversationPointFrame.GetGlobalFrame();
					if (asVec.NearlyEquals(globalFrame.origin.AsVec2, 3f))
					{
						this._crusasAndSeaHoundMovedToTheConversationPoints = true;
						return;
					}
				}
				WorldPosition worldPosition = new WorldPosition(base.Mission.Scene, this._crusasConversationPointFrame.GetGlobalFrame().origin);
				Vec3 vec = this._crusasConversationPointFrame.GetGlobalFrame().origin - this._crusasAgent.Position;
				this._crusasAgent.SetScriptedPositionAndDirection(ref worldPosition, vec.RotationX.ToRadians(), true, Agent.AIScriptedFrameFlags.None);
				WorldPosition worldPosition2 = new WorldPosition(base.Mission.Scene, this._slaveTraderConversationPointFrame.GetGlobalFrame().origin);
				float scriptedDirection = (this._slaveTraderConversationPointFrame.GetGlobalFrame().origin - this._slaveTraderAgent.Position).RotationX.ToRadians();
				this._slaveTraderAgent.SetScriptedPositionAndDirection(ref worldPosition2, scriptedDirection, true, Agent.AIScriptedFrameFlags.None);
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0002E3F8 File Offset: 0x0002C5F8
		private Equipment GetScriptedStealthEquipment()
		{
			Equipment equipment = MBObjectManager.Instance.GetObject<MBEquipmentRoster>("naval_storyline_quest5_stealth_set").DefaultEquipment.Clone(false);
			if (equipment == null)
			{
				equipment = Campaign.Current.DefaultStealthEquipment.Clone(false);
				for (int i = 0; i < 12; i++)
				{
					if (i == 5)
					{
						ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("assassin_hood");
						if (@object != null)
						{
							equipment[i] = new EquipmentElement(@object, null, null, false);
						}
					}
					else if (i == 9)
					{
						ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("assassin_shoulder");
						if (object2 != null)
						{
							equipment[i] = new EquipmentElement(object2, null, null, false);
						}
					}
					else if (i == 6)
					{
						ItemObject object3 = MBObjectManager.Instance.GetObject<ItemObject>("assassin_armor");
						if (object3 != null)
						{
							equipment[i] = new EquipmentElement(object3, null, null, false);
						}
					}
					else if (i == 7)
					{
						ItemObject object4 = MBObjectManager.Instance.GetObject<ItemObject>("assassin_boot");
						if (object4 != null)
						{
							equipment[i] = new EquipmentElement(object4, null, null, false);
						}
					}
					if ((i == 0 || i == 1 || i == 2 || i == 3 || i == 4) && !equipment[i].IsEmpty && equipment[i].Item.WeaponComponent != null && equipment[i].Item.WeaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.Stone)
					{
						equipment[i] = EquipmentElement.Invalid;
					}
				}
			}
			return equipment;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0002E568 File Offset: 0x0002C768
		private void HandleEscapeShipCutLoose()
		{
			if (this._escapeShipCutLooseTimer != null && this._escapeShipCutLooseTimer.Check(false))
			{
				this._escapeShipCutLooseTimer = null;
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._phase1EnemyShip3.AttachmentMachines)
				{
					if (shipAttachmentMachine.IsShipAttachmentMachineBridged())
					{
						shipAttachmentMachine.DisconnectAttachment();
					}
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._phase1EnemyShip2.AttachmentMachines)
				{
					if (shipAttachmentMachine2.IsShipAttachmentMachineBridged() && shipAttachmentMachine2.CurrentAttachment.AttachmentTarget.OwnerShip == this._phase1EnemyShip3)
					{
						shipAttachmentMachine2.DisconnectAttachment();
					}
				}
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0002E650 File Offset: 0x0002C850
		public bool ShouldTeleportPlayerBetweenTargetPositionAndHidingSpot()
		{
			if (Agent.Main != null && Agent.Main.IsActive() && !Agent.Main.IsInWater())
			{
				return false;
			}
			if (this._allowedSwimRadiusCheckTimer == null)
			{
				this._allowedSwimRadiusCheckTimer = new MissionTimer(5f);
			}
			else if (Agent.Main != null && Agent.Main.IsActive() && this._allowedSwimRadiusCheckTimer.Check(false))
			{
				this._allowedSwimRadiusCheckTimer.Reset();
				if (Agent.Main.Position.Distance(this.HidingSpot1Position.GlobalPosition) > 200f)
				{
					MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(new TextObject("{=4O6feRM9}Hey! Over here! Let's not get separated.", null), NavalStorylineData.Gunnar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
					this._dialogNotificationHandleCache.Add(item);
					return true;
				}
				if (Agent.Main.Position.Distance(this._phase1EnemyShip1.GameEntity.GlobalPosition) < 25f)
				{
					MBInformationManager.DialogNotificationHandle item2 = CampaignInformationManager.AddDialogLine(new TextObject("{=y0EgxaLN}Keep away from those lookouts!", null), NavalStorylineData.Gunnar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
					this._dialogNotificationHandleCache.Add(item2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0002E77C File Offset: 0x0002C97C
		public void TeleportPlayerBetweenTargetPositionAndHidingSpot(out Vec3 mainAgentDirection)
		{
			mainAgentDirection = Agent.Main.LookDirection;
			if (this.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip)
			{
				StandingPoint pilotStandingPoint = this._playerShip.ShipControllerMachine.PilotStandingPoint;
				Agent.Main.TeleportToPosition(pilotStandingPoint.GameEntity.GlobalPosition);
				Agent.Main.HandleStartUsingAction(pilotStandingPoint, -1);
				return;
			}
			Vec3 vec = (this._approachPointEntity.GlobalPosition + this.HidingSpot1Position.GlobalPosition) * 0.5f;
			mainAgentDirection = (this.HidingSpot1Position.GlobalPosition - vec).NormalizedCopy();
			Agent.Main.TeleportToPosition(vec);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0002E828 File Offset: 0x0002CA28
		public bool ShouldTeleportPlayerShipToStartingPosition()
		{
			if (this._playerShip != null)
			{
				MatrixFrame globalFrame = this._playerShip.GlobalFrame;
				if (globalFrame.origin.NearlyEquals(this._phase1PlayerShipSpawnPosition, 2f))
				{
					return false;
				}
				if (this._lastCachedPlayerShipDistanceToTargetApproachPoint.ApproximatelyEqualsTo(0f, 1E-05f))
				{
					globalFrame = this._playerShip.GlobalFrame;
					this._lastCachedPlayerShipDistanceToTargetApproachPoint = globalFrame.origin.Distance(this._approachPointEntity.GlobalPosition);
					this._playerShipsTargetApproachPointDistanceCheckTimer = new MissionTimer(6f);
				}
				else
				{
					MissionTimer playerShipsTargetApproachPointDistanceCheckTimer = this._playerShipsTargetApproachPointDistanceCheckTimer;
					if (playerShipsTargetApproachPointDistanceCheckTimer != null && playerShipsTargetApproachPointDistanceCheckTimer.Check(false))
					{
						globalFrame = this._playerShip.GlobalFrame;
						float num = globalFrame.origin.Distance(this._approachPointEntity.GlobalPosition);
						if (num > this._lastCachedPlayerShipDistanceToTargetApproachPoint)
						{
							this._lastCachedPlayerShipDistanceToTargetApproachPoint = 0f;
							this._playerShipsTargetApproachPointDistanceCheckTimer = null;
							return true;
						}
						this._lastCachedPlayerShipDistanceToTargetApproachPoint = num;
					}
				}
			}
			return false;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0002E918 File Offset: 0x0002CB18
		public void TeleportPlayerShipToStartingPosition(out Vec3 mainAgentDirection)
		{
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("phase_1_player_ship_sp");
			this._navalShipsLogic.TeleportShip(this._playerShip, gameEntity.GetGlobalFrame(), true, false, true);
			mainAgentDirection = Agent.Main.LookDirection;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0002E968 File Offset: 0x0002CB68
		public Vec3 CalculateMissionStartDirection()
		{
			return (this._approachPointEntity.GetGlobalFrame().origin - Agent.Main.Frame.origin).NormalizedCopy();
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0002E9A4 File Offset: 0x0002CBA4
		private void HandlePlayersBridgeAndControlPointUsagesForPhase1GoToEnemyShip()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				if (missionShip != this._playerShip)
				{
					foreach (ClimbingMachine climbingMachine in missionShip.ClimbingMachines)
					{
						foreach (StandingPoint standingPoint in climbingMachine.StandingPoints)
						{
							standingPoint.IsDisabledForPlayers = true;
						}
					}
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine in missionShip.AttachmentMachines)
				{
					foreach (StandingPoint standingPoint2 in shipAttachmentMachine.StandingPoints)
					{
						standingPoint2.IsDisabledForPlayers = true;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in missionShip.AttachmentPointMachines)
				{
					foreach (StandingPoint standingPoint3 in shipAttachmentPointMachine.StandingPoints)
					{
						standingPoint3.IsDisabledForPlayers = true;
					}
				}
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0002EBC8 File Offset: 0x0002CDC8
		private void HandlePlayersBridgeAndControlPointUsagesForPhase1SwimmingAndStealthPhase()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				if (missionShip != this._phase1EnemyShip4)
				{
					using (List<ClimbingMachine>.Enumerator enumerator2 = missionShip.ClimbingMachines.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							ClimbingMachine climbingMachine = enumerator2.Current;
							foreach (StandingPoint standingPoint in climbingMachine.StandingPoints)
							{
								standingPoint.IsDisabledForPlayers = true;
							}
						}
						goto IL_E9;
					}
					goto IL_88;
				}
				goto IL_88;
				IL_E9:
				foreach (ShipAttachmentMachine shipAttachmentMachine in missionShip.AttachmentMachines)
				{
					foreach (StandingPoint standingPoint2 in shipAttachmentMachine.StandingPoints)
					{
						standingPoint2.IsDisabledForPlayers = true;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in missionShip.AttachmentPointMachines)
				{
					foreach (StandingPoint standingPoint3 in shipAttachmentPointMachine.StandingPoints)
					{
						standingPoint3.IsDisabledForPlayers = true;
					}
				}
				continue;
				IL_88:
				foreach (ClimbingMachine climbingMachine2 in missionShip.ClimbingMachines)
				{
					foreach (StandingPoint standingPoint4 in climbingMachine2.StandingPoints)
					{
						standingPoint4.IsDisabledForPlayers = false;
					}
				}
				goto IL_E9;
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0002EE7C File Offset: 0x0002D07C
		private void HandlePlayersBridgeAndControlPointUsagesForPhase1EscapePhase()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				foreach (ClimbingMachine climbingMachine in missionShip.ClimbingMachines)
				{
					foreach (StandingPoint standingPoint in climbingMachine.StandingPoints)
					{
						standingPoint.IsDisabledForPlayers = false;
					}
				}
				if (missionShip != this._phase1EnemyShip3)
				{
					foreach (ShipAttachmentMachine shipAttachmentMachine in missionShip.AttachmentMachines)
					{
						foreach (StandingPoint standingPoint2 in shipAttachmentMachine.StandingPoints)
						{
							standingPoint2.IsDisabledForPlayers = true;
						}
					}
					using (List<ShipAttachmentPointMachine>.Enumerator enumerator5 = missionShip.AttachmentPointMachines.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							ShipAttachmentPointMachine shipAttachmentPointMachine = enumerator5.Current;
							foreach (StandingPoint standingPoint3 in shipAttachmentPointMachine.StandingPoints)
							{
								standingPoint3.IsDisabledForPlayers = true;
							}
						}
						continue;
					}
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine2 in missionShip.AttachmentMachines)
				{
					if (shipAttachmentMachine2.CurrentAttachment == null)
					{
						using (List<StandingPoint>.Enumerator enumerator3 = shipAttachmentMachine2.StandingPoints.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								StandingPoint standingPoint4 = enumerator3.Current;
								standingPoint4.IsDisabledForPlayers = true;
							}
							continue;
						}
					}
					foreach (StandingPoint standingPoint5 in shipAttachmentMachine2.StandingPoints)
					{
						standingPoint5.IsDisabledForPlayers = false;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in missionShip.AttachmentPointMachines)
				{
					if (shipAttachmentPointMachine2.CurrentAttachment == null)
					{
						using (List<StandingPoint>.Enumerator enumerator3 = shipAttachmentPointMachine2.StandingPoints.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								StandingPoint standingPoint6 = enumerator3.Current;
								standingPoint6.IsDisabledForPlayers = true;
							}
							continue;
						}
					}
					foreach (StandingPoint standingPoint7 in shipAttachmentPointMachine2.StandingPoints)
					{
						standingPoint7.IsDisabledForPlayers = false;
					}
				}
			}
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0002F284 File Offset: 0x0002D484
		private void ClearPhase1OnPhaseTransition()
		{
			this._phase1EnemyShip1 = null;
			this._phase1EnemyShip2 = null;
			this._phase1EnemyShip4 = null;
			this._dynamicPatrolAreas = null;
			this._stealthAgents = null;
			this._crusasConversationPointFrame = WeakGameEntity.Invalid;
			this._slaveTraderConversationPointFrame = WeakGameEntity.Invalid;
			this._approachPointEntity = null;
			this._phase1EnemyShipToInteriorShipDoorEntity = null;
			this._phase1InteriorToEnemyShip3ShipDoorEntity = null;
			this._phase1EnemyShip1InitialSpawnEntity = null;
			this._phase1EnemyShip1TargetEntity = null;
			this._conversationSounds = null;
			this._dialogNotificationHandleCache.Clear();
			this._sisterWoundedAnimationActionIndexCache = ActionIndexCache.act_none;
			this._slaveTraderShipOarsmanActionIndexCache = ActionIndexCache.act_none;
			this.Phase1InteriorCameraSisterEntity = null;
			GC.Collect();
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0002F321 File Offset: 0x0002D521
		public void TriggerInitializePhase2()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part1;
			MBMusicManager.Current.StartTheme(MusicTheme.BattleNord, 0.3f, false);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0002F340 File Offset: 0x0002D540
		public void CompletePhase1ToPhase2Transition()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0002F34C File Offset: 0x0002D54C
		private void InitializePhase2Part1()
		{
			Mission.Current.Scene.SetAtmosphereWithName("TOD_naval_03_00_sunset");
			if (this._gunnarAgent != null && this._gunnarAgent.IsUsingGameObject)
			{
				this._gunnarAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			if (Agent.Main != null && Agent.Main.IsActive() && Agent.Main.IsUsingGameObject)
			{
				Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			if (this._slaveTraderAgent != null && this._slaveTraderAgent.IsActive())
			{
				this._slaveTraderAgent.FadeOut(true, false);
				for (int i = 0; i < this._slaveTraderShipOarsmen.Length; i++)
				{
					Agent agent = this._slaveTraderShipOarsmen[i];
					if (agent != null)
					{
						agent.FadeOut(true, false);
					}
				}
				this._navalTrajectoryPlanningLogic.ForceReinitialize();
			}
			Quest5WanderingShipsMissionLogic missionBehavior = base.Mission.GetMissionBehavior<Quest5WanderingShipsMissionLogic>();
			if (missionBehavior != null)
			{
				missionBehavior.OnPhase2Started();
			}
			foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
			{
				CampaignInformationManager.ClearDialogNotification(handle, true);
			}
			this._dialogNotificationHandleCache.Clear();
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0002F474 File Offset: 0x0002D674
		private void InitializePhase2Part2()
		{
			this._phase2AllyShip1 = this.CreateShip("aserai_heavy_ship", "phase_2_ally_ship_1_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip1UpgradePieceList, null, true);
			this._phase2AllyShip2 = this.CreateShip("nord_medium_ship", "phase_2_ally_ship_2_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip2UpgradePieceList, null, true);
			this._phase2AllyShip3 = this.CreateShip("northern_medium_ship", "phase_2_ally_ship_3_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip3UpgradePieceList, null, true);
			this._phase2AllyShip4 = this.CreateShip("sturgia_heavy_ship", "phase_2_ally_ship_4_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip4UpgradePieceList, null, true);
			this._phase2AllyShip5 = this.CreateShip("northern_medium_ship", "phase_2_ally_ship_5_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip5UpgradePieceList, null, true);
			if (this._phase1EnemyShip3 == null)
			{
				this._isCheckpointInitialize = true;
				TeamAINavalComponent teamAI = new TeamAINavalComponent(base.Mission, base.Mission.AttackerTeam, 5f, 1f);
				base.Mission.AttackerTeam.AddTeamAI(teamAI, false);
				base.Mission.AttackerTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.AttackerTeam));
				TeamAINavalComponent teamAI2 = new TeamAINavalComponent(base.Mission, base.Mission.DefenderTeam, 5f, 1f);
				base.Mission.DefenderTeam.AddTeamAI(teamAI2, false);
				base.Mission.DefenderTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.DefenderTeam));
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._playerShip = this.CreateShip("ship_dromon_storyline", "phase_1_enemy_ship_3_sp", this._playerFormation, false, this._escapeShipUpgradePieceList, null, true);
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._playerShip, 2);
				Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
				this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalShipsLogic.SetDeploymentMode(false);
				this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.PlayerTeam, false, null);
				this.SpawnGunnarOnShip(this._playerShip);
				this._gunnarAgent.Controller = AgentControllerType.None;
				this._gunnarAgent.SetMortalityState(Agent.MortalityState.Immortal);
				this._playerShip.SetController(ShipControllerType.AI, true);
				this._phase1EnemyShipToInteriorShipDoorEntity = Mission.Current.Scene.FindEntityWithTag("phase_1_enemy_ship_3_to_interior_door_tag");
				this._phase1EnemyShipToInteriorShipDoorEntity.GetFirstScriptOfType<ShipDoorUsePoint>().SetShipDoorUsePointEnabled(false);
				Agent.Main.TeleportToPosition(this._playerShip.GetMiddleInnerSpawnGlobalFrame().origin);
				this._playerShip.SetAnchor(false, false, 1f);
				this._playerShip.SetShipOrderActive(true);
				this._playerShip.ShipControllerMachine.PilotStandingPoint.IsDisabledForPlayers = true;
			}
			else
			{
				Formation availableAllyFormation = this.GetAvailableAllyFormation();
				this._navalShipsLogic.TransferShipToTeam(this.EscapeShip, base.Mission.PlayerTeam, availableAllyFormation, FormationClass.NumberOfRegularFormations);
				this._navalAgentsLogic.AddAgentToShip(this._gunnarAgent, this.EscapeShip);
				this._navalAgentsLogic.TransferAgentToShip(Agent.Main, this.EscapeShip);
				this.RemoveShipInternal(this._playerShip);
				this.AddAvailableAllyFormation(availableAllyFormation);
				this._navalShipsLogic.TransferShipToFormation(this.EscapeShip, this._playerFormation);
				this._playerShip = this.EscapeShip;
				this._navalAgentsLogic.AssignCaptainToShip(this._gunnarAgent, this.EscapeShip, null);
				this.EscapeShip.ShipOrder.ManageShipDetachments();
				this._gunnarAgent.TeleportToPosition(this.GunnarShipUsePosition.origin);
				this.EscapeShip.ShipControllerMachine.PilotStandingPoint.IsDisabledForPlayers = true;
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this.EscapeShip);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalShipsLogic.SetDeploymentMode(false);
				Vec3 position = Agent.Main.Position;
				Agent.Main.TeleportToPosition(position);
				this.AddAvailableEnemyFormation(this._phase1EnemyShip1.Formation);
				this.RemoveShipInternal(this._phase1EnemyShip1);
				this.AddAvailableEnemyFormation(this._phase1EnemyShip4.Formation);
				this.RemoveShipInternal(this._phase1EnemyShip4);
				this._navalTrajectoryPlanningLogic.ForceReinitialize();
			}
			this._phase2EnemyShip1 = this.CreateShip("ship_meditlight_storyline_q5", "phase_2_enemy_ship_1_sp", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase2EnemyShip2 = this.CreateShip("ship_meditlight_storyline_q5", "phase_2_enemy_ship_2_sp", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase2EnemyShip3 = this.CreateShip("ship_meditlight_storyline_q5", "phase_2_enemy_ship_3_sp", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase2EnemyShip4 = this.CreateShip("ship_meditlight_storyline_q5", "phase_2_enemy_ship_4_sp", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase2EnemyShip5 = this.CreateShip("ship_meditlight_storyline_q5", "phase_2_enemy_ship_5_sp", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase2EnemyShip1.SetCanBeTakenOver(false);
			this._phase2EnemyShip2.SetCanBeTakenOver(false);
			this._phase2EnemyShip3.SetCanBeTakenOver(false);
			this._phase2EnemyShip4.SetCanBeTakenOver(false);
			this._phase2EnemyShip5.SetCanBeTakenOver(false);
			this._phase2EnemyShipStationary1 = this.CreateShip("western_medium_ship", "phase_2_enemy_ship_stationary_1", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase2EnemyShipStationary1.SetCanBeTakenOver(false);
			this.AddTriggerPointForPirateShip(this._phase2EnemyShip1, base.Mission.Scene.FindEntityWithTag("phase_2_enemy_ship_1_target"));
			this.AddTriggerPointForPirateShip(this._phase2EnemyShip2, base.Mission.Scene.FindEntityWithTag("phase_2_enemy_ship_2_target"));
			this.AddTriggerPointForPirateShip(this._phase2EnemyShip3, base.Mission.Scene.FindEntityWithTag("phase_2_enemy_ship_3_target"));
			this.AddTriggerPointForPirateShip(this._phase2EnemyShip4, base.Mission.Scene.FindEntityWithTag("phase_2_enemy_ship_4_target"));
			this.AddTriggerPointForPirateShip(this._phase2EnemyShip5, base.Mission.Scene.FindEntityWithTag("phase_2_enemy_ship_5_target"));
			this._phase2EnemyShip1.SetFoldSailsOnBridgeConnection(false);
			this._phase2EnemyShip2.SetFoldSailsOnBridgeConnection(false);
			this._phase2EnemyShip3.SetFoldSailsOnBridgeConnection(false);
			this._phase2EnemyShip4.SetFoldSailsOnBridgeConnection(false);
			this._phase2EnemyShip5.SetFoldSailsOnBridgeConnection(false);
			this._autoCutLooseTimersForPirateShips.Add(this._phase2EnemyShip1, null);
			this._autoCutLooseTimersForPirateShips.Add(this._phase2EnemyShip2, null);
			this._autoCutLooseTimersForPirateShips.Add(this._phase2EnemyShip3, null);
			this._autoCutLooseTimersForPirateShips.Add(this._phase2EnemyShip4, null);
			this._autoCutLooseTimersForPirateShips.Add(this._phase2EnemyShip5, null);
			this._autoEstablishConnectionsForPirateShips.Add(this._phase2EnemyShip1, null);
			this._autoEstablishConnectionsForPirateShips.Add(this._phase2EnemyShip2, null);
			this._autoEstablishConnectionsForPirateShips.Add(this._phase2EnemyShip3, null);
			this._autoEstablishConnectionsForPirateShips.Add(this._phase2EnemyShip4, null);
			this._autoEstablishConnectionsForPirateShips.Add(this._phase2EnemyShip5, null);
			this.EscapeShip.SetFoldSailsOnBridgeConnection(false);
			foreach (ShipAttachmentMachine shipAttachmentMachine in this.EscapeShip.AttachmentMachines)
			{
				if (shipAttachmentMachine.IsDisabled)
				{
					shipAttachmentMachine.SetEnabledAndMakeVisible(false, false);
				}
			}
			this.SetShipAttachmentJointPhysicsEnabledForShip(this._phase2EnemyShip1, false);
			this.SetShipAttachmentJointPhysicsEnabledForShip(this._phase2EnemyShip2, false);
			this.SetShipAttachmentJointPhysicsEnabledForShip(this._phase2EnemyShip3, false);
			this.SetShipAttachmentJointPhysicsEnabledForShip(this._phase2EnemyShip4, false);
			this.SetShipAttachmentJointPhysicsEnabledForShip(this._phase2EnemyShip5, false);
			this.EscapeShip.SetController(ShipControllerType.AI, true);
			base.Mission.SetMissionMode(MissionMode.Battle, true);
			this._escapeShipTargetSpeed = 0f;
			this._escapeShipSpeed = 0f;
			MatrixFrame bodyWorldTransform = this.EscapeShip.GameEntity.GetBodyWorldTransform();
			this._escapeShipTargetDirection = bodyWorldTransform.rotation.f.AsVec2.Normalized();
			bodyWorldTransform = this.EscapeShip.GameEntity.GetBodyWorldTransform();
			this._escapeShipDirection = bodyWorldTransform.rotation.f.AsVec2.Normalized();
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0002FCB4 File Offset: 0x0002DEB4
		private void InitializePhase2Part3()
		{
			this.SetDisableShipAttachmentMachinesForPlayer(this.EscapeShip, true);
			this.SpawnPhase2AllyTroops();
			this.SpawnPhase2EnemyTroops();
			if (this._isCheckpointInitialize)
			{
				base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
			}
			else
			{
				this._phase2EnemyShip1.FinalizeDeployment(true);
				this._phase2EnemyShip2.FinalizeDeployment(true);
				this._phase2EnemyShip3.FinalizeDeployment(true);
				this._phase2EnemyShip4.FinalizeDeployment(true);
				this._phase2EnemyShip5.FinalizeDeployment(true);
				this._phase2EnemyShipStationary1.FinalizeDeployment(true);
				this._phase2AllyShip1.FinalizeDeployment(true);
				this._phase2AllyShip2.FinalizeDeployment(true);
				this._phase2AllyShip3.FinalizeDeployment(true);
				this._phase2AllyShip4.FinalizeDeployment(true);
				this._phase2AllyShip5.FinalizeDeployment(true);
				this._navalTrajectoryPlanningLogic.ForceReinitialize();
			}
			this._lightScriptedFiresMissionController.TriggerFiring();
			this._gunnarAgent.Controller = AgentControllerType.None;
			this.HandlePlayersBridgeAndControlPointUsagesForPhase2InProgress();
			this.RemoveShipControlPointDescriptionOfAllEnemyShips();
			this._isMissionShipBoardedToTheEscapeShip.Add(this._phase2EnemyShip1, false);
			this._isMissionShipBoardedToTheEscapeShip.Add(this._phase2EnemyShip2, false);
			this._isMissionShipBoardedToTheEscapeShip.Add(this._phase2EnemyShip3, false);
			this._isMissionShipBoardedToTheEscapeShip.Add(this._phase2EnemyShip4, false);
			this._isMissionShipBoardedToTheEscapeShip.Add(this._phase2EnemyShip5, false);
			this._phase2EscapeShipPirateTargetFrame1 = Mission.Current.Scene.FindEntityWithTag("phase_2_anchor_1");
			this._phase2EscapeShipPirateTargetFrame2 = Mission.Current.Scene.FindEntityWithTag("phase_2_anchor_2");
			this._phase2EscapeShipPirateTargetFrame3 = Mission.Current.Scene.FindEntityWithTag("phase_2_anchor_3");
			this._phase2EscapeShipPirateTargetFrame4 = Mission.Current.Scene.FindEntityWithTag("phase_2_anchor_4");
			this._phase2EscapeShipPirateTargetFrame5 = Mission.Current.Scene.FindEntityWithTag("phase_2_anchor_5");
			this.EscapeShip.SetCustomSailSetting(true, SailInput.Full);
			if (!this._isCheckpointInitialize)
			{
				this.ClearPhase1OnPhaseTransition();
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0002FE9C File Offset: 0x0002E09C
		private void InitializePhase2Part4()
		{
			if (this._isCheckpointInitialize)
			{
				this._gunnarAgent.Controller = AgentControllerType.AI;
				this._navalAgentsLogic.AssignCaptainToShip(this._gunnarAgent, this.EscapeShip, null);
				this._navalAgentsLogic.TransferAgentToShip(Agent.Main, this.EscapeShip);
				this.EscapeShip.ShipOrder.ManageShipDetachments();
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this.EscapeShip);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalShipsLogic.SetDeploymentMode(false);
				this._gunnarAgent.Controller = AgentControllerType.None;
				this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.UseTheEscapeShip;
				MatrixFrame matrixFrame;
				this._playerShip.GetNextCrewSpawnGlobalFrame(out matrixFrame);
				Agent.Main.TeleportToPosition(matrixFrame.origin);
				Agent.Main.SetClothingColor1(4279111698U);
				Agent.Main.SetClothingColor2(4279111698U);
				Agent.Main.UpdateSpawnEquipmentAndRefreshVisuals(this.GetScriptedStealthEquipment());
				this._gunnarAgent.UpdateSpawnEquipmentAndRefreshVisuals(this.GetScriptedStealthEquipment());
				this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.GunnarUsesShip;
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress;
			}
			else
			{
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeIn;
			}
			this.RemoveGunnarsHelmet();
			this.ModifyMainAgentEquipmentForPhase2();
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0002FFD8 File Offset: 0x0002E1D8
		private void AddTriggerPointForPirateShip(MissionShip ship, GameEntity triggerPoint)
		{
			this._pirateShipTriggerPoints[ship] = triggerPoint;
			this._isPirateShipTriggered[ship] = false;
			this._isPirateShipMovementDisabled[ship] = false;
			this._pirateShipEnabledAttachmentMachine[ship] = null;
			this._isPirateShipMovingToTheEscapeShip[ship] = false;
			this._isPirateShipLostItsCrew[ship] = false;
			this._limitPirateShipChasingSpeed[ship] = false;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00030040 File Offset: 0x0002E240
		private void SpawnPhase2AllyTroops()
		{
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip1, this.Phase2AllyShip1TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip2, this.Phase2AllyShip2TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip3, this.Phase2AllyShip3TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip4, this.Phase2AllyShip4TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip5, this.Phase2AllyShip5TroopCount);
			this.AddMissionShipTroops(this._phase2AllyShip1Troops, this._phase2AllyShip1, PartyBase.MainParty);
			this.AddMissionShipTroops(this._phase2AllyShip2Troops, this._phase2AllyShip2, PartyBase.MainParty);
			this.AddMissionShipTroops(this._phase2AllyShip3Troops, this._phase2AllyShip3, PartyBase.MainParty);
			this.AddMissionShipTroops(this._phase2AllyShip4Troops, this._phase2AllyShip4, PartyBase.MainParty);
			this.AddMissionShipTroops(this._phase2AllyShip5Troops, this._phase2AllyShip5, PartyBase.MainParty);
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.PlayerTeam, false, null);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip1);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip2);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip3);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip4);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip5);
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x000301C8 File Offset: 0x0002E3C8
		private void SpawnPhase2EnemyTroops()
		{
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2EnemyShip1, this.Phase2EnemyShip1TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2EnemyShip2, this.Phase2EnemyShip2TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2EnemyShip3, this.Phase2EnemyShip3TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2EnemyShip4, this.Phase2EnemyShip4TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2EnemyShip5, this.Phase2EnemyShip5TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2EnemyShipStationary1, this.Phase2EnemyShipStationary1TroopCount);
			this.AddMissionShipTroops(this._phase2EnemyShip1Troops, this._phase2EnemyShip1, null);
			this.AddMissionShipTroops(this._phase2EnemyShip2Troops, this._phase2EnemyShip2, null);
			this.AddMissionShipTroops(this._phase2EnemyShip3Troops, this._phase2EnemyShip3, null);
			this.AddMissionShipTroops(this._phase2EnemyShip4Troops, this._phase2EnemyShip4, null);
			this.AddMissionShipTroops(this._phase2EnemyShip5Troops, this._phase2EnemyShip5, null);
			this.AddMissionShipTroops(this._phase2EnemyShipStationary1Troops, this._phase2EnemyShipStationary1, null);
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.EnemyTeam, false, null);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2EnemyShip1);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2EnemyShip2);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2EnemyShip3);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2EnemyShip4);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2EnemyShip5);
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00030368 File Offset: 0x0002E568
		private void HandleEscapeShipMovement()
		{
			if (!this.EscapeShip.IsAIControlled)
			{
				this.EscapeShip.SetController(ShipControllerType.AI, true);
			}
			if (this._currentPhase2EscapeShipTargetPoint == null)
			{
				if (!this._phase2EscapeShipTargetPoints.IsEmpty<GameEntity>())
				{
					this._currentPhase2EscapeShipTargetPoint = this._phase2EscapeShipTargetPoints.Dequeue();
				}
				else
				{
					this._currentPhase2EscapeShipTargetPoint = base.Mission.Scene.FindEntityWithTag("phase_3_enemy_ship_2_sp");
				}
				Vec2 asVec;
				if (!this._isPirateShipMovementDisabled[this._phase2EnemyShip5])
				{
					asVec = (this._currentPhase2EscapeShipTargetPoint.GetGlobalFrame().origin - this.EscapeShip.GameEntity.GetBodyWorldTransform().origin).AsVec2;
					this._escapeShipTargetDirection = asVec.Normalized();
				}
				else
				{
					MatrixFrame bodyWorldTransform = this.EscapeShip.GameEntity.GetBodyWorldTransform();
					asVec = bodyWorldTransform.rotation.f.AsVec2;
					this._escapeShipTargetDirection = asVec.Normalized();
				}
				ShipOrder shipOrder = this.EscapeShip.ShipOrder;
				asVec = this._currentPhase2EscapeShipTargetPoint.GlobalPosition.AsVec2;
				shipOrder.SetShipMovementOrder(asVec);
				this.EscapeShip.ShipOrder.SetOrderOarsmenLevel(2);
			}
			else
			{
				Vec3 globalPosition = this._currentPhase2EscapeShipTargetPoint.GlobalPosition;
				MatrixFrame bodyWorldTransform = this.EscapeShip.GameEntity.GetBodyWorldTransform();
				if (globalPosition.NearlyEquals(bodyWorldTransform.origin, 35f))
				{
					this._currentPhase2EscapeShipTargetPoint = null;
				}
			}
			if (this._currentPhase2EscapeShipTargetPoint != null)
			{
				this.EscapeShip.ShipOrder.SetOrderOarsmenLevel(2);
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000304FA File Offset: 0x0002E6FA
		private void HandleEscapeShipSpeed()
		{
			if (this.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress)
			{
				this.AdjustWindDirectionAccordingToTargetFrame(this.EscapeShip.GlobalFrame, 1f, false);
				this._escapeShipTargetSpeed = (this.GetIsThereActiveBridgeToBetweenEscapeShipAndAnyPirateShips() ? 2.7f : 5f);
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00030538 File Offset: 0x0002E738
		private void HandlePirateShipGettingCloseToEscapeShip(MissionShip pirateShip, GameEntity finalTargetFrameEntity, float gettingCloseSpeed, float fixedDt)
		{
			if (this._navalAgentsLogic.GetActiveAgentCountOfShip(pirateShip) > 0 && this._isPirateShipMovingToTheEscapeShip[pirateShip])
			{
				MatrixFrame globalFrameImpreciseForFixedTick = finalTargetFrameEntity.GetGlobalFrameImpreciseForFixedTick();
				MatrixFrame bodyWorldTransform = pirateShip.GameEntity.GetBodyWorldTransform();
				Vec2 asVec = bodyWorldTransform.origin.AsVec2;
				Vec2 v = globalFrameImpreciseForFixedTick.origin.AsVec2 - asVec;
				float length = v.Length;
				Vec2 asVec2 = this.EscapeShip.Physics.LinearVelocity.AsVec2;
				float f = (length > 1E-06f) ? MathF.Min(gettingCloseSpeed, length / fixedDt) : 0f;
				Vec2 v2 = (length > 1E-06f) ? (v / length) : new Vec2(1f, 0f);
				Vec2 v3 = asVec2 + v2 * f;
				if (this._limitPirateShipChasingSpeed[pirateShip])
				{
					v3.ClampMagnitude(0f, v3.Length * 0.5f);
				}
				Vec2 targetPosition = asVec + v3 * fixedDt;
				Vec2 v4 = (v3.Length > 1E-06f) ? v3.Normalized() : bodyWorldTransform.rotation.f.AsVec2.Normalized();
				float alpha = 1f - MathF.Min(length, 200f) / 200f;
				Vec2 targetDirection = Vec2.Zero;
				if (length <= 4f)
				{
					targetDirection = globalFrameImpreciseForFixedTick.rotation.f.AsVec2.Normalized();
				}
				else
				{
					targetDirection = Vec2.Lerp(v4, globalFrameImpreciseForFixedTick.rotation.f.AsVec2.Normalized(), alpha);
				}
				pirateShip.MoveShipToTheTargetWithDirection(bodyWorldTransform, targetPosition, targetDirection, 5f, 2.5f, fixedDt);
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00030704 File Offset: 0x0002E904
		private void HandlePirateShipMovement(MissionShip pirateShip, GameEntity finalTargetFrameEntity)
		{
			if (this._navalAgentsLogic.GetActiveAgentCountOfShip(pirateShip) > 0)
			{
				pirateShip.ShipOrder.SetCutLoose(false);
				if (this._isPirateShipMovingToTheEscapeShip[pirateShip])
				{
					MatrixFrame matrixFrame = pirateShip.GlobalFrame;
					if (matrixFrame.origin.Distance(finalTargetFrameEntity.GetGlobalFrame().origin) <= 60f)
					{
						pirateShip.Formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
						pirateShip.Formation.SetTargetFormation(Agent.Main.Formation);
						pirateShip.ShipOrder.SetShipEngageOrder(this.EscapeShip);
						pirateShip.ShipOrder.SetBoardingTargetShip(this.EscapeShip);
					}
					matrixFrame = pirateShip.GameEntity.GetBodyWorldTransform();
					Vec2 asVec = matrixFrame.origin.AsVec2;
					matrixFrame = finalTargetFrameEntity.GetGlobalFrame();
					if (asVec.DistanceSquared(matrixFrame.origin.AsVec2) <= 2f)
					{
						if (this._pirateShipEnabledAttachmentMachine[pirateShip] != null)
						{
							this._pirateShipEnabledAttachmentMachine[pirateShip].SetEnabled(true);
							this._pirateShipEnabledAttachmentMachine[pirateShip].SetIsDisabledForAI(false);
							return;
						}
						ShipAttachmentMachine shipAttachmentMachine = null;
						float num = -1f;
						foreach (ShipAttachmentMachine shipAttachmentMachine2 in pirateShip.AttachmentMachines)
						{
							if (Vec3.DotProduct(shipAttachmentMachine2.GameEntity.GetGlobalFrame().rotation.f, this.EscapeShip.GameEntity.GetBodyWorldTransform().origin - shipAttachmentMachine2.GameEntity.GetGlobalFrame().origin) > 0f)
							{
								foreach (ShipAttachmentPointMachine attachmentTarget in this.EscapeShip.AttachmentPointMachines)
								{
									float num2 = ShipAttachmentMachine.ComputePotentialAttachmentValue(shipAttachmentMachine2, attachmentTarget, true, true, false);
									if (num2 > num)
									{
										num = num2;
										shipAttachmentMachine = shipAttachmentMachine2;
									}
								}
							}
						}
						if (shipAttachmentMachine != null)
						{
							this._pirateShipEnabledAttachmentMachine[pirateShip] = shipAttachmentMachine;
							return;
						}
						return;
					}
					else
					{
						pirateShip.Formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
						pirateShip.Formation.SetTargetFormation(Agent.Main.Formation);
						pirateShip.ShipOrder.SetShipEngageOrder(this.EscapeShip);
						using (List<ShipAttachmentMachine>.Enumerator enumerator = pirateShip.AttachmentMachines.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								ShipAttachmentMachine shipAttachmentMachine3 = enumerator.Current;
								if (shipAttachmentMachine3.CurrentAttachment == null)
								{
									if (shipAttachmentMachine3.PilotAgent != null)
									{
										shipAttachmentMachine3.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
									}
									shipAttachmentMachine3.SetDisabled(true);
								}
								else if (shipAttachmentMachine3.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || shipAttachmentMachine3.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown)
								{
									shipAttachmentMachine3.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
									if (shipAttachmentMachine3.PilotAgent != null)
									{
										shipAttachmentMachine3.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
									}
									shipAttachmentMachine3.SetDisabled(true);
								}
							}
							return;
						}
					}
				}
				if (this._isPirateShipTriggered[pirateShip])
				{
					MatrixFrame matrixFrame = pirateShip.GameEntity.GetBodyWorldTransform();
					float num3 = matrixFrame.origin.Distance(this._pirateShipTriggerPoints[pirateShip].GlobalPosition);
					matrixFrame = pirateShip.GlobalFrame;
					float num4 = matrixFrame.origin.Distance(this.EscapeShip.GlobalFrame.origin);
					if (num3 <= 40f || num4 < 40f)
					{
						pirateShip.ShipOrder.SetShipEngageOrder(this.EscapeShip);
						pirateShip.Formation.SetTargetFormation(this.EscapeShip.Formation);
						foreach (ShipAttachmentMachine shipAttachmentMachine4 in pirateShip.AttachmentMachines)
						{
							if (shipAttachmentMachine4.PilotAgent != null)
							{
								shipAttachmentMachine4.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							}
							shipAttachmentMachine4.SetDisabled(true);
						}
						foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in pirateShip.AttachmentPointMachines)
						{
							if (shipAttachmentPointMachine.PilotAgent != null)
							{
								shipAttachmentPointMachine.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							}
							shipAttachmentPointMachine.SetDisabled(false);
							foreach (StandingPoint standingPoint in shipAttachmentPointMachine.StandingPoints)
							{
								standingPoint.SetDisabled(false);
							}
						}
						this._isPirateShipMovingToTheEscapeShip[pirateShip] = true;
						return;
					}
					pirateShip.SetShipOrderActive(true);
					ShipOrder shipOrder = pirateShip.ShipOrder;
					Vec2 asVec = this._pirateShipTriggerPoints[pirateShip].GlobalPosition.AsVec2;
					shipOrder.SetShipMovementOrder(asVec);
					return;
				}
				else
				{
					if (this._isPirateShipLostItsCrew[pirateShip])
					{
						this._isPirateShipMovementDisabled[pirateShip] = true;
						this._isPirateShipTriggered[pirateShip] = false;
						this._isPirateShipMovingToTheEscapeShip[pirateShip] = false;
						pirateShip.SetAnchor(true, false, 1f);
						this.TargetMainAgentFormation(pirateShip);
						foreach (ShipAttachmentMachine shipAttachmentMachine5 in pirateShip.AttachmentMachines)
						{
							shipAttachmentMachine5.SetDisabled(true);
						}
						using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = pirateShip.AttachmentPointMachines.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								ShipAttachmentPointMachine shipAttachmentPointMachine2 = enumerator2.Current;
								shipAttachmentPointMachine2.SetDisabled(false);
								foreach (StandingPoint standingPoint2 in shipAttachmentPointMachine2.StandingPoints)
								{
									standingPoint2.SetDisabled(false);
								}
							}
							return;
						}
					}
					if (this._isPirateShipMovementDisabled[pirateShip])
					{
						pirateShip.SetAnchor(true, false, 1f);
						pirateShip.ShipOrder.SetShipStopOrder();
						pirateShip.Formation.SetMovementOrder(MovementOrder.MovementOrderStop);
						foreach (ShipAttachmentMachine shipAttachmentMachine6 in pirateShip.AttachmentMachines)
						{
							shipAttachmentMachine6.SetDisabled(true);
						}
						using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = pirateShip.AttachmentPointMachines.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								ShipAttachmentPointMachine shipAttachmentPointMachine3 = enumerator2.Current;
								shipAttachmentPointMachine3.SetDisabled(false);
								foreach (StandingPoint standingPoint3 in shipAttachmentPointMachine3.StandingPoints)
								{
									standingPoint3.SetDisabled(false);
								}
							}
							return;
						}
					}
					if (this._pirateShipTriggerPoints[pirateShip].GlobalPosition.Distance(this.EscapeShip.GlobalFrame.origin) < 170f)
					{
						this._isPirateShipTriggered[pirateShip] = true;
						pirateShip.SetController(ShipControllerType.None, true);
						pirateShip.SetAnchor(false, false, 1f);
						pirateShip.SetShipOrderActive(true);
						ShipOrder shipOrder2 = pirateShip.ShipOrder;
						Vec2 asVec = this._pirateShipTriggerPoints[pirateShip].GlobalPosition.AsVec2;
						shipOrder2.SetShipMovementOrder(asVec);
						if (this._instructionState == Quest5SetPieceBattleMissionController.Quest5InstructionState.WaitForEscapeQuietly)
						{
							this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.EscapeQuietly;
							return;
						}
					}
					else
					{
						pirateShip.SetAnchor(true, false, 1f);
						pirateShip.ShipOrder.SetShipStopOrder();
						pirateShip.SetShipOrderActive(false);
					}
				}
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00030EC0 File Offset: 0x0002F0C0
		private void TargetMainAgentFormation(MissionShip ship)
		{
			ship.Formation.SetTargetFormation(Agent.Main.Formation);
			ship.Formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00030EE8 File Offset: 0x0002F0E8
		private void HandlePirateShipSailModeAccordingToTheGlobalWindVelocity(MissionShip ship)
		{
			if (this._navalAgentsLogic.GetActiveAgentCountOfShip(ship) <= 0)
			{
				ship.SetAnchor(true, false, 1f);
				return;
			}
			MatrixFrame globalFrame = this.EscapeShip.GlobalFrame;
			if (globalFrame.origin.Distance(ship.GlobalFrame.origin) < 40f)
			{
				ship.SetCustomSailSetting(true, SailInput.Raised);
				return;
			}
			globalFrame = ship.GlobalFrame;
			Vec2 va = globalFrame.rotation.f.AsVec2.Normalized();
			Vec2 vb = base.Mission.Scene.GetGlobalWindVelocity().Normalized();
			float num = MathF.Abs(Vec2.DotProduct(va, vb));
			ship.SetCustomSailSetting(true, (num > 0.75f) ? SailInput.Full : SailInput.Raised);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00030FA0 File Offset: 0x0002F1A0
		private bool GetIsThereActiveBridgeToBetweenEscapeShipAndAnyPirateShips()
		{
			return this.EscapeShip.GetIsThereActiveBridgeTo(this._phase2EnemyShip1) || this.EscapeShip.GetIsThereActiveBridgeTo(this._phase2EnemyShip2) || this.EscapeShip.GetIsThereActiveBridgeTo(this._phase2EnemyShip3) || this.EscapeShip.GetIsThereActiveBridgeTo(this._phase2EnemyShip4) || this.EscapeShip.GetIsThereActiveBridgeTo(this._phase2EnemyShip5);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0003100C File Offset: 0x0002F20C
		private void HandleStationaryShipMovement(MissionShip stationaryShip)
		{
			stationaryShip.SetAnchor(true, false, 1f);
			stationaryShip.ShipOrder.SetShipStopOrder();
			stationaryShip.SetShipOrderActive(false);
			stationaryShip.SetCustomSailSetting(true, SailInput.Raised);
			foreach (Agent agent in this._navalAgentsLogic.GetActiveAgentsOfShip(stationaryShip))
			{
				if (agent.IsUsingGameObject)
				{
					agent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
			}
			stationaryShip.Formation.SetTargetFormation(this._playerFormation);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000310A8 File Offset: 0x0002F2A8
		private void AutoEstablishConnectionsForPirateShips(MissionShip ship, GameEntity finalTargetFrameEntity)
		{
			if (!this._isPirateShipMovementDisabled[ship] && this._isPirateShipMovingToTheEscapeShip[ship])
			{
				if (this._autoEstablishConnectionsForPirateShips[ship] == null)
				{
					if (!this.EscapeShip.GetIsThereActiveBridgeTo(ship))
					{
						MatrixFrame matrixFrame = ship.GameEntity.GetBodyWorldTransform();
						Vec2 asVec = matrixFrame.origin.AsVec2;
						matrixFrame = finalTargetFrameEntity.GetGlobalFrame();
						if (asVec.DistanceSquared(matrixFrame.origin.AsVec2) <= 2f)
						{
							this._autoEstablishConnectionsForPirateShips[ship] = new MissionTimer(7f);
							return;
						}
					}
				}
				else if (this._autoEstablishConnectionsForPirateShips[ship].Check(false) && !this.EscapeShip.GetIsThereActiveBridgeTo(ship))
				{
					this.EscapeShip.TryToConnectionToAttachmentMachine(this._pirateShipEnabledAttachmentMachine[ship], true, false);
					this._autoEstablishConnectionsForPirateShips[ship] = null;
				}
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00031194 File Offset: 0x0002F394
		private void AutoCutLooseEmptyPirateShipIfPlayerDoesNotForALongTime(MissionShip ship)
		{
			if (this._autoCutLooseTimersForPirateShips[ship] == null)
			{
				if (this.EscapeShip.GetIsThereActiveBridgeTo(ship))
				{
					this._autoCutLooseTimersForPirateShips[ship] = new MissionTimer(25f);
					return;
				}
			}
			else if (this._autoCutLooseTimersForPirateShips[ship].Check(false))
			{
				this._isPirateShipLostItsCrew[ship] = true;
				this._isPirateShipMovingToTheEscapeShip[ship] = false;
				this._isPirateShipTriggered[ship] = false;
				this._isPirateShipMovementDisabled[ship] = true;
				this.TargetMainAgentFormation(ship);
				foreach (ShipAttachmentMachine shipAttachmentMachine in ship.AttachmentMachines)
				{
					if (shipAttachmentMachine.CurrentAttachment != null)
					{
						shipAttachmentMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in ship.AttachmentPointMachines)
				{
					if (shipAttachmentPointMachine.CurrentAttachment != null)
					{
						shipAttachmentPointMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					}
				}
				this._autoCutLooseTimersForPirateShips[ship] = null;
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000312D8 File Offset: 0x0002F4D8
		private void SetShipAttachmentJointPhysicsEnabledForShip(MissionShip ship, bool enabled)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in ship.AttachmentMachines)
			{
				shipAttachmentMachine.SetShipAttachmentJointPhysicsEnabled(enabled);
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0003132C File Offset: 0x0002F52C
		private void SetDisableShipAttachmentMachinesForPlayer(MissionShip ship, bool isDisabled)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in ship.AttachmentMachines)
			{
				if (isDisabled)
				{
					shipAttachmentMachine.SetDisabled(false);
				}
				else
				{
					shipAttachmentMachine.SetEnabled(false);
				}
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0003138C File Offset: 0x0002F58C
		private void OnAttachmentBroken(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
		{
			MissionShip ownerShip = attachmentMachine.OwnerShip;
			bool flag;
			if (ownerShip != this.EscapeShip && attachmentPointMachine != null && attachmentPointMachine.PilotAgent != null && attachmentPointMachine.PilotAgent == Agent.Main && this._isPirateShipMovingToTheEscapeShip.TryGetValue(ownerShip, out flag))
			{
				this._isPirateShipMovingToTheEscapeShip[ownerShip] = false;
				this._isPirateShipLostItsCrew[ownerShip] = true;
				this.TargetMainAgentFormation(ownerShip);
				foreach (ShipAttachmentMachine shipAttachmentMachine in ownerShip.AttachmentMachines)
				{
					if (attachmentMachine.CurrentAttachment != null)
					{
						attachmentMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					}
					attachmentMachine.SetDisabled(true);
				}
				ownerShip.ShipControllerMachine.SetDisabled(true);
				foreach (ShipOarMachine shipOarMachine in ownerShip.LeftSideShipOarMachines)
				{
					shipOarMachine.SetDisabled(true);
				}
				foreach (ShipOarMachine shipOarMachine2 in ownerShip.RightSideShipOarMachines)
				{
					shipOarMachine2.SetDisabled(true);
				}
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000314E8 File Offset: 0x0002F6E8
		private void HandleAllyShipMovementDuringPhase2(MissionShip ship)
		{
			ship.SetAnchor(true, false, 1f);
			ship.ShipOrder.SetShipStopOrder();
			ship.SetController(ShipControllerType.None, true);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0003150C File Offset: 0x0002F70C
		private void HandlePirateShipBridgeConnectionCount(MissionShip pirateShip)
		{
			if (this.EscapeShip.GetIsThereActiveBridgeTo(pirateShip))
			{
				if (!this._isMissionShipBoardedToTheEscapeShip[pirateShip])
				{
					this._isMissionShipBoardedToTheEscapeShip[pirateShip] = true;
					MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(new TextObject("{=s3PsXlsG}They've grappled us!", null), NavalStorylineData.Gunnar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
					this._dialogNotificationHandleCache.Add(item);
				}
				bool flag = true;
				pirateShip.Formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
				foreach (Agent agent in this._navalAgentsLogic.GetActiveAgentsOfShip(pirateShip))
				{
					agent.SetAutomaticTargetSelection(false);
					agent.SetTargetAgent(Agent.Main);
					flag = (flag && this.EscapeShip.GetIsAgentOnShip(agent, false));
				}
				if (!flag || !Agent.Main.IsActive() || !this.EscapeShip.GetIsAgentOnShip(Agent.Main, false))
				{
					return;
				}
				MBInformationManager.DialogNotificationHandle item2 = CampaignInformationManager.AddDialogLine(new TextObject("{=RUavLWSF}They're on deck!", null), NavalStorylineData.Gunnar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
				this._dialogNotificationHandleCache.Add(item2);
				this._isPirateShipMovingToTheEscapeShip[pirateShip] = false;
				this._isPirateShipLostItsCrew[pirateShip] = true;
				this._isPirateShipTriggered[pirateShip] = false;
				pirateShip.SetAnchor(true, false, 1f);
				this.TargetMainAgentFormation(pirateShip);
				foreach (ShipAttachmentMachine shipAttachmentMachine in pirateShip.AttachmentMachines)
				{
					if (shipAttachmentMachine.CurrentAttachment != null)
					{
						shipAttachmentMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					}
					shipAttachmentMachine.SetDisabled(true);
				}
				pirateShip.ShipControllerMachine.SetDisabled(true);
				foreach (ShipOarMachine shipOarMachine in pirateShip.LeftSideShipOarMachines)
				{
					shipOarMachine.SetDisabled(true);
				}
				using (List<ShipOarMachine>.Enumerator enumerator3 = pirateShip.RightSideShipOarMachines.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						ShipOarMachine shipOarMachine2 = enumerator3.Current;
						shipOarMachine2.SetDisabled(true);
					}
					return;
				}
			}
			if (this._isMissionShipBoardedToTheEscapeShip[pirateShip])
			{
				this._isMissionShipBoardedToTheEscapeShip[pirateShip] = false;
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00031784 File Offset: 0x0002F984
		private bool AreAllPhase2PirateShipsEliminated()
		{
			return this._phase2EnemyShip1.Formation.CountOfUnits <= 0 && this._phase2EnemyShip2.Formation.CountOfUnits <= 0 && this._phase2EnemyShip3.Formation.CountOfUnits <= 0 && this._phase2EnemyShip4.Formation.CountOfUnits <= 0 && this._phase2EnemyShip5.Formation.CountOfUnits <= 0;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x000317F8 File Offset: 0x0002F9F8
		private void HandlePlayersBridgeAndControlPointUsagesForPhase2InProgress()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in missionShip.AttachmentMachines)
				{
					foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
					{
						standingPoint.IsDisabledForPlayers = false;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in missionShip.AttachmentPointMachines)
				{
					foreach (StandingPoint standingPoint2 in shipAttachmentPointMachine.StandingPoints)
					{
						standingPoint2.IsDisabledForPlayers = false;
					}
				}
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00031944 File Offset: 0x0002FB44
		private void CheckForEscapeShipStuck()
		{
			if (this.CheckIfThereIsAnActiveAgentOfShip(this._phase2EnemyShip1) && this.CheckIfThereIsAnActiveAgentOfShip(this._phase2EnemyShip2) && this.CheckIfThereIsAnActiveAgentOfShip(this._phase2EnemyShip3) && this.CheckIfThereIsAnActiveAgentOfShip(this._phase2EnemyShip4) && this.CheckIfThereIsAnActiveAgentOfShip(this._phase2EnemyShip5))
			{
				if (this._phase2EscapeShipStuckTimer == null)
				{
					this._phase2EscapeShipStuckTimer = new MissionTimer(10f);
					this._phase2EscapeShipStuckCheckPosition = this.EscapeShip.GlobalFrame.origin;
					return;
				}
				if (this._phase2EscapeShipStuckTimer.Check(false))
				{
					if (this.EscapeShip.GlobalFrame.origin.NearlyEquals(this._phase2EscapeShipStuckCheckPosition, 3f))
					{
						this.IsEscapeShipStuck = true;
						return;
					}
					this._phase2EscapeShipStuckTimer = null;
					this._phase2EscapeShipStuckCheckPosition = Vec3.Invalid;
				}
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00031A1F File Offset: 0x0002FC1F
		private bool CheckIfThereIsAnActiveAgentOfShip(MissionShip ship)
		{
			return ship == null || !this._isPirateShipTriggered.ContainsKey(ship) || !this._isPirateShipTriggered[ship] || this._navalAgentsLogic.GetActiveAgentCountOfShip(ship) <= 0;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00031A52 File Offset: 0x0002FC52
		public void HandleEscapeShipStuck()
		{
			this.IsEscapeShipStuck = false;
			this._phase2EscapeShipStuckTimer = null;
			this._phase2EscapeShipStuckCheckPosition = Vec3.Invalid;
			this._navalShipsLogic.TeleportShip(this.EscapeShip, this._currentPhase2EscapeShipTargetPoint.GetGlobalFrame(), true, false, true);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00031A8C File Offset: 0x0002FC8C
		private void MoveEscapeShipAlongTheTrack(float fixedDt)
		{
			if (this._escapeShipSpeed != 0f)
			{
				Vec2 v = this._escapeShipDirection * this._escapeShipSpeed * fixedDt;
				MatrixFrame bodyWorldTransform = this.EscapeShip.GameEntity.GetBodyWorldTransform();
				Vec2 targetPosition = bodyWorldTransform.origin.AsVec2 + v;
				this.EscapeShip.MoveShipToTheTargetWithDirection(bodyWorldTransform, targetPosition, this._escapeShipDirection, 100f, 2.5f, fixedDt);
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00031B04 File Offset: 0x0002FD04
		private void UpdatePhase2MovingShipParameters(float dt)
		{
			this._escapeShipSpeed = MathF.Lerp(this._escapeShipSpeed, this._escapeShipTargetSpeed, dt * 0.25f, 1E-05f);
			this._escapeShipDirection = Vec2.Slerp(this._escapeShipDirection, this._escapeShipTargetDirection, dt * 0.15f);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00031B54 File Offset: 0x0002FD54
		private void ModifyMainAgentEquipmentForPhase2()
		{
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("nord_shield_tier_2_d");
			Equipment equipment = Agent.Main.SpawnEquipment.Clone(false);
			for (int i = 0; i < 12; i++)
			{
				ItemObject item = equipment[i].Item;
				if (item != null && item.StringId.Equals("Broad_Skaen"))
				{
					equipment[i] = new EquipmentElement(@object, null, null, false);
					break;
				}
			}
			Agent.Main.UpdateSpawnEquipmentAndRefreshVisuals(equipment);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00031BD3 File Offset: 0x0002FDD3
		public void TriggerInitializePhase3()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part1;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00031BDD File Offset: 0x0002FDDD
		public void CompletePhase2ToPhase3Transition()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3InProgress;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00031BE8 File Offset: 0x0002FDE8
		private void InitializePhase3Part1()
		{
			this._gunnarMovementState = Quest5SetPieceBattleMissionController.GunnarMovementState.End;
			if (this._phase2EnemyShip1 != null)
			{
				this._phase2EnemyShip1.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase2EnemyShip1.Formation);
				this.RemoveShipInternal(this._phase2EnemyShip1);
				this._phase2EnemyShip1 = null;
			}
			else
			{
				this._isCheckpointInitialize = true;
			}
			if (this._isCheckpointInitialize)
			{
				TeamAINavalComponent teamAI = new TeamAINavalComponent(base.Mission, base.Mission.AttackerTeam, 5f, 1f);
				base.Mission.AttackerTeam.AddTeamAI(teamAI, false);
				base.Mission.AttackerTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.AttackerTeam));
				TeamAINavalComponent teamAI2 = new TeamAINavalComponent(base.Mission, base.Mission.DefenderTeam, 5f, 1f);
				base.Mission.DefenderTeam.AddTeamAI(teamAI2, false);
				base.Mission.DefenderTeam.AddTacticOption(new TacticNavalBalancedOffense(base.Mission.DefenderTeam));
			}
			if (this._phase2EnemyShip2 != null)
			{
				this._phase2EnemyShip2.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase2EnemyShip2.Formation);
				this.RemoveShipInternal(this._phase2EnemyShip2);
				this._phase2EnemyShip2 = null;
			}
			else
			{
				this._isCheckpointInitialize = true;
			}
			if (this._phase2EnemyShip3 != null)
			{
				this._phase2EnemyShip3.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase2EnemyShip3.Formation);
				this.RemoveShipInternal(this._phase2EnemyShip3);
				this._phase2EnemyShip3 = null;
			}
			else
			{
				this._isCheckpointInitialize = true;
			}
			if (this._phase2EnemyShip4 != null)
			{
				this._phase2EnemyShip4.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase2EnemyShip4.Formation);
				this.RemoveShipInternal(this._phase2EnemyShip4);
				this._phase2EnemyShip4 = null;
			}
			else
			{
				this._isCheckpointInitialize = true;
			}
			if (this._phase2EnemyShip5 != null)
			{
				this._phase2EnemyShip5.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase2EnemyShip5.Formation);
				this.RemoveShipInternal(this._phase2EnemyShip5);
				this._phase2EnemyShip5 = null;
			}
			else
			{
				this._isCheckpointInitialize = true;
			}
			if (this._phase1EnemyShip2 != null)
			{
				this._phase1EnemyShip2.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase1EnemyShip2.Formation);
				this.RemoveShipInternal(this._phase1EnemyShip2);
			}
			if (this._phase1EnemyShip4 != null)
			{
				this._phase1EnemyShip4.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase1EnemyShip4.Formation);
				this.RemoveShipInternal(this._phase1EnemyShip4);
			}
			if (this._phase2EnemyShipStationary1 != null)
			{
				this._phase2EnemyShipStationary1.BreakAllExistingConnections();
				this.AddAvailableEnemyFormation(this._phase2EnemyShipStationary1.Formation);
				this.RemoveShipInternal(this._phase2EnemyShipStationary1);
			}
			this._phase3EnemyShip1 = this.CreateShip("eastern_heavy_ship", "phase_3_enemy_ship_1_sp", this.GetAvailableEnemyFormation(), false, this._phase3EnemyShip1UpgradePieceList, null, true);
			this._phase3EnemyShip2 = this.CreateShip("aserai_heavy_ship", "phase_3_enemy_ship_2_sp", this.GetAvailableEnemyFormation(), false, this._phase3EnemyShip2UpgradePieceList, null, true);
			this._phase3EnemyShip3 = this.CreateShip("nord_medium_ship", "phase_3_enemy_ship_3_sp", this.GetAvailableEnemyFormation(), false, this._phase3EnemyShip3UpgradePieceList, null, true);
			this._phase3EnemyShip4 = this.CreateShip("nord_medium_ship", "phase_3_enemy_ship_4_sp", this.GetAvailableEnemyFormation(), false, this._phase3EnemyShip4UpgradePieceList, null, true);
			this._phase3EnemyShip5 = this.CreateShip("khuzait_heavy_ship", "phase_3_enemy_ship_5_sp", this.GetAvailableEnemyFormation(), false, this._phase3EnemyShip5UpgradePieceList, null, true);
			this._phase3EnemyShip1.SetCanBeTakenOver(false);
			this._phase3EnemyShip2.SetCanBeTakenOver(false);
			this._phase3EnemyShip3.SetCanBeTakenOver(false);
			this._phase3EnemyShip4.SetCanBeTakenOver(false);
			this._phase3EnemyShip5.SetCanBeTakenOver(false);
			if (this._phase2AllyShip1 != null)
			{
				GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("phase_3_ally_ship_1_sp");
				this._navalShipsLogic.TeleportShip(this._phase2AllyShip1, gameEntity.GetGlobalFrame(), true, false, true);
			}
			else
			{
				this._phase2AllyShip1 = this.CreateShip("aserai_heavy_ship", "phase_3_ally_ship_1_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip1UpgradePieceList, null, true);
			}
			if (this._phase2AllyShip2 != null)
			{
				GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("phase_3_ally_ship_2_sp");
				this._navalShipsLogic.TeleportShip(this._phase2AllyShip2, gameEntity2.GetGlobalFrame(), true, false, true);
			}
			else
			{
				this._phase2AllyShip2 = this.CreateShip("nord_medium_ship", "phase_3_ally_ship_2_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip2UpgradePieceList, null, true);
			}
			if (this._phase2AllyShip3 != null)
			{
				GameEntity gameEntity3 = Mission.Current.Scene.FindEntityWithTag("phase_3_ally_ship_3_sp");
				this._navalShipsLogic.TeleportShip(this._phase2AllyShip3, gameEntity3.GetGlobalFrame(), true, false, true);
			}
			else
			{
				this._phase2AllyShip3 = this.CreateShip("northern_medium_ship", "phase_3_ally_ship_3_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip3UpgradePieceList, null, true);
			}
			if (this._phase2AllyShip4 != null)
			{
				GameEntity gameEntity4 = Mission.Current.Scene.FindEntityWithTag("phase_3_ally_ship_4_sp");
				this._navalShipsLogic.TeleportShip(this._phase2AllyShip4, gameEntity4.GetGlobalFrame(), true, false, true);
			}
			else
			{
				this._phase2AllyShip4 = this.CreateShip("sturgia_heavy_ship", "phase_3_ally_ship_4_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip4UpgradePieceList, null, true);
			}
			if (this._phase2AllyShip5 != null)
			{
				GameEntity gameEntity5 = Mission.Current.Scene.FindEntityWithTag("phase_3_ally_ship_5_sp");
				this._navalShipsLogic.TeleportShip(this._phase2AllyShip5, gameEntity5.GetGlobalFrame(), true, false, true);
			}
			else
			{
				this._phase2AllyShip5 = this.CreateShip("northern_medium_ship", "phase_3_ally_ship_5_sp", this.GetAvailableAllyFormation(), false, this._phase2AllyShip5UpgradePieceList, null, true);
			}
			this._navalTrajectoryPlanningLogic.ForceReinitialize();
			foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
			{
				CampaignInformationManager.ClearDialogNotification(handle, true);
			}
			this._dialogNotificationHandleCache.Clear();
			if (!this._isCheckpointInitialize)
			{
				this._lightScriptedFiresMissionController.PutOutFires();
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000321C0 File Offset: 0x000303C0
		private void InitializePhase3Part2()
		{
			Mission.Current.Scene.SetAtmosphereWithName("TOD_naval_05_30_sunset");
			if (this._playerShip != null)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._playerShip.AttachmentMachines)
				{
					if (shipAttachmentMachine.CurrentAttachment != null)
					{
						shipAttachmentMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					}
				}
				if (Agent.Main.IsUsingGameObject)
				{
					Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				this._navalAgentsLogic.TransferAgentToShip(Agent.Main, this._phase2AllyShip1);
				Agent gunnarAgent = this._gunnarAgent;
				if (gunnarAgent != null && gunnarAgent.IsActive())
				{
					this._gunnarAgent.Controller = AgentControllerType.AI;
					this._navalAgentsLogic.TransferAgentToShip(this._gunnarAgent, this._phase2AllyShip1);
				}
				if (this._playerShip != null)
				{
					if (this._gunnarAgent.IsUsingGameObject)
					{
						this._gunnarAgent.Controller = AgentControllerType.AI;
						this._gunnarAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					this.RemoveShipInternal(this._playerShip);
				}
				if (this._phase1EnemyShip3 != null && this._phase1EnemyShip3.Team != null)
				{
					Agent gunnarAgent2 = this._gunnarAgent;
					if (gunnarAgent2 != null && gunnarAgent2.IsUsingGameObject)
					{
						this._gunnarAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					this._navalAgentsLogic.UnassignCaptainOfShip(this._phase1EnemyShip3);
					this.RemoveShipInternal(this._phase1EnemyShip3);
				}
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._playerShip = this.CreateShip("empire_heavy_ship", "phase_3_player_ship_sp", this._playerFormation, false, this._escapeShipUpgradePieceList, this.EscapeShipFigurehead, true);
				this._navalShipsLogic.SetDeploymentMode(false);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalAgentsLogic.TransferAgentToShip(Agent.Main, this._playerShip);
				Agent gunnarAgent3 = this._gunnarAgent;
				if (gunnarAgent3 != null && gunnarAgent3.IsActive())
				{
					this._navalAgentsLogic.TransferAgentToShip(this._gunnarAgent, this._playerShip);
				}
				this._playerShip.ShipOrder.SetShipStopOrder();
				this._playerShip.Formation.PlayerOwner = Agent.Main;
			}
			else
			{
				this._playerShip = this.CreateShip("empire_heavy_ship", "phase_3_player_ship_sp", this._playerFormation, false, this._escapeShipUpgradePieceList, this.EscapeShipFigurehead, true);
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalShipsLogic.SetDeploymentMode(false);
				this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.PlayerTeam, false, null);
				this._playerShip.Formation.PlayerOwner = Agent.Main;
			}
			this._navalTrajectoryPlanningLogic.ForceReinitialize();
			Agent.Main.TeleportToPosition(this._playerShip.GetCaptainSpawnGlobalFrame().origin);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000324D0 File Offset: 0x000306D0
		private void ClearPhase2OnPhaseTransition()
		{
			this._phase2EnemyShip1 = null;
			this._phase2EnemyShip2 = null;
			this._phase2EnemyShip3 = null;
			this._phase2EnemyShip4 = null;
			this._phase2EnemyShip5 = null;
			this._phase2EnemyShipStationary1 = null;
			this._phase2EscapeShipPirateTargetFrame1 = null;
			this._phase2EscapeShipPirateTargetFrame2 = null;
			this._phase2EscapeShipPirateTargetFrame3 = null;
			this._phase2EscapeShipPirateTargetFrame4 = null;
			this._phase2EscapeShipPirateTargetFrame5 = null;
			this._currentPhase2EscapeShipTargetPoint = null;
			this._pirateShipTriggerPoints.Clear();
			this._isPirateShipTriggered.Clear();
			this._isPirateShipMovingToTheEscapeShip.Clear();
			this._isPirateShipLostItsCrew.Clear();
			this._limitPirateShipChasingSpeed.Clear();
			this._autoCutLooseTimersForPirateShips.Clear();
			this._isMissionShipBoardedToTheEscapeShip.Clear();
			this._phase2EscapeShipTargetPointEntities.Clear();
			this._phase2EscapeShipTargetPoints.Clear();
			this._playerLeftTheEscapeShipTimer = null;
			this._phase2EscapeShipStuckTimer = null;
			GC.Collect();
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000325A8 File Offset: 0x000307A8
		private void InitializePhase3Part3()
		{
			this._navalAgentsLogic.AssignCaptainToShip(Agent.Main, this._playerShip, null);
			this._playerShip.Formation.PlayerOwner = Agent.Main;
			this.SpawnPhase3EnemyTroops();
			this.SpawnPhase3AllyTroops();
			Agent.Main.SetClothingColor1(4279111698U);
			Agent.Main.SetClothingColor2(4279111698U);
			Agent.Main.UpdateSpawnEquipmentAndRefreshVisuals(Hero.MainHero.BattleEquipment);
			this._gunnarAgent.UpdateSpawnEquipmentAndRefreshVisuals(NavalStorylineData.Gunnar.CharacterObject.Equipment);
			this._gunnarAgent.TeleportToPosition(this._playerShip.GetCaptainSpawnGlobalFrame().origin);
			if (this._isCheckpointInitialize)
			{
				base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
			}
			else
			{
				this._phase3EnemyShip1.FinalizeDeployment(true);
				this._phase3EnemyShip2.FinalizeDeployment(true);
				this._phase3EnemyShip3.FinalizeDeployment(true);
				this._phase3EnemyShip4.FinalizeDeployment(true);
				this._phase3EnemyShip5.FinalizeDeployment(true);
				this._playerShip.FinalizeDeployment(true);
				this._navalTrajectoryPlanningLogic.ForceReinitialize();
			}
			this.TriggerShip(this._phase3EnemyShip1);
			this.TriggerShip(this._phase3EnemyShip2);
			this.TriggerShip(this._phase3EnemyShip3);
			this.TriggerShip(this._phase3EnemyShip4);
			this.TriggerShip(this._phase3EnemyShip5);
			this.TriggerShip(this._phase2AllyShip1);
			this.TriggerShip(this._phase2AllyShip2);
			this.TriggerShip(this._phase2AllyShip3);
			this.TriggerShip(this._phase2AllyShip4);
			this.TriggerShip(this._phase2AllyShip5);
			this._gunnarAgent.Controller = AgentControllerType.AI;
			this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.DefeatEnemies;
			this.State = (this._isCheckpointInitialize ? Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3InProgress : Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeIn);
			this._playerShip.SetController(ShipControllerType.Player, true);
			this.HandlePlayersBridgeAndControlPointUsagesForPhase3InProgress();
			this.AdjustWindDirectionAccordingToTargetFrame(this._playerShip.GlobalFrame, 3f, false);
			this.ShowStartNotifications();
			this.RemoveShipControlPointDescriptionOfAllEnemyShips();
			this._phase3TotalEnemyCount = this.Phase3EnemyShip1TroopCount + this.Phase3EnemyShip2TroopCount + this.Phase3EnemyShip3TroopCount + this.Phase3EnemyShip4TroopCount + this.Phase3EnemyShip5TroopCount;
			foreach (Formation formation in base.Mission.PlayerTeam.FormationsIncludingEmpty)
			{
				formation.PlayerOwner = Agent.Main;
			}
			if (!this._gunnarAgent.IsAlarmed())
			{
				this._gunnarAgent.SetAlarmState(Agent.AIStateFlag.Alarmed);
			}
			if (!this._isCheckpointInitialize)
			{
				this.ClearPhase2OnPhaseTransition();
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00032838 File Offset: 0x00030A38
		private void SpawnPhase3EnemyTroops()
		{
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase3EnemyShip1, this.Phase3EnemyShip1TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase3EnemyShip2, this.Phase3EnemyShip2TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase3EnemyShip3, this.Phase3EnemyShip3TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase3EnemyShip4, this.Phase3EnemyShip4TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase3EnemyShip5, this.Phase3EnemyShip5TroopCount);
			this.AddMissionShipTroops(this._phase3EnemyShip1Troops, this._phase3EnemyShip1, null);
			this.AddMissionShipTroops(this._phase3EnemyShip2Troops, this._phase3EnemyShip2, null);
			this.AddMissionShipTroops(this._phase3EnemyShip3Troops, this._phase3EnemyShip3, null);
			this.AddMissionShipTroops(this._phase3EnemyShip4Troops, this._phase3EnemyShip4, null);
			this.AddMissionShipTroops(this._phase3EnemyShip5Troops, this._phase3EnemyShip5, null);
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.EnemyTeam, false, null);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase3EnemyShip1);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase3EnemyShip2);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase3EnemyShip3);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase3EnemyShip4);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase3EnemyShip5);
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000329AC File Offset: 0x00030BAC
		private void SpawnPhase3AllyTroops()
		{
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._playerShip, this.Phase3PlayerShipTroopCount + 2);
			this.AddMissionShipTroops(this._phase3PlayerShipTroops, this._playerShip, PartyBase.MainParty);
			if (this._isCheckpointInitialize)
			{
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip1, this.Phase2AllyShip1TroopCount + 2);
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip2, this.Phase2AllyShip2TroopCount + 2);
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip3, this.Phase2AllyShip3TroopCount + 2);
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip4, this.Phase2AllyShip4TroopCount + 2);
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase2AllyShip5, this.Phase2AllyShip5TroopCount + 2);
				this.AddMissionShipTroops(this._phase2AllyShip1Troops, this._phase2AllyShip1, PartyBase.MainParty);
				this.AddMissionShipTroops(this._phase2AllyShip2Troops, this._phase2AllyShip2, PartyBase.MainParty);
				this.AddMissionShipTroops(this._phase2AllyShip3Troops, this._phase2AllyShip3, PartyBase.MainParty);
				this.AddMissionShipTroops(this._phase2AllyShip4Troops, this._phase2AllyShip4, PartyBase.MainParty);
				this.AddMissionShipTroops(this._phase2AllyShip5Troops, this._phase2AllyShip5, PartyBase.MainParty);
			}
			this.SpawnBjolgurOnShip(this._phase2AllyShip2);
			this.SpawnLaharOnShip(this._phase2AllyShip3);
			if (this._gunnarAgent == null || !this._gunnarAgent.IsActive())
			{
				this.SpawnGunnarOnShip(this._playerShip);
			}
			this._gunnarAgent.SetMortalityState(Agent.MortalityState.Immortal);
			this._bjolgurAgent.SetMortalityState(Agent.MortalityState.Immortal);
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.PlayerTeam, false, null);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._playerShip);
			if (this._isCheckpointInitialize)
			{
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip1);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip2);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip3);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip4);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase2AllyShip5);
			}
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00032BE4 File Offset: 0x00030DE4
		private void CallReinforcement()
		{
			this._isReinforcementCalled = true;
			this._phase3EnemyReinforcementShip1 = this.CreateShip("empire_medium_ship", "phase_3_enemy_reinforcement_1_sp", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase3EnemyReinforcementShip2 = this.CreateShip("nord_medium_ship", "phase_3_enemy_reinforcement_2_sp", this.GetAvailableEnemyFormation(), false, null, null, true);
			this._phase3EnemyReinforcementShip1.SetCanBeTakenOver(false);
			this._phase3EnemyReinforcementShip2.SetCanBeTakenOver(false);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00032C50 File Offset: 0x00030E50
		private void InitializeReinforcement()
		{
			this._isReinforcementInitialized = true;
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase3EnemyReinforcementShip1, this.Phase3EnemyReinforcementShip1TroopCount);
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this._phase3EnemyReinforcementShip2, this.Phase3EnemyReinforcementShip2TroopCount);
			this._phase3TotalEnemyCount += this.Phase3EnemyReinforcementShip1TroopCount + this.Phase3EnemyReinforcementShip2TroopCount;
			this.AddMissionShipTroops(this._phase3EnemyReinforcementShip1Troops, this._phase3EnemyReinforcementShip1, null);
			this.AddMissionShipTroops(this._phase3EnemyReinforcementShip2Troops, this._phase3EnemyReinforcementShip2, null);
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.EnemyTeam, false, null);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase3EnemyReinforcementShip1);
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._phase3EnemyReinforcementShip2);
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
			this._phase3EnemyReinforcementShip1.FinalizeDeployment(true);
			this._phase3EnemyReinforcementShip2.FinalizeDeployment(true);
			this._navalTrajectoryPlanningLogic.ForceReinitialize();
			base.Mission.PlayerEnemyTeam.MasterOrderController.SelectAllFormations(false);
			base.Mission.PlayerEnemyTeam.MasterOrderController.SetOrder(OrderType.Charge);
			MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(new TextObject("{=jxQc5JVQ}Ah, gods - I see more of them coming up... No rest for my sword-arm today!", null), NavalStorylineData.Gunnar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
			this._dialogNotificationHandleCache.Add(item);
			this._phase3EnemyReinforcementShip1.ShipOrder.SetShipEngageOrder(true);
			this._phase3EnemyReinforcementShip2.ShipOrder.SetShipEngageOrder(true);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00032DD0 File Offset: 0x00030FD0
		private bool CanProceedToPhase4()
		{
			MBReadOnlyList<Agent> activeAgents = base.Mission.PlayerEnemyTeam.ActiveAgents;
			bool flag = activeAgents.Count <= 0;
			if (!flag)
			{
				bool flag2 = true;
				using (List<Agent>.Enumerator enumerator = activeAgents.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Formation != null)
						{
							flag2 = false;
							break;
						}
					}
				}
				flag = flag2;
			}
			return flag;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00032E48 File Offset: 0x00031048
		public void TriggerInitializePhase4()
		{
			if (Agent.Main.IsUsingGameObject)
			{
				Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase4Part1;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00032E6A File Offset: 0x0003106A
		public void CompletePhase3ToPhase4Transition()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4InProgress;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00032E74 File Offset: 0x00031074
		private void ShowStartNotifications()
		{
			MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(new TextObject("{=a1IqRXcx}Ahoy to you, Gunnar! An exemplary escape! Is the captive safe?", null), NavalStorylineData.Lahar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
			this._dialogNotificationHandleCache.Add(item);
			MBInformationManager.DialogNotificationHandle item2 = CampaignInformationManager.AddDialogLine(new TextObject("{=EdYmUbcM}You two snatched their ship right out from under their noses! A fine story to tell my brothers, if we survive this.", null), NavalStorylineData.Bjolgur.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
			this._dialogNotificationHandleCache.Add(item2);
			MBInformationManager.DialogNotificationHandle item3 = CampaignInformationManager.AddDialogLine(new TextObject("{=HgdLgYtA}Ahoy to you, Bjolgur! And ahoy to you, Lahar! She is indeed safe, with us. But now it looks like the whole pack of Hounds are coming baying out to meet us. You two brave fellows get on our flanks, and we'll meet them prow to prow", null), NavalStorylineData.Gunnar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
			this._dialogNotificationHandleCache.Add(item3);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00032F00 File Offset: 0x00031100
		private void ClearPhase4OnPhaseTransition()
		{
			if (this._phase2AllyShip1 != null)
			{
				((Ship)this._phase2AllyShip1.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip2 != null)
			{
				((Ship)this._phase2AllyShip2.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip3 != null)
			{
				((Ship)this._phase2AllyShip3.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip4 != null)
			{
				((Ship)this._phase2AllyShip4.ShipOrigin).Owner = null;
			}
			if (this._phase2AllyShip5 != null)
			{
				((Ship)this._phase2AllyShip5.ShipOrigin).Owner = null;
			}
			this._phase2AllyShip1 = null;
			this._phase2AllyShip2 = null;
			this._phase2AllyShip3 = null;
			this._phase2AllyShip4 = null;
			this._phase2AllyShip5 = null;
			this._phase3EnemyShip1 = null;
			this._phase3EnemyShip2 = null;
			this._phase3EnemyShip3 = null;
			this._phase3EnemyShip4 = null;
			this._phase3EnemyShip5 = null;
			this._phase3EnemyReinforcementShip1 = null;
			this._phase3EnemyReinforcementShip2 = null;
			this._phase3TriggerVolumeBox = null;
			this._allyShipTargetKeysBuffer.Clear();
			this._assignedEnemyShips.Clear();
			GC.Collect();
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00033019 File Offset: 0x00031219
		public void TriggerInitializeBossFight()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeBossFightPart1;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00033023 File Offset: 0x00031223
		public void CompletePhase4ToBossFightTransition()
		{
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.StartBossFightConversation;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00033030 File Offset: 0x00031230
		private void HandlePlayersBridgeAndControlPointUsagesForPhase3InProgress()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in missionShip.AttachmentMachines)
				{
					foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
					{
						standingPoint.IsDisabledForPlayers = false;
					}
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in missionShip.AttachmentPointMachines)
				{
					foreach (StandingPoint standingPoint2 in shipAttachmentPointMachine.StandingPoints)
					{
						standingPoint2.IsDisabledForPlayers = false;
					}
				}
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0003317C File Offset: 0x0003137C
		public void OnPurigCutsceneStarted()
		{
			this._isPurigCutsceneStarted = true;
			this._playerShip.ShipOrder.SetShipStopOrder();
			this._playerShip.SetAnchor(true, false, 1f);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x000331A8 File Offset: 0x000313A8
		public void OnPurigShipCutsceneEnded()
		{
			this._playerShip.SetAnchor(false, false, 1f);
			if (this._isPlayerUsingShipAtTheStartOfThePurigCutscene)
			{
				Agent.Main.HandleStartUsingAction(this._playerStandingPointAtTheStartOfThePurigCutscene, -1);
				this._isPlayerUsingShipAtTheStartOfThePurigCutscene = false;
				this._playerStandingPointAtTheStartOfThePurigCutscene = null;
			}
			this._playerShip.ShipOrder.SetShipEngageOrder(this.Phase4PurigShip);
			this.Phase4PurigShip.ShipOrder.SetShipEngageOrder(this._playerShip);
			this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.DefeatPurigsShip;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00033224 File Offset: 0x00031424
		private void CheckIfEnemyAgentFallIntoTheWater()
		{
			MBReadOnlyList<Agent> activeAgents = base.Mission.PlayerEnemyTeam.ActiveAgents;
			if (activeAgents.Count < 10)
			{
				for (int i = activeAgents.Count - 1; i >= 0; i--)
				{
					Agent agent = activeAgents[i];
					if (agent.IsInWater())
					{
						agent.FadeOut(true, false);
					}
				}
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00033278 File Offset: 0x00031478
		public void GetIntendedMainAgentDirectionForBossFight(out Vec3 direction)
		{
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("naval_boss_fight_player_sp");
			GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("naval_boss_fight_enemy_boss_sp");
			direction = (gameEntity2.GlobalPosition - gameEntity.GlobalPosition).NormalizedCopy();
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x000332D0 File Offset: 0x000314D0
		private void CollectPurigCutsceneNotifications()
		{
			StringHelpers.SetCharacterProperties("QUEST_5_COMPANION", NavalStorylineData.Gunnar.CharacterObject, null, false);
			this._purigNotifications.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=jm8pWVv6}Who dares provoke the Hounds in their lair? Is that you, {QUEST_5_COMPANION.NAME}? You and your companion? I will fall upon you like an eagle and tear out your livers, I will shatter your ships to splinters!", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Purig.CharacterObject));
			this._purigNotifications.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=qPaqVlQX}I will spill your blood upon the waters, I will send your corpses to the slimy depths!", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Purig.CharacterObject));
			this._purigNotifications.Enqueue(new Quest5SetPieceBattleMissionController.ConversationSound(new TextObject("{=SdqOuRuL}Your skull will be a home for scuttling things and Ran shall make a toothpick of your shin-bone! Do you hear me!", null), MBInformationManager.NotificationPriority.Medium, NavalStorylineData.Purig.CharacterObject));
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00033368 File Offset: 0x00031568
		private void CheckAndPlayPurigCutsceneNotifications()
		{
			if (this._isPurigCutsceneStarted && !this._purigNotifications.IsEmpty<Quest5SetPieceBattleMissionController.ConversationSound>())
			{
				Quest5SetPieceBattleMissionController.ConversationSound conversationSound = this._purigNotifications.Dequeue();
				MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(conversationSound.Line, conversationSound.Character, null, 0, conversationSound.Priority);
				this._dialogNotificationHandleCache.Add(item);
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x000333BC File Offset: 0x000315BC
		private void InitializePhase4Part1()
		{
			this._playerShip.ShipOrder.SetShipStopOrder();
			this.Phase4PurigShip = this.CreateShip("purigs_roundship_storyline", "phase_4_purig_ship_sp", this.GetAvailableEnemyFormation(), false, this._phase4PurigsShipUpgradePieceList, null, true);
			this.Phase4PurigShip.SetCanBeTakenOver(false);
			if (this._playerShip == null)
			{
				this._isCheckpointInitialize = true;
				this._playerShip = this.CreateShip("ship_dromon_storyline", "phase_3_player_ship_sp", this._playerFormation, false, this._escapeShipUpgradePieceList, null, true);
			}
			this.CollectPurigCutsceneNotifications();
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase4Part2;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0003344C File Offset: 0x0003164C
		private void InitializePhase4Part2()
		{
			this.Phase4PurigShip.SetController(ShipControllerType.AI, true);
			ShipOrder shipOrder = this.Phase4PurigShip.ShipOrder;
			Vec2 asVec = base.Mission.Scene.FindEntityWithTag("phase_3_enemy_ship_5_sp").GlobalPosition.AsVec2;
			shipOrder.SetShipMovementOrder(asVec);
			this.SpawnPhase4EnemyTroops();
			this.Phase4PurigShip.FinalizeDeployment(true);
			this._navalTrajectoryPlanningLogic.ForceReinitialize();
			if (this._isCheckpointInitialize)
			{
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._playerShip.Formation.PlayerOwner = Agent.Main;
				this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
				this.SpawnGunnarOnShip(this._playerShip);
				this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.PlayerTeam, false, null);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this._playerShip);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalShipsLogic.SetDeploymentMode(false);
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4InProgress;
			}
			else
			{
				this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeIn;
			}
			this.RemoveShipControlPointDescriptionOfAllEnemyShips();
			this._purigShipAgents = new List<Agent>(this._navalAgentsLogic.GetActiveAgentsOfShip(this.Phase4PurigShip));
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00033598 File Offset: 0x00031798
		private void SpawnPhase4EnemyTroops()
		{
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("sea_hounds");
			this._navalAgentsLogic.SetDesiredTroopCountOfShip(this.Phase4PurigShip, 40);
			for (int i = 0; i < 40; i++)
			{
				this._navalAgentsLogic.AddReservedTroopToShip(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor)), this.Phase4PurigShip);
			}
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.EnemyTeam, false, null);
			this.SpawnImmortalAgents();
			this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(this.Phase4PurigShip);
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00033650 File Offset: 0x00031850
		private void SpawnImmortalAgents()
		{
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("sp_immortal_purig");
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Purig.CharacterObject).TroopOrigin(new PartyAgentOrigin(this._enemyParty.Party, NavalStorylineData.Purig.CharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerEnemyTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			Vec2 asVec = globalFrame.rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(asVec).NoHorses(true).NoWeapons(false);
			this._purigAgent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
			this._purigAgent.SetTeam(Team.Invalid, true);
			this._purigAgent.SetAlarmState(Agent.AIStateFlag.None);
			this._purigAgent.SetIsAIPaused(true);
			this._purigAgent.SetMortalityState(Agent.MortalityState.Immortal);
			foreach (Agent agent in base.Mission.Agents)
			{
				if (agent.Team == base.Mission.PlayerEnemyTeam && this.Phase4PurigShip.GetIsAgentOnShip(agent, false))
				{
					this._purigShipAgents.Add(agent);
				}
			}
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("sea_hounds");
			GameEntity gameEntity2 = Mission.Current.Scene.FindEntityWithTag("sp_immortal_bodyguard_1");
			AgentBuildData agentBuildData4 = new AgentBuildData(@object).TroopOrigin(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam);
			globalPosition = gameEntity2.GlobalPosition;
			AgentBuildData agentBuildData5 = agentBuildData4.InitialPosition(globalPosition);
			globalFrame = gameEntity2.GetGlobalFrame();
			asVec = globalFrame.rotation.f.AsVec2;
			AgentBuildData agentBuildData6 = agentBuildData5.InitialDirection(asVec).NoHorses(true).NoWeapons(false);
			this._purigBodyguard1 = Mission.Current.SpawnAgent(agentBuildData6, false, null, null);
			this._purigBodyguard1.SetTeam(Team.Invalid, true);
			this._purigBodyguard1.SetAlarmState(Agent.AIStateFlag.None);
			this._purigBodyguard1.SetIsAIPaused(true);
			this._purigBodyguard1.SetMortalityState(Agent.MortalityState.Immortal);
			GameEntity gameEntity3 = Mission.Current.Scene.FindEntityWithTag("sp_immortal_bodyguard_2");
			AgentBuildData agentBuildData7 = new AgentBuildData(@object).TroopOrigin(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam);
			globalPosition = gameEntity3.GlobalPosition;
			AgentBuildData agentBuildData8 = agentBuildData7.InitialPosition(globalPosition);
			globalFrame = gameEntity3.GetGlobalFrame();
			asVec = globalFrame.rotation.f.AsVec2;
			AgentBuildData agentBuildData9 = agentBuildData8.InitialDirection(asVec).NoHorses(true).NoWeapons(false);
			this._purigBodyguard2 = Mission.Current.SpawnAgent(agentBuildData9, false, null, null);
			this._purigBodyguard2.SetTeam(Team.Invalid, true);
			this._purigBodyguard2.SetAlarmState(Agent.AIStateFlag.None);
			this._purigBodyguard2.SetIsAIPaused(true);
			this._purigBodyguard2.SetMortalityState(Agent.MortalityState.Immortal);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00033968 File Offset: 0x00031B68
		private void InitializeNavalBossFightPart1()
		{
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			this.Phase4PurigShip.ShipOrder.SetShipStopOrder();
			this.Phase4PurigShip.SetShipOrderActive(false);
			this.Phase4PurigShip.SetAnchor(true, false, 1f);
			this.BossFightConversationCameraGameEntity = Mission.Current.Scene.FindEntityWithTag("sp_boss_fight_camera");
			MBObjectManager.Instance.GetObject<CharacterObject>("gangradirs_kin_melee");
			MBObjectManager.Instance.GetObject<CharacterObject>("sea_hounds");
			this._duelPhaseAllyAgents = new List<Agent>();
			this._duelPhaseEnemyAgents = new List<Agent>();
			this._playerSpawnPointEntity = Mission.Current.Scene.FindEntityWithTag("naval_boss_fight_player_sp");
			if (Agent.Main.IsUsingGameObject)
			{
				Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				missionShip.SetController(ShipControllerType.None, false);
			}
			Agent.Main.TeleportToPosition(this._playerSpawnPointEntity.GlobalPosition);
			List<GameEntity> list = new List<GameEntity>();
			this.GetAllyFrames(out list);
			if (this._gunnarAgent != null && this._gunnarAgent.IsActive())
			{
				this._gunnarAgent.ClearTargetFrame();
				GameEntity gameEntity = list.First<GameEntity>();
				this._gunnarAgent.TeleportToPosition(gameEntity.GlobalPosition);
				list.Remove(gameEntity);
				this._duelPhaseAllyAgents.Add(this._gunnarAgent);
			}
			if (this._bjolgurAgent != null && this._bjolgurAgent.IsActive())
			{
				this._bjolgurAgent.ClearTargetFrame();
				GameEntity gameEntity2 = list.First<GameEntity>();
				this._bjolgurAgent.TeleportToPosition(gameEntity2.GlobalPosition);
				list.Remove(gameEntity2);
				this._duelPhaseAllyAgents.Add(this._bjolgurAgent);
			}
			this._enemyBossSpawnPointEntity = Mission.Current.Scene.FindEntityWithTag("naval_boss_fight_enemy_boss_sp");
			this._purigAgent.SetTeam(base.Mission.PlayerEnemyTeam, true);
			this._purigAgent.TeleportToPosition(this._enemyBossSpawnPointEntity.GlobalPosition);
			this._purigAgent.SetIsAIPaused(false);
			this._purigAgent.SetMortalityState(Agent.MortalityState.Mortal);
			this._duelPhaseEnemyAgents.Add(this._purigAgent);
			this._navalAgentsLogic.AddAgentToShip(this._purigAgent, this.Phase4PurigShip);
			List<GameEntity> list2 = new List<GameEntity>();
			this.GetEnemyFrames(out list2);
			this._purigBodyguard1.SetTeam(base.Mission.PlayerEnemyTeam, true);
			this._purigBodyguard1.TeleportToPosition(list2[0].GlobalPosition);
			this._purigBodyguard1.SetIsAIPaused(false);
			this._purigBodyguard1.SetMortalityState(Agent.MortalityState.Mortal);
			this._duelPhaseEnemyAgents.Add(this._purigBodyguard1);
			this._navalAgentsLogic.AddAgentToShip(this._purigBodyguard1, this.Phase4PurigShip);
			this._purigBodyguard2.SetTeam(base.Mission.PlayerEnemyTeam, true);
			this._purigBodyguard2.TeleportToPosition(list2[1].GlobalPosition);
			this._purigBodyguard2.SetIsAIPaused(false);
			this._purigBodyguard2.SetMortalityState(Agent.MortalityState.Mortal);
			this._duelPhaseEnemyAgents.Add(this._purigBodyguard2);
			this._navalAgentsLogic.AddAgentToShip(this._purigBodyguard2, this.Phase4PurigShip);
			this.RemoveAllAgentsExcept(new List<Agent>
			{
				Agent.Main,
				this._gunnarAgent,
				this._bjolgurAgent,
				this._purigAgent,
				this._purigBodyguard1,
				this._purigBodyguard2
			});
			foreach (ShipAttachmentMachine shipAttachmentMachine in this.Phase4PurigShip.AttachmentMachines)
			{
				if (shipAttachmentMachine.IsShipAttachmentMachineBridged())
				{
					shipAttachmentMachine.DisconnectAttachment();
				}
				foreach (StandingPoint standingPoint in shipAttachmentMachine.StandingPoints)
				{
					standingPoint.IsDisabledForPlayers = true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this.Phase4PurigShip.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null)
				{
					shipAttachmentPointMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
				}
				foreach (StandingPoint standingPoint2 in shipAttachmentPointMachine.StandingPoints)
				{
					standingPoint2.IsDisabledForPlayers = true;
				}
			}
			this.Phase4PurigShip.SetCustomSailSetting(true, SailInput.Raised);
			this.Phase4PurigShip.ShipOrder.SetShipStopOrder();
			this.Phase4PurigShip.SetAnchor(true, false, 1f);
			this._playerShip.ShipOrder.SetShipStopOrder();
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
			this.ClearPhase4OnPhaseTransition();
			this._navalTrajectoryPlanningLogic.ForceReinitialize();
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00033EA8 File Offset: 0x000320A8
		private void InitializeNavalBossFightPart2()
		{
			foreach (Agent agent in this._duelPhaseAllyAgents.Concat(this._duelPhaseEnemyAgents))
			{
				if (agent != Agent.Main)
				{
					this.ResetAgentForBossFight(agent);
				}
			}
			if (this._gunnarAgent != null && this._gunnarAgent.IsActive())
			{
				this._gunnarAgent.SetTargetPosition(this._gunnarAgent.Position.AsVec2);
				this._gunnarAgent.SetAlarmState(Agent.AIStateFlag.None);
			}
			if (this._bjolgurAgent != null && this._bjolgurAgent.IsActive())
			{
				this._bjolgurAgent.SetTargetPosition(this._bjolgurAgent.Position.AsVec2);
				this._bjolgurAgent.SetAlarmState(Agent.AIStateFlag.None);
			}
			Agent.Main.SetLookAgent(this._purigAgent);
			this._purigAgent.SetLookAgent(Agent.Main);
			foreach (Formation formation in base.Mission.Teams.Attacker.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.SetMovementOrder(MovementOrder.MovementOrderStop);
				}
			}
			foreach (Formation formation2 in base.Mission.Teams.Defender.FormationsIncludingEmpty)
			{
				if (formation2.CountOfUnits > 0)
				{
					formation2.SetMovementOrder(MovementOrder.MovementOrderStop);
				}
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0003406C File Offset: 0x0003226C
		private void RemoveAllAgentsExcept(List<Agent> exceptionAgents)
		{
			for (int i = base.Mission.Agents.Count - 1; i >= 0; i--)
			{
				Agent agent = base.Mission.Agents[i];
				if (agent.IsActive() && !exceptionAgents.Contains(agent))
				{
					agent.FadeOut(true, false);
				}
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000340C1 File Offset: 0x000322C1
		public void StartBossFight(bool isDuel)
		{
			this._instructionState = Quest5SetPieceBattleMissionController.Quest5InstructionState.DefeatPurig;
			this.BossFightConversationCameraGameEntity = null;
			if (isDuel)
			{
				this.BossFightState = Quest5SetPieceBattleMissionController.BossFightStateEnum.Duel;
				this.StartBossFightDuelModeInternal();
				return;
			}
			this.BossFightState = Quest5SetPieceBattleMissionController.BossFightStateEnum.All;
			this.BossFightOutCome = Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerRefusedTheDuel;
			this.StartBossFightBattleModeInternal();
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x000340F8 File Offset: 0x000322F8
		private void StartBossFightDuelModeInternal()
		{
			this.ResetAgentForBossFight(this._purigAgent);
			base.Mission.GetMissionBehavior<MissionConversationLogic>().DisableStartConversation(true);
			foreach (Agent agent in this._duelPhaseAllyAgents)
			{
				if (!agent.IsMainAgent)
				{
					agent.SetTeam(Team.Invalid, true);
					WorldPosition worldPosition = agent.GetWorldPosition();
					agent.SetScriptedPosition(ref worldPosition, false, Agent.AIScriptedFrameFlags.None);
					agent.SetLookAgent(Agent.Main);
				}
			}
			foreach (Agent agent2 in this._duelPhaseEnemyAgents)
			{
				if (agent2 != this._purigAgent)
				{
					agent2.SetTeam(Team.Invalid, true);
					WorldPosition worldPosition2 = agent2.GetWorldPosition();
					agent2.SetScriptedPosition(ref worldPosition2, false, Agent.AIScriptedFrameFlags.None);
					agent2.SetLookAgent(this._purigAgent);
					agent2.SetTargetPosition(agent2.Position.AsVec2);
				}
			}
			this._purigAgent.SetTargetAgent(Agent.Main);
			this._purigAgent.Formation.AI.ResetBehaviorWeights();
			this._purigAgent.HumanAIComponent.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Charge, ArrangementOrder.ArrangementOrderEnum.Line);
			this._purigAgent.SetAlarmState(Agent.AIStateFlag.Alarmed);
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightInProgressAsDuel;
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00034260 File Offset: 0x00032460
		private void StartBossFightBattleModeInternal()
		{
			foreach (Agent agent in this._duelPhaseAllyAgents.Concat(this._duelPhaseEnemyAgents))
			{
				if (agent != Agent.Main)
				{
					this.ResetAgentForBossFight(agent);
				}
			}
			base.Mission.GetMissionBehavior<MissionConversationLogic>().DisableStartConversation(true);
			this._purigAgent.Formation.AI.ResetBehaviorWeights();
			this._purigAgent.HumanAIComponent.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Charge, ArrangementOrder.ArrangementOrderEnum.Line);
			this._purigAgent.SetAlarmState(Agent.AIStateFlag.Alarmed);
			base.Mission.PlayerTeam.SetIsEnemyOf(base.Mission.PlayerEnemyTeam, true);
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.BossFightInProgressAsAll;
			foreach (Agent agent2 in this._duelPhaseEnemyAgents)
			{
				agent2.Formation.AI.ResetBehaviorWeights();
				agent2.HumanAIComponent.RefreshBehaviorValues(MovementOrder.MovementOrderEnum.Charge, ArrangementOrder.ArrangementOrderEnum.Line);
				agent2.SetAlarmState(Agent.AIStateFlag.Alarmed);
			}
			foreach (Agent agent3 in this._duelPhaseAllyAgents)
			{
				if (!agent3.IsMainAgent)
				{
					agent3.SetAlarmState(Agent.AIStateFlag.Alarmed);
				}
			}
			base.Mission.PlayerTeam.PlayerOrderController.SelectAllFormations(false);
			base.Mission.PlayerTeam.PlayerOrderController.SetOrder(OrderType.Charge);
			base.Mission.PlayerEnemyTeam.MasterOrderController.SelectAllFormations(false);
			base.Mission.PlayerEnemyTeam.MasterOrderController.SetOrder(OrderType.Charge);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0003442C File Offset: 0x0003262C
		private void ResetAgentForBossFight(Agent agent)
		{
			if (agent.IsUsingGameObject)
			{
				agent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			agent.ClearTargetFrame();
			ActionIndexCache act_none = ActionIndexCache.act_none;
			float blendInPeriod = -0.2f;
			agent.SetActionChannel(1, act_none, false, (AnimFlags)72UL, 0f, 1f, blendInPeriod, 0.4f, 0f, false, -0.2f, 0, true);
			agent.SetActionChannel(0, act_none, false, (AnimFlags)72UL, 0f, 1f, blendInPeriod, 0.4f, 0f, false, -0.2f, 0, true);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x000344B1 File Offset: 0x000326B1
		private void StartBossFightConversation()
		{
			this._gunnarAgent.SetMortalityState(Agent.MortalityState.Mortal);
			this._bjolgurAgent.SetMortalityState(Agent.MortalityState.Mortal);
			MissionConversationLogic missionBehavior = base.Mission.GetMissionBehavior<MissionConversationLogic>();
			missionBehavior.DisableStartConversation(false);
			missionBehavior.StartConversation(this._purigAgent, false, false);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x000344EC File Offset: 0x000326EC
		private void GetAllyFrames(out List<GameEntity> allyFrames)
		{
			allyFrames = new List<GameEntity>();
			for (int i = 0; i < 2; i++)
			{
				GameEntity item = Mission.Current.Scene.FindEntityWithTag("naval_boss_fight_player_ally_sp_" + (i + 1));
				allyFrames.Add(item);
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00034538 File Offset: 0x00032738
		private void GetEnemyFrames(out List<GameEntity> enemyFrames)
		{
			enemyFrames = new List<GameEntity>();
			for (int i = 0; i < 2; i++)
			{
				GameEntity item = Mission.Current.Scene.FindEntityWithTag("naval_boss_fight_player_enemy_sp_" + (i + 1));
				enemyFrames.Add(item);
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00034584 File Offset: 0x00032784
		private void OnDuelOver(BattleSideEnum winnerSide)
		{
			AgentVictoryLogic missionBehavior = base.Mission.GetMissionBehavior<AgentVictoryLogic>();
			if (missionBehavior != null)
			{
				missionBehavior.SetCheerActionGroup(AgentVictoryLogic.CheerActionGroupEnum.HighCheerActions);
			}
			if (missionBehavior != null)
			{
				missionBehavior.SetCheerReactionTimerSettings(0.25f, 3f);
			}
			this._winnerSide = winnerSide;
			if (winnerSide == base.Mission.PlayerTeam.Side)
			{
				if (this.BossFightState == Quest5SetPieceBattleMissionController.BossFightStateEnum.Duel)
				{
					this.BossFightOutCome = Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedAndWonTheDuel;
				}
				MapEvent.PlayerMapEvent.SetOverrideWinner(base.Mission.PlayerTeam.Side);
			}
			else
			{
				this.BossFightOutCome = Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerDefeatedWaitingForConversation;
				MapEvent.PlayerMapEvent.SetOverrideWinner(base.Mission.PlayerEnemyTeam.Side);
			}
			this.LastHitCheckpoint = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.End;
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.End;
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00034638 File Offset: 0x00032838
		private MissionShip CreateShip(string shipHullId, string spawnPointId, Formation formation, bool spawnAnchored = false, List<KeyValuePair<string, string>> additionalUpgradePieces = null, Figurehead figurehead = null, bool checkForFreeArea = true)
		{
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag(spawnPointId);
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, false, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			Ship ship = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>(shipHullId));
			if (formation.Team == base.Mission.PlayerEnemyTeam)
			{
				ship.Owner = this._enemyParty.Party;
			}
			else if (formation.Team == base.Mission.PlayerTeam)
			{
				ship.Owner = PartyBase.MainParty;
				ship.CanHaveUnlockedPieces = true;
			}
			if (additionalUpgradePieces != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in additionalUpgradePieces)
				{
					if (!string.IsNullOrEmpty(keyValuePair.Value))
					{
						ShipUpgradePiece @object = MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value);
						ship.EquipUpgradePiece(keyValuePair.Key, @object);
					}
				}
			}
			if (figurehead != null)
			{
				ship.ChangeFigurehead(figurehead);
			}
			MatrixFrame identity = MatrixFrame.Identity;
			Vec3 globalPosition = gameEntity.GlobalPosition;
			globalPosition.z = base.Mission.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, true, false);
			identity.origin = globalPosition;
			identity.rotation.f = globalFrame.rotation.f.AsVec2.Normalized().ToVec3(0f);
			identity.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			MissionShip missionShip = this._navalShipsLogic.SpawnShip(ship, identity, formation.Team, formation, spawnAnchored, FormationClass.NumberOfRegularFormations, checkForFreeArea);
			missionShip.ShipOrder.FormationJoinShip(formation);
			return missionShip;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0003482C File Offset: 0x00032A2C
		private Formation GetAvailableAllyFormation()
		{
			Formation formation = this._availableAllyFormations.FirstOrDefault<Formation>();
			if (formation != null)
			{
				this._availableAllyFormations.Remove(formation);
			}
			else
			{
				MBReadOnlyList<MissionShip> allShips = this._navalShipsLogic.AllShips;
				for (int i = allShips.Count - 1; i >= 0; i--)
				{
					MissionShip missionShip = allShips[i];
					if (missionShip.Formation.Team == base.Mission.PlayerTeam)
					{
						MBReadOnlyList<Agent> activeAgentsOfShip = this._navalAgentsLogic.GetActiveAgentsOfShip(missionShip);
						if (activeAgentsOfShip == null || activeAgentsOfShip.IsEmpty<Agent>())
						{
							formation = missionShip.Formation;
							this.RemoveShipInternal(missionShip);
							this._navalTrajectoryPlanningLogic.ForceReinitialize();
							break;
						}
					}
				}
			}
			return formation;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000348D0 File Offset: 0x00032AD0
		private void SpawnGunnarOnShip(MissionShip ship)
		{
			WeakGameEntity gameEntity = ship.LeftSideShipOarMachines.GetRandomElement<ShipOarMachine>().GameEntity;
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Gunnar.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, NavalStorylineData.Gunnar.CharacterObject, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			Vec2 vec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(vec).NoHorses(true).NoWeapons(false).Banner(base.Mission.PlayerTeam.Banner);
			this._gunnarAgent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
			this._navalAgentsLogic.SetIgnoreTroopCapacities(true);
			this._navalAgentsLogic.AddAgentToShip(this._gunnarAgent, ship);
			this._gunnarAgentNavalComponent = this._gunnarAgent.GetComponent<AgentNavalComponent>();
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x000349D2 File Offset: 0x00032BD2
		private void TriggerShip(MissionShip ship)
		{
			ship.SetAnchor(false, false, 1f);
			ship.Formation.SetControlledByAI(true, false);
			ship.SetShipOrderActive(true);
			ship.ShipOrder.SetShipEngageOrder(true);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00034A04 File Offset: 0x00032C04
		private void SpawnCrusasOnShip(MissionShip ship)
		{
			WeakGameEntity gameEntity = ship.LeftSideShipOarMachines.GetRandomElement<ShipOarMachine>().GameEntity;
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Prusas.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, NavalStorylineData.Prusas.CharacterObject, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			Vec2 vec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(vec).NoHorses(true).NoWeapons(false);
			this._crusasAgent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
			this._navalAgentsLogic.AddAgentToShip(this._crusasAgent, ship);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00034AD4 File Offset: 0x00032CD4
		private void SpawnLaharOnShip(MissionShip ship)
		{
			WeakGameEntity gameEntity = ship.LeftSideShipOarMachines.GetRandomElement<ShipOarMachine>().GameEntity;
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Lahar.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, NavalStorylineData.Lahar.CharacterObject, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			Vec2 vec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(vec).NoHorses(true).NoWeapons(false);
			this._laharAgent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
			this._navalAgentsLogic.AddAgentToShip(this._laharAgent, ship);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00034BA4 File Offset: 0x00032DA4
		private void SpawnBjolgurOnShip(MissionShip ship)
		{
			WeakGameEntity gameEntity = ship.LeftSideShipOarMachines.GetRandomElement<ShipOarMachine>().GameEntity;
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Bjolgur.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, NavalStorylineData.Bjolgur.CharacterObject, -1, default(UniqueTroopDescriptor), false, true)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			Vec2 vec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(vec).NoHorses(true).NoWeapons(false);
			this._bjolgurAgent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
			this._navalAgentsLogic.AddAgentToShip(this._bjolgurAgent, ship);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00034C74 File Offset: 0x00032E74
		private void AddAvailableAllyFormation(Formation formation)
		{
			if (!this._availableAllyFormations.Contains(formation))
			{
				this._availableAllyFormations.Add(formation);
				return;
			}
			Debug.FailedAssert("Formation has been already added.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\Quest5SetPieceBattleMissionController.cs", "AddAvailableAllyFormation", 6268);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00034CAC File Offset: 0x00032EAC
		private Formation GetAvailableEnemyFormation()
		{
			Formation formation = this._availableEnemyFormations.FirstOrDefault<Formation>();
			if (formation != null)
			{
				this._availableEnemyFormations.Remove(formation);
			}
			else
			{
				foreach (Formation formation2 in base.Mission.PlayerEnemyTeam.FormationsIncludingEmpty)
				{
					if (!this._navalShipsLogic.IsAShipAssignedToFormation(formation2))
					{
						formation = formation2;
						break;
					}
				}
				if (formation == null)
				{
					MissionShip missionShip = null;
					int num = 0;
					MBReadOnlyList<MissionShip> allShips = this._navalShipsLogic.AllShips;
					for (int i = allShips.Count - 1; i >= 0; i--)
					{
						MissionShip missionShip2 = allShips[i];
						if (missionShip2.Formation.Team == base.Mission.PlayerEnemyTeam)
						{
							MBReadOnlyList<Agent> activeAgentsOfShip = this._navalAgentsLogic.GetActiveAgentsOfShip(missionShip2);
							if (missionShip2 != this._phase3EnemyReinforcementShip1 && missionShip2 != this._phase3EnemyReinforcementShip2)
							{
								if (activeAgentsOfShip == null || activeAgentsOfShip.IsEmpty<Agent>())
								{
									formation = missionShip2.Formation;
									this.RemoveShipInternal(missionShip2);
									this._navalTrajectoryPlanningLogic.ForceReinitialize();
									break;
								}
								if (missionShip == null || activeAgentsOfShip.Count < num)
								{
									missionShip = missionShip2;
									num = activeAgentsOfShip.Count;
								}
							}
						}
					}
					if (formation == null && missionShip != null)
					{
						formation = missionShip.Formation;
						this.RemoveShipInternal(missionShip);
						this._navalTrajectoryPlanningLogic.ForceReinitialize();
					}
				}
			}
			return formation;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00034E18 File Offset: 0x00033018
		private void AddAvailableEnemyFormation(Formation formation)
		{
			if (!this._availableEnemyFormations.Contains(formation))
			{
				this._availableEnemyFormations.Add(formation);
				return;
			}
			Debug.FailedAssert("Formation has been already added.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\Quest5SetPieceBattleMissionController.cs", "AddAvailableEnemyFormation", 6354);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00034E50 File Offset: 0x00033050
		private void AdjustWindDirectionAccordingToTargetFrame(MatrixFrame frame, float windPowerMultiplier, bool addRandomRotation = false)
		{
			Vec2 vec = frame.rotation.f.AsVec2;
			Vec2 v = vec.Normalized();
			Scene scene = Mission.Current.Scene;
			vec = v * windPowerMultiplier;
			scene.SetGlobalWindVelocity(vec);
			Scene scene2 = Mission.Current.Scene;
			vec = v * windPowerMultiplier;
			scene2.SetGlobalWindStrengthVector(vec);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00034EAC File Offset: 0x000330AC
		private void TriggerMissionFailPopup()
		{
			this._isMissionFailPopUpTriggered = true;
			InformationManager.ShowInquiry(new InquiryData(new TextObject("{=wQbfWNZO}Mission Failed!", null).ToString(), new TextObject("{=xOhvBfoE}You have been caught.", null).ToString(), true, false, GameTexts.FindText("str_ok", null).ToString(), string.Empty, new Action(this.EndMissionWithAutoContinueFromCheckpoint), null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00034F20 File Offset: 0x00033120
		private void CheckIfMainAgentLeftTheEscapeShip()
		{
			if (Agent.Main.IsActive())
			{
				if (this.EscapeShip.GetIsAgentOnShip(Agent.Main, false))
				{
					this._playerLeftTheEscapeShipTimer = null;
					return;
				}
				if (this._playerLeftTheEscapeShipTimer == null)
				{
					MBInformationManager.DialogNotificationHandle item = CampaignInformationManager.AddDialogLine(new TextObject("{=n17xuLkd*}Get back on our ship! Don't risk getting left behind!", null), NavalStorylineData.Gunnar.CharacterObject, null, 0, MBInformationManager.NotificationPriority.High);
					this._dialogNotificationHandleCache.Add(item);
					this._playerLeftTheEscapeShipTimer = new MissionTimer(10f);
					return;
				}
				if (!this._isMissionFailPopUpTriggered && this._playerLeftTheEscapeShipTimer.Check(false))
				{
					this.TriggerMissionFailPopup();
					this._playerLeftTheEscapeShipTimer = null;
				}
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00034FC0 File Offset: 0x000331C0
		private void EndMissionWithAutoContinueFromCheckpoint()
		{
			this.ShouldMissionContinueFromCheckpoint = true;
			this.MakeGunnarStopUsingGameObjectBeforeMissionEnd();
			foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
			{
				CampaignInformationManager.ClearDialogNotification(handle, true);
			}
			this._dialogNotificationHandleCache.Clear();
			this.State = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.End;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00035034 File Offset: 0x00033234
		private void RemoveGunnarsHelmet()
		{
			if (this._gunnarAgent != null && this._gunnarAgent.IsActive())
			{
				Equipment equipment = this.GetScriptedStealthEquipment().Clone(false);
				for (int i = 0; i < 12; i++)
				{
					if (i == 5)
					{
						equipment[i] = EquipmentElement.Invalid;
						break;
					}
				}
				this._gunnarAgent.UpdateSpawnEquipmentAndRefreshVisuals(equipment);
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00035090 File Offset: 0x00033290
		private void AddMissionShipTroops(List<KeyValuePair<string, int>> troops, MissionShip ship, PartyBase party = null)
		{
			this._navalAgentsLogic.SetIgnoreTroopCapacities(ship, true);
			foreach (KeyValuePair<string, int> keyValuePair in troops)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(keyValuePair.Key);
				int value = keyValuePair.Value;
				for (int i = 0; i < value; i++)
				{
					if (party != null)
					{
						this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(party, @object, -1, default(UniqueTroopDescriptor), false, true), ship);
					}
					else
					{
						this._navalAgentsLogic.AddReservedTroopToShip(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor)), ship);
					}
				}
			}
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00035154 File Offset: 0x00033354
		private void HealMainHero()
		{
			Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
			if (Agent.Main != null && Agent.Main.IsActive())
			{
				Agent.Main.Health = Agent.Main.HealthLimit;
			}
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00035192 File Offset: 0x00033392
		private void RemoveShipInternal(MissionShip ship)
		{
			ship.BreakAllExistingConnections();
			Formation formation = ship.Formation;
			this._navalShipsLogic.RemoveShip(ship.Formation);
			formation.AI.ResetBehaviorWeights();
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000351BC File Offset: 0x000333BC
		private void CutLooseAllBridgesOfTheShip(MissionShip ship)
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in ship.AttachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null)
				{
					shipAttachmentMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in ship.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null)
				{
					shipAttachmentPointMachine.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
				}
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0003526C File Offset: 0x0003346C
		private void MakeGunnarStopUsingGameObjectBeforeMissionEnd()
		{
			if (this._gunnarAgent != null && this._gunnarAgent.IsActive())
			{
				this._gunnarAgent.Controller = AgentControllerType.AI;
				if (this._gunnarAgent.IsUsingGameObject)
				{
					this._gunnarAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					return;
				}
				this._gunnarAgent.DisableScriptedMovement();
				if (this._gunnarAgent.IsAIControlled && this._gunnarAgent.AIMoveToGameObjectIsEnabled())
				{
					this._gunnarAgent.AIMoveToGameObjectDisable();
					Formation formation = this._gunnarAgent.Formation;
					if (formation == null)
					{
						return;
					}
					formation.Team.DetachmentManager.RemoveScoresOfAgentFromDetachments(this._gunnarAgent);
				}
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00035310 File Offset: 0x00033510
		private void SetLastCheckpoint(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState state)
		{
			if (state == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializeStealthPhasePart1 || state == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part1 || state == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase3Part1)
			{
				this.LastHitCheckpoint = state;
				InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=BWSp3Uyj}Checkpoint reached.", null).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			Debug.FailedAssert("Unexpected checkpoint set!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\Quest5SetPieceBattleMissionController.cs", "SetLastCheckpoint", 6542);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00035380 File Offset: 0x00033580
		private void TriggerPurigsDeadPopUp()
		{
			InformationManager.ShowInquiry(new InquiryData(new TextObject("{=dS3R9lW7}Success", null).ToString(), new TextObject("{=suHWcRSn}As you cut Purig down, there is a moment of silence. Then a great cheer wells up from your men. Gunnar closes his eyes and offers a muttered prayer to his gods. Meanwhile, with your sister foremost in your mind, you hurry back to the roundship.", null).ToString(), true, false, GameTexts.FindText("str_ok", null).ToString(), string.Empty, delegate()
			{
				this.LastHitCheckpoint = Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.End;
				MapEvent.PlayerMapEvent.SetOverrideWinner(base.Mission.PlayerTeam.Side);
				foreach (MBInformationManager.DialogNotificationHandle handle in this._dialogNotificationHandleCache)
				{
					CampaignInformationManager.ClearDialogNotification(handle, true);
				}
				this._dialogNotificationHandleCache.Clear();
				base.Mission.EndMission();
			}, null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000353EC File Offset: 0x000335EC
		private void MakeShipOarsInvisible(MissionShip ship)
		{
			foreach (WeakGameEntity weakGameEntity in ship.GameEntity.GetChildren())
			{
				if (weakGameEntity.Name.Equals("oars_holder"))
				{
					weakGameEntity.SetVisibilityExcludeParents(false);
					break;
				}
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00035458 File Offset: 0x00033658
		private void DisableAllShipOrderControllers()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				if (missionShip != this._playerShip)
				{
					this.DisableShipOrderController(missionShip);
				}
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x000354BC File Offset: 0x000336BC
		private void DisableShipOrderController(MissionShip ship)
		{
			ship.ShipOrder.SetShipStopOrder();
			ship.SetController(ShipControllerType.None, true);
			ship.SetShipOrderActive(false);
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				if (missionShip != ship && missionShip.ShipOrder.TargetShip == ship)
				{
					missionShip.ShipOrder.SetShipStopOrder();
					missionShip.ShipOrder.SetShipEngageOrder(true);
				}
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00035550 File Offset: 0x00033750
		private void RemoveShipControlPointDescriptionOfAllEnemyShips()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				if (missionShip.Team == base.Mission.PlayerEnemyTeam)
				{
					this.RemoveShipControlPointDescriptionOfShip(missionShip);
				}
			}
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000355BC File Offset: 0x000337BC
		private void RemoveShipControlPointDescriptionOfShip(MissionShip ship)
		{
			ship.ShipControllerMachine.SetOverridenDescriptionForActiveEnemyShipControllerMachine(TextObject.GetEmpty());
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000355D0 File Offset: 0x000337D0
		private bool IsThereAnyShipBoardedToThePlayerShip()
		{
			bool flag = false;
			using (List<ShipAttachmentMachine>.Enumerator enumerator = this._playerShip.AttachmentMachines.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsShipAttachmentMachineBridged())
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				using (List<ShipAttachmentPointMachine>.Enumerator enumerator2 = this._playerShip.AttachmentPointMachines.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.CurrentAttachment != null)
						{
							flag = true;
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0003567C File Offset: 0x0003387C
		private bool IsThereAnyEnemyShipsWithinRange(MissionShip missionShip, float range)
		{
			bool result = false;
			foreach (MissionShip missionShip2 in this._navalShipsLogic.AllShips)
			{
				if (missionShip2.Team != missionShip.Team && missionShip2.Team != Team.Invalid && this._navalAgentsLogic.GetActiveAgentCountOfShip(missionShip2) > 0 && missionShip2.GameEntity.GlobalPosition.Distance(missionShip.GameEntity.GlobalPosition) <= range)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00035728 File Offset: 0x00033928
		public void StartSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0003572A File Offset: 0x0003392A
		public void StopSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0003572C File Offset: 0x0003392C
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			return true;
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0003572F File Offset: 0x0003392F
		public float GetReinforcementInterval(BattleSideEnum side = BattleSideEnum.None)
		{
			return 0f;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00035736 File Offset: 0x00033936
		public bool IsSideDepleted(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00035739 File Offset: 0x00033939
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			return new List<IAgentOriginBase>();
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00035740 File Offset: 0x00033940
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return true;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00035743 File Offset: 0x00033943
		public int GetNumberOfPlayerControllableTroops()
		{
			return base.Mission.PlayerTeam.ActiveAgents.Count - 1;
		}

		// Token: 0x04000363 RID: 867
		private const string SceneStealthPhaseAtmosphereName = "TOD_02_00_SemiCloudy";

		// Token: 0x04000364 RID: 868
		private const string SceneInteriorAtmosphereName = "TOD_01_00_SemiCloudy";

		// Token: 0x04000365 RID: 869
		private const string ScenePhase2AtmosphereName = "TOD_naval_03_00_sunset";

		// Token: 0x04000366 RID: 870
		private const string ScenePhase3AtmosphereName = "TOD_naval_05_30_sunset";

		// Token: 0x04000367 RID: 871
		private const string MainOarPrefabName = "oars_holder";

		// Token: 0x04000368 RID: 872
		private const float GunnarFellIntoTheWaterTimer = 10f;

		// Token: 0x04000369 RID: 873
		private const string RampHolderId = "ramp_holder";

		// Token: 0x0400036A RID: 874
		private const string GunnarInitialJumpOffPositionTag = "gangradir_jump_off_initial";

		// Token: 0x0400036B RID: 875
		private const string GunnarJumpOffTargetPositionTag = "gangradir_jump_off_target";

		// Token: 0x0400036C RID: 876
		private const string Phase1EnemyShip4GunnarHidingSpotStringId = "sp_gangradir_hiding_spot";

		// Token: 0x0400036D RID: 877
		private const float MaximumAllowedReachDistanceToPhase1EnemyShip1 = 25f;

		// Token: 0x0400036E RID: 878
		private const float AllowedSwimRadius = 200f;

		// Token: 0x0400036F RID: 879
		private const float AllowedSwimRadiusCheckFrequencyAsSeconds = 5f;

		// Token: 0x04000370 RID: 880
		private const string Phase1CustomStealthEquipmentId = "naval_storyline_quest5_stealth_set";

		// Token: 0x04000371 RID: 881
		private const string Phase1ApproachPointTag = "phase_1_approach_point";

		// Token: 0x04000372 RID: 882
		private const float Phase1ApproachDistance = 30f;

		// Token: 0x04000373 RID: 883
		private const float Phase1EscapePhaseAutoCutLooseTimer = 300f;

		// Token: 0x04000374 RID: 884
		private const string Phase1SlaveTraderAgentCharacterStringId = "sea_hounds";

		// Token: 0x04000375 RID: 885
		private const string Phase1StealthAgentCharacterStringId = "sea_hound_captivity";

		// Token: 0x04000376 RID: 886
		private const string Phase1PlayerShipStringId = "crusas_roundship_nested_q5";

		// Token: 0x04000377 RID: 887
		private const string Phase1PlayerShipSpawnPointTag = "phase_1_player_ship_sp";

		// Token: 0x04000378 RID: 888
		private const string Phase1EnemyShip1StringId = "sturgia_heavy_ship";

		// Token: 0x04000379 RID: 889
		private const string Phase1EnemyShip1SpawnPointTag = "phase_1_enemy_ship_1_sp_initial";

		// Token: 0x0400037A RID: 890
		private const string Phase1EnemyShip1TargetPointTag = "phase_1_enemy_ship_1_sp";

		// Token: 0x0400037B RID: 891
		private const int Phase1EnemyShip1TroopCount = 7;

		// Token: 0x0400037C RID: 892
		private const string Phase1EnemyShip2StringId = "ship_lodya_storyline";

		// Token: 0x0400037D RID: 893
		private const string Phase1EnemyShip2SpawnPointTag = "phase_1_enemy_ship_2_sp";

		// Token: 0x0400037E RID: 894
		private const int Phase1EnemyShip2TroopCount = 6;

		// Token: 0x0400037F RID: 895
		private const string Phase1EnemyShip2AttachmentPoint1Tag = "bridge_a";

		// Token: 0x04000380 RID: 896
		private const string Phase1EnemyShip2AttachmentPoint2Tag = "bridge_b";

		// Token: 0x04000381 RID: 897
		private const string Phase1EnemyShip2AttachmentPoint3Tag = "bridge_c";

		// Token: 0x04000382 RID: 898
		private const string Phase1EnemyShip3StringId = "ship_dromon_storyline";

		// Token: 0x04000383 RID: 899
		private const string Phase1EnemyShip3SpawnPointTag = "phase_1_enemy_ship_3_sp";

		// Token: 0x04000384 RID: 900
		private const int Phase1EnemyShip3TroopCount = 100;

		// Token: 0x04000385 RID: 901
		private const string Phase1EnemyShip3AttachmentPoint1Tag = "bridge_a";

		// Token: 0x04000386 RID: 902
		private const string Phase1EnemyShip3AttachmentPoint2Tag = "bridge_b";

		// Token: 0x04000387 RID: 903
		private const string Phase1EnemyShip3ToInteriorDoorTag = "phase_1_enemy_ship_3_to_interior_door_tag";

		// Token: 0x04000388 RID: 904
		private const string Phase1EnemyShip4StringId = "ship_birlinn_storyline";

		// Token: 0x04000389 RID: 905
		private const string Phase1EnemyShip4AttachmentPoint1Tag = "bridge_d";

		// Token: 0x0400038A RID: 906
		private const string Phase1EnemyShip4SpawnPointTag = "phase_1_enemy_ship_4_sp";

		// Token: 0x0400038B RID: 907
		private const int Phase1EnemyShip4TroopCount = 6;

		// Token: 0x0400038C RID: 908
		private const string Phase1EnemyShip4StealthCheckpointSpawnPointStringId = "sp_player_stealth_checkpoint";

		// Token: 0x0400038D RID: 909
		private const string Phase1InteriorMissionPlayerSpawnPointTag = "phase_1_interior_player_sp";

		// Token: 0x0400038E RID: 910
		private const string Phase1InteriorMissionSisterSpawnPointTag = "phase_1_interior_sister_sp";

		// Token: 0x0400038F RID: 911
		private const string Phase1InteriorToEnemyShip3DoorTag = "phase_1_interior_to_enemy_ship_3_door_tag";

		// Token: 0x04000390 RID: 912
		private const string CrusasPhase1EquipmentStringId = "npc_merchant_equipment_empire";

		// Token: 0x04000391 RID: 913
		private const string EscapeShipRoofUpgradeId = "roof_5";

		// Token: 0x04000392 RID: 914
		private const string EscapeShipDeckUpgradeId = "deck_large_arrow_and_javelin_crates_lvl3";

		// Token: 0x04000393 RID: 915
		private const string SlaveTraderShipOarsmanActionId = "act_sit_2";

		// Token: 0x04000394 RID: 916
		private const string SisterWoundedActionId = "act_conversation_weary2_loop";

		// Token: 0x04000395 RID: 917
		private const string Phase1InteriorCameraSisterTag = "phase_1_interior_camera_sister";

		// Token: 0x04000396 RID: 918
		private const string Phase2EscapeShipPirateTargetFrame1Tag = "phase_2_anchor_1";

		// Token: 0x04000397 RID: 919
		private const string Phase2EscapeShipPirateTargetFrame2Tag = "phase_2_anchor_2";

		// Token: 0x04000398 RID: 920
		private const string Phase2EscapeShipPirateTargetFrame3Tag = "phase_2_anchor_3";

		// Token: 0x04000399 RID: 921
		private const string Phase2EscapeShipPirateTargetFrame4Tag = "phase_2_anchor_4";

		// Token: 0x0400039A RID: 922
		private const string Phase2EscapeShipPirateTargetFrame5Tag = "phase_2_anchor_5";

		// Token: 0x0400039B RID: 923
		private const string Phase2EnemyShip1SpawnPointTag = "phase_2_enemy_ship_1_sp";

		// Token: 0x0400039C RID: 924
		private const string Phase2EnemyShip2SpawnPointTag = "phase_2_enemy_ship_2_sp";

		// Token: 0x0400039D RID: 925
		private const string Phase2EnemyShip3SpawnPointTag = "phase_2_enemy_ship_3_sp";

		// Token: 0x0400039E RID: 926
		private const string Phase2EnemyShip4SpawnPointTag = "phase_2_enemy_ship_4_sp";

		// Token: 0x0400039F RID: 927
		private const string Phase2EnemyShip5SpawnPointTag = "phase_2_enemy_ship_5_sp";

		// Token: 0x040003A0 RID: 928
		private const string Phase2EnemyShipStationary1SpawnPointTag = "phase_2_enemy_ship_stationary_1";

		// Token: 0x040003A1 RID: 929
		private const string Phase2EnemyShip1TargetPointTag = "phase_2_enemy_ship_1_target";

		// Token: 0x040003A2 RID: 930
		private const string Phase2EnemyShip2TargetPointTag = "phase_2_enemy_ship_2_target";

		// Token: 0x040003A3 RID: 931
		private const string Phase2EnemyShip3TargetPointTag = "phase_2_enemy_ship_3_target";

		// Token: 0x040003A4 RID: 932
		private const string Phase2EnemyShip4TargetPointTag = "phase_2_enemy_ship_4_target";

		// Token: 0x040003A5 RID: 933
		private const string Phase2EnemyShip5TargetPointTag = "phase_2_enemy_ship_5_target";

		// Token: 0x040003A6 RID: 934
		private const string Phase2EnemyShip1StringId = "ship_meditlight_storyline_q5";

		// Token: 0x040003A7 RID: 935
		private const string Phase2EnemyShip2StringId = "ship_meditlight_storyline_q5";

		// Token: 0x040003A8 RID: 936
		private const string Phase2EnemyShip3StringId = "ship_meditlight_storyline_q5";

		// Token: 0x040003A9 RID: 937
		private const string Phase2EnemyShip4StringId = "ship_meditlight_storyline_q5";

		// Token: 0x040003AA RID: 938
		private const string Phase2EnemyShip5StringId = "ship_meditlight_storyline_q5";

		// Token: 0x040003AB RID: 939
		private const string Phase2EnemyShipStationary1StringId = "western_medium_ship";

		// Token: 0x040003AC RID: 940
		private const string Phase2AllyShip1SpawnPointTag = "phase_2_ally_ship_1_sp";

		// Token: 0x040003AD RID: 941
		private const string Phase2AllyShip2SpawnPointTag = "phase_2_ally_ship_2_sp";

		// Token: 0x040003AE RID: 942
		private const string Phase2AllyShip3SpawnPointTag = "phase_2_ally_ship_3_sp";

		// Token: 0x040003AF RID: 943
		private const string Phase2AllyShip4SpawnPointTag = "phase_2_ally_ship_4_sp";

		// Token: 0x040003B0 RID: 944
		private const string Phase2AllyShip5SpawnPointTag = "phase_2_ally_ship_5_sp";

		// Token: 0x040003B1 RID: 945
		private const string Phase2AllyShip1StringId = "aserai_heavy_ship";

		// Token: 0x040003B2 RID: 946
		private const string Phase2AllyShip2StringId = "nord_medium_ship";

		// Token: 0x040003B3 RID: 947
		private const string Phase2AllyShip3StringId = "northern_medium_ship";

		// Token: 0x040003B4 RID: 948
		private const string Phase2AllyShip4StringId = "sturgia_heavy_ship";

		// Token: 0x040003B5 RID: 949
		private const string Phase2AllyShip5StringId = "northern_medium_ship";

		// Token: 0x040003B6 RID: 950
		private const float AutoCutLoosePirateShipTimer = 25f;

		// Token: 0x040003B7 RID: 951
		private const float AutoEstablishConnectionsForPirateShipsTimer = 7f;

		// Token: 0x040003B8 RID: 952
		private const string Phase2EscapeShipTargetPointPrefix = "phase_2_escape_ship_target";

		// Token: 0x040003B9 RID: 953
		private const string Phase2EscapeShipTargetPointExpression = "phase_2_escape_ship_target(_\\d+)*";

		// Token: 0x040003BA RID: 954
		private const string Phase2EscapeShipBarrierTag = "phase_2_barricade";

		// Token: 0x040003BB RID: 955
		private const string Phase3TriggerVolumeBoxTag = "phase_3_trigger_volume_box_tag";

		// Token: 0x040003BC RID: 956
		private const string Phase3EnemyShip1StringId = "eastern_heavy_ship";

		// Token: 0x040003BD RID: 957
		private const string Phase3EnemyShip2StringId = "aserai_heavy_ship";

		// Token: 0x040003BE RID: 958
		private const string Phase3EnemyShip3StringId = "nord_medium_ship";

		// Token: 0x040003BF RID: 959
		private const string Phase3EnemyShip4StringId = "nord_medium_ship";

		// Token: 0x040003C0 RID: 960
		private const string Phase3EnemyShip5StringId = "khuzait_heavy_ship";

		// Token: 0x040003C1 RID: 961
		private const string Phase3EnemyShip1SpawnPointTag = "phase_3_enemy_ship_1_sp";

		// Token: 0x040003C2 RID: 962
		private const string Phase3EnemyShip2SpawnPointTag = "phase_3_enemy_ship_2_sp";

		// Token: 0x040003C3 RID: 963
		private const string Phase3EnemyShip3SpawnPointTag = "phase_3_enemy_ship_3_sp";

		// Token: 0x040003C4 RID: 964
		private const string Phase3EnemyShip4SpawnPointTag = "phase_3_enemy_ship_4_sp";

		// Token: 0x040003C5 RID: 965
		private const string Phase3EnemyShip5SpawnPointTag = "phase_3_enemy_ship_5_sp";

		// Token: 0x040003C6 RID: 966
		private const string Phase3EnemyShipReinforcementSpawnPoint1Tag = "phase_3_enemy_reinforcement_1_sp";

		// Token: 0x040003C7 RID: 967
		private const string Phase3EnemyShipReinforcementSpawnPoint2Tag = "phase_3_enemy_reinforcement_2_sp";

		// Token: 0x040003C8 RID: 968
		private const string Phase3EnemyReinforcementShip1StringId = "empire_medium_ship";

		// Token: 0x040003C9 RID: 969
		private const string Phase3EnemyReinforcementShip2StringId = "nord_medium_ship";

		// Token: 0x040003CA RID: 970
		private const string Phase3EnemyReinforcementShip3StringId = "sturgia_heavy_ship";

		// Token: 0x040003CB RID: 971
		private const string Phase3AllyShip1SpawnPointTag = "phase_3_ally_ship_1_sp";

		// Token: 0x040003CC RID: 972
		private const string Phase3AllyShip2SpawnPointTag = "phase_3_ally_ship_2_sp";

		// Token: 0x040003CD RID: 973
		private const string Phase3AllyShip3SpawnPointTag = "phase_3_ally_ship_3_sp";

		// Token: 0x040003CE RID: 974
		private const string Phase3AllyShip4SpawnPointTag = "phase_3_ally_ship_4_sp";

		// Token: 0x040003CF RID: 975
		private const string Phase3AllyShip5SpawnPointTag = "phase_3_ally_ship_5_sp";

		// Token: 0x040003D0 RID: 976
		private const string Phase3PlayerShipSpawnPointTag = "phase_3_player_ship_sp";

		// Token: 0x040003D1 RID: 977
		private const string Phase3PlayerShipStringId = "empire_heavy_ship";

		// Token: 0x040003D2 RID: 978
		private const string Phase3PlayerShipUsePointStringId = "sp_troop_captain";

		// Token: 0x040003D3 RID: 979
		private const string PurigsEnterenceTriggerBoxTag = "phase_4_purigs_entrance_trigger_box";

		// Token: 0x040003D4 RID: 980
		private const string PurigImmortalShipSpawnPointTag = "sp_immortal_purig";

		// Token: 0x040003D5 RID: 981
		private const string PurigBodyguard1ImmortalShipSpawnPointTag = "sp_immortal_bodyguard_1";

		// Token: 0x040003D6 RID: 982
		private const string PurigBodyguard2ImmortalShipSpawnPointTag = "sp_immortal_bodyguard_2";

		// Token: 0x040003D7 RID: 983
		private const string PurigShipSpawnPointTag = "phase_4_purig_ship_sp";

		// Token: 0x040003D8 RID: 984
		private const string PurigShipStringId = "purigs_roundship_storyline";

		// Token: 0x040003D9 RID: 985
		private const string PurigShipTroopStringId = "sea_hounds";

		// Token: 0x040003DA RID: 986
		private const int PurigShipTroopCount = 40;

		// Token: 0x040003DB RID: 987
		private const string NavalBossFightPlayerSpawnPointTag = "naval_boss_fight_player_sp";

		// Token: 0x040003DC RID: 988
		private const string NavalBossFightPlayerAllySpawnPointTagPrefix = "naval_boss_fight_player_ally_sp_";

		// Token: 0x040003DD RID: 989
		private const string NavalBossFightEnemyBossSpawnPointTag = "naval_boss_fight_enemy_boss_sp";

		// Token: 0x040003DE RID: 990
		private const string NavalBossFightEnemyTroopSpawnPointTagPrefix = "naval_boss_fight_player_enemy_sp_";

		// Token: 0x040003DF RID: 991
		private const int NavalBossFightAllyTroopCount = 2;

		// Token: 0x040003E0 RID: 992
		private const int NavalBossFightEnemyTroopCount = 2;

		// Token: 0x040003E1 RID: 993
		private const string NavalBossFightPlayerBodyguardTroopStringId = "gangradirs_kin_melee";

		// Token: 0x040003E2 RID: 994
		private const string NavalBossFightEnemyBodyguardTroopStringId = "sea_hounds";

		// Token: 0x040003E3 RID: 995
		private const string BossFightConversationCameraTag = "sp_boss_fight_camera";

		// Token: 0x040003E4 RID: 996
		private readonly List<KeyValuePair<string, string>> _phase1EnemyShip2UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", ""),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", ""),
			new KeyValuePair<string, string>("roof", "roof_7"),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "")
		};

		// Token: 0x040003E5 RID: 997
		private readonly List<KeyValuePair<string, string>> _escapeShipUpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_large_arrow_and_javelin_crates_lvl3"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", ""),
			new KeyValuePair<string, string>("roof", "roof_5"),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "")
		};

		// Token: 0x040003E6 RID: 998
		private readonly List<KeyValuePair<string, string>> _phase2AllyShip1UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("aft", "aft_battlement_lvl3_wbarracks"),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_arrow_and_javelin_crates_lvl2"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_southern_shields_lvl1")
		};

		// Token: 0x040003E7 RID: 999
		private readonly List<KeyValuePair<string, string>> _phase2AllyShip2UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_arrow_and_javelin_crates_lvl2"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl3"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_northern_shields_lvl1")
		};

		// Token: 0x040003E8 RID: 1000
		private readonly List<KeyValuePair<string, string>> _phase2AllyShip3UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_large_arrow_and_javelin_crates_lvl3"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl3"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_northern_shields_lvl2")
		};

		// Token: 0x040003E9 RID: 1001
		private readonly List<KeyValuePair<string, string>> _phase2AllyShip4UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_large_arrow_and_javelin_crates_lvl3"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_northern_shields_lvl2")
		};

		// Token: 0x040003EA RID: 1002
		private readonly List<KeyValuePair<string, string>> _phase2AllyShip5UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_arrow_and_javelin_crates_lvl2"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_northern_shields_lvl1")
		};

		// Token: 0x040003EB RID: 1003
		private readonly List<KeyValuePair<string, string>> _phase3EnemyShip1UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_arrow_and_javelin_crates_lvl2"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl3"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_southern_shields_lvl2")
		};

		// Token: 0x040003EC RID: 1004
		private readonly List<KeyValuePair<string, string>> _phase3EnemyShip2UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_ammo_crates_lvl2"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_southern_shields_lvl2")
		};

		// Token: 0x040003ED RID: 1005
		private readonly List<KeyValuePair<string, string>> _phase3EnemyShip3UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_ammo_crates_lvl2"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "")
		};

		// Token: 0x040003EE RID: 1006
		private readonly List<KeyValuePair<string, string>> _phase3EnemyShip4UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_ammo_bins_lvl1"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl3"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_northern_shields_lvl1")
		};

		// Token: 0x040003EF RID: 1007
		private readonly List<KeyValuePair<string, string>> _phase3EnemyShip5UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_ammo_bins_lvl1"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_southern_shields_lvl1")
		};

		// Token: 0x040003F0 RID: 1008
		private readonly List<KeyValuePair<string, string>> _phase3EnemyReinforcementShip1UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_boarding_weapons_lvl3"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_southern_shields_lvl2")
		};

		// Token: 0x040003F1 RID: 1009
		private readonly List<KeyValuePair<string, string>> _phase3EnemyReinforcementShip2UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_boarding_weapons_lvl3"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl3"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_northern_shields_lvl1")
		};

		// Token: 0x040003F2 RID: 1010
		private readonly List<KeyValuePair<string, string>> _phase3EnemyReinforcementShip3UpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", ""),
			new KeyValuePair<string, string>("aft", ""),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", "deck_boarding_weapons_lvl3"),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl2"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "side_northern_shields_lvl2")
		};

		// Token: 0x040003F3 RID: 1011
		private readonly List<KeyValuePair<string, string>> _phase4PurigsShipUpgradePieceList = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("fore", "fore_battlement_lvl3_wbarracks"),
			new KeyValuePair<string, string>("aft", "aft_battlement_lvl3_wbarracks"),
			new KeyValuePair<string, string>("hull", ""),
			new KeyValuePair<string, string>("deck", ""),
			new KeyValuePair<string, string>("oars", ""),
			new KeyValuePair<string, string>("sail", "sails_lvl3"),
			new KeyValuePair<string, string>("roof", ""),
			new KeyValuePair<string, string>("bow", ""),
			new KeyValuePair<string, string>("side", "")
		};

		// Token: 0x040003F4 RID: 1012
		private Quest5SetPieceBattleMissionController.Quest5InstructionState _instructionState;

		// Token: 0x040003F5 RID: 1013
		private Quest5ApproachObjective _approachObjective;

		// Token: 0x040003F6 RID: 1014
		private Quest5JumpObjective _jumpObjective;

		// Token: 0x040003F7 RID: 1015
		private Quest5SwimObjective _swimObjective;

		// Token: 0x040003F8 RID: 1016
		private Quest5ClearGuardsObjective _clearGuardsObjective;

		// Token: 0x040003F9 RID: 1017
		private Quest5CheckInteriorObjective _checkInteriorObjective;

		// Token: 0x040003FA RID: 1018
		private Quest5TalkWithYourSisterObjective _talkWithYourSisterObjective;

		// Token: 0x040003FB RID: 1019
		private Quest5ReturnToDeckObjective _returnToDeckObjective;

		// Token: 0x040003FC RID: 1020
		private Quest5CutLooseObjective _cutLooseObjective;

		// Token: 0x040003FD RID: 1021
		private Quest5GunnarUsesShipObjective _gunnarUsesShipObjective;

		// Token: 0x040003FE RID: 1022
		private Quest5EscapeObjective _escapeObjective;

		// Token: 0x040003FF RID: 1023
		private Quest5ReachAlliesObjective _reachAlliesObjective;

		// Token: 0x04000400 RID: 1024
		private Quest5DefeatEnemiesObjective _defeatEnemiesObjective;

		// Token: 0x04000401 RID: 1025
		private Quest5DefeatPurigsShipObjective _defeatPurigsShipObjective;

		// Token: 0x04000402 RID: 1026
		private Quest5DefeatPurigObjective _defeatPurigObjective;

		// Token: 0x04000403 RID: 1027
		private Quest5SetPieceBattleMissionController.GunnarMovementState _gunnarMovementState;

		// Token: 0x04000404 RID: 1028
		private Quest5SetPieceBattleMissionController.GunnarMovementStateForClimbingShip _gunnarMovementStateForClimbingShip;

		// Token: 0x04000405 RID: 1029
		private ClimbingMachine _targetClimbingMachine;

		// Token: 0x04000406 RID: 1030
		private MissionTimer _gunnarFellIntoTheWaterTimer;

		// Token: 0x04000407 RID: 1031
		private GameEntity _jumpOffInitialPositionGameEntity;

		// Token: 0x04000408 RID: 1032
		private GameEntity _jumpOffTargetPositionGameEntity;

		// Token: 0x04000409 RID: 1033
		private GameEntity _hidingSpot1PositionGameEntity;

		// Token: 0x0400040A RID: 1034
		private MissionShip _phase1EnemyShip1;

		// Token: 0x0400040B RID: 1035
		private MissionShip _phase1EnemyShip2;

		// Token: 0x0400040C RID: 1036
		private MissionShip _phase1EnemyShip3;

		// Token: 0x0400040D RID: 1037
		private MissionShip _phase1EnemyShip4;

		// Token: 0x0400040E RID: 1038
		private Figurehead EscapeShipFigurehead = DefaultFigureheads.Lion;

		// Token: 0x0400040F RID: 1039
		private bool _talkedWithSister;

		// Token: 0x04000410 RID: 1040
		private bool _crusasAndSeaHoundMovedToTheConversationPoints;

		// Token: 0x04000411 RID: 1041
		private List<GameEntity> _dynamicPatrolAreas = new List<GameEntity>();

		// Token: 0x04000412 RID: 1042
		private List<Agent> _stealthAgents = new List<Agent>();

		// Token: 0x04000413 RID: 1043
		private WeakGameEntity _crusasConversationPointFrame;

		// Token: 0x04000414 RID: 1044
		private WeakGameEntity _slaveTraderConversationPointFrame;

		// Token: 0x04000415 RID: 1045
		private GameEntity _approachPointEntity;

		// Token: 0x04000416 RID: 1046
		private GameEntity _phase1EnemyShipToInteriorShipDoorEntity;

		// Token: 0x04000417 RID: 1047
		private GameEntity _phase1InteriorToEnemyShip3ShipDoorEntity;

		// Token: 0x04000418 RID: 1048
		private GameEntity _phase1EnemyShip1InitialSpawnEntity;

		// Token: 0x04000419 RID: 1049
		private GameEntity _phase1EnemyShip1TargetEntity;

		// Token: 0x0400041A RID: 1050
		private Queue<Quest5SetPieceBattleMissionController.ConversationSound> _conversationSounds = new Queue<Quest5SetPieceBattleMissionController.ConversationSound>();

		// Token: 0x0400041B RID: 1051
		private List<MBInformationManager.DialogNotificationHandle> _dialogNotificationHandleCache = new List<MBInformationManager.DialogNotificationHandle>();

		// Token: 0x0400041C RID: 1052
		private float _lastCachedPlayerShipDistanceToTargetApproachPoint;

		// Token: 0x0400041D RID: 1053
		private MissionTimer _playerShipsTargetApproachPointDistanceCheckTimer;

		// Token: 0x0400041E RID: 1054
		private MissionTimer _escapeShipCutLooseTimer;

		// Token: 0x0400041F RID: 1055
		private MissionTimer _allowedSwimRadiusCheckTimer;

		// Token: 0x04000420 RID: 1056
		private ActionIndexCache _sisterWoundedAnimationActionIndexCache;

		// Token: 0x04000421 RID: 1057
		private ActionIndexCache _slaveTraderShipOarsmanActionIndexCache;

		// Token: 0x04000422 RID: 1058
		private Vec3 _phase1PlayerShipSpawnPosition = Vec3.Invalid;

		// Token: 0x04000423 RID: 1059
		private Equipment _mainAgentEquipmentCopyForInteriorMission;

		// Token: 0x04000425 RID: 1061
		private MissionShip _phase2EnemyShip1;

		// Token: 0x04000426 RID: 1062
		private MissionShip _phase2EnemyShip2;

		// Token: 0x04000427 RID: 1063
		private MissionShip _phase2EnemyShip3;

		// Token: 0x04000428 RID: 1064
		private MissionShip _phase2EnemyShip4;

		// Token: 0x04000429 RID: 1065
		private MissionShip _phase2EnemyShip5;

		// Token: 0x0400042A RID: 1066
		private MissionShip _phase2EnemyShipStationary1;

		// Token: 0x0400042B RID: 1067
		private GameEntity _phase2EscapeShipPirateTargetFrame1;

		// Token: 0x0400042C RID: 1068
		private GameEntity _phase2EscapeShipPirateTargetFrame2;

		// Token: 0x0400042D RID: 1069
		private GameEntity _phase2EscapeShipPirateTargetFrame3;

		// Token: 0x0400042E RID: 1070
		private GameEntity _phase2EscapeShipPirateTargetFrame4;

		// Token: 0x0400042F RID: 1071
		private GameEntity _phase2EscapeShipPirateTargetFrame5;

		// Token: 0x04000430 RID: 1072
		private GameEntity _currentPhase2EscapeShipTargetPoint;

		// Token: 0x04000431 RID: 1073
		private MissionShip _phase2AllyShip1;

		// Token: 0x04000432 RID: 1074
		private MissionShip _phase2AllyShip2;

		// Token: 0x04000433 RID: 1075
		private MissionShip _phase2AllyShip3;

		// Token: 0x04000434 RID: 1076
		private MissionShip _phase2AllyShip4;

		// Token: 0x04000435 RID: 1077
		private MissionShip _phase2AllyShip5;

		// Token: 0x04000436 RID: 1078
		private Dictionary<MissionShip, GameEntity> _pirateShipTriggerPoints = new Dictionary<MissionShip, GameEntity>();

		// Token: 0x04000437 RID: 1079
		private Dictionary<MissionShip, bool> _isPirateShipMovementDisabled = new Dictionary<MissionShip, bool>();

		// Token: 0x04000438 RID: 1080
		private Dictionary<MissionShip, ShipAttachmentMachine> _pirateShipEnabledAttachmentMachine = new Dictionary<MissionShip, ShipAttachmentMachine>();

		// Token: 0x04000439 RID: 1081
		private Dictionary<MissionShip, bool> _isPirateShipTriggered = new Dictionary<MissionShip, bool>();

		// Token: 0x0400043A RID: 1082
		private Dictionary<MissionShip, bool> _isPirateShipMovingToTheEscapeShip = new Dictionary<MissionShip, bool>();

		// Token: 0x0400043B RID: 1083
		private Dictionary<MissionShip, bool> _isPirateShipLostItsCrew = new Dictionary<MissionShip, bool>();

		// Token: 0x0400043C RID: 1084
		private Dictionary<MissionShip, bool> _limitPirateShipChasingSpeed = new Dictionary<MissionShip, bool>();

		// Token: 0x0400043D RID: 1085
		private Dictionary<MissionShip, MissionTimer> _autoCutLooseTimersForPirateShips = new Dictionary<MissionShip, MissionTimer>();

		// Token: 0x0400043E RID: 1086
		private Dictionary<MissionShip, MissionTimer> _autoEstablishConnectionsForPirateShips = new Dictionary<MissionShip, MissionTimer>();

		// Token: 0x0400043F RID: 1087
		private Dictionary<MissionShip, bool> _isMissionShipBoardedToTheEscapeShip = new Dictionary<MissionShip, bool>();

		// Token: 0x04000440 RID: 1088
		private List<GameEntity> _phase2EscapeShipTargetPointEntities = new List<GameEntity>(32);

		// Token: 0x04000441 RID: 1089
		private Queue<GameEntity> _phase2EscapeShipTargetPoints = new Queue<GameEntity>();

		// Token: 0x04000442 RID: 1090
		private MissionTimer _playerLeftTheEscapeShipTimer;

		// Token: 0x04000443 RID: 1091
		private MissionTimer _phase2EscapeShipStuckTimer;

		// Token: 0x04000444 RID: 1092
		private Vec3 _phase2EscapeShipStuckCheckPosition = Vec3.Invalid;

		// Token: 0x04000445 RID: 1093
		private float _escapeShipTargetSpeed;

		// Token: 0x04000446 RID: 1094
		private float _escapeShipSpeed;

		// Token: 0x04000447 RID: 1095
		private Vec2 _escapeShipTargetDirection;

		// Token: 0x04000448 RID: 1096
		private Vec2 _escapeShipDirection;

		// Token: 0x0400044A RID: 1098
		private readonly List<KeyValuePair<string, int>> _phase2AllyShip1Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("aserai_marine_t5", 54),
			new KeyValuePair<string, int>("southern_pirates_chief", 18)
		};

		// Token: 0x0400044B RID: 1099
		private readonly List<KeyValuePair<string, int>> _phase2AllyShip2Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("skolderbrotva_tier_2", 5),
			new KeyValuePair<string, int>("skolderbrotva_tier_3", 34)
		};

		// Token: 0x0400044C RID: 1100
		private readonly List<KeyValuePair<string, int>> _phase2AllyShip3Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("gangradirs_kin_ranged", 18),
			new KeyValuePair<string, int>("gangradirs_kin_melee", 19)
		};

		// Token: 0x0400044D RID: 1101
		private readonly List<KeyValuePair<string, int>> _phase2AllyShip4Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("skolderbrotva_tier_2", 32),
			new KeyValuePair<string, int>("skolderbrotva_tier_3", 34)
		};

		// Token: 0x0400044E RID: 1102
		private readonly List<KeyValuePair<string, int>> _phase2AllyShip5Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("skolderbrotva_tier_3", 18),
			new KeyValuePair<string, int>("skolderbrotva_tier_2", 17)
		};

		// Token: 0x0400044F RID: 1103
		private readonly List<KeyValuePair<string, int>> _phase2EnemyShip1Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hound_captivity", 4),
			new KeyValuePair<string, int>("sea_hound_captivity", 1)
		};

		// Token: 0x04000450 RID: 1104
		private readonly List<KeyValuePair<string, int>> _phase2EnemyShip2Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hound_captivity", 3),
			new KeyValuePair<string, int>("sea_hound_captivity", 2)
		};

		// Token: 0x04000451 RID: 1105
		private readonly List<KeyValuePair<string, int>> _phase2EnemyShip3Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hound_captivity", 3),
			new KeyValuePair<string, int>("sea_hound_captivity", 2)
		};

		// Token: 0x04000452 RID: 1106
		private readonly List<KeyValuePair<string, int>> _phase2EnemyShip4Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hound_captivity", 3),
			new KeyValuePair<string, int>("sea_hound_captivity", 2)
		};

		// Token: 0x04000453 RID: 1107
		private readonly List<KeyValuePair<string, int>> _phase2EnemyShip5Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hound_captivity", 3),
			new KeyValuePair<string, int>("sea_hound_captivity", 2)
		};

		// Token: 0x04000454 RID: 1108
		private readonly List<KeyValuePair<string, int>> _phase2EnemyShipStationary1Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds_marksman", 8)
		};

		// Token: 0x04000455 RID: 1109
		private MissionShip _phase3EnemyShip1;

		// Token: 0x04000456 RID: 1110
		private MissionShip _phase3EnemyShip2;

		// Token: 0x04000457 RID: 1111
		private MissionShip _phase3EnemyShip3;

		// Token: 0x04000458 RID: 1112
		private MissionShip _phase3EnemyShip4;

		// Token: 0x04000459 RID: 1113
		private MissionShip _phase3EnemyShip5;

		// Token: 0x0400045A RID: 1114
		private MissionShip _phase3EnemyReinforcementShip1;

		// Token: 0x0400045B RID: 1115
		private MissionShip _phase3EnemyReinforcementShip2;

		// Token: 0x0400045C RID: 1116
		private VolumeBox _phase3TriggerVolumeBox;

		// Token: 0x0400045D RID: 1117
		private readonly List<MissionShip> _allyShipTargetKeysBuffer = new List<MissionShip>(16);

		// Token: 0x0400045E RID: 1118
		private readonly HashSet<MissionShip> _assignedEnemyShips = new HashSet<MissionShip>();

		// Token: 0x0400045F RID: 1119
		private bool _isReinforcementCalled;

		// Token: 0x04000460 RID: 1120
		private bool _isReinforcementInitialized;

		// Token: 0x04000461 RID: 1121
		private readonly List<KeyValuePair<string, int>> _phase3PlayerShipTroops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("gangradirs_kin_melee", 40),
			new KeyValuePair<string, int>("gangradirs_kin_melee", 40)
		};

		// Token: 0x04000462 RID: 1122
		private readonly List<KeyValuePair<string, int>> _phase3EnemyShip1Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds", 52),
			new KeyValuePair<string, int>("sea_hounds_marksman", 10)
		};

		// Token: 0x04000463 RID: 1123
		private readonly List<KeyValuePair<string, int>> _phase3EnemyShip2Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds_pups", 64),
			new KeyValuePair<string, int>("sea_hounds_marksman", 10)
		};

		// Token: 0x04000464 RID: 1124
		private readonly List<KeyValuePair<string, int>> _phase3EnemyShip3Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds_pups", 25),
			new KeyValuePair<string, int>("sea_hounds", 44)
		};

		// Token: 0x04000465 RID: 1125
		private readonly List<KeyValuePair<string, int>> _phase3EnemyShip4Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds_pups", 15),
			new KeyValuePair<string, int>("sea_hounds", 50)
		};

		// Token: 0x04000466 RID: 1126
		private readonly List<KeyValuePair<string, int>> _phase3EnemyShip5Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds_marksman", 16),
			new KeyValuePair<string, int>("sea_hounds", 50)
		};

		// Token: 0x04000467 RID: 1127
		private readonly List<KeyValuePair<string, int>> _phase3EnemyReinforcementShip1Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds_marksman", 15),
			new KeyValuePair<string, int>("sea_hound_captivity", 30)
		};

		// Token: 0x04000468 RID: 1128
		private readonly List<KeyValuePair<string, int>> _phase3EnemyReinforcementShip2Troops = new List<KeyValuePair<string, int>>
		{
			new KeyValuePair<string, int>("sea_hounds_marksman", 15),
			new KeyValuePair<string, int>("sea_hounds", 30)
		};

		// Token: 0x04000469 RID: 1129
		private int _phase3TotalEnemyCount;

		// Token: 0x0400046A RID: 1130
		private Quest5SetPieceBattleMissionController.BossFightStateEnum BossFightState;

		// Token: 0x0400046C RID: 1132
		private List<Agent> _purigShipAgents = new List<Agent>();

		// Token: 0x0400046D RID: 1133
		private List<Agent> _duelPhaseAllyAgents;

		// Token: 0x0400046E RID: 1134
		private List<Agent> _duelPhaseEnemyAgents;

		// Token: 0x0400046F RID: 1135
		private Queue<Quest5SetPieceBattleMissionController.ConversationSound> _purigNotifications = new Queue<Quest5SetPieceBattleMissionController.ConversationSound>();

		// Token: 0x04000470 RID: 1136
		private Agent _purigBodyguard1;

		// Token: 0x04000471 RID: 1137
		private Agent _purigBodyguard2;

		// Token: 0x04000472 RID: 1138
		private bool _isPurigCutsceneStarted;

		// Token: 0x04000473 RID: 1139
		private bool _isPlayerUsingShipAtTheStartOfThePurigCutscene;

		// Token: 0x04000474 RID: 1140
		private StandingPoint _playerStandingPointAtTheStartOfThePurigCutscene;

		// Token: 0x04000475 RID: 1141
		private VolumeBox _phase4TriggerVolumeBox;

		// Token: 0x04000476 RID: 1142
		private GameEntity _playerSpawnPointEntity;

		// Token: 0x04000477 RID: 1143
		private GameEntity _enemyBossSpawnPointEntity;

		// Token: 0x04000478 RID: 1144
		private BattleSideEnum _winnerSide = BattleSideEnum.None;

		// Token: 0x0400047B RID: 1147
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x0400047C RID: 1148
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400047D RID: 1149
		private NavalTrajectoryPlanningLogic _navalTrajectoryPlanningLogic;

		// Token: 0x0400047E RID: 1150
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x0400047F RID: 1151
		private LightScriptedFiresMissionController _lightScriptedFiresMissionController;

		// Token: 0x04000480 RID: 1152
		private List<Formation> _availableAllyFormations = new List<Formation>();

		// Token: 0x04000481 RID: 1153
		private List<Formation> _availableEnemyFormations = new List<Formation>();

		// Token: 0x04000482 RID: 1154
		private MissionTimer _endMissionTimer;

		// Token: 0x04000483 RID: 1155
		private Formation _playerFormation;

		// Token: 0x04000484 RID: 1156
		private MissionShip _playerShip;

		// Token: 0x04000485 RID: 1157
		private readonly MobileParty _enemyParty;

		// Token: 0x04000486 RID: 1158
		private Agent _laharAgent;

		// Token: 0x04000487 RID: 1159
		private Agent _bjolgurAgent;

		// Token: 0x04000488 RID: 1160
		private Agent _crusasAgent;

		// Token: 0x04000489 RID: 1161
		private Agent _gunnarAgent;

		// Token: 0x0400048A RID: 1162
		private Agent _purigAgent;

		// Token: 0x0400048B RID: 1163
		private Agent _slaveTraderAgent;

		// Token: 0x0400048C RID: 1164
		private CharacterObject _slaveTraderCharacter;

		// Token: 0x0400048D RID: 1165
		private Agent[] _slaveTraderShipOarsmen = new Agent[6];

		// Token: 0x0400048E RID: 1166
		private AgentNavalComponent _gunnarAgentNavalComponent;

		// Token: 0x0400048F RID: 1167
		private bool _isCheckpointInitialize;

		// Token: 0x04000490 RID: 1168
		private bool _isMissionFailPopUpTriggered;

		// Token: 0x020001EC RID: 492
		public class ConversationSound
		{
			// Token: 0x06001B1D RID: 6941 RVA: 0x000B7781 File Offset: 0x000B5981
			public ConversationSound(TextObject line, MBInformationManager.NotificationPriority priority, CharacterObject character)
			{
				this.Line = line;
				this.Priority = priority;
				this.Character = character;
			}

			// Token: 0x04000E01 RID: 3585
			public TextObject Line;

			// Token: 0x04000E02 RID: 3586
			public MBInformationManager.NotificationPriority Priority;

			// Token: 0x04000E03 RID: 3587
			public CharacterObject Character;
		}

		// Token: 0x020001ED RID: 493
		public enum Quest5SetPieceBattleMissionState
		{
			// Token: 0x04000E05 RID: 3589
			None,
			// Token: 0x04000E06 RID: 3590
			InitializePhase1Part1,
			// Token: 0x04000E07 RID: 3591
			InitializePhase1Part2,
			// Token: 0x04000E08 RID: 3592
			Phase1GoToEnemyShip,
			// Token: 0x04000E09 RID: 3593
			Phase1SwimmingPhase,
			// Token: 0x04000E0A RID: 3594
			InitializeStealthPhasePart1,
			// Token: 0x04000E0B RID: 3595
			InitializeStealthPhasePart2,
			// Token: 0x04000E0C RID: 3596
			Phase1StealthPhase,
			// Token: 0x04000E0D RID: 3597
			Phase1GoToShipInteriorFadeOut,
			// Token: 0x04000E0E RID: 3598
			Phase1InitializeShipInteriorPhase,
			// Token: 0x04000E0F RID: 3599
			Phase1GoToShipInteriorFadeIn,
			// Token: 0x04000E10 RID: 3600
			Phase1ShipInteriorPhase,
			// Token: 0x04000E11 RID: 3601
			Phase1GoBackToShipFadeOut,
			// Token: 0x04000E12 RID: 3602
			Phase1InitializeGoBackToShip,
			// Token: 0x04000E13 RID: 3603
			Phase1GoBackToShipFadeIn,
			// Token: 0x04000E14 RID: 3604
			Phase1EscapePhase,
			// Token: 0x04000E15 RID: 3605
			Phase1ToPhase2FadeOut,
			// Token: 0x04000E16 RID: 3606
			InitializePhase2Part1,
			// Token: 0x04000E17 RID: 3607
			InitializePhase2Part2,
			// Token: 0x04000E18 RID: 3608
			InitializePhase2Part3,
			// Token: 0x04000E19 RID: 3609
			InitializePhase2Part4,
			// Token: 0x04000E1A RID: 3610
			Phase1ToPhase2FadeIn,
			// Token: 0x04000E1B RID: 3611
			Phase2InProgress,
			// Token: 0x04000E1C RID: 3612
			Phase2ToPhase3FadeOut,
			// Token: 0x04000E1D RID: 3613
			InitializePhase3Part1,
			// Token: 0x04000E1E RID: 3614
			InitializePhase3Part2,
			// Token: 0x04000E1F RID: 3615
			InitializePhase3Part3,
			// Token: 0x04000E20 RID: 3616
			Phase2ToPhase3FadeIn,
			// Token: 0x04000E21 RID: 3617
			Phase3InProgress,
			// Token: 0x04000E22 RID: 3618
			Phase3ToPhase4FadeOut,
			// Token: 0x04000E23 RID: 3619
			InitializePhase4Part1,
			// Token: 0x04000E24 RID: 3620
			InitializePhase4Part2,
			// Token: 0x04000E25 RID: 3621
			Phase3ToPhase4FadeIn,
			// Token: 0x04000E26 RID: 3622
			Phase4InProgress,
			// Token: 0x04000E27 RID: 3623
			Phase4ToBossFightFadeOut,
			// Token: 0x04000E28 RID: 3624
			InitializeBossFightPart1,
			// Token: 0x04000E29 RID: 3625
			InitializeBossFightPart2,
			// Token: 0x04000E2A RID: 3626
			Phase4ToBossFightFadeIn,
			// Token: 0x04000E2B RID: 3627
			StartBossFightConversation,
			// Token: 0x04000E2C RID: 3628
			BossFightConversationInProgress,
			// Token: 0x04000E2D RID: 3629
			BossFightInProgressAsDuel,
			// Token: 0x04000E2E RID: 3630
			BossFightInProgressAsAll,
			// Token: 0x04000E2F RID: 3631
			End,
			// Token: 0x04000E30 RID: 3632
			Exit
		}

		// Token: 0x020001EE RID: 494
		private enum Quest5InstructionState
		{
			// Token: 0x04000E32 RID: 3634
			None,
			// Token: 0x04000E33 RID: 3635
			Approach,
			// Token: 0x04000E34 RID: 3636
			WaitForJump,
			// Token: 0x04000E35 RID: 3637
			Jump,
			// Token: 0x04000E36 RID: 3638
			WaitForSwim,
			// Token: 0x04000E37 RID: 3639
			Swim,
			// Token: 0x04000E38 RID: 3640
			WaitForClearGuards,
			// Token: 0x04000E39 RID: 3641
			ClearGuards,
			// Token: 0x04000E3A RID: 3642
			WaitForCheckInterior,
			// Token: 0x04000E3B RID: 3643
			CheckInterior,
			// Token: 0x04000E3C RID: 3644
			WaitForTalkSister,
			// Token: 0x04000E3D RID: 3645
			TalkSister,
			// Token: 0x04000E3E RID: 3646
			WaitForReturnToDeck,
			// Token: 0x04000E3F RID: 3647
			ReturnToDeck,
			// Token: 0x04000E40 RID: 3648
			WaitForCutLoose,
			// Token: 0x04000E41 RID: 3649
			CutLoose,
			// Token: 0x04000E42 RID: 3650
			WaitForGunnarUsesShip,
			// Token: 0x04000E43 RID: 3651
			GunnarUsesShip,
			// Token: 0x04000E44 RID: 3652
			WaitForEscapeQuietly,
			// Token: 0x04000E45 RID: 3653
			EscapeQuietly,
			// Token: 0x04000E46 RID: 3654
			WaitForReachAllies,
			// Token: 0x04000E47 RID: 3655
			ReachAllies,
			// Token: 0x04000E48 RID: 3656
			WaitForDefeatEnemies,
			// Token: 0x04000E49 RID: 3657
			DefeatEnemies,
			// Token: 0x04000E4A RID: 3658
			WaitForDefeatPurigsShip,
			// Token: 0x04000E4B RID: 3659
			DefeatPurigsShip,
			// Token: 0x04000E4C RID: 3660
			WaitForDefeatPurig,
			// Token: 0x04000E4D RID: 3661
			DefeatPurig,
			// Token: 0x04000E4E RID: 3662
			WaitForEnd,
			// Token: 0x04000E4F RID: 3663
			End
		}

		// Token: 0x020001EF RID: 495
		private enum GunnarMovementState
		{
			// Token: 0x04000E51 RID: 3665
			None,
			// Token: 0x04000E52 RID: 3666
			GoToInitialJumpingPosition,
			// Token: 0x04000E53 RID: 3667
			WaitForReachingInitialJumpingPosition,
			// Token: 0x04000E54 RID: 3668
			GoToJumpingTargetPosition,
			// Token: 0x04000E55 RID: 3669
			WaitForReachingJumpingTargetPosition,
			// Token: 0x04000E56 RID: 3670
			SwimToTheHidingSpot,
			// Token: 0x04000E57 RID: 3671
			WaitForTeleportingToTheHidingSpot,
			// Token: 0x04000E58 RID: 3672
			TeleportToTargetPosition,
			// Token: 0x04000E59 RID: 3673
			WaitAtTheHidingSpot,
			// Token: 0x04000E5A RID: 3674
			GoToTheEscapeShip,
			// Token: 0x04000E5B RID: 3675
			WaitForReachingToTheEscapeShip,
			// Token: 0x04000E5C RID: 3676
			UseTheEscapeShip,
			// Token: 0x04000E5D RID: 3677
			End
		}

		// Token: 0x020001F0 RID: 496
		private enum GunnarMovementStateForClimbingShip
		{
			// Token: 0x04000E5F RID: 3679
			None,
			// Token: 0x04000E60 RID: 3680
			Start,
			// Token: 0x04000E61 RID: 3681
			GoingToTheTargetClimbingMachine,
			// Token: 0x04000E62 RID: 3682
			TargetReached,
			// Token: 0x04000E63 RID: 3683
			UsingClimbingMachine,
			// Token: 0x04000E64 RID: 3684
			OnDeck,
			// Token: 0x04000E65 RID: 3685
			GoToFinalTargetPoint,
			// Token: 0x04000E66 RID: 3686
			End
		}

		// Token: 0x020001F1 RID: 497
		public enum BossFightOutComeEnum
		{
			// Token: 0x04000E68 RID: 3688
			None,
			// Token: 0x04000E69 RID: 3689
			PlayerRefusedTheDuel,
			// Token: 0x04000E6A RID: 3690
			PlayerAcceptedAndWonTheDuel,
			// Token: 0x04000E6B RID: 3691
			PlayerDefeatedWaitingForConversation,
			// Token: 0x04000E6C RID: 3692
			PlayerAcceptedTheDuelLostItAndLetPurigGo,
			// Token: 0x04000E6D RID: 3693
			PlayerAcceptedTheDuelLostItAndHadPurigKilledAnyway
		}

		// Token: 0x020001F2 RID: 498
		private enum BossFightStateEnum
		{
			// Token: 0x04000E6F RID: 3695
			None,
			// Token: 0x04000E70 RID: 3696
			Duel,
			// Token: 0x04000E71 RID: 3697
			All
		}
	}
}
