using System;
using System.Collections.Generic;
using NavalDLC.Missions.Handlers;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000E2 RID: 226
	public class NavalRaidDeploymentMissionController : DeploymentMissionController
	{
		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060011E4 RID: 4580 RVA: 0x00083AC8 File Offset: 0x00081CC8
		// (remove) Token: 0x060011E5 RID: 4581 RVA: 0x00083B00 File Offset: 0x00081D00
		public event Action PlayerShipsUpdated;

		// Token: 0x060011E6 RID: 4582 RVA: 0x00083B35 File Offset: 0x00081D35
		public NavalRaidDeploymentMissionController(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00083B40 File Offset: 0x00081D40
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalRaidMissionLogic = base.Mission.GetMissionBehavior<NavalRaidMissionAgentSpawnLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalRaidMissionLogic.PlayerShipsUpdated += this.OnPlayerShipsUpdated;
			this._navalRaidDeploymentHandler = base.Mission.GetMissionBehavior<NavalRaidDeploymentHandler>();
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00083BB0 File Offset: 0x00081DB0
		protected override void OnAfterStart()
		{
			for (int i = 0; i < 2; i++)
			{
				this._navalRaidMissionLogic.SetSpawnTroops((BattleSideEnum)i, false, false);
			}
			this._navalRaidMissionLogic.SetDefenderReinforcementSpawnEnabled(false, true);
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00083BE4 File Offset: 0x00081DE4
		public override void OnMissionStateFinalized()
		{
			this._navalRaidMissionLogic.PlayerShipsUpdated -= this.OnPlayerShipsUpdated;
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x00083C00 File Offset: 0x00081E00
		public bool TryAssignShipToFormation(IShipOrigin shipOrigin, Formation formation, bool updateShips = true)
		{
			ShipAssignment shipAssignment = null;
			bool flag = shipOrigin != null && this._navalShipsLogic.FindAssignmentOfShipOrigin(shipOrigin, out shipAssignment);
			if (flag && shipAssignment.Formation == formation)
			{
				return false;
			}
			bool flag2 = this._navalShipsLogic.IsAShipAssignedToFormation(formation);
			if (shipOrigin == null && !flag2)
			{
				return false;
			}
			if (flag2)
			{
				this._navalShipsLogic.RemoveShip(formation);
			}
			if (shipOrigin != null)
			{
				if (flag)
				{
					this._navalShipsLogic.TransferShipToFormation(shipOrigin, shipAssignment.Formation, formation);
				}
				else
				{
					NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
					MatrixFrame zero = MatrixFrame.Zero;
					navalShipsLogic.SpawnShip(shipOrigin, zero, formation.Team, formation, true, FormationClass.NumberOfRegularFormations, true).SetController(ShipControllerType.None, true);
				}
			}
			if (updateShips)
			{
				this.UpdateShipsAttackerShips();
			}
			return true;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x00083CA0 File Offset: 0x00081EA0
		public void UpdateShipsAttackerShips()
		{
			this._navalRaidMissionLogic.UpdateAttackerShips();
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00083CAD File Offset: 0x00081EAD
		public bool IsShipAssignedToFormation(Formation formation)
		{
			return this._navalShipsLogic.IsAShipAssignedToFormation(formation);
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00083CBC File Offset: 0x00081EBC
		public bool TryAssignCaptainToFormation(IAgentOriginBase captainOrigin, Formation formation)
		{
			MissionShip missionShip;
			this._navalShipsLogic.GetShip(formation, out missionShip);
			if (captainOrigin != null)
			{
				Agent agent;
				MissionShip captainsCurrentShip;
				bool flag = this._navalAgentsLogic.IsAgentOnAnyShip(captainOrigin, out agent, out captainsCurrentShip, formation.Team.TeamSide);
				if (flag && formation.Captain == agent)
				{
					return false;
				}
				if (!flag)
				{
					this._navalAgentsLogic.SpawnExistingHero(captainOrigin, missionShip, out agent);
				}
				this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(agent, missionShip, captainsCurrentShip);
				return true;
			}
			else
			{
				if (formation.Captain == null)
				{
					return false;
				}
				this._navalAgentsLogic.UnassignCaptainOfShipForDeploymentMode(missionShip);
				return true;
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00083D40 File Offset: 0x00081F40
		public bool SetAttackerSideTroopClassFilter(TroopTraitsMask troopClassFilter, Formation targetFormation, bool updateShips)
		{
			MissionShip ship;
			this._navalShipsLogic.GetShip(targetFormation, out ship);
			this._navalAgentsLogic.SetTroopClassFilter(ship, troopClassFilter);
			if (updateShips)
			{
				this.UpdateShipsAttackerShips();
			}
			return updateShips;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00083D74 File Offset: 0x00081F74
		public bool SetAttackerSideTroopTraitsFilter(TroopTraitsMask troopTraitsFilter, Formation targetFormation, bool updateShips)
		{
			MissionShip ship;
			this._navalShipsLogic.GetShip(targetFormation, out ship);
			this._navalAgentsLogic.SetTroopTraitsFilter(ship, troopTraitsFilter);
			if (updateShips)
			{
				this.UpdateShipsAttackerShips();
			}
			return updateShips;
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00083DA7 File Offset: 0x00081FA7
		public IReadOnlyCollection<IAgentOriginBase> GetAllPlayerTeamHeroes()
		{
			return this._navalAgentsLogic.GetTeamHeroOrigins(TeamSideEnum.PlayerTeam);
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00083DB5 File Offset: 0x00081FB5
		public MBReadOnlyList<IShipOrigin> GetAllPlayerShips()
		{
			return this._navalRaidMissionLogic.PlayerShips;
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00083DC2 File Offset: 0x00081FC2
		public MBReadOnlyList<Formation> GetUsableFormations()
		{
			return base.Mission.PlayerTeam.FormationsIncludingEmpty;
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00083DD4 File Offset: 0x00081FD4
		protected override void OnSetupTeamsOfSide(BattleSideEnum battleSide)
		{
			if (battleSide == BattleSideEnum.Attacker)
			{
				this._navalRaidMissionLogic.DeployAttackerSideShips();
				this._navalRaidMissionLogic.DeployAttackerSideTroops();
			}
			else
			{
				this._navalRaidMissionLogic.DeployDefenderSideTroops();
			}
			this._navalRaidMissionLogic.OnSideDeploymentOver(battleSide);
			base.SetupAgentAIStatesForSide(battleSide);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x00083E10 File Offset: 0x00082010
		protected override void OnSetupTeamsFinished()
		{
			base.Mission.IsTeleportingAgents = true;
			this._navalShipsLogic.SetTeleportShips(true);
			Team defender = base.Mission.Teams.Defender;
			if (defender.GeneralAgent != null)
			{
				WorldPosition worldPosition;
				Vec2 vec;
				base.Mission.GetFormationSpawnFrame(defender, FormationClass.NumberOfRegularFormations, false, out worldPosition, out vec, true);
				if (worldPosition.GetNavMesh() != UIntPtr.Zero && worldPosition.IsValid)
				{
					defender.GeneralAgent.TrySetFormationFrame(worldPosition, vec);
				}
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00083E90 File Offset: 0x00082090
		protected override void SetupAIOfEnemySide(BattleSideEnum enemySide)
		{
			if (enemySide == BattleSideEnum.Attacker)
			{
				Team attackerTeam = base.Mission.AttackerTeam;
				this.SetupAIOfEnemyTeam(attackerTeam);
				return;
			}
			Team defenderTeam = base.Mission.DefenderTeam;
			base.SetupAIOfEnemyTeam(defenderTeam);
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00083EC8 File Offset: 0x000820C8
		protected override void SetupAIOfEnemyTeam(Team team)
		{
			foreach (Formation formation in team.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.SetControlledByAI(true, false);
				}
			}
			team.QuerySystem.Expire();
			base.Mission.AllowAiTicking = true;
			base.Mission.ForceTickOccasionally = true;
			team.ResetTactic();
			base.Mission.AllowAiTicking = false;
			base.Mission.ForceTickOccasionally = false;
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00083F68 File Offset: 0x00082168
		protected override void BeforeDeploymentFinished()
		{
			base.Mission.IsTeleportingAgents = false;
			this._navalShipsLogic.SetTeleportShips(false);
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x00083F82 File Offset: 0x00082182
		protected override void AfterDeploymentFinished()
		{
			this._navalRaidMissionLogic.SetDefenderReinforcementSpawnEnabled(true, true);
			base.Mission.RemoveMissionBehavior(this._navalRaidDeploymentHandler);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00083FA2 File Offset: 0x000821A2
		internal void OnPlayerShipsUpdated()
		{
			Action playerShipsUpdated = this.PlayerShipsUpdated;
			if (playerShipsUpdated == null)
			{
				return;
			}
			playerShipsUpdated();
		}

		// Token: 0x04000A5E RID: 2654
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A5F RID: 2655
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000A60 RID: 2656
		private NavalRaidMissionAgentSpawnLogic _navalRaidMissionLogic;

		// Token: 0x04000A61 RID: 2657
		private NavalRaidDeploymentHandler _navalRaidDeploymentHandler;
	}
}
