using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000018 RID: 24
	public class ShipUpgradePieceVM : ShipUpgradePieceBaseVM
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060001F1 RID: 497 RVA: 0x0000B270 File Offset: 0x00009470
		// (remove) Token: 0x060001F2 RID: 498 RVA: 0x0000B2A4 File Offset: 0x000094A4
		public static event Func<Ship, ShipUpgradePiece, int> GetUpgradePrice;

		// Token: 0x060001F3 RID: 499 RVA: 0x0000B2D8 File Offset: 0x000094D8
		public ShipUpgradePieceVM(ShipUpgradePiece piece, Ship ship, Action<ShipUpgradePieceBaseVM> onSelected) : base(onSelected)
		{
			this.Piece = piece;
			this.Ship = ship;
			base.UpgradePieceTier = (ShipUpgradePieceBaseVM.ShipUpgradePieceTier)MathF.Clamp((float)this.Piece.RequiredPortLevel, 1f, 4f);
			base.Identifier = piece.StringId;
			this.RefreshValues();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000B330 File Offset: 0x00009530
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.Name = this.Piece.GetName().ToString();
			Func<Ship, ShipUpgradePiece, int> getUpgradePrice = ShipUpgradePieceVM.GetUpgradePrice;
			base.Price = ((getUpgradePrice != null) ? getUpgradePrice(this.Ship, this.Piece) : 0);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000B37C File Offset: 0x0000957C
		protected override PropertyBasedTooltipVM GetProperties()
		{
			object[] invokedArgs = new object[]
			{
				this.Piece
			};
			PropertyBasedTooltipVM propertyBasedTooltipVM = new PropertyBasedTooltipVM(typeof(ShipUpgradePiece), invokedArgs);
			if (!TextObject.IsNullOrEmpty(this.Piece.Description))
			{
				TooltipProperty item = new TooltipProperty(this.Piece.Description.ToString(), string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None);
				propertyBasedTooltipVM.TooltipPropertyList.Insert(0, item);
				item = new TooltipProperty(" ", " ", 0, false, TooltipProperty.TooltipPropertyFlags.None);
				propertyBasedTooltipVM.TooltipPropertyList.Insert(1, item);
			}
			if (!base.IsInspectedFromSlot)
			{
				propertyBasedTooltipVM.AddProperty(" ", " ", 0, TooltipProperty.TooltipPropertyFlags.None);
				if (base.IsSelected)
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=OSoAVlqc}Equipped", null).ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				else if (base.IsDisabled)
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=DovqkMg1}Not Available In Settlement", null).ToString(), string.Empty, 0, TooltipProperty.TooltipPropertyFlags.None);
				}
				else if (base.Price > 0)
				{
					propertyBasedTooltipVM.AddProperty(new TextObject("{=ebUrBmHK}Price", null).ToString(), base.Price.ToString(), 0, TooltipProperty.TooltipPropertyFlags.None);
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

		// Token: 0x040000C4 RID: 196
		public readonly ShipUpgradePiece Piece;

		// Token: 0x040000C5 RID: 197
		public readonly Ship Ship;
	}
}
