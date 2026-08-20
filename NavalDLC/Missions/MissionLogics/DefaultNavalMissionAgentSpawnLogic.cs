using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.Objects;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CA RID: 202
	public class DefaultNavalMissionAgentSpawnLogic : MissionLogic, IMissionAgentSpawnLogic, IMissionBehavior, INavalMissionAgentSpawnLogic
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000F27 RID: 3879 RVA: 0x000761C8 File Offset: 0x000743C8
		// (remove) Token: 0x06000F28 RID: 3880 RVA: 0x00076200 File Offset: 0x00074400
		public event Action PlayerShipsUpdated;

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x00076235 File Offset: 0x00074435
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x0007623D File Offset: 0x0007443D
		public BattleSideEnum PlayerSide { get; private set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00076246 File Offset: 0x00074446
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x0007624E File Offset: 0x0007444E
		public int DeployablePlayerShipCount { get; private set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x00076257 File Offset: 0x00074457
		public bool ReassignCaptainsOfRemovedShips
		{
			get
			{
				return this._setReassignCaptainsOfRemovedShips;
			}
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00076260 File Offset: 0x00074460
		public DefaultNavalMissionAgentSpawnLogic(IMissionTroopSupplier[] suppliers, BattleSideEnum playerSide, int deployablePlayerShipCount = 0, int[] maxDeployableTroopCountPerTeam = null)
		{
			this.PlayerSide = playerSide;
			this._missionTeamSides = new MBList<NavalTeamSideSpawnContext>();
			int num = 3;
			this.DeployablePlayerShipCount = deployablePlayerShipCount;
			this._maxDeployableTroopCountPerTeam = new int[num];
			if (maxDeployableTroopCountPerTeam == null)
			{
				for (int i = 0; i < num; i++)
				{
					this._maxDeployableTroopCountPerTeam[i] = int.MaxValue;
				}
			}
			else
			{
				for (int j = 0; j < num; j++)
				{
					int num2 = maxDeployableTroopCountPerTeam[j];
					this._maxDeployableTroopCountPerTeam[j] = num2;
				}
			}
			this._battleSideTroopSuppliers = suppliers;
			this._playerSide = playerSide;
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x000762E8 File Offset: 0x000744E8
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._agentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._agentsLogic.SetDeploymentMode(true);
			this._shipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._shipsLogic.BeforeShipRemovedEvent += this.OnBeforeShipRemoved;
			MissionGameModels.Current.BattleInitializationModel.InitializeModel();
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0007634F File Offset: 0x0007454F
		public override void OnMissionStateFinalized()
		{
			this._shipsLogic.BeforeShipRemovedEvent -= this.OnBeforeShipRemoved;
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00076368 File Offset: 0x00074568
		public override void EarlyStart()
		{
			base.EarlyStart();
			this.InitializeMissionTeamSides();
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00076378 File Offset: 0x00074578
		public override void OnDeploymentFinished()
		{
			foreach (NavalTeamSideSpawnContext navalTeamSideSpawnContext in this._missionTeamSides)
			{
				navalTeamSideSpawnContext.OnDeploymentFinished();
			}
			this._agentsLogic.SetIgnoreTroopCapacities(true);
			this._agentsLogic.SetDeploymentMode(false);
			BattleAgentLogic missionBehavior = base.Mission.GetMissionBehavior<BattleAgentLogic>();
			foreach (MissionShip ship in this._shipsLogic.AllShips)
			{
				foreach (Agent agent in this._agentsLogic.GetActiveAgentsOfShip(ship))
				{
					if (missionBehavior != null)
					{
						missionBehavior.OnAgentBuild(agent, null);
					}
				}
			}
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0007647C File Offset: 0x0007467C
		public override void OnMissionTick(float dt)
		{
			if (!base.Mission.IsDeploymentFinished)
			{
				foreach (NavalTeamSideSpawnContext navalTeamSideSpawnContext in this._missionTeamSides)
				{
					navalTeamSideSpawnContext.OnDeploymentTick(dt);
				}
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x000764DC File Offset: 0x000746DC
		public void StartSpawner(BattleSideEnum side)
		{
			foreach (NavalTeamSideSpawnContext navalTeamSideSpawnContext in this._missionTeamSides)
			{
				if (navalTeamSideSpawnContext.BattleSide == side)
				{
					navalTeamSideSpawnContext.SetSpawnTroops(true, false);
				}
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0007653C File Offset: 0x0007473C
		public void StopSpawner(BattleSideEnum side)
		{
			foreach (NavalTeamSideSpawnContext navalTeamSideSpawnContext in this._missionTeamSides)
			{
				if (navalTeamSideSpawnContext.BattleSide == side)
				{
					navalTeamSideSpawnContext.SetSpawnTroops(false, false);
				}
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0007659C File Offset: 0x0007479C
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			bool flag = false;
			foreach (NavalTeamSideSpawnContext navalTeamSideSpawnContext in this._missionTeamSides)
			{
				if (navalTeamSideSpawnContext.BattleSide == side)
				{
					flag = (flag || navalTeamSideSpawnContext.TroopSpawningActive);
				}
			}
			return flag;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00076604 File Offset: 0x00074804
		public bool IsSideDepleted(BattleSideEnum side)
		{
			int num = 0;
			foreach (Team team in base.Mission.Teams)
			{
				if (team.Side == side)
				{
					num += team.ActiveAgents.Count;
				}
			}
			num += this._agentsLogic.GetNumberOfReservedTroops(side, true);
			return num == 0;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00076684 File Offset: 0x00074884
		public float GetReinforcementInterval(BattleSideEnum side = BattleSideEnum.None)
		{
			return 0f;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0007668B File Offset: 0x0007488B
		public int GetNumberOfPlayerControllableTroops()
		{
			return this._numTroopsControllableByPlayer;
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00076694 File Offset: 0x00074894
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			return this._battleSideTroopSuppliers[(int)side].GetAllTroops();
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x000766B0 File Offset: 0x000748B0
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000766B3 File Offset: 0x000748B3
		public void OnPlayerShipsUpdated()
		{
			Action playerShipsUpdated = this.PlayerShipsUpdated;
			if (playerShipsUpdated == null)
			{
				return;
			}
			playerShipsUpdated();
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000766C5 File Offset: 0x000748C5
		public void SetReassignCaptainsOfRemovedShips(bool value)
		{
			this._setReassignCaptainsOfRemovedShips = value;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000766D0 File Offset: 0x000748D0
		internal void AllocateAndDeployInitialTroops(BattleSideEnum battleSide)
		{
			this.SetSpawnTroops(battleSide, true, false);
			foreach (NavalTeamSideSpawnContext navalTeamSideSpawnContext in this._missionTeamSides)
			{
				if (navalTeamSideSpawnContext.BattleSide == battleSide)
				{
					navalTeamSideSpawnContext.AllocateAndDeployInitialTroops(base.Mission);
				}
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0007673C File Offset: 0x0007493C
		internal void UpdateShips(TeamSideEnum teamSide)
		{
			NavalTeamSideSpawnContext navalTeamSideSpawnContext;
			this.GetMissionTeamSide(teamSide, out navalTeamSideSpawnContext);
			navalTeamSideSpawnContext.UpdateShips();
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0007675C File Offset: 0x0007495C
		internal void SetSpawnTroops(BattleSideEnum battleSide, bool spawnTroops, bool enforceSpawning = false)
		{
			foreach (NavalTeamSideSpawnContext navalTeamSideSpawnContext in this._missionTeamSides)
			{
				if (navalTeamSideSpawnContext.BattleSide == battleSide)
				{
					navalTeamSideSpawnContext.SetSpawnTroops(spawnTroops, enforceSpawning);
				}
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000767BC File Offset: 0x000749BC
		internal bool HasPendingCaptainAssignment(Formation formation)
		{
			NavalTeamSideSpawnContext navalTeamSideSpawnContext;
			this.GetMissionTeamSide(formation.Team.TeamSide, out navalTeamSideSpawnContext);
			return navalTeamSideSpawnContext.HasPendingCaptainAssignment(formation);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000767E4 File Offset: 0x000749E4
		internal void OnSideDeploymentOver(BattleSideEnum side)
		{
			base.Mission.OnInitialSpawnCompleted(side);
			foreach (Team team in Mission.GetTeamsOfSide(side))
			{
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						formation.QuerySystem.EvaluateAllPreliminaryQueryData();
					}
				}
			}
			Team playerTeam = base.Mission.PlayerTeam;
			Formation formation2 = (playerTeam != null) ? playerTeam.FormationsIncludingEmpty.FirstOrDefault(new Func<Formation, bool>(NavalDLCHelpers.IsPlayerCaptainOfFormationShip)) : null;
			NavalOrderController navalOrderController;
			if (formation2 != null && (navalOrderController = (base.Mission.PlayerTeam.PlayerOrderController as NavalOrderController)) != null)
			{
				navalOrderController.SelectFormation(formation2);
				navalOrderController.SetOrder(OrderType.Mount);
				navalOrderController.SetFormationUpdateEnabledAfterSetOrder(true);
				navalOrderController.ClearSelectedFormations();
			}
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x000768E8 File Offset: 0x00074AE8
		private void InitializeMissionTeamSides()
		{
			MBList<ValueTuple<Team, MBList<IAgentOriginBase>>> mblist = new MBList<ValueTuple<Team, MBList<IAgentOriginBase>>>();
			foreach (Team item in base.Mission.Teams)
			{
				mblist.Add(new ValueTuple<Team, MBList<IAgentOriginBase>>(item, new MBList<IAgentOriginBase>()));
			}
			for (int i = 0; i < 2; i++)
			{
				IMissionTroopSupplier missionTroopSupplier = this._battleSideTroopSuppliers[i];
				BattleSideEnum battleSideEnum = (BattleSideEnum)i;
				bool flag = battleSideEnum == this._playerSide;
				if (flag)
				{
					this._numTroopsControllableByPlayer = missionTroopSupplier.GetNumberOfPlayerControllableTroops();
				}
				bool flag2 = true;
				while (missionTroopSupplier.AnyTroopRemainsToBeSupplied && (flag2 || DefaultNavalMissionAgentSpawnLogic.IsAnyTeamsUnfilled(battleSideEnum, mblist, this._maxDeployableTroopCountPerTeam)))
				{
					flag2 = false;
					IAgentOriginBase agentOriginBase = missionTroopSupplier.SupplyOneTroop();
					if (agentOriginBase != null)
					{
						Team troopTeam = Mission.GetAgentTeam(agentOriginBase, flag);
						MBList<IAgentOriginBase> item2 = mblist.FirstOrDefault(([TupleElementNames(new string[]
						{
							"team",
							"troopOrigins"
						})] ValueTuple<Team, MBList<IAgentOriginBase>> tuple) => tuple.Item1 == troopTeam).Item2;
						if (item2.Count < this._maxDeployableTroopCountPerTeam[(int)troopTeam.TeamSide])
						{
							item2.Add(agentOriginBase);
							flag2 = true;
						}
					}
				}
			}
			ValueTuple<Team, MBList<IAgentOriginBase>> valueTuple = mblist.FirstOrDefault(([TupleElementNames(new string[]
			{
				"team",
				"troopOrigins"
			})] ValueTuple<Team, MBList<IAgentOriginBase>> tuple) => tuple.Item1.TeamSide == TeamSideEnum.PlayerTeam);
			this._numTroopsControllableByPlayer = MathF.Min(this._numTroopsControllableByPlayer, valueTuple.Item2.Count);
			foreach (ValueTuple<Team, MBList<IAgentOriginBase>> valueTuple2 in mblist)
			{
				BattleSideEnum side = valueTuple2.Item1.Side;
				TeamSideEnum teamSide = valueTuple2.Item1.TeamSide;
				MBList<IAgentOriginBase> item3 = valueTuple2.Item2;
				BattleSideEnum playerSide = this._playerSide;
				NavalTeamSideSpawnContext item4 = new NavalTeamSideSpawnContext(base.Mission, this, side, teamSide, item3);
				this._missionTeamSides.Add(item4);
				item3.Clear();
			}
			mblist.Clear();
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00076AF0 File Offset: 0x00074CF0
		private void OnBeforeShipRemoved(MissionShip ship)
		{
			NavalTeamSideSpawnContext navalTeamSideSpawnContext;
			if (ship.Team != null && this.GetMissionTeamSide(ship.Team.TeamSide, out navalTeamSideSpawnContext))
			{
				navalTeamSideSpawnContext.OnBeforeShipRemoved(ship);
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00076B24 File Offset: 0x00074D24
		private bool GetMissionTeamSide(TeamSideEnum teamSide, out NavalTeamSideSpawnContext missionTeamSide)
		{
			missionTeamSide = this._missionTeamSides.FirstOrDefault((NavalTeamSideSpawnContext mts) => mts.TeamSide == teamSide);
			return missionTeamSide != null;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00076B5C File Offset: 0x00074D5C
		private static bool IsAnyTeamsUnfilled(BattleSideEnum battleSide, [TupleElementNames(new string[]
		{
			"team",
			"troopOrigins"
		})] MBList<ValueTuple<Team, MBList<IAgentOriginBase>>> troopOriginsPerTeam, int[] maxDeployableTroopCountPerTeam)
		{
			foreach (ValueTuple<Team, MBList<IAgentOriginBase>> valueTuple in troopOriginsPerTeam)
			{
				if (valueTuple.Item1.Side == battleSide)
				{
					MBList<IAgentOriginBase> item = valueTuple.Item2;
					if (((item != null) ? item.Count : 0) < maxDeployableTroopCountPerTeam[(int)valueTuple.Item1.TeamSide])
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04000987 RID: 2439
		private NavalAgentsLogic _agentsLogic;

		// Token: 0x04000988 RID: 2440
		private NavalShipsLogic _shipsLogic;

		// Token: 0x04000989 RID: 2441
		private readonly MBList<NavalTeamSideSpawnContext> _missionTeamSides;

		// Token: 0x0400098A RID: 2442
		private IMissionTroopSupplier[] _battleSideTroopSuppliers;

		// Token: 0x0400098B RID: 2443
		private readonly int[] _maxDeployableTroopCountPerTeam;

		// Token: 0x0400098C RID: 2444
		private BattleSideEnum _playerSide;

		// Token: 0x0400098D RID: 2445
		private int _numTroopsControllableByPlayer;

		// Token: 0x0400098E RID: 2446
		private bool _setReassignCaptainsOfRemovedShips = true;
	}
}
