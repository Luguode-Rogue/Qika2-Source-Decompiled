using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200014A RID: 330
	public class NavalTradeAgreementModel : TradeAgreementModel
	{
		// Token: 0x060015EE RID: 5614 RVA: 0x000997E0 File Offset: 0x000979E0
		public override bool CanMakeTradeAgreement(Kingdom kingdom, Kingdom other, bool checkOtherSideTradeSupport, out TextObject reason, bool includeReason = false)
		{
			return base.BaseModel.CanMakeTradeAgreement(kingdom, other, checkOtherSideTradeSupport, out reason, includeReason);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x000997F4 File Offset: 0x000979F4
		public override int GetInfluenceCostOfProposingTradeAgreement(Clan clan)
		{
			return base.BaseModel.GetInfluenceCostOfProposingTradeAgreement(clan);
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x00099802 File Offset: 0x00097A02
		public override int GetMaximumTradeAgreementCount(Kingdom kingdom)
		{
			return base.BaseModel.GetMaximumTradeAgreementCount(kingdom);
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x00099810 File Offset: 0x00097A10
		public override int GetProfitPerCaravanVisit(MobileParty mobileParty)
		{
			if (mobileParty.HasNavalNavigationCapability)
			{
				return 1000;
			}
			return base.BaseModel.GetProfitPerCaravanVisit(mobileParty);
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0009982C File Offset: 0x00097A2C
		public override float GetScoreOfStartingTradeAgreement(Kingdom kingdom, Kingdom targetKingdom, Clan clan, out TextObject explanation, bool includeExplanation = false)
		{
			return base.BaseModel.GetScoreOfStartingTradeAgreement(kingdom, targetKingdom, clan, out explanation, includeExplanation);
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00099840 File Offset: 0x00097A40
		public override CampaignTime GetTradeAgreementDurationInYears(Kingdom iniatatingKingdom, Kingdom otherKingdom)
		{
			return base.BaseModel.GetTradeAgreementDurationInYears(iniatatingKingdom, otherKingdom);
		}
	}
}
