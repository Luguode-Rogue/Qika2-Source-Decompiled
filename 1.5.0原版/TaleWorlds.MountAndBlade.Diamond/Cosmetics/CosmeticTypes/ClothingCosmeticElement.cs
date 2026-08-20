using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes
{
	// Token: 0x0200017D RID: 381
	public class ClothingCosmeticElement : CosmeticElement
	{
		// Token: 0x06000AA9 RID: 2729 RVA: 0x00011E25 File Offset: 0x00010025
		public ClothingCosmeticElement(string id, CosmeticsManager.CosmeticRarity rarity, int cost, List<string> replaceItemsId, List<Tuple<string, string>> replaceItemless) : base(id, rarity, cost, CosmeticsManager.CosmeticType.Clothing)
		{
			this.ReplaceItemsId = replaceItemsId;
			this.ReplaceItemless = replaceItemless;
		}

		// Token: 0x0400053F RID: 1343
		public readonly List<string> ReplaceItemsId;

		// Token: 0x04000540 RID: 1344
		public readonly List<Tuple<string, string>> ReplaceItemless;
	}
}
