using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GatherArmy
{
	// Token: 0x0200014C RID: 332
	public class BoostCohesionPopupWidget : Widget
	{
		// Token: 0x060011B9 RID: 4537 RVA: 0x00031771 File Offset: 0x0002F971
		public BoostCohesionPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0003177C File Offset: 0x0002F97C
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.ClosePopupButton != null && !this.ClosePopupButton.ClickEventHandlers.Contains(new Action<Widget>(this.ClosePopup)))
			{
				this.ClosePopupButton.ClickEventHandlers.Add(new Action<Widget>(this.ClosePopup));
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x000317D2 File Offset: 0x0002F9D2
		public void ClosePopup(Widget widget)
		{
			base.ParentWidget.IsVisible = false;
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x000317E0 File Offset: 0x0002F9E0
		// (set) Token: 0x060011BD RID: 4541 RVA: 0x000317E8 File Offset: 0x0002F9E8
		[Editor(false)]
		public ButtonWidget ClosePopupButton
		{
			get
			{
				return this._closePopupButton;
			}
			set
			{
				if (this._closePopupButton != value)
				{
					this._closePopupButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ClosePopupButton");
				}
			}
		}

		// Token: 0x04000818 RID: 2072
		private ButtonWidget _closePopupButton;
	}
}
