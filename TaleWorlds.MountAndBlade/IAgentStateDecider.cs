using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000263 RID: 611
	public interface IAgentStateDecider : IMissionBehavior
	{
		// Token: 0x060022BF RID: 8895
		AgentState GetAgentState(Agent affectedAgent, float deathProbability, out bool usedSurgery);
	}
}
