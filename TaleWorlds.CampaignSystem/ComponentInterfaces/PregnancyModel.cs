using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001E9 RID: 489
	public abstract class PregnancyModel : MBGameModel<PregnancyModel>
	{
		// Token: 0x06001F5B RID: 8027
		public abstract float GetDailyChanceOfPregnancyForHero(Hero hero);

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001F5C RID: 8028
		public abstract float PregnancyDurationInDays { get; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001F5D RID: 8029
		public abstract float MaternalMortalityProbabilityInLabor { get; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001F5E RID: 8030
		public abstract float StillbirthProbability { get; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001F5F RID: 8031
		public abstract float DeliveringFemaleOffspringProbability { get; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001F60 RID: 8032
		public abstract float DeliveringTwinsProbability { get; }
	}
}
