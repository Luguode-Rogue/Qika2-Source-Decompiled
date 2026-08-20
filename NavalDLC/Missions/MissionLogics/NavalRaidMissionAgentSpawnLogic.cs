using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D3 RID: 211
	public class NavalRaidMissionAgentSpawnLogic : MissionLogic, IBattleMissionAgentSpawnLogic, IMissionAgentSpawnLogic, IMissionBehavior, INavalMissionAgentSpawnLogic, IAgentStateDecider
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000FD5 RID: 4053 RVA: 0x000792A8 File Offset: 0x000774A8
		// (remove) Token: 0x06000FD6 RID: 4054 RVA: 0x000792E0 File Offset: 0x000774E0
		public event Action PlayerShipsUpdated;

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x00079315 File Offset: 0x00077515
		public BattleSideEnum PlayerSide
		{
			get
			{
				return this._playerSide;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0007931D File Offset: 0x0007751D
		public int TotalSpawnNumber
		{
			get
			{
				return ((this._defenderSpawnPhase != null) ? this._defenderSpawnPhase.TotalSpawnNumber : 0) + this._attackerTeamSpawnContext.TotalSpawnNumber;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00079341 File Offset: 0x00077541
		public int BattleSize
		{
			get
			{
				return this._battleSize;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00079349 File Offset: 0x00077549
		public int NumberOfAgents
		{
			get
			{
				return base.Mission.AllAgents.Count;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0007935B File Offset: 0x0007755B
		public MissionSpawnPhase DefenderActivePhase
		{
			get
			{
				return this._defenderSpawnPhase;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x00079363 File Offset: 0x00077563
		public MissionSpawnPhase AttackerActivePhase
		{
			get
			{
				Debug.FailedAssert("Naval raid missions does not use phase system for attacker (naval) side", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\MissionLogics\\NavalRaidMissionAgentSpawnLogic.cs", "AttackerActivePhase", 92);
				return null;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0007937C File Offset: 0x0007757C
		public ref readonly MissionSpawnSettings SpawnSettings
		{
			get
			{
				return ref this._defenderSpawnSettings;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x00079384 File Offset: 0x00077584
		public IMissionDeploymentPlan DeploymentPlan
		{
			get
			{
				return this._deploymentPlan;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0007938C File Offset: 0x0007758C
		public bool ReassignCaptainsOfRemovedShips
		{
			get
			{
				return this._setReassignCaptainsOfRemovedShips;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x00079394 File Offset: 0x00077594
		public int DeployablePlayerShipCount
		{
			get
			{
				if (this._playerSide != BattleSideEnum.Attacker)
				{
					return 0;
				}
				return this._attackerTeamShipDeploymentLimit.NetDeploymentLimit;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x000793BA File Offset: 0x000775BA
		public bool IsInitialSpawnOver
		{
			get
			{
				return this.DefenderActivePhase.InitialSpawnNumber == 0 && this._attackerTeamSpawnContext.IsInitialSpawnOver;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x000793D6 File Offset: 0x000775D6
		public bool IsDeploymentOver
		{
			get
			{
				return base.Mission.Mode != MissionMode.Deployment && this.IsInitialSpawnOver;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x000793EE File Offset: 0x000775EE
		public MBReadOnlyList<IShipOrigin> AttackerTeamShips
		{
			get
			{
				return this._attackerTeamShips;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x000793F6 File Offset: 0x000775F6
		public MBReadOnlyList<IShipOrigin> PlayerShips
		{
			get
			{
				if (this._playerSide == BattleSideEnum.Attacker)
				{
					return this._attackerTeamShips;
				}
				return null;
			}
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0007940C File Offset: 0x0007760C
		public NavalRaidMissionAgentSpawnLogic(IMissionTroopSupplier[] suppliers, BattleSideEnum playerSide, MBList<IShipOrigin> attackerSideShips, NavalShipDeploymentLimit attackerSideShipDeploymentLimit, int attackerTroopCount, int defenderTroopCount)
		{
			this._playerSide = playerSide;
			this._battleSize = BannerlordConfig.GetRealBattleSize();
			this._battleSize = MathF.Min(this._battleSize, DefaultBattleMissionAgentSpawnLogic.MaxNumberOfTroopsForMission);
			this._battleSideTroopSuppliers = suppliers;
			this._attackerTeamSide = ((this._playerSide == BattleSideEnum.Attacker) ? TeamSideEnum.PlayerTeam : TeamSideEnum.EnemyTeam);
			this._attackerTeamShips = attackerSideShips;
			this._attackerTeamShipDeploymentLimit = attackerSideShipDeploymentLimit;
			int num;
			int defenderInitialTroopCount;
			NavalRaidMissionAgentSpawnLogic.ComputeInitialTroopCounts(attackerTroopCount, defenderTroopCount, out num, out defenderInitialTroopCount);
			if (attackerTroopCount > num)
			{
				MBDebug.ShowWarning("Attacker deployable troop count is not supported by current battle size. Make sure UI side clamps this number w.r.t. battle size");
				this._attackerInitialTroopCount = num;
			}
			else
			{
				this._attackerInitialTroopCount = attackerTroopCount;
			}
			this._defenderInitialTroopCount = defenderInitialTroopCount;
			this._defenderTotalTroopCount = defenderTroopCount;
			this._isAttackerSideDeployed = false;
			this._isDefenderSideDeployed = false;
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x000794C8 File Offset: 0x000776C8
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetTeamShipDeploymentLimit(this._attackerTeamSide, this._attackerTeamShipDeploymentLimit);
			this._navalShipsLogic.BeforeShipRemovedEvent += this.OnBeforeShipRemoved;
			this._deploymentPlan = base.Mission.GetMissionBehavior<NavalRaidMissionDeploymentPlanningLogic>();
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			MissionGameModels.Current.BattleInitializationModel.InitializeModel();
			BattleInitializationModel.SetBypassPlayerDeployment(true);
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00079575 File Offset: 0x00077775
		public override void OnMissionStateFinalized()
		{
			SailWindProfile.FinalizeProfile();
			this._navalShipsLogic.BeforeShipRemovedEvent -= this.OnBeforeShipRemoved;
			BattleInitializationModel.SetBypassPlayerDeployment(false);
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x00079599 File Offset: 0x00077799
		public override void EarlyStart()
		{
			base.EarlyStart();
			this.InitializeMissionTeamSides();
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x000795A8 File Offset: 0x000777A8
		public override void AfterStart()
		{
			base.AfterStart();
			DefaultNavalMissionLogic.UpdateSceneWindDirection();
			this.InitializeShipAssignments();
			this._defenderSpawnPhase = new MissionSpawnPhase
			{
				TotalSpawnNumber = this._defenderTotalTroopCount,
				InitialSpawnNumber = this._defenderInitialTroopCount,
				RemainingSpawnNumber = this._defenderTotalTroopCount - this._defenderInitialTroopCount
			};
			Team team = base.Mission.Teams.FirstOrDefault((Team t) => t.TeamSide != this._attackerTeamSide);
			this._deploymentPlan.SetSpawnWithHorses(team, false);
			base.Mission.SetBattleAgentCount(MathF.Min(this._defenderSpawnPhase.InitialSpawnNumber, this._attackerTeamSpawnContext.TotalSpawnNumber));
			base.Mission.SetInitialAgentCountForSide(BattleSideEnum.Defender, this._defenderInitialTroopCount);
			base.Mission.SetInitialAgentCountForSide(BattleSideEnum.Attacker, this._attackerTeamSpawnContext.TotalSpawnNumber);
			this._bannerBearerLogic = base.Mission.GetMissionBehavior<BannerBearerLogic>();
			if (this._bannerBearerLogic != null)
			{
				for (int i = 0; i < 2; i++)
				{
					this._defenderSideSpawnContext.SetBannerBearerLogic(this._bannerBearerLogic);
				}
			}
			MissionGameModels.Current.BattleSpawnModel.OnMissionStart();
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x000796BC File Offset: 0x000778BC
		public override void OnDeploymentFinished()
		{
			foreach (MissionShip missionShip in this._navalShipsLogic.AllShips)
			{
				missionShip.SetAnchor(false, false, 1f);
				if (!missionShip.IsPlayerShip)
				{
					missionShip.SetController(ShipControllerType.AI, true);
				}
			}
			this._navalShipsLogic.SetDeploymentMode(false);
			this._attackerTeamSpawnContext.OnDeploymentFinished();
			this._navalAgentsLogic.SetIgnoreTroopCapacities(true);
			this._navalAgentsLogic.SetDeploymentMode(false);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0007975C File Offset: 0x0007795C
		public override void OnMissionTick(float dt)
		{
			if (!this._isAttackerSideDeployed || !this._isDefenderSideDeployed)
			{
				return;
			}
			if (!base.Mission.IsDeploymentFinished)
			{
				this._attackerTeamSpawnContext.OnDeploymentTick(dt);
				return;
			}
			if (this._defenderReinforcementSpawnEnabled)
			{
				this.CheckDefenderReinforcementBatch();
			}
			if (this._defenderSideSpawningReinforcements)
			{
				this.CheckDefenderReinforcementSpawn();
			}
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x000797B3 File Offset: 0x000779B3
		public AgentState GetAgentState(Agent affectedAgent, float deathProbability, out bool usedSurgery)
		{
			return DefaultNavalMissionLogic.GetNavalAgentState(affectedAgent, deathProbability, out usedSurgery);
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x000797BD File Offset: 0x000779BD
		public void StartSpawner(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Attacker)
			{
				this._attackerTeamSpawnContext.SetSpawnTroops(true, false);
				return;
			}
			if (side == BattleSideEnum.Defender)
			{
				this._defenderSideSpawnContext.SetSpawnTroops(true);
			}
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x000797E0 File Offset: 0x000779E0
		public void StopSpawner(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Attacker)
			{
				this._attackerTeamSpawnContext.SetSpawnTroops(false, false);
				return;
			}
			this._defenderSideSpawnContext.SetSpawnTroops(false);
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x00079800 File Offset: 0x00077A00
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Attacker)
			{
				return this._attackerTeamSpawnContext.TroopSpawningActive;
			}
			return this._defenderSideSpawnContext.TroopSpawnActive;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00079820 File Offset: 0x00077A20
		public bool IsSideDepleted(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Attacker)
			{
				int num = 0;
				foreach (Team team in base.Mission.Teams)
				{
					if (team.Side == side)
					{
						num += team.ActiveAgents.Count;
					}
				}
				num += this._navalAgentsLogic.GetNumberOfReservedTroops(side, true);
				return num == 0;
			}
			return this._defenderSideSpawnContext.NumberOfActiveTroops == 0 && this._defenderSpawnPhase.RemainingSpawnNumber == 0;
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x000798C0 File Offset: 0x00077AC0
		internal void SetDefenderReinforcementSpawnEnabled(bool value, bool resetTimers = true)
		{
			if (this._defenderReinforcementSpawnEnabled != value)
			{
				this._defenderReinforcementSpawnEnabled = value;
				if (resetTimers)
				{
					this._defenderReinforcementSpawnTimer.Reset();
				}
			}
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x000798E0 File Offset: 0x00077AE0
		public float GetReinforcementInterval(BattleSideEnum battleSide)
		{
			if (battleSide == BattleSideEnum.Attacker)
			{
				return NavalAgentsLogic.ComputeReinforcementSpawnDuration(0);
			}
			return this._defenderSpawnSettings.GlobalReinforcementInterval;
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x000798F8 File Offset: 0x00077AF8
		public int GetNumberOfPlayerControllableTroops()
		{
			if (this._attackerTeamSide == TeamSideEnum.PlayerTeam)
			{
				return this._attackerInitialTroopCount;
			}
			return this._defenderSideSpawnContext.GetNumberOfPlayerControllableTroops();
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00079914 File Offset: 0x00077B14
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			return this._battleSideTroopSuppliers[(int)side].GetAllTroops();
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00079930 File Offset: 0x00077B30
		public void SetSpawnTroops(BattleSideEnum battleSide, bool spawnTroops, bool enforceSpawning = false)
		{
			if (battleSide == BattleSideEnum.Defender)
			{
				this._defenderSideSpawnContext.SetSpawnTroops(spawnTroops);
				return;
			}
			this._attackerTeamSpawnContext.SetSpawnTroops(spawnTroops, false);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0007994F File Offset: 0x00077B4F
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return side == BattleSideEnum.Defender && this._defenderSideSpawnContext.SpawnWithHorses;
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00079964 File Offset: 0x00077B64
		public void OnSideDeploymentOver(BattleSideEnum battleSide)
		{
			base.Mission.OnInitialSpawnCompleted(battleSide);
			foreach (Team team in base.Mission.Teams)
			{
				if (team.Side == battleSide)
				{
					foreach (Formation formation in team.FormationsIncludingEmpty)
					{
						if (formation.CountOfUnits > 0)
						{
							formation.QuerySystem.EvaluateAllPreliminaryQueryData();
						}
					}
				}
				if (team.Side == BattleSideEnum.Defender)
				{
					team.MasterOrderController.OnOrderIssued += this.OrderController_OnOrderIssued;
					for (int i = 8; i < 10; i++)
					{
						Formation formation2 = team.FormationsIncludingSpecialAndEmpty[i];
						if (formation2.CountOfUnits > 0)
						{
							team.MasterOrderController.SelectFormation(formation2);
							team.MasterOrderController.SetOrderWithAgent(OrderType.FollowMe, team.GeneralAgent);
							team.MasterOrderController.ClearSelectedFormations();
							formation2.SetControlledByAI(true, false);
						}
					}
					team.MasterOrderController.OnOrderIssued -= this.OrderController_OnOrderIssued;
				}
			}
			if (battleSide == BattleSideEnum.Attacker && battleSide == this._playerSide)
			{
				Team playerTeam = base.Mission.PlayerTeam;
				Formation formation3 = (playerTeam != null) ? playerTeam.FormationsIncludingEmpty.FirstOrDefault(new Func<Formation, bool>(NavalDLCHelpers.IsPlayerCaptainOfFormationShip)) : null;
				NavalOrderController navalOrderController;
				if (formation3 != null && (navalOrderController = (base.Mission.PlayerTeam.PlayerOrderController as NavalOrderController)) != null)
				{
					navalOrderController.SelectFormation(formation3);
					navalOrderController.SetOrder(OrderType.Mount);
					navalOrderController.SetFormationUpdateEnabledAfterSetOrder(true);
					navalOrderController.ClearSelectedFormations();
				}
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x00079B2C File Offset: 0x00077D2C
		public void DeployAttackerSideShips()
		{
			this.MakeAttackerDeploymentPlans();
			Team team = base.Mission.Teams.FirstOrDefault((Team t) => t.Side == BattleSideEnum.Attacker);
			foreach (Formation formation in team.FormationsIncludingEmpty)
			{
				FormationClass formationIndex = formation.FormationIndex;
				IFormationDeploymentPlan formationPlan = this._deploymentPlan.GetFormationPlan(team, formationIndex, false);
				if (formationPlan.HasFrame())
				{
					MatrixFrame frame = formationPlan.GetFrame();
					this._navalShipsLogic.SpawnShip(formation, frame, true, false).SetController(ShipControllerType.None, true);
				}
			}
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x00079BF0 File Offset: 0x00077DF0
		public void DeployAttackerSideTroops()
		{
			this.SetSpawnTroops(BattleSideEnum.Attacker, true, false);
			this._attackerTeamSpawnContext.AllocateAndDeployInitialTroops(base.Mission);
			this._isAttackerSideDeployed = true;
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00079C13 File Offset: 0x00077E13
		public void UpdateAttackerShips()
		{
			this._attackerTeamSpawnContext.UpdateShips();
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00079C20 File Offset: 0x00077E20
		public void OnPlayerShipsUpdated()
		{
			Action playerShipsUpdated = this.PlayerShipsUpdated;
			if (playerShipsUpdated == null)
			{
				return;
			}
			playerShipsUpdated();
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00079C32 File Offset: 0x00077E32
		public void SetReassignCaptainsOfRemovedShips(bool value)
		{
			this._setReassignCaptainsOfRemovedShips = value;
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00079C3C File Offset: 0x00077E3C
		private void InitializeShipAssignments()
		{
			this._navalShipsLogic.ClearShipAssignments();
			int num = MathF.Min(this._attackerTeamShipDeploymentLimit.NetDeploymentLimit, this._attackerTeamShips.Count);
			num = MathF.Min(this._navalAgentsLogic.GetTeamTroopOrigins(this._attackerTeamSide).Count<IAgentOriginBase>(), num);
			foreach (ValueTuple<FormationClass, IShipOrigin> valueTuple in this.AssignShipsToFormations(this._attackerTeamShips, num))
			{
				this._navalShipsLogic.SetShipAssignment(this._attackerTeamSide, valueTuple.Item1, valueTuple.Item2);
			}
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00079CF4 File Offset: 0x00077EF4
		public bool HasPendingCaptainAssignment(Formation formation)
		{
			return this._attackerTeamSpawnContext.HasPendingCaptainAssignment(formation);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00079D04 File Offset: 0x00077F04
		[return: TupleElementNames(new string[]
		{
			"formationIndex",
			"ship"
		})]
		private List<ValueTuple<FormationClass, IShipOrigin>> AssignShipsToFormations(MBReadOnlyList<IShipOrigin> ships, int shipCount)
		{
			List<ValueTuple<FormationClass, IShipOrigin>> list = new List<ValueTuple<FormationClass, IShipOrigin>>();
			int num = 8;
			int num2 = 0;
			foreach (IShipOrigin item in ships)
			{
				if (num2 >= num || num2 >= shipCount)
				{
					break;
				}
				list.Add(new ValueTuple<FormationClass, IShipOrigin>((FormationClass)num2, item));
				num2++;
			}
			return list;
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00079D74 File Offset: 0x00077F74
		private void MakeAttackerDeploymentPlans()
		{
			Team team = (from t in base.Mission.Teams
			where t.Side == BattleSideEnum.Attacker && this._navalShipsLogic.GetCountOfSetShipAssignments(t.TeamSide) > 0
			select t).First<Team>();
			this.AddTeamShipsToDeploymentPlan(team);
			this._deploymentPlan.MakeDeploymentPlan(team, 0f, 0f);
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x00079DC0 File Offset: 0x00077FC0
		private void AddTeamShipsToDeploymentPlan(Team team)
		{
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._navalShipsLogic.GetShipAssignment(team.TeamSide, (FormationClass)i);
				if (shipAssignment.IsSet)
				{
					this._deploymentPlan.AddShip(team, shipAssignment.FormationIndex, shipAssignment.ShipOrigin);
				}
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00079E0D File Offset: 0x0007800D
		private void OnBeforeShipRemoved(MissionShip ship)
		{
			if (ship.Team != null)
			{
				this._attackerTeamSpawnContext.OnBeforeShipRemoved(ship);
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00079E24 File Offset: 0x00078024
		public void DeployDefenderSideTroops()
		{
			this.SetSpawnTroops(BattleSideEnum.Defender, true, false);
			Team defenderTeam = base.Mission.Teams.FirstOrDefault((Team t) => t.Side == BattleSideEnum.Defender);
			int b = MathF.Max(BannerlordConfig.GetRealBattleSize() - this._attackerInitialTroopCount, 0);
			int number = MathF.Min(this._defenderSpawnPhase.InitialSpawnNumber, b);
			this._defenderSideSpawnContext.SetSpawnWithHorses(false);
			this._defenderSideSpawnContext.ReserveTroops(number);
			this.MakeDefenderDeploymentPlans(defenderTeam);
			this._defenderSideSpawnContext.SpawnTroops(number, false);
			this.DefenderActivePhase.OnInitialTroopsSpawned();
			this._defenderSideSpawnContext.OnInitialSpawnOver();
			this._isDefenderSideDeployed = true;
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x00079EDC File Offset: 0x000780DC
		private void CheckDefenderReinforcementSpawn()
		{
			if (this._defenderSideSpawnContext.HasSpawnableReinforcements && (float)this._defenderSideSpawnContext.ReinforcementsSpawnedInLastBatch < this._defenderSideSpawnContext.ReinforcementBatchSize)
			{
				int num = 0;
				int num2 = this._defenderSideSpawnContext.TryReinforcementSpawn();
				this.DefenderActivePhase.RemainingSpawnNumber -= num2;
				if (num + num2 > 0)
				{
					this.NotifyDefenderReinforcementTroopsSpawned(true);
				}
			}
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x00079F40 File Offset: 0x00078140
		private void MakeDefenderDeploymentPlans(Team defenderTeam)
		{
			MBList<ValueTuple<Team, MissionFormationSpawnData[]>> source;
			this._defenderSideSpawnContext.GetTeamFormationsSpawnData(out source);
			MissionFormationSpawnData[] item = source.First<ValueTuple<Team, MissionFormationSpawnData[]>>().Item2;
			for (int i = 0; i < item.Length; i++)
			{
				if (item[i].NumTroops > 0)
				{
					this._deploymentPlan.AddTroops(defenderTeam, (FormationClass)i, item[i].FootTroopCount, item[i].MountedTroopCount, false);
				}
			}
			this._deploymentPlan.MakeDeploymentPlan(defenderTeam, 0f, 0f);
			if (!this._deploymentPlan.IsReinforcementPlanMade(defenderTeam))
			{
				int num = Math.Max(this._battleSize / (2 * item.Length), 1);
				for (int j = 0; j < item.Length; j++)
				{
					if (((FormationClass)j).IsMounted())
					{
						this._deploymentPlan.AddTroops(defenderTeam, (FormationClass)j, 0, num, true);
					}
					else
					{
						this._deploymentPlan.AddTroops(defenderTeam, (FormationClass)j, num, 0, true);
					}
				}
				this._deploymentPlan.MakeReinforcementDeploymentPlan(defenderTeam);
			}
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0007A02C File Offset: 0x0007822C
		private void CheckDefenderReinforcementBatch()
		{
			if (this._defenderReinforcementSpawnTimer.ElapsedTime >= this._defenderSpawnSettings.GlobalReinforcementInterval)
			{
				this.NotifyDefenderReinforcementTroopsSpawned(false);
				bool flag = this._defenderSideSpawnContext.CheckReinforcementBatch();
				this._defenderSideSpawningReinforcements = (flag && this.CheckDefenderMinimumBatchQuotaRequirement());
				this._defenderReinforcementSpawnTimer.Reset();
			}
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0007A084 File Offset: 0x00078284
		private bool CheckDefenderMinimumBatchQuotaRequirement()
		{
			int num = DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission - this.NumberOfAgents;
			int num2 = 0;
			for (int i = 0; i < 2; i++)
			{
				num2 += this._defenderSideSpawnContext.ReinforcementQuotaRequirement;
			}
			return num >= num2;
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0007A0C4 File Offset: 0x000782C4
		private void NotifyDefenderReinforcementTroopsSpawned(bool checkEmptyReserves)
		{
			int reinforcementsSpawnedInLastBatch = this._defenderSideSpawnContext.ReinforcementsSpawnedInLastBatch;
			if (!this._defenderSideSpawnContext.ReinforcementsNotifiedOnLastBatch && reinforcementsSpawnedInLastBatch > 0 && (!checkEmptyReserves || (checkEmptyReserves && !this._defenderSideSpawnContext.HasReservedTroops)))
			{
				this._defenderSideSpawnContext.SetReinforcementsNotifiedOnLastBatch(true);
			}
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0007A10D File Offset: 0x0007830D
		private void OrderController_OnOrderIssued(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController, params object[] delegateParams)
		{
			DeploymentHandler.OrderController_OnOrderIssued_Aux(orderType, appliedFormations, orderController, delegateParams);
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0007A11C File Offset: 0x0007831C
		private void InitializeMissionTeamSides()
		{
			this._defenderReinforcementSpawnTimer = new BasicMissionTimer();
			this._defenderSpawnSettings = new MissionSpawnSettings(MissionSpawnSettings.InitialSpawnMethod.FreeAllocation, MissionSpawnSettings.ReinforcementTimingMethod.GlobalTimer, MissionSpawnSettings.ReinforcementSpawnMethod.Balanced, 3f, 0.1f, 0.2f, 0f, 0, 0f, 0f, 1f, 0.75f);
			this._defenderSideSpawnContext = new MissionBattleSideSpawnContext(this, BattleSideEnum.Defender, this._battleSideTroopSuppliers[0], this._playerSide == BattleSideEnum.Defender, false);
			MBList<IAgentOriginBase> mblist = new MBList<IAgentOriginBase>();
			foreach (IAgentOriginBase item in this._battleSideTroopSuppliers[1].SupplyTroops(this._attackerInitialTroopCount))
			{
				mblist.Add(item);
			}
			this._attackerTeamSpawnContext = new NavalTeamSideSpawnContext(base.Mission, this, BattleSideEnum.Attacker, this._attackerTeamSide, mblist);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0007A1F8 File Offset: 0x000783F8
		public static void ComputeInitialTroopCounts(int totalAttackerTroopCount, int totalDefenderTroopCount, out int initialAttackerTroopCount, out int initialDefenderTroopCount)
		{
			int realBattleSize = BannerlordConfig.GetRealBattleSize();
			int num = totalAttackerTroopCount + totalDefenderTroopCount;
			if (num <= realBattleSize)
			{
				initialAttackerTroopCount = totalAttackerTroopCount;
				initialDefenderTroopCount = totalDefenderTroopCount;
				return;
			}
			int minimumDeployableTroopCountPerSide = NavalRaidMissionAgentSpawnLogic.GetMinimumDeployableTroopCountPerSide(realBattleSize);
			initialAttackerTroopCount = MathF.Round((float)realBattleSize * ((float)totalAttackerTroopCount / (float)num));
			if (totalAttackerTroopCount >= minimumDeployableTroopCountPerSide)
			{
				initialAttackerTroopCount = Math.Max(initialAttackerTroopCount, minimumDeployableTroopCountPerSide);
			}
			if (totalDefenderTroopCount >= minimumDeployableTroopCountPerSide)
			{
				int val = realBattleSize - minimumDeployableTroopCountPerSide;
				initialAttackerTroopCount = Math.Min(initialAttackerTroopCount, val);
			}
			initialAttackerTroopCount = Math.Min(initialAttackerTroopCount, totalAttackerTroopCount);
			initialAttackerTroopCount = Math.Max(0, initialAttackerTroopCount);
			initialDefenderTroopCount = realBattleSize - initialAttackerTroopCount;
			initialDefenderTroopCount = Math.Min(initialDefenderTroopCount, totalDefenderTroopCount);
			initialDefenderTroopCount = Math.Max(0, initialDefenderTroopCount);
			int num2 = realBattleSize - (initialAttackerTroopCount + initialDefenderTroopCount);
			if (num2 > 0)
			{
				int num3 = Math.Min(num2, totalAttackerTroopCount - initialAttackerTroopCount);
				initialAttackerTroopCount += num3;
			}
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0007A29F File Offset: 0x0007849F
		public static int GetMinimumDeployableTroopCountPerSide(int battleSize)
		{
			return Math.Max(1, MathF.Floor((float)battleSize * 0.2f));
		}

		// Token: 0x040009AE RID: 2478
		private const float DefenderGlobalReinforcementSpawnInterval = 3f;

		// Token: 0x040009AF RID: 2479
		private const float DefenderReinforcementBatchPercentage = 0.1f;

		// Token: 0x040009B0 RID: 2480
		private const float DefenderDesiredReinforcementPercentage = 0.2f;

		// Token: 0x040009B1 RID: 2481
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x040009B2 RID: 2482
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040009B3 RID: 2483
		private BannerBearerLogic _bannerBearerLogic;

		// Token: 0x040009B4 RID: 2484
		private NavalRaidMissionDeploymentPlanningLogic _deploymentPlan;

		// Token: 0x040009B5 RID: 2485
		private IMissionTroopSupplier[] _battleSideTroopSuppliers;

		// Token: 0x040009B6 RID: 2486
		private readonly int _battleSize;

		// Token: 0x040009B7 RID: 2487
		private NavalTeamSideSpawnContext _attackerTeamSpawnContext;

		// Token: 0x040009B8 RID: 2488
		private MissionBattleSideSpawnContext _defenderSideSpawnContext;

		// Token: 0x040009B9 RID: 2489
		private readonly BattleSideEnum _playerSide;

		// Token: 0x040009BA RID: 2490
		private readonly TeamSideEnum _attackerTeamSide;

		// Token: 0x040009BB RID: 2491
		private readonly int _attackerInitialTroopCount;

		// Token: 0x040009BC RID: 2492
		private readonly int _defenderInitialTroopCount;

		// Token: 0x040009BD RID: 2493
		private readonly int _defenderTotalTroopCount;

		// Token: 0x040009BE RID: 2494
		private BasicMissionTimer _defenderReinforcementSpawnTimer;

		// Token: 0x040009BF RID: 2495
		private MissionSpawnSettings _defenderSpawnSettings;

		// Token: 0x040009C0 RID: 2496
		private MissionSpawnPhase _defenderSpawnPhase;

		// Token: 0x040009C1 RID: 2497
		private bool _defenderReinforcementSpawnEnabled = true;

		// Token: 0x040009C2 RID: 2498
		private bool _defenderSideSpawningReinforcements;

		// Token: 0x040009C3 RID: 2499
		private bool _setReassignCaptainsOfRemovedShips = true;

		// Token: 0x040009C4 RID: 2500
		private bool _isAttackerSideDeployed;

		// Token: 0x040009C5 RID: 2501
		private bool _isDefenderSideDeployed;

		// Token: 0x040009C6 RID: 2502
		private readonly MBList<IShipOrigin> _attackerTeamShips;

		// Token: 0x040009C7 RID: 2503
		private readonly NavalShipDeploymentLimit _attackerTeamShipDeploymentLimit;
	}
}
