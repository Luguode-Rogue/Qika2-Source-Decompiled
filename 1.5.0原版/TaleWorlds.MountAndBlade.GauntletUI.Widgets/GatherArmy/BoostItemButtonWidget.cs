using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GatherArmy
{
	// Token: 0x0200014D RID: 333
	public class BoostItemButtonWidget : ButtonWidget
	{
		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x00031806 File Offset: 0x0002FA06
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x0003180E File Offset: 0x0002FA0E
		public BoostCohesionPopupWidget ParentPopupWidget { get; private set; }

		// Token: 0x060011C0 RID: 4544 RVA: 0x00031817 File Offset: 0x0002FA17
		public BoostItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00031828 File Offset: 0x0002FA28
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.BoostCurrencyIconWidget != null)
			{
				int boostCurrencyType = this.BoostCurrencyType;
				if (boostCurrencyType != 0)
				{
					if (boostCurrencyType == 1)
					{
						this.BoostCurrencyIconWidget.SetState("Influence");
					}
				}
				else
				{
					this.BoostCurrencyIconWidget.SetState("Gold");
				}
			}
			if (this.ParentPopupWidget == null)
			{
				this.ParentPopupWidget = this.FindParentPopupWidget();
				if (this.ParentPopupWidget != null)
				{
					this.ClickEventHandlers.Add(new Action<Widget>(this.ParentPopupWidget.ClosePopup));
				}
			}
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x000318B0 File Offset: 0x0002FAB0
		private BoostCohesionPopupWidget FindParentPopupWidget()
		{
			Widget widget = this;
			while (widget != base.EventManager.Root && this.ParentPopupWidget == null)
			{
				if (widget is BoostCohesionPopupWidget)
				{
					return widget as BoostCohesionPopupWidget;
				}
				widget = widget.ParentWidget;
			}
			return null;
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x000318EE File Offset: 0x0002FAEE
		// (set) Token: 0x060011C4 RID: 4548 RVA: 0x000318F6 File Offset: 0x0002FAF6
		[Editor(false)]
		public int BoostCurrencyType
		{
			get
			{
				return this._boostCurrencyType;
			}
			set
			{
				if (this._boostCurrencyType != value)
				{
					this._boostCurrencyType = value;
					base.OnPropertyChanged(value, "BoostCurrencyType");
				}
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x00031914 File Offset: 0x0002FB14
		// (set) Token: 0x060011C6 RID: 4550 RVA: 0x0003191C File Offset: 0x0002FB1C
		[Editor(false)]
		public Widget BoostCurrencyIconWidget
		{
			get
			{
				return this._boostCurrencyIconWidget;
			}
			set
			{
				if (this._boostCurrencyIconWidget != value)
				{
					this._boostCurrencyIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "BoostCurrencyIconWidget");
				}
			}
		}

		// Token: 0x0400081A RID: 2074
		private int _boostCurrencyType = -1;

		// Token: 0x0400081B RID: 2075
		private Widget _boostCurrencyIconWidget;
	}
}
