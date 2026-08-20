using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000378 RID: 888
	[Flags]
	public enum TargetFlags
	{
		// Token: 0x0400157F RID: 5503
		None = 0,
		// Token: 0x04001580 RID: 5504
		IsMoving = 1,
		// Token: 0x04001581 RID: 5505
		IsFlammable = 2,
		// Token: 0x04001582 RID: 5506
		IsStructure = 4,
		// Token: 0x04001583 RID: 5507
		IsSiegeEngine = 8,
		// Token: 0x04001584 RID: 5508
		IsAttacker = 16,
		// Token: 0x04001585 RID: 5509
		IsSmall = 32,
		// Token: 0x04001586 RID: 5510
		NotAThreat = 64,
		// Token: 0x04001587 RID: 5511
		DebugThreat = 128,
		// Token: 0x04001588 RID: 5512
		IsSiegeTower = 256,
		// Token: 0x04001589 RID: 5513
		IsShip = 512
	}
}
