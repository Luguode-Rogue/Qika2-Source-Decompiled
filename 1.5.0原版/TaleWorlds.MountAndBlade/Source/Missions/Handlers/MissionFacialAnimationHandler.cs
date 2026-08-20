using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Source.Missions.Handlers
{
	// Token: 0x020003DF RID: 991
	public class MissionFacialAnimationHandler : MissionLogic
	{
		// Token: 0x06003722 RID: 14114 RVA: 0x000E4CC5 File Offset: 0x000E2EC5
		public override void EarlyStart()
		{
			this._animRefreshTimer = new Timer(base.Mission.CurrentTime, 5f, true);
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x000E4CE3 File Offset: 0x000E2EE3
		public override void AfterStart()
		{
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x000E4CE5 File Offset: 0x000E2EE5
		public override void OnMissionTick(float dt)
		{
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x000E4CE8 File Offset: 0x000E2EE8
		private void SetDefaultFacialAnimationsForAllAgents()
		{
			foreach (Agent agent in base.Mission.Agents)
			{
				if (agent.IsActive() && agent.IsHuman)
				{
					agent.SetAgentFacialAnimation(Agent.FacialAnimChannel.Low, "idle_tired", true);
				}
			}
		}

		// Token: 0x040017B7 RID: 6071
		private Timer _animRefreshTimer;
	}
}
