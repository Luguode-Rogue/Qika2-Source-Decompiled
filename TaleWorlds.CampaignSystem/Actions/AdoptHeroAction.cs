using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004B8 RID: 1208
	public static class AdoptHeroAction
	{
		// Token: 0x06004CF2 RID: 19698 RVA: 0x00184A1D File Offset: 0x00182C1D
		private static void ApplyInternal(Hero adoptedHero)
		{
			if (Hero.MainHero.IsFemale)
			{
				adoptedHero.Mother = Hero.MainHero;
			}
			else
			{
				adoptedHero.Father = Hero.MainHero;
			}
			adoptedHero.Clan = Clan.PlayerClan;
		}

		// Token: 0x06004CF3 RID: 19699 RVA: 0x00184A4E File Offset: 0x00182C4E
		public static void Apply(Hero adoptedHero)
		{
			AdoptHeroAction.ApplyInternal(adoptedHero);
		}
	}
}
