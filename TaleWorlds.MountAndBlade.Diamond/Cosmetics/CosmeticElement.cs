using System;

namespace TaleWorlds.MountAndBlade.Diamond.Cosmetics
{
	// Token: 0x0200017B RID: 379
	public class CosmeticElement
	{
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x0001184F File Offset: 0x0000FA4F
		public bool IsFree
		{
			get
			{
				return this.Cost <= 0;
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0001185D File Offset: 0x0000FA5D
		public CosmeticElement(string id, CosmeticsManager.CosmeticRarity rarity, int cost, CosmeticsManager.CosmeticType type)
		{
			this.UsageIndex = -1;
			this.Id = id;
			this.Rarity = rarity;
			this.Cost = cost;
			this.Type = type;
		}

		// Token: 0x04000538 RID: 1336
		public int UsageIndex;

		// Token: 0x04000539 RID: 1337
		public string Id;

		// Token: 0x0400053A RID: 1338
		public CosmeticsManager.CosmeticRarity Rarity;

		// Token: 0x0400053B RID: 1339
		public int Cost;

		// Token: 0x0400053C RID: 1340
		public CosmeticsManager.CosmeticType Type;
	}
}
