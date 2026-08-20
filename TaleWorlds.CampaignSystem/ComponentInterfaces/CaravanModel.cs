using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001A0 RID: 416
	public abstract class CaravanModel : MBGameModel<CaravanModel>
	{
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001D00 RID: 7424
		public abstract int MaxNumberOfItemsToBuyFromSingleCategory { get; }

		// Token: 0x06001D01 RID: 7425
		public abstract int GetMaxGoldToSpendOnOneItemCategory(MobileParty caravan, ItemCategory itemCategory);

		// Token: 0x06001D02 RID: 7426
		public abstract int GetInitialTradeGold(Hero owner, bool isNavalCaravan, bool eliteCaravan);

		// Token: 0x06001D03 RID: 7427
		public abstract int GetCaravanFormingCost(bool eliteCaravan, bool navalCaravan);

		// Token: 0x06001D04 RID: 7428
		public abstract int GetPowerChangeAfterCaravanCreation(Hero hero, MobileParty caravanParty);

		// Token: 0x06001D05 RID: 7429
		public abstract bool CanHeroCreateCaravan(Hero hero);

		// Token: 0x06001D06 RID: 7430
		public abstract float GetEliteCaravanSpawnChance(Hero hero);
	}
}
