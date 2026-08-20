using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000194 RID: 404
	[EngineStruct("Melee_collision_reaction", true, "mcr", false)]
	public enum MeleeCollisionReaction
	{
		// Token: 0x04000621 RID: 1569
		Invalid = -1,
		// Token: 0x04000622 RID: 1570
		SlicedThrough,
		// Token: 0x04000623 RID: 1571
		ContinueChecking,
		// Token: 0x04000624 RID: 1572
		Stuck,
		// Token: 0x04000625 RID: 1573
		Bounced,
		// Token: 0x04000626 RID: 1574
		Staggered
	}
}
