using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001D3 RID: 467
	public abstract class SettlementValueModel : MBGameModel<SettlementValueModel>
	{
		// Token: 0x06001EB6 RID: 7862
		public abstract Settlement FindMostSuitableHomeSettlement(Clan clan);

		// Token: 0x06001EB7 RID: 7863
		public abstract float CalculateSettlementValueForFaction(Settlement settlement, IFaction faction);

		// Token: 0x06001EB8 RID: 7864
		public abstract float CalculateSettlementBaseValue(Settlement settlement);

		// Token: 0x06001EB9 RID: 7865
		public abstract float CalculateSettlementValueForEnemyHero(Settlement settlement, Hero hero);
	}
}
