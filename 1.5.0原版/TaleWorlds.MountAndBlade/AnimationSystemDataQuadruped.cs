using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000192 RID: 402
	[EngineStruct("Animation_system_data_quadruped", false, null)]
	[Serializable]
	public struct AnimationSystemDataQuadruped
	{
		// Token: 0x04000606 RID: 1542
		public Vec3 ReinHandleLeftLocalPosition;

		// Token: 0x04000607 RID: 1543
		public Vec3 ReinHandleRightLocalPosition;

		// Token: 0x04000608 RID: 1544
		public string ReinSkeleton;

		// Token: 0x04000609 RID: 1545
		public string ReinCollisionBody;

		// Token: 0x0400060A RID: 1546
		public sbyte IndexOfBoneToDetectGroundSlopeFront;

		// Token: 0x0400060B RID: 1547
		public sbyte IndexOfBoneToDetectGroundSlopeBack;

		// Token: 0x0400060C RID: 1548
		public AnimationSystemBoneDataQuadruped Bones;
	}
}
