using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.GameOver
{
	// Token: 0x02000150 RID: 336
	public class GameOverCategoryIconBrushWidget : BrushWidget
	{
		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x00031A98 File Offset: 0x0002FC98
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x00031AA0 File Offset: 0x0002FCA0
		public string CategoryID { get; set; }

		// Token: 0x060011D7 RID: 4567 RVA: 0x00031AA9 File Offset: 0x0002FCA9
		public GameOverCategoryIconBrushWidget(UIContext context) : base(context)
		{
			base.EventManager.AddLateUpdateAction(this, new Action<float>(this.OnManualLateUpdate), 4);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00031ACB File Offset: 0x0002FCCB
		private void OnManualLateUpdate(float obj)
		{
			base.Brush = base.Context.GetBrush("GameOver.Category.Visual." + this.CategoryID);
		}
	}
}
