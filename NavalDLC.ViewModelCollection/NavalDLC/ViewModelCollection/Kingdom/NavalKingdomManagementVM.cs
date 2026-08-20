using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;

namespace NavalDLC.ViewModelCollection.Kingdom
{
	// Token: 0x02000035 RID: 53
	public class NavalKingdomManagementVM : KingdomManagementVM
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x00014992 File Offset: 0x00012B92
		public NavalKingdomManagementVM(Action onClose, Action onManageArmy, Action<Army> onShowArmyOnMap) : base(onClose, onManageArmy, onShowArmyOnMap)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001499D File Offset: 0x00012B9D
		protected override KingdomSettlementVM CreateSettlementVM(Action<KingdomDecision> forceDecision, Action<Settlement> onGrantFief)
		{
			return new NavalKingdomSettlementVM(forceDecision, onGrantFief);
		}
	}
}
