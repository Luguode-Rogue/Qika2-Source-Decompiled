using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Encyclopedia
{
	// Token: 0x0200015C RID: 348
	public class EncyclopediaSearchBarBrushWidget : BrushWidget
	{
		// Token: 0x06001277 RID: 4727 RVA: 0x00032EE6 File Offset: 0x000310E6
		public EncyclopediaSearchBarBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00032EF0 File Offset: 0x000310F0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			bool flag = base.EventManager.LatestMouseUpWidget == this || base.CheckIsMyChildRecursive(base.EventManager.LatestMouseUpWidget) || base.EventManager.LatestMouseDownWidget == this || base.CheckIsMyChildRecursive(base.EventManager.LatestMouseDownWidget);
			bool flag2 = this.SearchResultPanel.CheckIsMyChildRecursive(base.EventManager.LatestMouseUpWidget) || this.SearchResultPanel.CheckIsMyChildRecursive(base.EventManager.LatestMouseDownWidget);
			this.ShowResults = ((flag || flag2) && this.SearchInputWidget.Text.Length >= this.MinCharAmountToShowResults);
			this.SearchResultPanel.IsVisible = this.ShowResults;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00032FB4 File Offset: 0x000311B4
		protected override void OnMousePressed()
		{
			base.OnMousePressed();
			base.EventFired("SearchBarClick", Array.Empty<object>());
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x00032FCC File Offset: 0x000311CC
		// (set) Token: 0x0600127B RID: 4731 RVA: 0x00032FD4 File Offset: 0x000311D4
		public bool ShowResults
		{
			get
			{
				return this._showChat;
			}
			set
			{
				if (value != this._showChat)
				{
					this._showChat = value;
					base.OnPropertyChanged(value, "ShowResults");
				}
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x00032FF2 File Offset: 0x000311F2
		// (set) Token: 0x0600127D RID: 4733 RVA: 0x00032FFC File Offset: 0x000311FC
		public EditableTextWidget SearchInputWidget
		{
			get
			{
				return this._searchInputWidget;
			}
			set
			{
				if (value != this._searchInputWidget)
				{
					if (this._searchInputWidget != null)
					{
						this._searchInputWidget.EventFire -= this.OnSearchInputClick;
					}
					this._searchInputWidget = value;
					base.OnPropertyChanged<EditableTextWidget>(value, "SearchInputWidget");
					if (this._searchInputWidget != null)
					{
						this._searchInputWidget.EventFire += this.OnSearchInputClick;
					}
				}
			}
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00033063 File Offset: 0x00031263
		private void OnSearchInputClick(Widget widget, string eventName, object[] arguments)
		{
			if (eventName == "MouseDown")
			{
				base.EventFired("SearchBarClick", Array.Empty<object>());
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x00033082 File Offset: 0x00031282
		// (set) Token: 0x06001280 RID: 4736 RVA: 0x0003308A File Offset: 0x0003128A
		public ScrollablePanel SearchResultPanel
		{
			get
			{
				return this._searchResultPanel;
			}
			set
			{
				if (value != this._searchResultPanel)
				{
					this._searchResultPanel = value;
					base.OnPropertyChanged<ScrollablePanel>(value, "SearchResultPanel");
				}
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x000330A8 File Offset: 0x000312A8
		// (set) Token: 0x06001282 RID: 4738 RVA: 0x000330B0 File Offset: 0x000312B0
		public int MinCharAmountToShowResults
		{
			get
			{
				return this._minCharAmountToShowResults;
			}
			set
			{
				if (value != this._minCharAmountToShowResults)
				{
					this._minCharAmountToShowResults = value;
					base.OnPropertyChanged(value, "MinCharAmountToShowResults");
				}
			}
		}

		// Token: 0x04000862 RID: 2146
		private bool _showChat;

		// Token: 0x04000863 RID: 2147
		private ScrollablePanel _searchResultPanel;

		// Token: 0x04000864 RID: 2148
		private EditableTextWidget _searchInputWidget;

		// Token: 0x04000865 RID: 2149
		private int _minCharAmountToShowResults;
	}
}
