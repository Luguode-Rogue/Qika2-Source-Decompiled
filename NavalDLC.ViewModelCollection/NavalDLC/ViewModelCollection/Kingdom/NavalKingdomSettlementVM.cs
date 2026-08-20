using System;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;

namespace NavalDLC.ViewModelCollection.Kingdom
{
	// Token: 0x02000036 RID: 54
	public class NavalKingdomSettlementVM : KingdomSettlementVM
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x000149A6 File Offset: 0x00012BA6
		public NavalKingdomSettlementVM(Action<KingdomDecision> forceDecision, Action<Settlement> onGrantFief) : base(forceDecision, onGrantFief)
		{
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000149B0 File Offset: 0x00012BB0
		protected override KingdomSettlementItemVM CreateSettlementItemVM(Settlement settlement, Action<KingdomSettlementItemVM> onSelect)
		{
			return new NavalKingdomSettlementItemVM(settlement, onSelect);
		}
	}
}
