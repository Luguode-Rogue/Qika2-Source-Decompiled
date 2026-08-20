using System;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace SandBox.AI
{
	// Token: 0x0200010E RID: 270
	public class AgentBehaviorManager : IAgentBehaviorManager
	{
		// Token: 0x06000D7B RID: 3451 RVA: 0x00061E18 File Offset: 0x00060018
		public void AddQuestCharacterBehaviors(IAgent agent)
		{
			BehaviorSets.AddQuestCharacterBehaviors(agent);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00061E20 File Offset: 0x00060020
		void IAgentBehaviorManager.AddWandererBehaviors(IAgent agent)
		{
			BehaviorSets.AddWandererBehaviors(agent);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00061E28 File Offset: 0x00060028
		void IAgentBehaviorManager.AddOutdoorWandererBehaviors(IAgent agent)
		{
			BehaviorSets.AddOutdoorWandererBehaviors(agent);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00061E30 File Offset: 0x00060030
		void IAgentBehaviorManager.AddIndoorWandererBehaviors(IAgent agent)
		{
			BehaviorSets.AddIndoorWandererBehaviors(agent);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x00061E38 File Offset: 0x00060038
		void IAgentBehaviorManager.AddFixedCharacterBehaviors(IAgent agent)
		{
			BehaviorSets.AddFixedCharacterBehaviors(agent);
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00061E40 File Offset: 0x00060040
		void IAgentBehaviorManager.AddPatrollingThugBehaviors(IAgent agent)
		{
			BehaviorSets.AddPatrollingThugBehaviors(agent);
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00061E48 File Offset: 0x00060048
		void IAgentBehaviorManager.AddStandGuardBehaviors(IAgent agent)
		{
			BehaviorSets.AddStandGuardBehaviors(agent);
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00061E50 File Offset: 0x00060050
		void IAgentBehaviorManager.AddFixedGuardBehaviors(IAgent agent)
		{
			BehaviorSets.AddFixedGuardBehaviors(agent);
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00061E58 File Offset: 0x00060058
		void IAgentBehaviorManager.AddStealthAgentBehaviors(IAgent agent)
		{
			BehaviorSets.StealthAgentBehaviors(agent);
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00061E60 File Offset: 0x00060060
		void IAgentBehaviorManager.AddPatrollingGuardBehaviors(IAgent agent)
		{
			BehaviorSets.AddPatrollingGuardBehaviors(agent);
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00061E68 File Offset: 0x00060068
		void IAgentBehaviorManager.AddCompanionBehaviors(IAgent agent)
		{
			BehaviorSets.AddCompanionBehaviors(agent);
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00061E70 File Offset: 0x00060070
		void IAgentBehaviorManager.AddBodyguardBehaviors(IAgent agent)
		{
			BehaviorSets.AddBodyguardBehaviors(agent);
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00061E78 File Offset: 0x00060078
		public void AddFirstCompanionBehavior(IAgent agent)
		{
			BehaviorSets.AddFirstCompanionBehavior(agent);
		}
	}
}
