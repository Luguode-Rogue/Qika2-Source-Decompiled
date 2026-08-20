using System;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Overlay;
using TaleWorlds.Core.ViewModelCollection.Information;

namespace NavalDLC.ViewModelCollection.Map
{
	// Token: 0x02000031 RID: 49
	[MenuOverlay("SettlementMenuOverlay")]
	public class NavalSettlementMenuOverlayVM : SettlementMenuOverlayVM
	{
		// Token: 0x06000460 RID: 1120 RVA: 0x000145DA File Offset: 0x000127DA
		public NavalSettlementMenuOverlayVM(GameMenu.MenuOverlayType type) : base(type)
		{
			base.ShipyardHint = new BasicTooltipViewModel(() => NavalUIHelper.GetShipyardTooltip(this._settlement.Town));
			this.RefreshValues();
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00014600 File Offset: 0x00012800
		public override void RefreshValues()
		{
			base.RefreshValues();
			Town town = this._settlement.Town;
			Building building = (town != null) ? town.GetShipyard() : null;
			base.IsShipyardEnabled = (building != null);
			base.ShipyardLbl = (base.IsShipyardEnabled ? building.CurrentLevel.ToString() : string.Empty);
		}
	}
}
