using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000148 RID: 328
	public class DefaultPregnancyModel : PregnancyModel
	{
		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x00083EE4 File Offset: 0x000820E4
		public override float PregnancyDurationInDays
		{
			get
			{
				return (float)((Campaign.Current.Options.AccelerationMode == GameAccelerationMode.Fast) ? 18 : 36);
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x00083EFF File Offset: 0x000820FF
		public override float MaternalMortalityProbabilityInLabor
		{
			get
			{
				return 0.015f;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001A2E RID: 6702 RVA: 0x00083F06 File Offset: 0x00082106
		public override float StillbirthProbability
		{
			get
			{
				return 0.01f;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001A2F RID: 6703 RVA: 0x00083F0D File Offset: 0x0008210D
		public override float DeliveringFemaleOffspringProbability
		{
			get
			{
				return 0.51f;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001A30 RID: 6704 RVA: 0x00083F14 File Offset: 0x00082114
		public override float DeliveringTwinsProbability
		{
			get
			{
				return 0.03f;
			}
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x00083F1B File Offset: 0x0008211B
		private bool IsHeroAgeSuitableForPregnancy(Hero hero)
		{
			return hero.Age >= 18f && hero.Age <= 45f;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x00083F3C File Offset: 0x0008213C
		public override float GetDailyChanceOfPregnancyForHero(Hero hero)
		{
			int num = hero.Children.Count + 1;
			float num2 = (float)(4 + 4 * hero.Clan.Tier);
			int count = hero.Clan.AliveLords.Count;
			float num3 = (hero != Hero.MainHero && hero.Spouse != Hero.MainHero) ? Math.Min(1f, (2f * num2 - (float)count) / num2) : 1f;
			float num4 = (1.2f - (hero.Age - 18f) * 0.04f) / (float)(num * num) * 0.12f * num3;
			float baseNumber = (hero.Spouse != null && this.IsHeroAgeSuitableForPregnancy(hero)) ? num4 : 0f;
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			bool perkValue = hero.GetPerkValue(DefaultPerks.Charm.Virile);
			bool perkValue2 = hero.Spouse.GetPerkValue(DefaultPerks.Charm.Virile);
			if (perkValue || perkValue2)
			{
				explainedNumber.AddFactor(DefaultPerks.Charm.Virile.PrimaryBonus, DefaultPerks.Charm.Virile.Name);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x040008AC RID: 2220
		private const int MinPregnancyAge = 18;

		// Token: 0x040008AD RID: 2221
		private const int MaxPregnancyAge = 45;
	}
}
