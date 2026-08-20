using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000101 RID: 257
	[EngineStruct("Agent_movement_locked_state", true, "amls", false)]
	public enum AgentMovementLockedState
	{
		// Token: 0x040002CA RID: 714
		None,
		// Token: 0x040002CB RID: 715
		PositionLocked,
		// Token: 0x040002CC RID: 716
		FrameLocked
	}
}
