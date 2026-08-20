using System;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200042E RID: 1070
	public interface ITradeAgreementsCampaignBehavior
	{
		// Token: 0x060043F7 RID: 17399
		void MakeTradeAgreement(Kingdom kingdom1, Kingdom kingdom2, CampaignTime duration);

		// Token: 0x060043F8 RID: 17400
		bool HasTradeAgreement(Kingdom kingdom, Kingdom other, out TradeAgreementsCampaignBehavior.TradeAgreement tradeAgreement);

		// Token: 0x060043F9 RID: 17401
		void EndTradeAgreement(Kingdom kingdom, Kingdom other);

		// Token: 0x060043FA RID: 17402
		void OnTradeAgreementOfferedToPlayer(Kingdom fromKingdom);

		// Token: 0x060043FB RID: 17403
		CampaignTime GetTradeAgreementEndDate(Kingdom kingdom, Kingdom other);

		// Token: 0x060043FC RID: 17404
		void OnTradeGoldDistributedInKingdom(Kingdom kingdom1, Kingdom kingdom2, Clan clan, int share);
	}
}
