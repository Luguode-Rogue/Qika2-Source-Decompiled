using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001DB RID: 475
	[EngineStruct("Skeleton_model_bounds_rec_flags", true, "smbrf", false)]
	public enum SkeletonModelBoundsRecFlags : sbyte
	{
		// Token: 0x04000999 RID: 2457
		None,
		// Token: 0x0400099A RID: 2458
		UseSmallerRadiusMultWhileHoldingShield,
		// Token: 0x0400099B RID: 2459
		Sweep,
		// Token: 0x0400099C RID: 2460
		DoNotScaleAccordingToAgentScale = 4
	}
}
