using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x0200006E RID: 110
	internal class Quest5BattleObserverMissionLogic : BattleObserverMissionLogic
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x000285C4 File Offset: 0x000267C4
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent.Character != NavalStorylineData.Gunnar.CharacterObject)
			{
				base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000285E3 File Offset: 0x000267E3
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			if (agent.Character == NavalStorylineData.Gunnar.CharacterObject)
			{
				if (!this._isGunnarAddedBefore)
				{
					this._isGunnarAddedBefore = true;
					base.OnAgentBuild(agent, banner);
					return;
				}
			}
			else
			{
				base.OnAgentBuild(agent, banner);
			}
		}

		// Token: 0x04000360 RID: 864
		private bool _isGunnarAddedBefore;
	}
}
