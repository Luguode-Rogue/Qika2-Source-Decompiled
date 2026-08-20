using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000271 RID: 625
	public class AgentHumanAILogic : MissionLogic
	{
		// Token: 0x06002343 RID: 9027 RVA: 0x0007D37C File Offset: 0x0007B57C
		public override void OnAgentCreated(Agent agent)
		{
			base.OnAgentCreated(agent);
			if (agent.IsAIControlled && agent.IsHuman)
			{
				agent.AddComponent(new HumanAIComponent(agent));
			}
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x0007D3A4 File Offset: 0x0007B5A4
		protected internal override void OnAgentControllerChanged(Agent agent, AgentControllerType oldController)
		{
			base.OnAgentControllerChanged(agent, oldController);
			if (agent.IsHuman)
			{
				if (agent.Controller == AgentControllerType.AI)
				{
					agent.AddComponent(new HumanAIComponent(agent));
					return;
				}
				if (oldController == AgentControllerType.AI && agent.HumanAIComponent != null)
				{
					agent.RemoveComponent(agent.HumanAIComponent);
				}
			}
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x0007D3F0 File Offset: 0x0007B5F0
		public override void OnAgentMount(Agent agent)
		{
			base.OnAgentMount(agent);
			Mission.Current.UpdateMountReservationsAfterRiderMounts(agent, agent.MountAgent);
		}
	}
}
