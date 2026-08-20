using System;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;

namespace NavalDLC.ViewModelCollection.ClanManagement
{
	// Token: 0x0200003E RID: 62
	public class NavalClanFiefsVM : ClanFiefsVM
	{
		// Token: 0x060004D4 RID: 1236 RVA: 0x00015C14 File Offset: 0x00013E14
		public NavalClanFiefsVM(Action onRefresh, Action<ClanCardSelectionInfo> openCardSelectionPopup) : base(onRefresh, openCardSelectionPopup)
		{
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00015C1E File Offset: 0x00013E1E
		protected override ClanSettlementItemVM CreateSettlementItem(Settlement settlement, Action<ClanSettlementItemVM> onSelection, Action onShowSendMembers, ITeleportationCampaignBehavior teleportationBehavior)
		{
			return new NavalClanSettlementItemVM(settlement, onSelection, onShowSendMembers, teleportationBehavior);
		}
	}
}
