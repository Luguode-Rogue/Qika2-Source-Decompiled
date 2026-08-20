using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x0200016A RID: 362
	public class CraftingScreenWidget : Widget
	{
		// Token: 0x0600131B RID: 4891 RVA: 0x00034389 File Offset: 0x00032589
		public CraftingScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00034394 File Offset: 0x00032594
		private void OnMainAction(Widget widget)
		{
			if (this.IsInCraftingMode)
			{
				base.Context.TwoDimensionContext.PlaySound("crafting/craft_success");
				return;
			}
			if (this.IsInRefinementMode)
			{
				base.Context.TwoDimensionContext.PlaySound("crafting/refine_success");
				return;
			}
			if (this.IsInSmeltingMode)
			{
				base.Context.TwoDimensionContext.PlaySound("crafting/smelt_success");
			}
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x000343FA File Offset: 0x000325FA
		private void OnFinalAction(Widget widget)
		{
			if (this.NewCraftedWeaponPopupWidget != null && this.IsInCraftingMode)
			{
				bool isVisible = this.NewCraftedWeaponPopupWidget.IsVisible;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00034418 File Offset: 0x00032618
		// (set) Token: 0x0600131F RID: 4895 RVA: 0x00034420 File Offset: 0x00032620
		[Editor(false)]
		public bool IsInCraftingMode
		{
			get
			{
				return this._isInCraftingMode;
			}
			set
			{
				if (this._isInCraftingMode != value)
				{
					this._isInCraftingMode = value;
					base.OnPropertyChanged(value, "IsInCraftingMode");
				}
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x0003443E File Offset: 0x0003263E
		// (set) Token: 0x06001321 RID: 4897 RVA: 0x00034446 File Offset: 0x00032646
		[Editor(false)]
		public bool IsInRefinementMode
		{
			get
			{
				return this._isInRefinementMode;
			}
			set
			{
				if (this._isInRefinementMode != value)
				{
					this._isInRefinementMode = value;
					base.OnPropertyChanged(value, "IsInRefinementMode");
				}
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x00034464 File Offset: 0x00032664
		// (set) Token: 0x06001323 RID: 4899 RVA: 0x0003446C File Offset: 0x0003266C
		[Editor(false)]
		public bool IsInSmeltingMode
		{
			get
			{
				return this._isInSmeltingMode;
			}
			set
			{
				if (this._isInSmeltingMode != value)
				{
					this._isInSmeltingMode = value;
					base.OnPropertyChanged(value, "IsInSmeltingMode");
				}
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x0003448A File Offset: 0x0003268A
		// (set) Token: 0x06001325 RID: 4901 RVA: 0x00034494 File Offset: 0x00032694
		[Editor(false)]
		public ButtonWidget MainActionButtonWidget
		{
			get
			{
				return this._mainActionButtonWidget;
			}
			set
			{
				if (this._mainActionButtonWidget != value)
				{
					this._mainActionButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "MainActionButtonWidget");
					if (!value.ClickEventHandlers.Contains(new Action<Widget>(this.OnMainAction)))
					{
						value.ClickEventHandlers.Add(new Action<Widget>(this.OnMainAction));
					}
				}
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x000344ED File Offset: 0x000326ED
		// (set) Token: 0x06001327 RID: 4903 RVA: 0x000344F8 File Offset: 0x000326F8
		[Editor(false)]
		public ButtonWidget FinalCraftButtonWidget
		{
			get
			{
				return this._mainActionButtonWidget;
			}
			set
			{
				if (this._finalCraftButtonWidget != value)
				{
					this._finalCraftButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "FinalCraftButtonWidget");
					if (!value.ClickEventHandlers.Contains(new Action<Widget>(this.OnFinalAction)))
					{
						value.ClickEventHandlers.Add(new Action<Widget>(this.OnFinalAction));
					}
				}
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x00034551 File Offset: 0x00032751
		// (set) Token: 0x06001329 RID: 4905 RVA: 0x00034559 File Offset: 0x00032759
		[Editor(false)]
		public Widget NewCraftedWeaponPopupWidget
		{
			get
			{
				return this._newCraftedWeaponPopupWidget;
			}
			set
			{
				if (this._newCraftedWeaponPopupWidget != value)
				{
					this._newCraftedWeaponPopupWidget = value;
					base.OnPropertyChanged<Widget>(value, "NewCraftedWeaponPopupWidget");
				}
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x00034577 File Offset: 0x00032777
		// (set) Token: 0x0600132B RID: 4907 RVA: 0x0003457F File Offset: 0x0003277F
		[Editor(false)]
		public Widget CraftingOrderPopupWidget
		{
			get
			{
				return this._craftingOrdersPopupWidget;
			}
			set
			{
				if (this._craftingOrdersPopupWidget != value)
				{
					this._craftingOrdersPopupWidget = value;
					base.OnPropertyChanged<Widget>(value, "CraftingOrderPopupWidget");
				}
			}
		}

		// Token: 0x040008A9 RID: 2217
		private ButtonWidget _mainActionButtonWidget;

		// Token: 0x040008AA RID: 2218
		private ButtonWidget _finalCraftButtonWidget;

		// Token: 0x040008AB RID: 2219
		private bool _isInCraftingMode;

		// Token: 0x040008AC RID: 2220
		private bool _isInRefinementMode;

		// Token: 0x040008AD RID: 2221
		private bool _isInSmeltingMode;

		// Token: 0x040008AE RID: 2222
		private Widget _newCraftedWeaponPopupWidget;

		// Token: 0x040008AF RID: 2223
		private Widget _craftingOrdersPopupWidget;
	}
}
