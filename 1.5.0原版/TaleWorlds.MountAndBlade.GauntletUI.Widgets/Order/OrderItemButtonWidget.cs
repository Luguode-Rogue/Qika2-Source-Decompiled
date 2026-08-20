using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Order
{
	// Token: 0x02000071 RID: 113
	public class OrderItemButtonWidget : ButtonWidget
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x00011FAC File Offset: 0x000101AC
		public OrderItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00011FB5 File Offset: 0x000101B5
		private void SelectionStateChanged()
		{
			if (!string.IsNullOrEmpty(this.SelectionState))
			{
				ImageWidget selectionVisualWidget = this.SelectionVisualWidget;
				if (selectionVisualWidget != null && selectionVisualWidget.ContainsState(this.SelectionState))
				{
					this.SelectionVisualWidget.SetState(this.SelectionState);
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00011FEF File Offset: 0x000101EF
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x00011FF7 File Offset: 0x000101F7
		[Editor(false)]
		public string SelectionState
		{
			get
			{
				return this._selectionState;
			}
			set
			{
				if (this._selectionState != value)
				{
					this._selectionState = value;
					base.OnPropertyChanged<string>(value, "SelectionState");
					this.SelectionStateChanged();
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00012020 File Offset: 0x00010220
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00012028 File Offset: 0x00010228
		[Editor(false)]
		public ImageWidget SelectionVisualWidget
		{
			get
			{
				return this._selectionVisualWidget;
			}
			set
			{
				if (this._selectionVisualWidget != value)
				{
					this._selectionVisualWidget = value;
					base.OnPropertyChanged<ImageWidget>(value, "SelectionVisualWidget");
					if (value != null)
					{
						value.AddState("Disabled");
						value.AddState("PartiallyActive");
						value.AddState("Active");
					}
					this.SelectionStateChanged();
				}
			}
		}

		// Token: 0x0400029C RID: 668
		private string _selectionState;

		// Token: 0x0400029D RID: 669
		private ImageWidget _selectionVisualWidget;
	}
}
