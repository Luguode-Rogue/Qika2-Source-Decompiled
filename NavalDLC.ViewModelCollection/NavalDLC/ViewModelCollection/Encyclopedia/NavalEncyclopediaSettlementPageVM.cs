using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Encyclopedia
{
	// Token: 0x0200003C RID: 60
	[EncyclopediaViewModel(typeof(Settlement))]
	public class NavalEncyclopediaSettlementPageVM : EncyclopediaSettlementPageVM
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x00015A63 File Offset: 0x00013C63
		public NavalEncyclopediaSettlementPageVM(EncyclopediaPageArgs args) : base(args)
		{
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00015A6C File Offset: 0x00013C6C
		public override void Refresh()
		{
			base.Refresh();
			Town town = this._settlement.Town;
			if (((town != null) ? town.GetShipyard() : null) != null)
			{
				TextObject textObject;
				bool flag = CampaignUIHelper.IsSettlementInformationHidden(this._settlement, out textObject);
				string text = GameTexts.FindText("str_missing_info_indicator", null).ToString();
				string shipyardText;
				if (!flag)
				{
					Town town2 = this._settlement.Town;
					if (town2 == null)
					{
						shipyardText = null;
					}
					else
					{
						Building shipyard = town2.GetShipyard();
						shipyardText = ((shipyard != null) ? shipyard.CurrentLevel.ToString() : null);
					}
				}
				else
				{
					shipyardText = text;
				}
				this.ShipyardText = shipyardText;
				this.ShipyardHint = new BasicTooltipViewModel(() => NavalUIHelper.GetShipyardTooltip(this._settlement.Town));
				for (int i = 0; i < base.LeftSideProperties.Count; i++)
				{
					if (base.LeftSideProperties[i].TypeString == "Wall")
					{
						EncyclopediaSettlementPageStatItemVM item = base.LeftSideProperties[base.LeftSideProperties.Count - 1];
						base.LeftSideProperties.Remove(item);
						base.RightSideProperties.Insert(0, item);
						base.LeftSideProperties.Insert(i + 1, new EncyclopediaSettlementPageStatItemVM(this.ShipyardHint, EncyclopediaSettlementPageStatItemVM.DescriptionType.Shipyard, this.ShipyardText));
						return;
					}
				}
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00015B9B File Offset: 0x00013D9B
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00015BA3 File Offset: 0x00013DA3
		[DataSourceProperty]
		public string ShipyardText
		{
			get
			{
				return this._shipyardText;
			}
			set
			{
				if (value != this._shipyardText)
				{
					this._shipyardText = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipyardText");
				}
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00015BC6 File Offset: 0x00013DC6
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00015BCE File Offset: 0x00013DCE
		[DataSourceProperty]
		public BasicTooltipViewModel ShipyardHint
		{
			get
			{
				return this._shipyardHint;
			}
			set
			{
				if (value != this._shipyardHint)
				{
					this._shipyardHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "ShipyardHint");
				}
			}
		}

		// Token: 0x040001E5 RID: 485
		private string _shipyardText;

		// Token: 0x040001E6 RID: 486
		private BasicTooltipViewModel _shipyardHint;
	}
}
