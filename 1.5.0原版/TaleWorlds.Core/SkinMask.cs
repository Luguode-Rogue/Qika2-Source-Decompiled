using System;

namespace TaleWorlds.Core
{
	// Token: 0x020000D1 RID: 209
	[Flags]
	public enum SkinMask
	{
		// Token: 0x04000633 RID: 1587
		NoneVisible = 0,
		// Token: 0x04000634 RID: 1588
		HeadVisible = 1,
		// Token: 0x04000635 RID: 1589
		BodyVisible = 32,
		// Token: 0x04000636 RID: 1590
		UnderwearVisible = 64,
		// Token: 0x04000637 RID: 1591
		HandsVisible = 128,
		// Token: 0x04000638 RID: 1592
		LegsVisible = 256,
		// Token: 0x04000639 RID: 1593
		AllVisible = 481
	}
}
