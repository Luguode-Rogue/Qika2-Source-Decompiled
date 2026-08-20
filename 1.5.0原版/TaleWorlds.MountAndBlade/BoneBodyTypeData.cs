using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001DC RID: 476
	[EngineStruct("Bone_body_type_data", false, null)]
	public struct BoneBodyTypeData
	{
		// Token: 0x0400099D RID: 2461
		[CustomEngineStructMemberData(true)]
		public readonly BoneBodyPartType BodyPartType;

		// Token: 0x0400099E RID: 2462
		[CustomEngineStructMemberData(true)]
		public readonly sbyte Priority;

		// Token: 0x0400099F RID: 2463
		[CustomEngineStructMemberData(true)]
		public readonly SkeletonModelBoundsRecFlags DataFlags;
	}
}
