using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x02000044 RID: 68
	public class ToggleButtonWidget : ButtonWidget
	{
		// Token: 0x060003DB RID: 987 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
		public ToggleButtonWidget(UIContext context) : base(context)
		{
			this.ClickEventHandlers.Add(new Action<Widget>(this.OnClick));
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000C401 File Offset: 0x0000A601
		protected virtual void OnClick(Widget widget)
		{
			if (this._widgetToClose != null)
			{
				this.IsTargetVisible = !this._widgetToClose.IsVisible;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000C41F File Offset: 0x0000A61F
		// (set) Token: 0x060003DE RID: 990 RVA: 0x0000C432 File Offset: 0x0000A632
		public bool IsTargetVisible
		{
			get
			{
				Widget widgetToClose = this._widgetToClose;
				return widgetToClose != null && widgetToClose.IsVisible;
			}
			set
			{
				if (this._widgetToClose != null && this._widgetToClose.IsVisible != value)
				{
					this._widgetToClose.IsVisible = value;
					base.OnPropertyChanged(value, "IsTargetVisible");
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0000C462 File Offset: 0x0000A662
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0000C46A File Offset: 0x0000A66A
		[Editor(false)]
		public Widget WidgetToClose
		{
			get
			{
				return this._widgetToClose;
			}
			set
			{
				if (this._widgetToClose != value)
				{
					this._widgetToClose = value;
					base.OnPropertyChanged<Widget>(value, "WidgetToClose");
				}
			}
		}

		// Token: 0x0400019B RID: 411
		private Widget _widgetToClose;
	}
}
