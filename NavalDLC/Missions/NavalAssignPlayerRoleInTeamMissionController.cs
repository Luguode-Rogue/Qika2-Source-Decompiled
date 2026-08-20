using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x02000083 RID: 131
	public class NavalAssignPlayerRoleInTeamMissionController : AssignPlayerRoleInTeamMissionController
	{
		// Token: 0x06000996 RID: 2454 RVA: 0x00044C68 File Offset: 0x00042E68
		public NavalAssignPlayerRoleInTeamMissionController(bool isPlayerGeneral, bool isPlayerSergeant, bool isPlayerInArmy, List<string> charactersInPlayerSideByPriority = null) : base(isPlayerGeneral, isPlayerSergeant, isPlayerInArmy, charactersInPlayerSideByPriority)
		{
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00044C75 File Offset: 0x00042E75
		public override void OnPlayerChoiceMade(int chosenIndex)
		{
			Debug.FailedAssert("Player cannot make a choice in naval battles as its decision is fixed by design", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\NavalAssignPlayerRoleInTeamMissionController.cs", "OnPlayerChoiceMade", 24);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00044C90 File Offset: 0x00042E90
		public override void OnPlayerTeamDeployed()
		{
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			base.PlayerChosenIndex = 0;
			if (MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle())
			{
				Team playerTeam = Mission.Current.PlayerTeam;
				this.FormationsLockedWithSergeants = new Dictionary<int, Agent>();
				this.FormationsWithLooselyChosenSergeants = new Dictionary<int, Agent>();
				if (playerTeam.IsPlayerGeneral)
				{
					this.CharacterNamesInPlayerSideByPriorityQueue = new Queue<string>();
					this.RemainingFormationsToAssignSergeantsTo = new List<Formation>();
					return;
				}
				this.CharacterNamesInPlayerSideByPriorityQueue = ((this.CharactersInPlayerSideByPriority != null) ? new Queue<string>(this.CharactersInPlayerSideByPriority) : new Queue<string>());
				this.RemainingFormationsToAssignSergeantsTo = playerTeam.FormationsIncludingSpecialAndEmpty.WhereQ((Formation f) => f.CountOfUnits > 0).ToList<Formation>();
				while (this.CharacterNamesInPlayerSideByPriorityQueue.Count > 0 && this.RemainingFormationsToAssignSergeantsTo.Count > 0)
				{
					string nextAgentNameToProcess = this.CharacterNamesInPlayerSideByPriorityQueue.Dequeue();
					Agent agent = playerTeam.ActiveAgents.FirstOrDefault((Agent aa) => aa.Character.StringId.Equals(nextAgentNameToProcess));
					if (agent != null)
					{
						Formation formation = this.RemainingFormationsToAssignSergeantsTo[0];
						this.FormationsLockedWithSergeants.Add(formation.Index, agent);
						this.RemainingFormationsToAssignSergeantsTo.Remove(formation);
					}
				}
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00044DEC File Offset: 0x00042FEC
		protected override void AssignSergeant(Formation formationToLead, Agent sergeant)
		{
			MissionShip targetShip;
			this._navalShipsLogic.GetShip(formationToLead, out targetShip);
			if (formationToLead.Captain != sergeant)
			{
				this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(sergeant, targetShip, null);
			}
			if (!sergeant.IsAIControlled || sergeant == Agent.Main)
			{
				formationToLead.PlayerOwner = sergeant;
			}
		}

		// Token: 0x0400058F RID: 1423
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000590 RID: 1424
		private NavalAgentsLogic _navalAgentsLogic;
	}
}
