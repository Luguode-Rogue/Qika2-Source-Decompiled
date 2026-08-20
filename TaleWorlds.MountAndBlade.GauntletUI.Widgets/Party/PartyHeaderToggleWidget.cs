using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x02000064 RID: 100
	public class PartyHeaderToggleWidget : ToggleButtonWidget
	{
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001033C File Offset: 0x0000E53C
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00010344 File Offset: 0x0000E544
		public bool AutoToggleTransferButtonState { get; set; } = true;

		// Token: 0x0600055E RID: 1374 RVA: 0x0001034D File Offset: 0x0000E54D
		public PartyHeaderToggleWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00010364 File Offset: 0x0000E564
		protected override void OnClick(Widget widget)
		{
			if (!this.BlockInputsWhenDisabled || this._listPanel == null || this._listPanel.ChildCount > 0)
			{
				base.OnClick(widget);
				this.UpdateCollapseIndicator();
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00010391 File Offset: 0x0000E591
		private void OnListSizeChange(Widget widget)
		{
			this.UpdateSize();
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00010399 File Offset: 0x0000E599
		private void OnListSizeChange(Widget parentWidget, Widget addedWidget)
		{
			this.UpdateSize();
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000103A1 File Offset: 0x0000E5A1
		public override void SetState(string stateName)
		{
			if (!this.BlockInputsWhenDisabled || this._listPanel == null || this._listPanel.ChildCount > 0)
			{
				base.SetState(stateName);
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000103C8 File Offset: 0x0000E5C8
		private void UpdateSize()
		{
			if (this.TransferButtonWidget != null && this.AutoToggleTransferButtonState)
			{
				this.TransferButtonWidget.IsEnabled = (this._listPanel.ChildCount > 0);
			}
			if (this.IsRelevant)
			{
				base.IsVisible = true;
				if (this._listPanel.ChildCount > 0)
				{
					this._listPanel.IsVisible = true;
				}
				if (this._listPanel.ChildCount > this._latestChildCount && !base.WidgetToClose.IsVisible)
				{
					this.HandleClick();
				}
			}
			else
			{
				this._listPanel.IsVisible = false;
			}
			this._latestChildCount = this._listPanel.ChildCount;
			this.UpdateCollapseIndicator();
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00010474 File Offset: 0x0000E674
		private void ListPanelUpdated()
		{
			if (this.TransferButtonWidget != null)
			{
				this.TransferButtonWidget.IsEnabled = false;
			}
			this._listPanel.ItemAfterRemoveEventHandlers.Add(new Action<Widget>(this.OnListSizeChange));
			this._listPanel.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.OnListSizeChange));
			this.UpdateSize();
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x000104D3 File Offset: 0x0000E6D3
		private void TransferButtonUpdated()
		{
			this.TransferButtonWidget.IsEnabled = false;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x000104E1 File Offset: 0x0000E6E1
		private void CollapseIndicatorUpdated()
		{
			this.CollapseIndicator.AddState("Collapsed");
			this.CollapseIndicator.AddState("Expanded");
			this.UpdateCollapseIndicator();
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00010509 File Offset: 0x0000E709
		private void UpdateCollapseIndicator()
		{
			if (base.WidgetToClose != null && this.CollapseIndicator != null)
			{
				if (base.WidgetToClose.IsVisible)
				{
					this.CollapseIndicator.SetState("Expanded");
					return;
				}
				this.CollapseIndicator.SetState("Collapsed");
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00010549 File Offset: 0x0000E749
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x00010551 File Offset: 0x0000E751
		[Editor(false)]
		public ListPanel ListPanel
		{
			get
			{
				return this._listPanel;
			}
			set
			{
				if (this._listPanel != value)
				{
					this._listPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "ListPanel");
					this.ListPanelUpdated();
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00010575 File Offset: 0x0000E775
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0001057D File Offset: 0x0000E77D
		[Editor(false)]
		public ButtonWidget TransferButtonWidget
		{
			get
			{
				return this._transferButtonWidget;
			}
			set
			{
				if (this._transferButtonWidget != value)
				{
					this._transferButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "TransferButtonWidget");
					this.TransferButtonUpdated();
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x000105A1 File Offset: 0x0000E7A1
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x000105A9 File Offset: 0x0000E7A9
		[Editor(false)]
		public BrushWidget CollapseIndicator
		{
			get
			{
				return this._collapseIndicator;
			}
			set
			{
				if (this._collapseIndicator != value)
				{
					this._collapseIndicator = value;
					base.OnPropertyChanged<BrushWidget>(value, "CollapseIndicator");
					this.CollapseIndicatorUpdated();
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x000105CD File Offset: 0x0000E7CD
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x000105D5 File Offset: 0x0000E7D5
		[Editor(false)]
		public bool IsRelevant
		{
			get
			{
				return this._isRelevant;
			}
			set
			{
				if (this._isRelevant != value)
				{
					this._isRelevant = value;
					if (!this._isRelevant)
					{
						base.IsVisible = false;
					}
					this.UpdateSize();
					base.OnPropertyChanged(value, "IsRelevant");
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00010608 File Offset: 0x0000E808
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x00010610 File Offset: 0x0000E810
		[Editor(false)]
		public bool BlockInputsWhenDisabled
		{
			get
			{
				return this._blockInputsWhenDisabled;
			}
			set
			{
				if (this._blockInputsWhenDisabled != value)
				{
					this._blockInputsWhenDisabled = value;
					base.OnPropertyChanged(value, "BlockInputsWhenDisabled");
				}
			}
		}

		// Token: 0x0400024A RID: 586
		private int _latestChildCount;

		// Token: 0x0400024C RID: 588
		private ListPanel _listPanel;

		// Token: 0x0400024D RID: 589
		private ButtonWidget _transferButtonWidget;

		// Token: 0x0400024E RID: 590
		private BrushWidget _collapseIndicator;

		// Token: 0x0400024F RID: 591
		private bool _isRelevant = true;

		// Token: 0x04000250 RID: 592
		private bool _blockInputsWhenDisabled;
	}
}
