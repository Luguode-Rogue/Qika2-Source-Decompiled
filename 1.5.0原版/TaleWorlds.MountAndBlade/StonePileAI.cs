using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200015B RID: 347
	public class StonePileAI : UsableMachineAIBase
	{
		// Token: 0x0600124B RID: 4683 RVA: 0x00039865 File Offset: 0x00037A65
		public StonePileAI(StonePile stonePile) : base(stonePile)
		{
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x00039870 File Offset: 0x00037A70
		public static Agent GetSuitableAgentForStandingPoint(StonePile usableMachine, StandingPoint standingPoint, List<Agent> agents, List<Agent> usedAgents)
		{
			float num = float.MinValue;
			Agent result = null;
			foreach (Agent agent in agents)
			{
				if (StonePileAI.IsAgentAssignable(agent) && !standingPoint.IsDisabledForAgent(agent) && standingPoint.GetUsageScoreForAgent(agent) > num)
				{
					num = standingPoint.GetUsageScoreForAgent(agent);
					result = agent;
				}
			}
			return result;
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x000398E8 File Offset: 0x00037AE8
		public static Agent GetSuitableAgentForStandingPoint(StonePile stonePile, StandingPoint standingPoint, List<ValueTuple<Agent, float>> agents, List<Agent> usedAgents, float weight)
		{
			float num = float.MinValue;
			Agent result = null;
			foreach (ValueTuple<Agent, float> valueTuple in agents)
			{
				Agent item = valueTuple.Item1;
				if (StonePileAI.IsAgentAssignable(item) && !standingPoint.IsDisabledForAgent(item) && standingPoint.GetUsageScoreForAgent(item) > num)
				{
					num = standingPoint.GetUsageScoreForAgent(item);
					result = item;
				}
			}
			return result;
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00039964 File Offset: 0x00037B64
		public static bool IsAgentAssignable(Agent agent)
		{
			return agent != null && agent.IsAIControlled && agent.IsActive() && !agent.IsRunningAway && !agent.InteractingWithAnyGameObject() && (agent.Formation == null || !agent.IsDetachedFromFormation);
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x0003999E File Offset: 0x00037B9E
		protected override void HandleAgentStopUsingStandingPoint(Agent agent, StandingPoint standingPoint)
		{
			agent.DisableScriptedCombatMovement();
			base.HandleAgentStopUsingStandingPoint(agent, standingPoint);
		}
	}
}
