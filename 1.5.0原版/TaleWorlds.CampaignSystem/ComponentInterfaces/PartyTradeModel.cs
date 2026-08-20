using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200019F RID: 415
	public abstract class PartyTradeModel : MBGameModel<PartyTradeModel>
	{
		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001CFD RID: 7421
		public abstract int CaravanTransactionHighestValueItemCount { get; }

		// Token: 0x06001CFE RID: 7422
		public abstract float GetTradePenaltyFactor(MobileParty party);
	}
}
