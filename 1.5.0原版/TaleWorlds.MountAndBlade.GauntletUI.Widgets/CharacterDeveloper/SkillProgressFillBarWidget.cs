using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x02000184 RID: 388
	public class SkillProgressFillBarWidget : FillBarWidget
	{
		// Token: 0x06001436 RID: 5174 RVA: 0x00037270 File Offset: 0x00035470
		public SkillProgressFillBarWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0003727C File Offset: 0x0003547C
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			if (this.PercentageIndicatorWidget != null)
			{
				base.ScaledPositionXOffset = Mathf.Clamp((this.PercentageIndicatorWidget.ScaledPositionXOffset - base.Size.X / 2f) * base._scaleToUse, 0f, 600f * base._scaleToUse);
			}
			base.OnRender(twoDimensionContext, drawContext);
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x000372D9 File Offset: 0x000354D9
		// (set) Token: 0x06001439 RID: 5177 RVA: 0x000372E1 File Offset: 0x000354E1
		public Widget PercentageIndicatorWidget
		{
			get
			{
				return this._percentageIndicatorWidget;
			}
			set
			{
				if (this._percentageIndicatorWidget != value)
				{
					this._percentageIndicatorWidget = value;
					base.OnPropertyChanged<Widget>(value, "PercentageIndicatorWidget");
				}
			}
		}

		// Token: 0x0400092D RID: 2349
		private Widget _percentageIndicatorWidget;
	}
}
