using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Information.RundownTooltip
{
	// Token: 0x0200014A RID: 330
	public class RundownLineWidget : ListPanel
	{
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x0003126E File Offset: 0x0002F46E
		// (set) Token: 0x060011A5 RID: 4517 RVA: 0x00031276 File Offset: 0x0002F476
		public TextWidget NameTextWidget { get; set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x0003127F File Offset: 0x0002F47F
		// (set) Token: 0x060011A7 RID: 4519 RVA: 0x00031287 File Offset: 0x0002F487
		public TextWidget ValueTextWidget { get; set; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x00031290 File Offset: 0x0002F490
		// (set) Token: 0x060011A9 RID: 4521 RVA: 0x00031298 File Offset: 0x0002F498
		public float Value { get; set; }

		// Token: 0x060011AA RID: 4522 RVA: 0x000312A1 File Offset: 0x0002F4A1
		public RundownLineWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000312AC File Offset: 0x0002F4AC
		public void RefreshValueOffset(float columnWidth)
		{
			if (columnWidth >= 0f && this.NameTextWidget.Size.X > 1E-05f && this.ValueTextWidget.Size.X > 1E-05f)
			{
				this.ValueTextWidget.ScaledPositionXOffset = columnWidth - (this.NameTextWidget.Size.X + this.ValueTextWidget.Size.X + base.ScaledMarginLeft + base.ScaledMarginRight);
			}
		}
	}
}
