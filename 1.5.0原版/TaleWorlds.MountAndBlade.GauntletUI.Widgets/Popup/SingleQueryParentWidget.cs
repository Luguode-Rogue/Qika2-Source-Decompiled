using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Popup
{
	// Token: 0x02000061 RID: 97
	public class SingleQueryParentWidget : Widget
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x000100D5 File Offset: 0x0000E2D5
		public SingleQueryParentWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000100DE File Offset: 0x0000E2DE
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.DescriptionScrollbar.IsVisible)
			{
				this.DescriptionScrollablePanel.GamepadNavigationIndex = 0;
				return;
			}
			this.DescriptionScrollablePanel.GamepadNavigationIndex = -1;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0001010D File Offset: 0x0000E30D
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00010115 File Offset: 0x0000E315
		[Editor(false)]
		public ScrollablePanel DescriptionScrollablePanel
		{
			get
			{
				return this._descriptionScrollablePanel;
			}
			set
			{
				if (value != this._descriptionScrollablePanel)
				{
					this._descriptionScrollablePanel = value;
					base.OnPropertyChanged<ScrollablePanel>(value, "DescriptionScrollablePanel");
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00010133 File Offset: 0x0000E333
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0001013B File Offset: 0x0000E33B
		[Editor(false)]
		public ScrollbarWidget DescriptionScrollbar
		{
			get
			{
				return this._descriptionScrollbar;
			}
			set
			{
				if (value != this._descriptionScrollbar)
				{
					this._descriptionScrollbar = value;
					base.OnPropertyChanged<ScrollbarWidget>(value, "DescriptionScrollbar");
				}
			}
		}

		// Token: 0x04000245 RID: 581
		private ScrollablePanel _descriptionScrollablePanel;

		// Token: 0x04000246 RID: 582
		private ScrollbarWidget _descriptionScrollbar;
	}
}
