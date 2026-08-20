using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GameOver
{
	// Token: 0x02000151 RID: 337
	public class GameOverScreenWidget : Widget
	{
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x00031AEE File Offset: 0x0002FCEE
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x00031AF6 File Offset: 0x0002FCF6
		public BrushWidget ConceptVisualWidget { get; set; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x00031AFF File Offset: 0x0002FCFF
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x00031B07 File Offset: 0x0002FD07
		public BrushWidget BannerBrushWidget { get; set; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x00031B10 File Offset: 0x0002FD10
		// (set) Token: 0x060011DE RID: 4574 RVA: 0x00031B18 File Offset: 0x0002FD18
		public BrushWidget BannerFrameBrushWidget1 { get; set; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x00031B21 File Offset: 0x0002FD21
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x00031B29 File Offset: 0x0002FD29
		public BrushWidget BannerFrameBrushWidget2 { get; set; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x00031B32 File Offset: 0x0002FD32
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x00031B3A File Offset: 0x0002FD3A
		public string GameOverReason { get; set; }

		// Token: 0x060011E3 RID: 4579 RVA: 0x00031B43 File Offset: 0x0002FD43
		public GameOverScreenWidget(UIContext context) : base(context)
		{
			base.EventManager.AddLateUpdateAction(this, new Action<float>(this.OnManualLateUpdate), 4);
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00031B68 File Offset: 0x0002FD68
		private void OnManualLateUpdate(float obj)
		{
			if (this.ConceptVisualWidget != null)
			{
				this.ConceptVisualWidget.Brush = base.Context.GetBrush("GameOver.Mask." + this.GameOverReason);
			}
			if (this.BannerBrushWidget != null)
			{
				this.BannerBrushWidget.Brush = base.Context.GetBrush("GameOver.Banner." + this.GameOverReason);
			}
			if (this.BannerFrameBrushWidget1 != null)
			{
				this.BannerFrameBrushWidget1.Brush = base.Context.GetBrush("GameOver.Banner.Frame." + this.GameOverReason);
			}
			if (this.BannerFrameBrushWidget2 != null)
			{
				this.BannerFrameBrushWidget2.Brush = base.Context.GetBrush("GameOver.Banner.Frame." + this.GameOverReason);
			}
		}
	}
}
