using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000199 RID: 409
	public abstract class ShipCostModel : MBGameModel<ShipCostModel>
	{
		// Token: 0x06001CD4 RID: 7380
		public abstract float GetShipTradeValue(Ship ship, PartyBase seller, PartyBase buyer);

		// Token: 0x06001CD5 RID: 7381
		public abstract float GetShipRepairCost(Ship ship, PartyBase owner);

		// Token: 0x06001CD6 RID: 7382
		public abstract int GetShipUpgradePieceCost(Ship ship, ShipUpgradePiece piece, PartyBase owner);

		// Token: 0x06001CD7 RID: 7383
		public abstract float GetShipSellingPenalty();
	}
}
