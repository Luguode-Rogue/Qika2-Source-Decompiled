using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000EB RID: 235
	[Flags]
	public enum ImplicitUseKindFlags
	{
		// Token: 0x04000227 RID: 551
		Default = 7,
		// Token: 0x04000228 RID: 552
		Access = 1,
		// Token: 0x04000229 RID: 553
		Assign = 2,
		// Token: 0x0400022A RID: 554
		InstantiatedWithFixedConstructorSignature = 4,
		// Token: 0x0400022B RID: 555
		InstantiatedNoFixedConstructorSignature = 8
	}
}
