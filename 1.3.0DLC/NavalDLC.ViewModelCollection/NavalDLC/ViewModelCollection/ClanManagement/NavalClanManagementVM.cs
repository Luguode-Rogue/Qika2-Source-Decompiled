using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;

namespace NavalDLC.ViewModelCollection.ClanManagement
{
	// Token: 0x0200003D RID: 61
	public class NavalClanManagementVM : ClanManagementVM
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x00015BFE File Offset: 0x00013DFE
		public NavalClanManagementVM(Action onClose, Action<Hero> showHeroOnMap, Action<Hero> openPartyAsManage, Action openBannerEditor) : base(onClose, showHeroOnMap, openPartyAsManage, openBannerEditor)
		{
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00015C0B File Offset: 0x00013E0B
		protected override ClanFiefsVM CreateFiefsDataSource(Action onRefresh, Action<ClanCardSelectionInfo> openCardSelectionPopup)
		{
			return new NavalClanFiefsVM(onRefresh, openCardSelectionPopup);
		}
	}
}
