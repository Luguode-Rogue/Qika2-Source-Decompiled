using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000270 RID: 624
	public class AgentCommonAILogic : MissionLogic
	{
		// Token: 0x06002340 RID: 9024 RVA: 0x0007D308 File Offset: 0x0007B508
		public override void OnAgentCreated(Agent agent)
		{
			base.OnAgentCreated(agent);
			if (agent.IsAIControlled)
			{
				agent.AddComponent(new CommonAIComponent(agent));
			}
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x0007D328 File Offset: 0x0007B528
		protected internal override void OnAgentControllerChanged(Agent agent, AgentControllerType oldController)
		{
			base.OnAgentControllerChanged(agent, oldController);
			if (agent.IsActive())
			{
				if (agent.Controller == AgentControllerType.AI)
				{
					agent.AddComponent(new CommonAIComponent(agent));
					return;
				}
				if (oldController == AgentControllerType.AI && agent.CommonAIComponent != null)
				{
					agent.RemoveComponent(agent.CommonAIComponent);
				}
			}
		}
	}
}
