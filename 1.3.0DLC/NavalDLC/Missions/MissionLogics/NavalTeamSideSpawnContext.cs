using System;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D9 RID: 217
	internal class NavalTeamSideSpawnContext
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x00080C18 File Offset: 0x0007EE18
		// (set) Token: 0x06001146 RID: 4422 RVA: 0x00080C20 File Offset: 0x0007EE20
		public BattleSideEnum BattleSide { get; private set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x00080C29 File Offset: 0x0007EE29
		public TeamSideEnum TeamSide { get; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x00080C31 File Offset: 0x0007EE31
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x00080C39 File Offset: 0x0007EE39
		public bool TroopSpawningActive
		{
			get
			{
				return this._troopSpawningActive;
			}
			private set
			{
				this._troopSpawningActive = value;
				if (this._agentsLogic.IsDeploymentFinished)
				{
					this._agentsLogic.SetSpawnReinforcementsOnTick(this._troopSpawningActive, true);
				}
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x00080C61 File Offset: 0x0007EE61
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x00080C69 File Offset: 0x0007EE69
		public bool IsInitialSpawnOver { get; private set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x00080C72 File Offset: 0x0007EE72
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x00080C7A File Offset: 0x0007EE7A
		public int TotalSpawnNumber { get; private set; }

		// Token: 0x0600114E RID: 4430 RVA: 0x00080C84 File Offset: 0x0007EE84
		public NavalTeamSideSpawnContext(Mission mission, INavalMissionAgentSpawnLogic agentSpawnLogic, BattleSideEnum battleSide, TeamSideEnum teamSide, MBList<IAgentOriginBase> troopOrigins)
		{
			this.TotalSpawnNumber = troopOrigins.Count;
			this._mission = mission;
			this._agentSpawnLogic = agentSpawnLogic;
			this.BattleSide = battleSide;
			this.TeamSide = teamSide;
			this._agentsLogic = this._mission.GetMissionBehavior<NavalAgentsLogic>();
			this._shipsLogic = this._mission.GetMissionBehavior<NavalShipsLogic>();
			this._agentsLogic.SetSpawnReinforcementsOnTick(teamSide, this.TroopSpawningActive, true);
			this._agentsLogic.AddTroopOrigins(teamSide, troopOrigins);
			this._agentsLogic.SetRestrictRecentlySwappedAgentTransfers(teamSide, true);
			this._pendingCaptainAssignments = new MBQueue<ValueTuple<Formation, IAgentOriginBase>>();
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00080D1F File Offset: 0x0007EF1F
		public void OnDeploymentFinished()
		{
			this._agentsLogic.SetRestrictRecentlySwappedAgentTransfers(this.TeamSide, false);
			this._agentsLogic.SetSpawnReinforcementsOnTick(this.TroopSpawningActive, true);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00080D48 File Offset: 0x0007EF48
		public void OnDeploymentTick(float dt)
		{
			this._agentsLogic.ClearRecentlySwappedAgentsData(this.TeamSide);
			if (this._updateShipsOnNextTick)
			{
				this._updateShipsOnNextTick = false;
				this._agentsLogic.AssignTroops(this.TeamSide, false);
				this._agentsLogic.InitializeReinforcementTimers(this.TeamSide, true, true);
				this.ReassignPendingCaptains();
				this.CheckSpawnNextBatch();
				this._agentsLogic.AssignAndTeleportCrewToShipMachines(this.TeamSide);
				if (this.TeamSide == TeamSideEnum.PlayerTeam)
				{
					this._agentSpawnLogic.OnPlayerShipsUpdated();
				}
			}
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00080DCC File Offset: 0x0007EFCC
		public void AllocateAndDeployInitialTroops(Mission mission)
		{
			this._agentsLogic.AutoComputeDesiredTroopCountsPerShip(this.TeamSide, true);
			if (this.TeamSide == TeamSideEnum.PlayerTeam)
			{
				this.AllocateAndDeployInitialTroopsOfPlayerTeam();
			}
			else
			{
				this.AllocateAndDeployInitialTroopsOfTeam();
			}
			this._agentsLogic.AssignAndTeleportCrewToShipMachines(this.TeamSide);
			this.IsInitialSpawnOver = true;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00080E19 File Offset: 0x0007F019
		public void UpdateShips()
		{
			this._agentsLogic.AutoComputeDesiredTroopCountsPerShip(this.TeamSide, true);
			this._agentsLogic.UnassignTroops(this.TeamSide);
			this._updateShipsOnNextTick = true;
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00080E45 File Offset: 0x0007F045
		public void SetSpawnTroops(bool spawnTroops, bool enforceSpawn = false)
		{
			this.TroopSpawningActive = spawnTroops;
			if (enforceSpawn)
			{
				this.CheckSpawnNextBatch();
			}
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00080E58 File Offset: 0x0007F058
		public bool HasPendingCaptainAssignment(Formation formation)
		{
			return this._pendingCaptainAssignments.Any(([TupleElementNames(new string[]
			{
				"formation",
				"captainOrigin"
			})] ValueTuple<Formation, IAgentOriginBase> pca) => pca.Item1 == formation);
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00080E8C File Offset: 0x0007F08C
		private void ReassignPendingCaptains()
		{
			while (!this._pendingCaptainAssignments.IsEmpty<ValueTuple<Formation, IAgentOriginBase>>())
			{
				ValueTuple<Formation, IAgentOriginBase> valueTuple = this._pendingCaptainAssignments.Dequeue();
				IAgentOriginBase item = valueTuple.Item2;
				Formation item2 = valueTuple.Item1;
				MissionShip missionShip;
				if (this._shipsLogic.GetShip(item2, out missionShip))
				{
					Agent agent;
					MissionShip captainsCurrentShip;
					if (!this._agentsLogic.IsAgentOnAnyShip(item, out agent, out captainsCurrentShip, this.TeamSide))
					{
						this._agentsLogic.SpawnExistingHero(item, missionShip, out agent);
						captainsCurrentShip = missionShip;
					}
					this._agentsLogic.AssignCaptainToShipForDeploymentMode(agent, missionShip, captainsCurrentShip);
				}
			}
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00080F0C File Offset: 0x0007F10C
		public void OnBeforeShipRemoved(MissionShip ship)
		{
			if (!this._shipsLogic.IsMissionEnding && this._agentSpawnLogic.ReassignCaptainsOfRemovedShips && ship.Captain != null)
			{
				this._pendingCaptainAssignments.Enqueue(new ValueTuple<Formation, IAgentOriginBase>(ship.Formation, ship.Captain.Origin));
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x00080F5C File Offset: 0x0007F15C
		private void AllocateAndDeployInitialTroopsOfPlayerTeam()
		{
			IAgentOriginBase troopOrigin = this._agentsLogic.FindTroopOrigin(this.TeamSide, (IAgentOriginBase origin) => origin.Troop.IsPlayerCharacter);
			MissionShip missionShip = this._shipsLogic.GetShipAssignment(TeamSideEnum.PlayerTeam, FormationClass.Infantry).MissionShip;
			this._agentsLogic.AddReservedTroopToShip(troopOrigin, missionShip);
			this._agentsLogic.AssignTroops(this.TeamSide, false);
			this._agentsLogic.InitializeReinforcementTimers(this.TeamSide, true, true);
			this.CheckSpawnNextBatch();
			Agent agent2 = this._agentsLogic.GetActiveHeroesOfShip(missionShip).FirstOrDefault((Agent agent) => agent.IsPlayerTroop);
			if (missionShip.Captain != agent2)
			{
				this._agentsLogic.AssignCaptainToShipForDeploymentMode(agent2, missionShip, missionShip);
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0008102F File Offset: 0x0007F22F
		private void AllocateAndDeployInitialTroopsOfTeam()
		{
			this._agentsLogic.AssignTroops(this.TeamSide, false);
			this._agentsLogic.InitializeReinforcementTimers(this.TeamSide, true, true);
			this.CheckSpawnNextBatch();
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00081060 File Offset: 0x0007F260
		private int CheckSpawnNextBatch()
		{
			int num = 0;
			if (this.TroopSpawningActive)
			{
				num += this._agentsLogic.SpawnNextBatch(this.TeamSide, false, null);
			}
			return num;
		}

		// Token: 0x04000A29 RID: 2601
		private readonly INavalMissionAgentSpawnLogic _agentSpawnLogic;

		// Token: 0x04000A2A RID: 2602
		private readonly Mission _mission;

		// Token: 0x04000A2B RID: 2603
		private readonly NavalShipsLogic _shipsLogic;

		// Token: 0x04000A2C RID: 2604
		private readonly NavalAgentsLogic _agentsLogic;

		// Token: 0x04000A2D RID: 2605
		[TupleElementNames(new string[]
		{
			"formation",
			"captainOrigin"
		})]
		private readonly MBQueue<ValueTuple<Formation, IAgentOriginBase>> _pendingCaptainAssignments;

		// Token: 0x04000A2E RID: 2606
		private bool _updateShipsOnNextTick;

		// Token: 0x04000A2F RID: 2607
		private bool _troopSpawningActive;
	}
}
