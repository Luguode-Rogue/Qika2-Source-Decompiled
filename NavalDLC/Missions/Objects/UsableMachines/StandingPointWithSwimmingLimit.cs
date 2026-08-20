using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000BF RID: 191
	public class StandingPointWithSwimmingLimit : StandingPoint
	{
		// Token: 0x06000E9B RID: 3739 RVA: 0x00071B97 File Offset: 0x0006FD97
		public override bool IsDisabledForAgent(Agent agent)
		{
			return !agent.IsInWater() || base.IsDisabledForAgent(agent);
		}
	}
}
