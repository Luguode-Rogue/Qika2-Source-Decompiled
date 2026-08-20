using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001EA RID: 490
	[Flags]
	[EngineStruct("Blow_flags", true, "bf", false)]
	public enum BlowFlags
	{
		// Token: 0x040009BD RID: 2493
		None = 0,
		// Token: 0x040009BE RID: 2494
		KnockBack = 16,
		// Token: 0x040009BF RID: 2495
		KnockDown = 32,
		// Token: 0x040009C0 RID: 2496
		NoSound = 64,
		// Token: 0x040009C1 RID: 2497
		CrushThrough = 128,
		// Token: 0x040009C2 RID: 2498
		ShrugOff = 256,
		// Token: 0x040009C3 RID: 2499
		MakesRear = 512,
		// Token: 0x040009C4 RID: 2500
		NonTipThrust = 1024,
		// Token: 0x040009C5 RID: 2501
		CanDismount = 2048
	}
}
