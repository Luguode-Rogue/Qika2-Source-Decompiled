using System;
using System.Collections.Generic;
using NavalDLC.Missions.Handlers;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000DE RID: 222
	public class NavalDeploymentMissionController : DeploymentMissionController
	{
		// Token: 0x14000029 RID: 41
		// (add) Token: 0x0600117B RID: 4475 RVA: 0x000825D0 File Offset: 0x000807D0
		// (remove) Token: 0x0600117C RID: 4476 RVA: 0x00082608 File Offset: 0x00080808
		public event Action PlayerShipsUpdated;

		// Token: 0x0600117D RID: 4477 RVA: 0x0008263D File Offset: 0x0008083D
		public NavalDeploymentMissionController(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00082648 File Offset: 0x00080848
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalMissionLogic = base.Mission.GetMissionBehavior<DefaultNavalMissionLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._shipAgentSpawnLogic = base.Mission.GetMissionBehavior<DefaultNavalMissionAgentSpawnLogic>();
			this._shipAgentSpawnLogic.PlayerShipsUpdated += this.OnPlayerShipsUpdated;
			this._navalDeploymentHandler = base.Mission.GetMissionBehavior<NavalDeploymentHandler>();
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x000826C8 File Offset: 0x000808C8
		protected override void OnAfterStart()
		{
			for (int i = 0; i < 2; i++)
			{
				this._shipAgentSpawnLogic.SetSpawnTroops((BattleSideEnum)i, false, false);
			}
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x000826EF File Offset: 0x000808EF
		public override void OnMissionStateFinalized()
		{
			this._shipAgentSpawnLogic.PlayerShipsUpdated -= this.OnPlayerShipsUpdated;
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x00082708 File Offset: 0x00080908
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
				this.UpdateShips(formation.Team.TeamSide);
			}
			return true;
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x000827B3 File Offset: 0x000809B3
		public void UpdateShips(TeamSideEnum teamSide)
		{
			this._shipAgentSpawnLogic.UpdateShips(teamSide);
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x000827C1 File Offset: 0x000809C1
		public bool IsShipAssignedToFormation(Formation formation)
		{
			return this._navalShipsLogic.IsAShipAssignedToFormation(formation);
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x000827D0 File Offset: 0x000809D0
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

		// Token: 0x06001185 RID: 4485 RVA: 0x00082854 File Offset: 0x00080A54
		public bool SetTroopClassFilter(TroopTraitsMask troopClassFilter, Formation targetFormation, bool updateShips)
		{
			MissionShip ship;
			this._navalShipsLogic.GetShip(targetFormation, out ship);
			this._navalAgentsLogic.SetTroopClassFilter(ship, troopClassFilter);
			if (updateShips)
			{
				this.UpdateShips(targetFormation.Team.TeamSide);
			}
			return updateShips;
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x00082894 File Offset: 0x00080A94
		public bool SetTroopTraitsFilter(TroopTraitsMask troopTraitsFilter, Formation targetFormation, bool updateShips)
		{
			MissionShip ship;
			this._navalShipsLogic.GetShip(targetFormation, out ship);
			this._navalAgentsLogic.SetTroopTraitsFilter(ship, troopTraitsFilter);
			if (updateShips)
			{
				this.UpdateShips(targetFormation.Team.TeamSide);
			}
			return updateShips;
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x000828D2 File Offset: 0x00080AD2
		public IReadOnlyCollection<IAgentOriginBase> GetAllPlayerTeamHeroes()
		{
			return this._navalAgentsLogic.GetTeamHeroOrigins(TeamSideEnum.PlayerTeam);
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x000828E0 File Offset: 0x00080AE0
		public MBReadOnlyList<IShipOrigin> GetAllPlayerShips()
		{
			return this._navalMissionLogic.PlayerShips;
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x000828ED File Offset: 0x00080AED
		public MBReadOnlyList<Formation> GetUsableFormations()
		{
			return base.Mission.PlayerTeam.FormationsIncludingEmpty;
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x000828FF File Offset: 0x00080AFF
		protected override void OnSetupTeamsOfSide(BattleSideEnum battleSide)
		{
			this._navalMissionLogic.DeployBattleSide(battleSide);
			this._shipAgentSpawnLogic.AllocateAndDeployInitialTroops(battleSide);
			base.SetupAgentAIStatesForSide(battleSide);
			this._shipAgentSpawnLogic.OnSideDeploymentOver(battleSide);
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0008292C File Offset: 0x00080B2C
		protected override void OnSetupTeamsFinished()
		{
			this._navalShipsLogic.SetTeleportShips(true);
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0008293C File Offset: 0x00080B3C
		protected override void SetupAIOfEnemySide(BattleSideEnum enemySide)
		{
			Team team = (enemySide == BattleSideEnum.Attacker) ? base.Mission.AttackerTeam : base.Mission.DefenderTeam;
			this.SetupAIOfEnemyTeam(team);
			Team team2 = (enemySide == BattleSideEnum.Attacker) ? base.Mission.AttackerAllyTeam : base.Mission.DefenderAllyTeam;
			if (team2 != null)
			{
				this.SetupAIOfEnemyTeam(team2);
			}
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x00082994 File Offset: 0x00080B94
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

		// Token: 0x0600118E RID: 4494 RVA: 0x00082A34 File Offset: 0x00080C34
		protected override void BeforeDeploymentFinished()
		{
			this._navalShipsLogic.SetTeleportShips(false);
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x00082A42 File Offset: 0x00080C42
		protected override void AfterDeploymentFinished()
		{
			base.Mission.RemoveMissionBehavior(this._navalDeploymentHandler);
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x00082A55 File Offset: 0x00080C55
		internal void OnPlayerShipsUpdated()
		{
			Action playerShipsUpdated = this.PlayerShipsUpdated;
			if (playerShipsUpdated == null)
			{
				return;
			}
			playerShipsUpdated();
		}

		// Token: 0x04000A43 RID: 2627
		private DefaultNavalMissionAgentSpawnLogic _shipAgentSpawnLogic;

		// Token: 0x04000A44 RID: 2628
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A45 RID: 2629
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000A46 RID: 2630
		private DefaultNavalMissionLogic _navalMissionLogic;

		// Token: 0x04000A47 RID: 2631
		private NavalDeploymentHandler _navalDeploymentHandler;
	}
}
