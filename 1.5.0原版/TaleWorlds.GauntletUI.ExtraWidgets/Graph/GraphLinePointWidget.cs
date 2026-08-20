using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI.ExtraWidgets.Graph
{
	// Token: 0x02000019 RID: 25
	public class GraphLinePointWidget : BrushWidget
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00007577 File Offset: 0x00005777
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000757F File Offset: 0x0000577F
		public float HorizontalValue { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00007588 File Offset: 0x00005788
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00007590 File Offset: 0x00005790
		public float VerticalValue { get; set; }

		// Token: 0x0600014F RID: 335 RVA: 0x00007599 File Offset: 0x00005799
		public GraphLinePointWidget(UIContext context) : base(context)
		{
		}
	}
}
