using System;
using NavalDLC.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;

namespace NavalDLC.ViewModelCollection.Kingdom
{
	// Token: 0x02000037 RID: 55
	public class NavalKingdomSettlementItemVM : KingdomSettlementItemVM
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x000149B9 File Offset: 0x00012BB9
		public NavalKingdomSettlementItemVM(Settlement settlement, Action<KingdomSettlementItemVM> onSelect) : base(settlement, onSelect)
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000149C4 File Offset: 0x00012BC4
		protected override void UpdateProperties()
		{
			base.UpdateProperties();
			Town town = this.Settlement.Town;
			Building building = (town != null) ? town.GetShipyard() : null;
			if (building != null)
			{
				BasicTooltipViewModel hint = new BasicTooltipViewModel(() => NavalUIHelper.GetShipyardTooltip(this.Settlement.Town));
				int currentLevel = building.CurrentLevel;
				base.ItemProperties.Insert(1, new SelectableFiefItemPropertyVM(GameTexts.FindText("str_shipyard", null).ToString(), currentLevel.ToString(), 0, SelectableItemPropertyVM.PropertyType.Shipyard, hint, false));
			}
			if (this.Settlement.IsTown && this.Settlement.HasPort)
			{
				BasicTooltipViewModel hint2 = new BasicTooltipViewModel(() => NavalUIHelper.GetTownCoastalPatrolTooltip(this.Settlement.Town));
				base.ItemProperties.Add(new SelectableFiefItemPropertyVM(GameTexts.FindText("str_coastal_patrol", null).ToString(), Campaign.Current.GetCampaignBehavior<INavalPatrolPartiesCampaignBehavior>().GetSettlementPatrolStatus(this.Settlement).ToString(), 0, SelectableItemPropertyVM.PropertyType.CoastalPatrol, hint2, false));
			}
		}
	}
}
