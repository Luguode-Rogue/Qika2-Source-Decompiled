using System;

namespace TaleWorlds.Core
{
	// Token: 0x0200009E RID: 158
	[Flags]
	public enum EquipmentCategories : uint
	{
		// Token: 0x0400050C RID: 1292
		None = 0U,
		// Token: 0x0400050D RID: 1293
		IsFemaleTemplate = 1U,
		// Token: 0x0400050E RID: 1294
		IsLordTemplate = 2U,
		// Token: 0x0400050F RID: 1295
		IsChildEquipmentTemplate = 4U,
		// Token: 0x04000510 RID: 1296
		IsTeenagerEquipmentTemplate = 8U,
		// Token: 0x04000511 RID: 1297
		IsKingdomRulerTemplate = 16U
	}
}
