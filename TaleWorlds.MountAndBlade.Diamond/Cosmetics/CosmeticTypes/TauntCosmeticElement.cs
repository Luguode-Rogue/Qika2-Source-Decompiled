using System;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Diamond.Cosmetics.CosmeticTypes
{
	// Token: 0x0200017F RID: 383
	public class TauntCosmeticElement : CosmeticElement
	{
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00011E55 File Offset: 0x00010055
		public static int MaxNumberOfTaunts
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00011E58 File Offset: 0x00010058
		public TextObject Name { get; }

		// Token: 0x06000AAD RID: 2733 RVA: 0x00011E60 File Offset: 0x00010060
		public TauntCosmeticElement(int index, string id, CosmeticsManager.CosmeticRarity rarity, int cost, string name) : base(id, rarity, cost, CosmeticsManager.CosmeticType.Taunt)
		{
			this.UsageIndex = index;
			this.Name = new TextObject(name, null);
		}
	}
}
