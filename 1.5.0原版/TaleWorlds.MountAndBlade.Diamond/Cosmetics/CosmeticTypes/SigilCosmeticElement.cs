using System;

namespace TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes
{
	// Token: 0x0200017E RID: 382
	public class SigilCosmeticElement : CosmeticElement
	{
		// Token: 0x06000AAA RID: 2730 RVA: 0x00011E41 File Offset: 0x00010041
		public SigilCosmeticElement(string id, CosmeticsManager.CosmeticRarity rarity, int cost, string bannerCode) : base(id, rarity, cost, CosmeticsManager.CosmeticType.Sigil)
		{
			this.BannerCode = bannerCode;
		}

		// Token: 0x04000541 RID: 1345
		public string BannerCode;
	}
}
