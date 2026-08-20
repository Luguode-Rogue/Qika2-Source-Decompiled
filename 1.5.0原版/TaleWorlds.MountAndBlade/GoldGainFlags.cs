using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200024A RID: 586
	[Flags]
	public enum GoldGainFlags : ushort
	{
		// Token: 0x04000D01 RID: 3329
		FirstRangedKill = 1,
		// Token: 0x04000D02 RID: 3330
		FirstMeleeKill = 2,
		// Token: 0x04000D03 RID: 3331
		FirstAssist = 4,
		// Token: 0x04000D04 RID: 3332
		SecondAssist = 8,
		// Token: 0x04000D05 RID: 3333
		ThirdAssist = 16,
		// Token: 0x04000D06 RID: 3334
		FifthKill = 32,
		// Token: 0x04000D07 RID: 3335
		TenthKill = 64,
		// Token: 0x04000D08 RID: 3336
		DefaultKill = 128,
		// Token: 0x04000D09 RID: 3337
		DefaultAssist = 256,
		// Token: 0x04000D0A RID: 3338
		ObjectiveCompleted = 512,
		// Token: 0x04000D0B RID: 3339
		ObjectiveDestroyed = 1024,
		// Token: 0x04000D0C RID: 3340
		PerkBonus = 2048
	}
}
