using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000011 RID: 17
	public class ShipFigureheadVM : ShipUpgradePieceBaseVM
	{
		// Token: 0x0600012A RID: 298 RVA: 0x00008D42 File Offset: 0x00006F42
		public ShipFigureheadVM(Figurehead figurehead, Action<ShipUpgradePieceBaseVM> onSelected) : base(onSelected)
		{
			this.Figurehead = figurehead;
			base.Price = 0;
			base.UpgradePieceTier = ShipUpgradePieceBaseVM.ShipUpgradePieceTier.Diamond;
			base.Identifier = figurehead.StringId;
			this.RefreshValues();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008D82 File Offset: 0x00006F82
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.Name = this.Figurehead.Name.ToString();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00008DA0 File Offset: 0x00006FA0
		protected override PropertyBasedTooltipVM GetProperties()
		{
			object[] invokedArgs = new object[]
			{
				this.Figurehead
			};
			PropertyBasedTooltipVM propertyBasedTooltipVM = new PropertyBasedTooltipVM(typeof(Figurehead), invokedArgs);
			if (base.IsHiddenFromPlayer)
			{
				propertyBasedTooltipVM.TooltipPropertyList.Clear();
				propertyBasedTooltipVM.AddProperty(new TextObject("{=4RUs8Cfu}Not Unlocked", null).ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.None);
				return propertyBasedTooltipVM;
			}
			if (!base.IsInspectedFromSlot)
			{
				propertyBasedTooltipVM.AddProperty(" ", " ", 0, TooltipProperty.TooltipPropertyFlags.None);
				if (base.IsSelected)
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=OSoAVlqc}Equipped", null).ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				else if (this.EquippedShip != null)
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=bQzObjHj}Attached Ship", null).ToString(), this.EquippedShip.Name.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				else if (base.IsDisabled)
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=4RUs8Cfu}Not Unlocked", null).ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				else
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=Ve1E1wXz}Unlocked", null).ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
			}
			else if (!TextObject.IsNullOrEmpty(this._slotHintText))
			{
				propertyBasedTooltipVM.AddProperty(" ", " ", 0, TooltipProperty.TooltipPropertyFlags.None);
				propertyBasedTooltipVM.AddProperty(this._slotHintText.ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.None);
			}
			return propertyBasedTooltipVM;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00008EF7 File Offset: 0x000070F7
		public override void InspectPiece(bool isInspectedFromSlot = false, TextObject slotHintText = null)
		{
			base.InspectPiece(isInspectedFromSlot, slotHintText);
			if (base.IsUnexamined)
			{
				this._viewDataTracker.OnFigureheadExamined(this.Figurehead);
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00008F1A File Offset: 0x0000711A
		public override void Update()
		{
			base.Update();
			base.IsUnexamined = (!base.IsDisabled && this._viewDataTracker.UnexaminedFigureheads.Contains(this.Figurehead));
		}

		// Token: 0x04000071 RID: 113
		public Ship EquippedShip;

		// Token: 0x04000072 RID: 114
		public readonly Figurehead Figurehead;

		// Token: 0x04000073 RID: 115
		private readonly IViewDataTracker _viewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();
	}
}
