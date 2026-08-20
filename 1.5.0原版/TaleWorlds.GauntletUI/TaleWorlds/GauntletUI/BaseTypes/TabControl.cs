using System;
using TaleWorlds.Library;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x02000069 RID: 105
	public class TabControl : Widget
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000738 RID: 1848 RVA: 0x0001F228 File Offset: 0x0001D428
		// (remove) Token: 0x06000739 RID: 1849 RVA: 0x0001F260 File Offset: 0x0001D460
		public event OnActiveTabChangeEvent OnActiveTabChange;

		// Token: 0x0600073A RID: 1850 RVA: 0x0001F295 File Offset: 0x0001D495
		public TabControl(UIContext context) : base(context)
		{
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0001F29E File Offset: 0x0001D49E
		protected override void OnBeforeChildRemoved(Widget child)
		{
			base.OnBeforeChildRemoved(child);
			if (child == this.ActiveTab)
			{
				this.ActiveTab = null;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0001F2B7 File Offset: 0x0001D4B7
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x0001F2BF File Offset: 0x0001D4BF
		[Editor(false)]
		public Widget ActiveTab
		{
			get
			{
				return this._activeTab;
			}
			private set
			{
				if (this._activeTab != value)
				{
					this._activeTab = value;
					OnActiveTabChangeEvent onActiveTabChange = this.OnActiveTabChange;
					if (onActiveTabChange == null)
					{
						return;
					}
					onActiveTabChange();
				}
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0001F2E4 File Offset: 0x0001D4E4
		private void SetActiveTab(int index)
		{
			Widget child = base.GetChild(index);
			this.SetActiveTab(child);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0001F300 File Offset: 0x0001D500
		public void SetActiveTab(string tabName)
		{
			Widget activeTab = base.FindChild(tabName);
			this.SetActiveTab(activeTab);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0001F31C File Offset: 0x0001D51C
		private void SetActiveTab(Widget newTab)
		{
			if (this.ActiveTab != newTab && newTab != null)
			{
				if (this.ActiveTab != null)
				{
					this.ActiveTab.IsVisible = false;
				}
				this.ActiveTab = newTab;
				this.ActiveTab.IsVisible = true;
				this.SelectedIndex = base.GetChildIndex(this.ActiveTab);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0001F370 File Offset: 0x0001D570
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.ActiveTab != null && this.ActiveTab.ParentWidget == null)
			{
				this.ActiveTab = null;
			}
			if (this.ActiveTab == null || this.ActiveTab.IsDisabled)
			{
				for (int i = 0; i < base.ChildCount; i++)
				{
					Widget child = base.GetChild(i);
					if (child.IsEnabled && !string.IsNullOrEmpty(child.Id))
					{
						this.ActiveTab = child;
						break;
					}
				}
			}
			for (int j = 0; j < base.ChildCount; j++)
			{
				Widget child2 = base.GetChild(j);
				if (this.ActiveTab != child2 && (child2.IsEnabled || child2.IsVisible))
				{
					child2.IsVisible = false;
				}
				if (this.ActiveTab == child2)
				{
					child2.IsVisible = true;
				}
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x0001F435 File Offset: 0x0001D635
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x0001F43D File Offset: 0x0001D63D
		[DataSourceProperty]
		public int SelectedIndex
		{
			get
			{
				return this._selectedIndex;
			}
			set
			{
				if (this._selectedIndex != value)
				{
					this._selectedIndex = value;
					this.SetActiveTab(this._selectedIndex);
					base.OnPropertyChanged(value, "SelectedIndex");
				}
			}
		}

		// Token: 0x04000361 RID: 865
		private Widget _activeTab;

		// Token: 0x04000362 RID: 866
		private int _selectedIndex;
	}
}
