using System;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x0200006A RID: 106
	public class TabToggleWidget : ButtonWidget
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x0001F467 File Offset: 0x0001D667
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x0001F46F File Offset: 0x0001D66F
		public TabControl TabControlWidget { get; set; }

		// Token: 0x06000746 RID: 1862 RVA: 0x0001F478 File Offset: 0x0001D678
		public TabToggleWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0001F481 File Offset: 0x0001D681
		protected override void HandleClick()
		{
			base.HandleClick();
			if (this.TabControlWidget != null && !string.IsNullOrEmpty(this.TabName))
			{
				this.TabControlWidget.SetActiveTab(this.TabName);
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0001F4B0 File Offset: 0x0001D6B0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			bool isDisabled = false;
			if (this.TabControlWidget == null || string.IsNullOrEmpty(this.TabName))
			{
				isDisabled = true;
			}
			else
			{
				Widget widget = this.TabControlWidget.FindChild(this.TabName);
				if (widget == null || widget.IsDisabled)
				{
					isDisabled = true;
				}
			}
			base.IsDisabled = isDisabled;
			base.IsSelected = this.DetermineIfIsSelected();
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0001F514 File Offset: 0x0001D714
		private bool DetermineIfIsSelected()
		{
			TabControl tabControlWidget = this.TabControlWidget;
			return ((tabControlWidget != null) ? tabControlWidget.ActiveTab : null) != null && !string.IsNullOrEmpty(this.TabName) && this.TabControlWidget.ActiveTab.Id == this.TabName && base.IsVisible;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0001F567 File Offset: 0x0001D767
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x0001F56F File Offset: 0x0001D76F
		[Editor(false)]
		public string TabName
		{
			get
			{
				return this._tabName;
			}
			set
			{
				if (this._tabName != value)
				{
					this._tabName = value;
					base.OnPropertyChanged<string>(value, "TabName");
				}
			}
		}

		// Token: 0x04000364 RID: 868
		private string _tabName;
	}
}
