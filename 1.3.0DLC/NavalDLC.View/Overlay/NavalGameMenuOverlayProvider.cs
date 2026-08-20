using System;
using NavalDLC.ViewModelCollection.Map;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Overlay;
using TaleWorlds.Library;

namespace NavalDLC.View.Overlay
{
	// Token: 0x02000017 RID: 23
	public class NavalGameMenuOverlayProvider : IGameMenuOverlayProvider
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00005C00 File Offset: 0x00003E00
		public GameMenuOverlay GetOverlay(GameMenu.MenuOverlayType menuOverlayType)
		{
			if (menuOverlayType == GameMenu.MenuOverlayType.Encounter)
			{
				return new EncounterMenuOverlayVM();
			}
			if (menuOverlayType == GameMenu.MenuOverlayType.SettlementWithParties || menuOverlayType == GameMenu.MenuOverlayType.SettlementWithCharacters || menuOverlayType == GameMenu.MenuOverlayType.SettlementWithBoth)
			{
				return new NavalSettlementMenuOverlayVM(menuOverlayType);
			}
			Debug.FailedAssert("Game menu overlay: " + menuOverlayType.ToString() + " could not be found", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.View\\Overlay\\NavalGameMenuOverlayProvider.cs", "GetOverlay", 23);
			return null;
		}
	}
}
