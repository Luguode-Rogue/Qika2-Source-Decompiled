using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace MBHelpers
{
	// Token: 0x020000DD RID: 221
	public static class BannerHelper
	{
		// Token: 0x06000906 RID: 2310 RVA: 0x0000F68A File Offset: 0x0000D88A
		public static void AddBannerBonusForBanner(BannerEffect bannerEffect, BannerComponent bannerComponent, ref FactoredNumber bonuses)
		{
			if (bannerComponent != null && bannerComponent.BannerEffect == bannerEffect)
			{
				BannerHelper.AddBannerEffectToStat(ref bonuses, bannerEffect.IncrementType, bannerComponent.GetBannerEffectBonus());
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0000F6AA File Offset: 0x0000D8AA
		private static void AddBannerEffectToStat(ref FactoredNumber stat, EffectIncrementType effectIncrementType, float number)
		{
			if (effectIncrementType == EffectIncrementType.Add)
			{
				stat.Add(number);
				return;
			}
			if (effectIncrementType == EffectIncrementType.AddFactor)
			{
				stat.AddFactor(number);
			}
		}
	}
}
