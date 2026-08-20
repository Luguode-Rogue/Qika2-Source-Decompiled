using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000E3 RID: 227
	public class ReloadBarHeightAdjustmentWidget : Widget
	{
		// Token: 0x06000BC3 RID: 3011 RVA: 0x00020C83 File Offset: 0x0001EE83
		public ReloadBarHeightAdjustmentWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00020C8C File Offset: 0x0001EE8C
		private void Refresh()
		{
			if (this.FillWidget != null)
			{
				base.ScaledSuggestedHeight = 50f * this.RelativeDurationToMaxDuration * base._scaleToUse;
				this.FillWidget.ScaledSuggestedHeight = base.ScaledSuggestedHeight - (this.FillWidget.MarginBottom + this.FillWidget.MarginTop) * base._scaleToUse;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00020CEA File Offset: 0x0001EEEA
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x00020CF2 File Offset: 0x0001EEF2
		public float RelativeDurationToMaxDuration
		{
			get
			{
				return this._relativeDurationToMaxDuration;
			}
			set
			{
				if (value != this._relativeDurationToMaxDuration)
				{
					this._relativeDurationToMaxDuration = value;
					this.Refresh();
				}
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00020D0A File Offset: 0x0001EF0A
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00020D12 File Offset: 0x0001EF12
		public Widget FillWidget
		{
			get
			{
				return this._fillWidget;
			}
			set
			{
				if (value != this._fillWidget)
				{
					this._fillWidget = value;
					this.Refresh();
				}
			}
		}

		// Token: 0x0400054F RID: 1359
		private const float _baseHeight = 50f;

		// Token: 0x04000550 RID: 1360
		private float _relativeDurationToMaxDuration;

		// Token: 0x04000551 RID: 1361
		private Widget _fillWidget;
	}
}
