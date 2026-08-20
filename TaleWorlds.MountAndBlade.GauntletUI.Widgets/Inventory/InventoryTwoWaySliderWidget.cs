using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000144 RID: 324
	public class InventoryTwoWaySliderWidget : TwoWaySliderWidget
	{
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x0002F48F File Offset: 0x0002D68F
		// (set) Token: 0x06001120 RID: 4384 RVA: 0x0002F497 File Offset: 0x0002D697
		public bool IsExtended
		{
			get
			{
				return this._isExtended;
			}
			set
			{
				if (this._isExtended != value)
				{
					this.CheckFillerState();
					this._isExtended = value;
				}
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0002F4AF File Offset: 0x0002D6AF
		public InventoryTwoWaySliderWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0002F4B8 File Offset: 0x0002D6B8
		protected override void OnParallelUpdate(float dt)
		{
			if (this._initFiller == null && base.Filler != null)
			{
				this._initFiller = base.Filler;
			}
			if (this.IsExtended)
			{
				base.OnParallelUpdate(dt);
				this.CheckFillerState();
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0002F4EC File Offset: 0x0002D6EC
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._isBeingDragged && !base.IsPressed)
			{
				Widget handle = base.Handle;
				if (handle != null && !handle.IsPressed)
				{
					this._shouldRemoveZeroCounts = true;
				}
			}
			bool isBeingDragged;
			if (!base.IsPressed)
			{
				Widget handle2 = base.Handle;
				isBeingDragged = (handle2 != null && handle2.IsPressed);
			}
			else
			{
				isBeingDragged = true;
			}
			this._isBeingDragged = isBeingDragged;
			if (this._shouldRemoveZeroCounts)
			{
				base.EventFired("RemoveZeroCounts", Array.Empty<object>());
				this._shouldRemoveZeroCounts = false;
			}
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0002F570 File Offset: 0x0002D770
		private void CheckFillerState()
		{
			if (this._initFiller != null)
			{
				if (this.IsExtended && base.Filler == null)
				{
					base.Filler = this._initFiller;
					return;
				}
				if (!this.IsExtended && base.Filler != null)
				{
					base.Filler = null;
				}
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0002F5AE File Offset: 0x0002D7AE
		private void OnStockChangeClick(Widget obj)
		{
			this._manuallyIncreased = true;
			this._shouldRemoveZeroCounts = true;
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0002F5BE File Offset: 0x0002D7BE
		// (set) Token: 0x06001127 RID: 4391 RVA: 0x0002F5C6 File Offset: 0x0002D7C6
		[Editor(false)]
		public ButtonWidget IncreaseStockButtonWidget
		{
			get
			{
				return this._increaseStockButtonWidget;
			}
			set
			{
				if (this._increaseStockButtonWidget != value)
				{
					this._increaseStockButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "IncreaseStockButtonWidget");
					value.ClickEventHandlers.Add(new Action<Widget>(this.OnStockChangeClick));
				}
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x0002F5FB File Offset: 0x0002D7FB
		// (set) Token: 0x06001129 RID: 4393 RVA: 0x0002F603 File Offset: 0x0002D803
		[Editor(false)]
		public ButtonWidget DecreaseStockButtonWidget
		{
			get
			{
				return this._decreaseStockButtonWidget;
			}
			set
			{
				if (this._decreaseStockButtonWidget != value)
				{
					this._decreaseStockButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "DecreaseStockButtonWidget");
					value.ClickEventHandlers.Add(new Action<Widget>(this.OnStockChangeClick));
				}
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x0002F638 File Offset: 0x0002D838
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x0002F640 File Offset: 0x0002D840
		[Editor(false)]
		public bool IsRightSide
		{
			get
			{
				return this._isRightSide;
			}
			set
			{
				if (this._isRightSide != value)
				{
					this._isRightSide = value;
					base.OnPropertyChanged(value, "IsRightSide");
				}
			}
		}

		// Token: 0x040007BE RID: 1982
		private bool _isExtended;

		// Token: 0x040007BF RID: 1983
		private Widget _initFiller;

		// Token: 0x040007C0 RID: 1984
		private bool _isBeingDragged;

		// Token: 0x040007C1 RID: 1985
		private bool _shouldRemoveZeroCounts;

		// Token: 0x040007C2 RID: 1986
		private ButtonWidget _increaseStockButtonWidget;

		// Token: 0x040007C3 RID: 1987
		private ButtonWidget _decreaseStockButtonWidget;

		// Token: 0x040007C4 RID: 1988
		private bool _isRightSide;
	}
}
