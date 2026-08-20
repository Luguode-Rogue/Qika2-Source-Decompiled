using System;
using System.Runtime.InteropServices;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000191 RID: 401
	[EngineStruct("Animation_system_bone_data_quadruped", false, null)]
	[Serializable]
	public struct AnimationSystemBoneDataQuadruped
	{
		// Token: 0x040005FA RID: 1530
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		public sbyte[] BoneIndicesToModifyOnSlopingGround;

		// Token: 0x040005FB RID: 1531
		public sbyte BoneIndicesToModifyOnSlopingGroundCount;

		// Token: 0x040005FC RID: 1532
		public sbyte BodyRotationReferenceBoneIndex;

		// Token: 0x040005FD RID: 1533
		public sbyte RiderSitBoneIndex;

		// Token: 0x040005FE RID: 1534
		public sbyte ReinHandleBoneIndex;

		// Token: 0x040005FF RID: 1535
		[CustomEngineStructMemberData("rein_collision_1_bone_index")]
		public sbyte ReinCollision1BoneIndex;

		// Token: 0x04000600 RID: 1536
		[CustomEngineStructMemberData("rein_collision_2_bone_index")]
		public sbyte ReinCollision2BoneIndex;

		// Token: 0x04000601 RID: 1537
		public sbyte ReinHeadBoneIndex;

		// Token: 0x04000602 RID: 1538
		public sbyte ReinHeadRightAttachmentBoneIndex;

		// Token: 0x04000603 RID: 1539
		public sbyte ReinHeadLeftAttachmentBoneIndex;

		// Token: 0x04000604 RID: 1540
		public sbyte ReinRightHandBoneIndex;

		// Token: 0x04000605 RID: 1541
		public sbyte ReinLeftHandBoneIndex;
	}
}
