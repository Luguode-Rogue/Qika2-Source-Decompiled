using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x0200010D RID: 269
	public class SliderPopupWidget : Widget
	{
		// Token: 0x06000E52 RID: 3666 RVA: 0x00027A2E File Offset: 0x00025C2E
		public SliderPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00027A38 File Offset: 0x00025C38
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.SliderValueTextWidget != null && this.ReserveAmountSlider != null)
			{
				this.SliderValueTextWidget.Text = this.ReserveAmountSlider.ValueInt.ToString();
			}
			if (base.ParentWidget.IsVisible && base.EventManager.LatestMouseDownWidget != this && base.EventManager.LatestMouseDownWidget != base.ParentWidget && base.EventManager.LatestMouseDownWidget != this.PopupParentWidget && !base.CheckIsMyChildRecursive(base.EventManager.LatestMouseDownWidget))
			{
				base.EventFired("ClosePopup", Array.Empty<object>());
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00027ADE File Offset: 0x00025CDE
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x00027AE6 File Offset: 0x00025CE6
		[Editor(false)]
		public Widget PopupParentWidget
		{
			get
			{
				return this._popupParentWidget;
			}
			set
			{
				if (this._popupParentWidget != value)
				{
					this._popupParentWidget = value;
					base.OnPropertyChanged<Widget>(value, "PopupParentWidget");
				}
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x00027B04 File Offset: 0x00025D04
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x00027B0C File Offset: 0x00025D0C
		[Editor(false)]
		public ButtonWidget ClosePopupWidget
		{
			get
			{
				return this._closePopupWidget;
			}
			set
			{
				if (this._closePopupWidget != value)
				{
					this._closePopupWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ClosePopupWidget");
				}
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00027B2A File Offset: 0x00025D2A
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00027B32 File Offset: 0x00025D32
		[Editor(false)]
		public TextWidget SliderValueTextWidget
		{
			get
			{
				return this._sliderValueTextWidget;
			}
			set
			{
				if (this._sliderValueTextWidget != value)
				{
					this._sliderValueTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "SliderValueTextWidget");
				}
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00027B50 File Offset: 0x00025D50
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x00027B58 File Offset: 0x00025D58
		[Editor(false)]
		public SliderWidget ReserveAmountSlider
		{
			get
			{
				return this._reserveAmountSlider;
			}
			set
			{
				if (this._reserveAmountSlider != value)
				{
					this._reserveAmountSlider = value;
					base.OnPropertyChanged<SliderWidget>(value, "ReserveAmountSlider");
				}
			}
		}

		// Token: 0x0400067E RID: 1662
		private ButtonWidget _closePopupWidget;

		// Token: 0x0400067F RID: 1663
		private TextWidget _sliderValueTextWidget;

		// Token: 0x04000680 RID: 1664
		private SliderWidget _reserveAmountSlider;

		// Token: 0x04000681 RID: 1665
		private Widget _popupParentWidget;
	}
}
