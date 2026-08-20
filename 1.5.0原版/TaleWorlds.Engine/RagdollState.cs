using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x0200008B RID: 139
	[EngineStruct("rglRagdoll::Ragdoll_state", true, "rds", false)]
	public enum RagdollState : ushort
	{
		// Token: 0x040001C0 RID: 448
		Disabled,
		// Token: 0x040001C1 RID: 449
		NeedsActivation,
		// Token: 0x040001C2 RID: 450
		ActiveFirstTick,
		// Token: 0x040001C3 RID: 451
		Active,
		// Token: 0x040001C4 RID: 452
		NeedsDeactivation
	}
}
