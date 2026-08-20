using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000121 RID: 289
	[Flags]
	internal enum InventoryItemType
	{
		// Token: 0x040002B9 RID: 697
		None = 0,
		// Token: 0x040002BA RID: 698
		Weapon = 1,
		// Token: 0x040002BB RID: 699
		Shield = 2,
		// Token: 0x040002BC RID: 700
		HeadArmor = 4,
		// Token: 0x040002BD RID: 701
		BodyArmor = 8,
		// Token: 0x040002BE RID: 702
		LegArmor = 16,
		// Token: 0x040002BF RID: 703
		HandArmor = 32,
		// Token: 0x040002C0 RID: 704
		Horse = 64,
		// Token: 0x040002C1 RID: 705
		HorseHarness = 128,
		// Token: 0x040002C2 RID: 706
		Goods = 256,
		// Token: 0x040002C3 RID: 707
		Book = 512,
		// Token: 0x040002C4 RID: 708
		Animal = 1024,
		// Token: 0x040002C5 RID: 709
		Cape = 2048,
		// Token: 0x040002C6 RID: 710
		HorseCategory = 192,
		// Token: 0x040002C7 RID: 711
		Armors = 2108,
		// Token: 0x040002C8 RID: 712
		Equipable = 2303,
		// Token: 0x040002C9 RID: 713
		All = 4095
	}
}
