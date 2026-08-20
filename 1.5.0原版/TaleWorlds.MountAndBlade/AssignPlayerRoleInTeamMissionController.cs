using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000275 RID: 629
	public class AssignPlayerRoleInTeamMissionController : MissionLogic
	{
		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06002363 RID: 9059 RVA: 0x0007DF70 File Offset: 0x0007C170
		// (remove) Token: 0x06002364 RID: 9060 RVA: 0x0007DFA8 File Offset: 0x0007C1A8
		public event PlayerTurnToChooseFormationToLeadEvent OnPlayerTurnToChooseFormationToLead;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06002365 RID: 9061 RVA: 0x0007DFE0 File Offset: 0x0007C1E0
		// (remove) Token: 0x06002366 RID: 9062 RVA: 0x0007E018 File Offset: 0x0007C218
		public event AllFormationsAssignedSergeantsEvent OnAllFormationsAssignedSergeants;

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x0007E04D File Offset: 0x0007C24D
		public bool IsPlayerInArmy { get; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06002368 RID: 9064 RVA: 0x0007E055 File Offset: 0x0007C255
		public bool IsPlayerGeneral { get; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06002369 RID: 9065 RVA: 0x0007E05D File Offset: 0x0007C25D
		public bool IsPlayerSergeant { get; }

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600236A RID: 9066 RVA: 0x0007E065 File Offset: 0x0007C265
		// (set) Token: 0x0600236B RID: 9067 RVA: 0x0007E06D File Offset: 0x0007C26D
		public int PlayerChosenIndex { get; protected set; }

		// Token: 0x0600236C RID: 9068 RVA: 0x0007E076 File Offset: 0x0007C276
		public AssignPlayerRoleInTeamMissionController(bool isPlayerGeneral, bool isPlayerSergeant, bool isPlayerInArmy, List<string> charactersInPlayerSideByPriority = null)
		{
			this.IsPlayerGeneral = isPlayerGeneral;
			this.IsPlayerSergeant = isPlayerSergeant;
			this.IsPlayerInArmy = isPlayerInArmy;
			this.PlayerChosenIndex = -1;
			this.CharactersInPlayerSideByPriority = charactersInPlayerSideByPriority;
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x0007E0A2 File Offset: 0x0007C2A2
		public override void AfterStart()
		{
			Mission.Current.PlayerTeam.SetPlayerRole(this.IsPlayerGeneral, this.IsPlayerSergeant);
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x0007E0C0 File Offset: 0x0007C2C0
		public override void OnBattleSideSpawned(BattleSideEnum side)
		{
			foreach (Team team in Mission.GetTeamsOfSide(side))
			{
				if (team == base.Mission.PlayerTeam)
				{
					team.PlayerOrderController.Owner = base.Mission.InitialPlayerAgent;
					if (team.IsPlayerGeneral)
					{
						foreach (Formation formation in team.FormationsIncludingEmpty)
						{
							formation.PlayerOwner = base.Mission.InitialPlayerAgent;
						}
					}
					team.PlayerOrderController.SelectAllFormations(false);
				}
			}
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x0007E18C File Offset: 0x0007C38C
		public virtual void OnPlayerTeamDeployed()
		{
			if (MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle())
			{
				Team playerTeam = Mission.Current.PlayerTeam;
				this.FormationsLockedWithSergeants = new Dictionary<int, Agent>();
				this.FormationsWithLooselyChosenSergeants = new Dictionary<int, Agent>();
				if (playerTeam.IsPlayerGeneral)
				{
					this.CharacterNamesInPlayerSideByPriorityQueue = new Queue<string>();
					this.RemainingFormationsToAssignSergeantsTo = new List<Formation>();
				}
				else
				{
					this.CharacterNamesInPlayerSideByPriorityQueue = ((this.CharactersInPlayerSideByPriority != null) ? new Queue<string>(this.CharactersInPlayerSideByPriority) : new Queue<string>());
					this.RemainingFormationsToAssignSergeantsTo = playerTeam.FormationsIncludingSpecialAndEmpty.WhereQ((Formation f) => f.CountOfUnits > 0).ToList<Formation>();
					while (this.RemainingFormationsToAssignSergeantsTo.Count > 0 && this.CharacterNamesInPlayerSideByPriorityQueue.Count > 0)
					{
						string nextAgentNameToProcess = this.CharacterNamesInPlayerSideByPriorityQueue.Dequeue();
						Agent agent = playerTeam.ActiveAgents.FirstOrDefault((Agent aa) => aa.Character.StringId.Equals(nextAgentNameToProcess));
						if (agent != null)
						{
							if (agent == base.Mission.InitialPlayerAgent)
							{
								break;
							}
							Formation formation = this.ChooseFormationToLead(this.RemainingFormationsToAssignSergeantsTo, agent);
							if (formation != null)
							{
								this.FormationsLockedWithSergeants.Add(formation.Index, agent);
								this.RemainingFormationsToAssignSergeantsTo.Remove(formation);
							}
						}
					}
				}
				PlayerTurnToChooseFormationToLeadEvent onPlayerTurnToChooseFormationToLead = this.OnPlayerTurnToChooseFormationToLead;
				if (onPlayerTurnToChooseFormationToLead == null)
				{
					return;
				}
				onPlayerTurnToChooseFormationToLead(this.FormationsLockedWithSergeants, (from ftcsf in this.RemainingFormationsToAssignSergeantsTo
				select ftcsf.Index).ToList<int>());
			}
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x0007E324 File Offset: 0x0007C524
		public virtual void OnPlayerChoiceMade(int chosenIndex)
		{
			if (this.PlayerChosenIndex != chosenIndex)
			{
				this.PlayerChosenIndex = chosenIndex;
				this.FormationsWithLooselyChosenSergeants.Clear();
				List<Formation> list = base.Mission.PlayerTeam.FormationsIncludingEmpty.WhereQ((Formation f) => f.CountOfUnits > 0 && !this.FormationsLockedWithSergeants.ContainsKey(f.Index)).ToList<Formation>();
				if (chosenIndex != -1)
				{
					Formation item = list.FirstOrDefault((Formation fr) => fr.Index == chosenIndex);
					this.FormationsWithLooselyChosenSergeants.Add(chosenIndex, base.Mission.PlayerTeam.PlayerOrderController.Owner);
					list.Remove(item);
				}
				Queue<string> queue = new Queue<string>(this.CharacterNamesInPlayerSideByPriorityQueue);
				while (list.Count > 0 && queue.Count > 0)
				{
					string nextAgentNameToProcess = queue.Dequeue();
					Agent agent = base.Mission.PlayerTeam.ActiveAgents.FirstOrDefault((Agent aa) => aa.Character.StringId.Equals(nextAgentNameToProcess));
					if (agent != null)
					{
						Formation formation = this.ChooseFormationToLead(list, agent);
						if (formation != null)
						{
							this.FormationsWithLooselyChosenSergeants.Add(formation.Index, agent);
							list.Remove(formation);
						}
					}
				}
				if (this.OnAllFormationsAssignedSergeants != null)
				{
					this.OnAllFormationsAssignedSergeants(this.FormationsWithLooselyChosenSergeants);
				}
			}
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x0007E480 File Offset: 0x0007C680
		public void OnPlayerChoiceFinalized()
		{
			foreach (KeyValuePair<int, Agent> keyValuePair in this.FormationsLockedWithSergeants)
			{
				this.AssignSergeant(keyValuePair.Value.Team.GetFormation((FormationClass)keyValuePair.Key), keyValuePair.Value);
			}
			foreach (KeyValuePair<int, Agent> keyValuePair2 in this.FormationsWithLooselyChosenSergeants)
			{
				this.AssignSergeant(keyValuePair2.Value.Team.GetFormation((FormationClass)keyValuePair2.Key), keyValuePair2.Value);
			}
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x0007E554 File Offset: 0x0007C754
		protected virtual void AssignSergeant(Formation formationToLead, Agent sergeant)
		{
			sergeant.Formation = formationToLead;
			if (!sergeant.IsAIControlled || sergeant == base.Mission.InitialPlayerAgent)
			{
				formationToLead.PlayerOwner = sergeant;
			}
			formationToLead.Captain = sergeant;
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x0007E584 File Offset: 0x0007C784
		private Formation ChooseFormationToLead(IEnumerable<Formation> formationsToChooseFrom, Agent agent)
		{
			bool hasMount = agent.HasMount;
			bool flag = agent.HasRangedWeapon(false);
			List<Formation> list = formationsToChooseFrom.ToList<Formation>();
			while (list.Count > 0)
			{
				Formation formation = list.MaxBy((Formation ftcf) => ftcf.QuerySystem.FormationPower);
				list.Remove(formation);
				if ((flag || (!formation.QuerySystem.IsRangedFormation && !formation.QuerySystem.IsRangedCavalryFormation)) && (hasMount || (!formation.QuerySystem.IsCavalryFormation && !formation.QuerySystem.IsRangedCavalryFormation)))
				{
					return formation;
				}
			}
			return null;
		}

		// Token: 0x04000D98 RID: 3480
		protected readonly List<string> CharactersInPlayerSideByPriority;

		// Token: 0x04000D99 RID: 3481
		protected Queue<string> CharacterNamesInPlayerSideByPriorityQueue;

		// Token: 0x04000D9A RID: 3482
		protected List<Formation> RemainingFormationsToAssignSergeantsTo;

		// Token: 0x04000D9B RID: 3483
		protected Dictionary<int, Agent> FormationsLockedWithSergeants;

		// Token: 0x04000D9C RID: 3484
		protected Dictionary<int, Agent> FormationsWithLooselyChosenSergeants;
	}
}
