using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic
{
	// Token: 0x020003E2 RID: 994
	public class BattleMissionAgentInteractionLogic : MissionLogic
	{
		// Token: 0x06003731 RID: 14129 RVA: 0x000E550C File Offset: 0x000E370C
		public override bool IsThereAgentAction(Agent userAgent, Agent otherAgent)
		{
			return otherAgent.IsMount && otherAgent.IsActive() && (otherAgent.RiderAgent == userAgent || (otherAgent.RiderAgent == null && (userAgent.GetAgentFlags() & AgentFlag.CanRide) == AgentFlag.CanRide));
		}
	}
}
