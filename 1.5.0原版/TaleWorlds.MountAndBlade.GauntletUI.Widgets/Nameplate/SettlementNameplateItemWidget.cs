using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate
{
	// Token: 0x02000081 RID: 129
	public class SettlementNameplateItemWidget : Widget
	{
		// Token: 0x06000731 RID: 1841 RVA: 0x000152AF File Offset: 0x000134AF
		public SettlementNameplateItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000152B8 File Offset: 0x000134B8
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x000152C0 File Offset: 0x000134C0
		public bool IsOverWidget { get; private set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x000152C9 File Offset: 0x000134C9
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x000152D1 File Offset: 0x000134D1
		public int QuestType { get; set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x000152DA File Offset: 0x000134DA
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x000152E2 File Offset: 0x000134E2
		public int IssueType { get; set; }

		// Token: 0x06000738 RID: 1848 RVA: 0x000152EC File Offset: 0x000134EC
		public void ParallelUpdate(float dt)
		{
			Widget widgetToShow = this._widgetToShow;
			Widget parentWidget = base.ParentWidget;
			if (widgetToShow == null)
			{
				Debug.FailedAssert("widgetToShow is null during ParallelUpdate!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Nameplate\\SettlementNameplateItemWidget.cs", "ParallelUpdate", 24);
				return;
			}
			if (parentWidget != null && parentWidget.IsEnabled)
			{
				this.IsOverWidget = this.IsMouseOverWidget();
				if (this.IsOverWidget && !this._hoverBegan)
				{
					this._hoverBegan = true;
					widgetToShow.IsVisible = true;
				}
				else if (!this.IsOverWidget && this._hoverBegan)
				{
					this._hoverBegan = false;
					widgetToShow.IsVisible = false;
				}
				if (!this.IsOverWidget && widgetToShow.IsVisible)
				{
					widgetToShow.IsVisible = false;
					return;
				}
			}
			else
			{
				widgetToShow.IsVisible = false;
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00015398 File Offset: 0x00013598
		private bool IsMouseOverWidget()
		{
			if (!base.EventManager.GetIsHitThisFrame() || !base.EventManager.IsPointInsideUsableArea(base.EventManager.MousePosition))
			{
				return false;
			}
			Vector2 mousePosition = base.EventManager.MousePosition;
			return this.AreaRect.IsPointInside(mousePosition);
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x000153E5 File Offset: 0x000135E5
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x000153ED File Offset: 0x000135ED
		public Widget InspectedIconWidget
		{
			get
			{
				return this._inspectedIconWidget;
			}
			set
			{
				if (this._inspectedIconWidget != value)
				{
					this._inspectedIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "InspectedIconWidget");
				}
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0001540B File Offset: 0x0001360B
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00015413 File Offset: 0x00013613
		public Widget PortIconWidget
		{
			get
			{
				return this._portIconWidget;
			}
			set
			{
				if (this._portIconWidget != value)
				{
					this._portIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "PortIconWidget");
				}
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00015431 File Offset: 0x00013631
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x00015439 File Offset: 0x00013639
		public GridWidget SettlementPartiesGridWidget
		{
			get
			{
				return this._settlementPartiesGridWidget;
			}
			set
			{
				if (this._settlementPartiesGridWidget != value)
				{
					this._settlementPartiesGridWidget = value;
					base.OnPropertyChanged<GridWidget>(value, "SettlementPartiesGridWidget");
				}
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00015457 File Offset: 0x00013657
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x0001545F File Offset: 0x0001365F
		public MapEventVisualBrushWidget MapEventVisualWidget
		{
			get
			{
				return this._mapEventVisualWidget;
			}
			set
			{
				if (this._mapEventVisualWidget != value)
				{
					this._mapEventVisualWidget = value;
					base.OnPropertyChanged<MapEventVisualBrushWidget>(value, "MapEventVisualWidget");
				}
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x0001547D File Offset: 0x0001367D
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00015485 File Offset: 0x00013685
		[Editor(false)]
		public Widget WidgetToShow
		{
			get
			{
				return this._widgetToShow;
			}
			set
			{
				if (this._widgetToShow != value)
				{
					this._widgetToShow = value;
					base.OnPropertyChanged<Widget>(value, "WidgetToShow");
				}
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x000154A3 File Offset: 0x000136A3
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x000154AB File Offset: 0x000136AB
		public MaskedTextureWidget SettlementBannerWidget
		{
			get
			{
				return this._settlementBannerWidget;
			}
			set
			{
				if (this._settlementBannerWidget != value)
				{
					this._settlementBannerWidget = value;
					base.OnPropertyChanged<MaskedTextureWidget>(value, "SettlementBannerWidget");
				}
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000154C9 File Offset: 0x000136C9
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x000154D1 File Offset: 0x000136D1
		public TextWidget SettlementNameTextWidget
		{
			get
			{
				return this._settlementNameTextWidget;
			}
			set
			{
				if (this._settlementNameTextWidget != value)
				{
					this._settlementNameTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "SettlementNameTextWidget");
				}
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x000154EF File Offset: 0x000136EF
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x000154F7 File Offset: 0x000136F7
		public Widget ParleyIconWidget
		{
			get
			{
				return this._parleyIconWidget;
			}
			set
			{
				if (this._parleyIconWidget != value)
				{
					this._parleyIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "ParleyIconWidget");
				}
			}
		}

		// Token: 0x0400031D RID: 797
		private bool _hoverBegan;

		// Token: 0x04000321 RID: 801
		private Widget _inspectedIconWidget;

		// Token: 0x04000322 RID: 802
		private Widget _portIconWidget;

		// Token: 0x04000323 RID: 803
		private MapEventVisualBrushWidget _mapEventVisualWidget;

		// Token: 0x04000324 RID: 804
		private MaskedTextureWidget _settlementBannerWidget;

		// Token: 0x04000325 RID: 805
		private TextWidget _settlementNameTextWidget;

		// Token: 0x04000326 RID: 806
		private GridWidget _settlementPartiesGridWidget;

		// Token: 0x04000327 RID: 807
		private Widget _widgetToShow;

		// Token: 0x04000328 RID: 808
		private Widget _parleyIconWidget;
	}
}
