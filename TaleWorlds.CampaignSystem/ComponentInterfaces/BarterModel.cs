using System;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001A2 RID: 418
	public abstract class BarterModel : MBGameModel<BarterModel>
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001D10 RID: 7440
		public abstract int BarterCooldownWithHeroInDays { get; }

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001D11 RID: 7441
		public abstract float MaximumPercentageOfNpcGoldToSpendAtBarter { get; }

		// Token: 0x06001D12 RID: 7442
		public abstract int CalculateOverpayRelationIncreaseCosts(Hero hero, float overpayAmount);

		// Token: 0x06001D13 RID: 7443
		public abstract ExplainedNumber GetBarterPenalty(IFaction faction, ItemBarterable itemBarterable, Hero otherHero, PartyBase otherParty);
	}
}
