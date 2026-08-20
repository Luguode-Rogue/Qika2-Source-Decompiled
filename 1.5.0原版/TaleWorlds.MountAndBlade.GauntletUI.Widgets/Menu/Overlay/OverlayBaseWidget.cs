using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.Overlay
{
	// Token: 0x02000111 RID: 273
	public class OverlayBaseWidget : Widget
	{
		// Token: 0x06000E9A RID: 3738 RVA: 0x0002850C File Offset: 0x0002670C
		public OverlayBaseWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x00028515 File Offset: 0x00026715
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x0002851D File Offset: 0x0002671D
		[Editor(false)]
		public OverlayPopupWidget PopupWidget
		{
			get
			{
				return this._popupWidget;
			}
			set
			{
				if (this._popupWidget != value)
				{
					this._popupWidget = value;
					base.OnPropertyChanged<OverlayPopupWidget>(value, "PopupWidget");
				}
			}
		}

		// Token: 0x040006A0 RID: 1696
		private OverlayPopupWidget _popupWidget;
	}
}
