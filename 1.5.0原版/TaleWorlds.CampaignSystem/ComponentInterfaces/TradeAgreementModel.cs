using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001CB RID: 459
	public abstract class TradeAgreementModel : MBGameModel<TradeAgreementModel>
	{
		// Token: 0x06001E88 RID: 7816
		public abstract int GetProfitPerCaravanVisit(MobileParty mobileParty);

		// Token: 0x06001E89 RID: 7817
		public abstract CampaignTime GetTradeAgreementDurationInYears(Kingdom iniatatingKingdom, Kingdom otherKingdom);

		// Token: 0x06001E8A RID: 7818
		public abstract int GetMaximumTradeAgreementCount(Kingdom kingdom);

		// Token: 0x06001E8B RID: 7819
		public abstract int GetInfluenceCostOfProposingTradeAgreement(Clan clan);

		// Token: 0x06001E8C RID: 7820
		public abstract float GetScoreOfStartingTradeAgreement(Kingdom kingdom, Kingdom targetKingdom, Clan clan, out TextObject explanation, bool includeExplanation = false);

		// Token: 0x06001E8D RID: 7821
		public abstract bool CanMakeTradeAgreement(Kingdom kingdom, Kingdom other, bool checkOtherSideTradeSupport, out TextObject reason, bool includeReason = false);
	}
}
