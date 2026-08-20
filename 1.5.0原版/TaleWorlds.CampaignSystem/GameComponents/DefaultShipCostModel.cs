using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200015B RID: 347
	public class DefaultShipCostModel : ShipCostModel
	{
		// Token: 0x06001AFC RID: 6908 RVA: 0x0008926F File Offset: 0x0008746F
		public override float GetShipTradeValue(Ship ship, PartyBase seller, PartyBase buyer)
		{
			return 0f;
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x00089276 File Offset: 0x00087476
		public override float GetShipRepairCost(Ship ship, PartyBase owner)
		{
			return 0f;
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x0008927D File Offset: 0x0008747D
		public override int GetShipUpgradePieceCost(Ship ship, ShipUpgradePiece piece, PartyBase owner)
		{
			return 0;
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x00089280 File Offset: 0x00087480
		public override float GetShipSellingPenalty()
		{
			return 0f;
		}
	}
}
