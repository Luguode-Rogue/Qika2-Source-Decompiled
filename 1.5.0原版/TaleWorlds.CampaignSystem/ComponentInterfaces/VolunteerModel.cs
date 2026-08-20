using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001B9 RID: 441
	public abstract class VolunteerModel : MBGameModel<VolunteerModel>
	{
		// Token: 0x06001DE7 RID: 7655
		public abstract int MaximumIndexHeroCanRecruitFromHero(Hero buyerHero, Hero sellerHero, int useValueAsRelation = -101);

		// Token: 0x06001DE8 RID: 7656
		public abstract int MaximumIndexGarrisonCanRecruitFromHero(Settlement settlement, Hero sellerHero);

		// Token: 0x06001DE9 RID: 7657
		public abstract float GetDailyVolunteerProductionProbability(Hero hero, int index, Settlement settlement);

		// Token: 0x06001DEA RID: 7658
		public abstract CharacterObject GetBasicVolunteer(Hero hero);

		// Token: 0x06001DEB RID: 7659
		public abstract bool CanHaveRecruits(Hero hero);

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001DEC RID: 7660
		public abstract int MaxVolunteerTier { get; }
	}
}
