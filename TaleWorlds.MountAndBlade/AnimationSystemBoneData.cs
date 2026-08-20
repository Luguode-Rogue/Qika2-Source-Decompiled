using System;
using System.Runtime.InteropServices;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200018F RID: 399
	[EngineStruct("Animation_system_bone_data", false, null)]
	[Serializable]
	public struct AnimationSystemBoneData
	{
		// Token: 0x040005D4 RID: 1492
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 11)]
		public sbyte[] IndicesOfRagdollBonesToCheckForCorpses;

		// Token: 0x040005D5 RID: 1493
		public sbyte CountOfRagdollBonesToCheckForCorpses;

		// Token: 0x040005D6 RID: 1494
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public sbyte[] RagdollFallSoundBoneIndices;

		// Token: 0x040005D7 RID: 1495
		public sbyte RagdollFallSoundBoneIndexCount;

		// Token: 0x040005D8 RID: 1496
		public sbyte HeadLookDirectionBoneIndex;

		// Token: 0x040005D9 RID: 1497
		public sbyte SpineLowerBoneIndex;

		// Token: 0x040005DA RID: 1498
		public sbyte SpineUpperBoneIndex;

		// Token: 0x040005DB RID: 1499
		public sbyte ThoraxLookDirectionBoneIndex;

		// Token: 0x040005DC RID: 1500
		public sbyte NeckRootBoneIndex;

		// Token: 0x040005DD RID: 1501
		public sbyte PelvisBoneIndex;

		// Token: 0x040005DE RID: 1502
		public sbyte RightUpperArmBoneIndex;

		// Token: 0x040005DF RID: 1503
		public sbyte LeftUpperArmBoneIndex;

		// Token: 0x040005E0 RID: 1504
		public sbyte FallBlowDamageBoneIndex;

		// Token: 0x040005E1 RID: 1505
		[CustomEngineStructMemberData("terrain_decal_bone_0_index")]
		public sbyte TerrainDecalBone0Index;

		// Token: 0x040005E2 RID: 1506
		[CustomEngineStructMemberData("terrain_decal_bone_1_index")]
		public sbyte TerrainDecalBone1Index;
	}
}
