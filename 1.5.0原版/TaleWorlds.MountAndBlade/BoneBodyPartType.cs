using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001DA RID: 474
	[EngineStruct("Bone_body_part_type", false, null)]
	public enum BoneBodyPartType : sbyte
	{
		// Token: 0x0400098B RID: 2443
		None = -1,
		// Token: 0x0400098C RID: 2444
		Head,
		// Token: 0x0400098D RID: 2445
		Neck,
		// Token: 0x0400098E RID: 2446
		Chest,
		// Token: 0x0400098F RID: 2447
		Abdomen,
		// Token: 0x04000990 RID: 2448
		ShoulderLeft,
		// Token: 0x04000991 RID: 2449
		ShoulderRight,
		// Token: 0x04000992 RID: 2450
		ArmLeft,
		// Token: 0x04000993 RID: 2451
		ArmRight,
		// Token: 0x04000994 RID: 2452
		Legs,
		// Token: 0x04000995 RID: 2453
		NumOfBodyPartTypes,
		// Token: 0x04000996 RID: 2454
		CriticalBodyPartsBegin = 0,
		// Token: 0x04000997 RID: 2455
		CriticalBodyPartsEnd = 6
	}
}
