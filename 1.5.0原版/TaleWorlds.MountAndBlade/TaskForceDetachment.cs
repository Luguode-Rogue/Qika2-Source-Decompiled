using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000178 RID: 376
	public class TaskForceDetachment : IDetachment
	{
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001394 RID: 5012 RVA: 0x00048CB0 File Offset: 0x00046EB0
		public MBReadOnlyList<Formation> UserFormations
		{
			get
			{
				return this._userFormations;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x00048CB8 File Offset: 0x00046EB8
		public bool IsLoose
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x00048CBB File Offset: 0x00046EBB
		// (set) Token: 0x06001397 RID: 5015 RVA: 0x00048CC3 File Offset: 0x00046EC3
		public int CountOfAgents { get; private set; }

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x00048CCC File Offset: 0x00046ECC
		public Agent TargetAgent { get; }

		// Token: 0x06001399 RID: 5017 RVA: 0x00048CD4 File Offset: 0x00046ED4
		public TaskForceDetachment(Agent attackedAgent, Agent targetAgent)
		{
			this._attackedAgent = attackedAgent;
			this.TargetAgent = targetAgent;
			this._userFormations = new MBList<Formation>();
			this._agents = new MBList<Agent>();
			this._tempAgentList = new MBList<Agent>();
			Mission.Current.GetNearbyAllyAgents(attackedAgent.Position.AsVec2, 5f, attackedAgent.Team, this._tempAgentList);
			int num = 0;
			foreach (Agent agent in this._tempAgentList)
			{
				if (agent.IsDetachableFromFormation && !agent.IsDetachedFromFormation && agent.Formation == attackedAgent.Formation)
				{
					if (num > 4)
					{
						break;
					}
					this.AddAgentAtSlotIndex(agent, num);
					num++;
				}
			}
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x00048DB4 File Offset: 0x00046FB4
		public void AddAgent(Agent agent, int slotIndex, Agent.AIScriptedFrameFlags customFlags = Agent.AIScriptedFrameFlags.None)
		{
			this._agents[slotIndex] = agent;
			int countOfAgents = this.CountOfAgents;
			this.CountOfAgents = countOfAgents + 1;
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x00048DE0 File Offset: 0x00046FE0
		public void AddAgentAtSlotIndex(Agent agent, int slotIndex)
		{
			if (this._agents.Count <= slotIndex)
			{
				this._agents.Add(agent);
			}
			else
			{
				this._agents[slotIndex] = agent;
			}
			int countOfAgents = this.CountOfAgents;
			this.CountOfAgents = countOfAgents + 1;
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.DetachUnit(agent, true);
			}
			agent.Detachment = this;
			agent.SetDetachmentWeight(1f);
			agent.SetDetachmentIndex(slotIndex);
			agent.SetFormationFrameDisabled();
			agent.SetAutomaticTargetSelection(false);
			agent.SetTargetAgent(this.TargetAgent);
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00048E6C File Offset: 0x0004706C
		public void AddReinforcementAgent(Agent agent)
		{
			bool flag = false;
			int i;
			for (i = 0; i < this._agents.Count; i++)
			{
				if (this._agents[i] == null)
				{
					this.AddAgentAtSlotIndex(agent, i);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.AddAgentAtSlotIndex(agent, i);
			}
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00048EB6 File Offset: 0x000470B6
		void IDetachment.FormationStartUsing(Formation formation)
		{
			this._userFormations.Add(formation);
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x00048EC4 File Offset: 0x000470C4
		void IDetachment.FormationStopUsing(Formation formation)
		{
			this._userFormations.Remove(formation);
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x00048ED3 File Offset: 0x000470D3
		public bool IsUsedByFormation(Formation formation)
		{
			return this._userFormations.Contains(formation);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x00048EE1 File Offset: 0x000470E1
		Agent IDetachment.GetMovingAgentAtSlotIndex(int slotIndex)
		{
			if (slotIndex >= this._agents.Count)
			{
				return null;
			}
			return this._agents[slotIndex];
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x00048EFF File Offset: 0x000470FF
		void IDetachment.GetSlotIndexWeightTuples(List<ValueTuple<int, float>> slotIndexWeightTuples)
		{
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x00048F01 File Offset: 0x00047101
		bool IDetachment.IsSlotAtIndexAvailableForAgent(int slotIndex, Agent agent)
		{
			return false;
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00048F04 File Offset: 0x00047104
		bool IDetachment.IsAgentEligible(Agent agent)
		{
			return agent.Detachment == this;
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x00048F0F File Offset: 0x0004710F
		void IDetachment.UnmarkDetachment()
		{
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x00048F11 File Offset: 0x00047111
		bool IDetachment.IsDetachmentRecentlyEvaluated()
		{
			return true;
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x00048F14 File Offset: 0x00047114
		void IDetachment.MarkSlotAtIndex(int slotIndex)
		{
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x00048F16 File Offset: 0x00047116
		bool IDetachment.IsAgentUsingOrInterested(Agent agent)
		{
			return agent.DetachmentIndex >= 0 && agent.DetachmentIndex < this._agents.Count && this._agents[agent.DetachmentIndex] == agent;
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x00048F4C File Offset: 0x0004714C
		void IDetachment.OnFormationLeave(Formation formation)
		{
			for (int i = this._agents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._agents[i];
				if (agent != null && agent.Formation == formation && !agent.IsPlayerControlled)
				{
					this._agents[i] = null;
					int countOfAgents = this.CountOfAgents;
					this.CountOfAgents = countOfAgents - 1;
					agent.DisableScriptedMovement();
					agent.DisableScriptedCombatMovement();
					formation.AttachUnit(agent);
				}
			}
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x00048FC2 File Offset: 0x000471C2
		public bool IsStandingPointAvailableForAgent(Agent agent)
		{
			return false;
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x00048FC5 File Offset: 0x000471C5
		public List<float> GetTemplateCostsOfAgent(Agent candidate, List<float> oldValue)
		{
			return oldValue;
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x00048FC8 File Offset: 0x000471C8
		float IDetachment.GetExactCostOfAgentAtSlot(Agent candidate, int slotIndex)
		{
			return float.MaxValue;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x00048FCF File Offset: 0x000471CF
		public float GetTemplateWeightOfAgent(Agent candidate)
		{
			return float.MaxValue;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x00048FD8 File Offset: 0x000471D8
		public float? GetWeightOfAgentAtNextSlot(List<Agent> newAgents, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00048FF4 File Offset: 0x000471F4
		public float? GetWeightOfAgentAtNextSlot(List<ValueTuple<Agent, float>> agentTemplateScores, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x0004900D File Offset: 0x0004720D
		public float? GetWeightOfAgentAtOccupiedSlot(Agent detachedAgent, List<Agent> newAgents, out Agent match)
		{
			match = null;
			return new float?(float.MaxValue);
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0004901C File Offset: 0x0004721C
		public void RemoveAgent(Agent agent)
		{
			if (agent == this._attackedAgent)
			{
				foreach (Agent agent2 in this._agents)
				{
					if (agent2 != this._attackedAgent)
					{
						this._attackedAgent = agent2;
						break;
					}
				}
			}
			this._agents[agent.DetachmentIndex] = null;
			int countOfAgents = this.CountOfAgents;
			this.CountOfAgents = countOfAgents - 1;
			agent.DisableScriptedMovement();
			agent.DisableScriptedCombatMovement();
			agent.SetAutomaticTargetSelection(true);
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x000490B8 File Offset: 0x000472B8
		public int GetNumberOfUsableSlots()
		{
			return 0;
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x000490BC File Offset: 0x000472BC
		public bool CalculateShouldBeDisbanded()
		{
			if (!this.TargetAgent.IsActive())
			{
				return true;
			}
			int num = 0;
			foreach (Agent agent in this._agents)
			{
				if (agent != null && agent.IsActive())
				{
					num++;
				}
			}
			if (num <= 0)
			{
				return true;
			}
			float num2 = this.TargetAgent.Position.DistanceSquared(this._attackedAgent.Position);
			if (this.TargetAgent.Formation != null && (this.TargetAgent.Formation.CountOfUnits > this.CountOfAgents || (float)this.TargetAgent.Formation.CountOfUnits > (float)this._userFormations[0].CountOfUnits * 0.5f) && num2 > this.TargetAgent.Position.AsVec2.DistanceSquared(this.TargetAgent.Formation.CachedAveragePosition) * 0.36f)
			{
				return true;
			}
			if (num2 > this.TargetAgent.Position.AsVec2.DistanceSquared(this.TargetAgent.Team.QuerySystem.AveragePosition) * 0.36f)
			{
				return true;
			}
			Mission.Current.GetNearbyEnemyAgents(this.TargetAgent.Position.AsVec2, 20f, this._attackedAgent.Team, this._tempAgentList);
			return this._tempAgentList.Count > num;
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00049258 File Offset: 0x00047458
		public WorldFrame? GetAgentFrame(Agent agent)
		{
			return null;
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00049270 File Offset: 0x00047470
		public float? GetWeightOfNextSlot(BattleSideEnum side)
		{
			return null;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00049286 File Offset: 0x00047486
		public float GetWeightOfOccupiedSlot(Agent agent)
		{
			return float.MinValue;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0004928D File Offset: 0x0004748D
		float IDetachment.GetDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00049294 File Offset: 0x00047494
		void IDetachment.ResetEvaluation()
		{
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00049296 File Offset: 0x00047496
		bool IDetachment.IsEvaluated()
		{
			return true;
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00049299 File Offset: 0x00047499
		void IDetachment.SetAsEvaluated()
		{
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0004929B File Offset: 0x0004749B
		float IDetachment.GetDetachmentWeightFromCache()
		{
			return float.MinValue;
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x000492A2 File Offset: 0x000474A2
		float IDetachment.ComputeAndCacheDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x04000502 RID: 1282
		private readonly MBList<Agent> _agents;

		// Token: 0x04000503 RID: 1283
		private readonly MBList<Agent> _tempAgentList;

		// Token: 0x04000504 RID: 1284
		private readonly MBList<Formation> _userFormations;

		// Token: 0x04000505 RID: 1285
		private Agent _attackedAgent;
	}
}
