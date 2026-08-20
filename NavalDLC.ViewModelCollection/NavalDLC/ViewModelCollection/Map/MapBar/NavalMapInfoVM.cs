using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Map.MapBar
{
	// Token: 0x02000033 RID: 51
	public class NavalMapInfoVM : MapInfoVM
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x00014679 File Offset: 0x00012879
		public NavalMapInfoVM()
		{
			this.RefreshValues();
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00014692 File Offset: 0x00012892
		public override void RefreshValues()
		{
			base.RefreshValues();
			this._invalidShipHealthText = new TextObject("{=4NaOKslb}-", null).ToString();
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000146B0 File Offset: 0x000128B0
		protected override void CreateItems()
		{
			base.CreateItems();
			this._shipHealthInfo = new MapInfoItemVM("ship_health", new Func<List<TooltipProperty>>(this.GetShipTooltip));
			base.PrimaryInfoItems.Insert(2, this._shipHealthInfo);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000146E8 File Offset: 0x000128E8
		protected override void UpdatePlayerInfo(bool updateForced)
		{
			base.UpdatePlayerInfo(updateForced);
			MobileParty mainParty = MobileParty.MainParty;
			if (((mainParty != null) ? mainParty.Ships : null) == null || MobileParty.MainParty.Ships.Count == 0)
			{
				this._shipHealthInfo.Value = this._invalidShipHealthText;
				return;
			}
			float num = MobileParty.MainParty.Ships.Average((Ship s) => s.GetHealthPercent());
			this._shipHealthInfo.HasWarning = (num < 20f);
			if (this._shipHealthInfo.FloatValue != num)
			{
				this._shipHealthInfo.Value = GameTexts.FindText("str_NUMBER_percent", null).SetTextVariable("NUMBER", MathF.Ceiling(num).ToString()).ToString();
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000147B8 File Offset: 0x000129B8
		private List<TooltipProperty> GetShipTooltip()
		{
			MobileParty mainParty = MobileParty.MainParty;
			if (((mainParty != null) ? mainParty.Ships : null) == null || MobileParty.MainParty.Ships.Count == 0)
			{
				return new List<TooltipProperty>
				{
					new TooltipProperty("", new TextObject("{=lb2hbQyx}You don't have any ships", null).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None)
				};
			}
			List<TooltipProperty> list = new List<TooltipProperty>();
			float f = MobileParty.MainParty.Ships.Average((Ship s) => s.GetHealthPercent());
			list.Add(new TooltipProperty(new TextObject("{=oTM78wf6}Fleet Condition", null).ToString(), GameTexts.FindText("str_NUMBER_percent", null).SetTextVariable("NUMBER", MathF.Ceiling(f).ToString()).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.Title));
			List<Ship> list2 = MobileParty.MainParty.Ships.ToList<Ship>();
			list2.Sort(this._shipHealthPercentageComparer);
			foreach (Ship ship in list2)
			{
				string value = GameTexts.FindText("str_NUMBER_percent", null).SetTextVariable("NUMBER", MathF.Ceiling(ship.GetHealthPercent()).ToString()).ToString();
				list.Add(new TooltipProperty(ship.Name.ToString(), value, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			return list;
		}

		// Token: 0x040001B5 RID: 437
		private MapInfoItemVM _shipHealthInfo;

		// Token: 0x040001B6 RID: 438
		private string _invalidShipHealthText;

		// Token: 0x040001B7 RID: 439
		private readonly ShipHealthPercentageComparer _shipHealthPercentageComparer = new ShipHealthPercentageComparer();
	}
}
