using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001AC RID: 428
	public abstract class MobilePartyFoodConsumptionModel : MBGameModel<MobilePartyFoodConsumptionModel>
	{
		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001D56 RID: 7510
		public abstract int NumberOfMenOnMapToEatOneFood { get; }

		// Token: 0x06001D57 RID: 7511
		public abstract ExplainedNumber CalculateDailyBaseFoodConsumptionf(MobileParty party, bool includeDescription = false);

		// Token: 0x06001D58 RID: 7512
		public abstract ExplainedNumber CalculateDailyFoodConsumptionf(MobileParty party, ExplainedNumber baseConsumption);

		// Token: 0x06001D59 RID: 7513
		public abstract bool DoesPartyConsumeFood(MobileParty mobileParty);
	}
}
