using System;
using TaleWorlds.MountAndBlade;

namespace SandBox.AI
{
	// Token: 0x02000110 RID: 272
	public class UsablePlaceAI : UsableMachineAIBase
	{
		// Token: 0x06000D8D RID: 3469 RVA: 0x00062138 File Offset: 0x00060338
		public UsablePlaceAI(UsableMachine usableMachine) : base(usableMachine)
		{
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00062144 File Offset: 0x00060344
		protected override Agent.AIScriptedFrameFlags GetScriptedFrameFlags(Agent agent)
		{
			if (!this.UsableMachine.GameEntity.HasTag("quest_wanderer_target"))
			{
				return Agent.AIScriptedFrameFlags.DoNotRun;
			}
			return Agent.AIScriptedFrameFlags.None;
		}
	}
}
