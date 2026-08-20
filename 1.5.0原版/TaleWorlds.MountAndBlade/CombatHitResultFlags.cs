using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000195 RID: 405
	[Flags]
	[EngineStruct("Combat_hit_result_flags", true, "chrf", false)]
	public enum CombatHitResultFlags : byte
	{
		// Token: 0x04000628 RID: 1576
		NormalHit = 0,
		// Token: 0x04000629 RID: 1577
		HitWithStartOfTheAnimation = 1,
		// Token: 0x0400062A RID: 1578
		HitWithArm = 2,
		// Token: 0x0400062B RID: 1579
		HitWithBackOfTheWeapon = 4
	}
}
