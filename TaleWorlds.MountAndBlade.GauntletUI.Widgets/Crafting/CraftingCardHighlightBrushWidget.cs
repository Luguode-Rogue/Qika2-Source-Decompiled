using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000164 RID: 356
	public class CraftingCardHighlightBrushWidget : BrushWidget
	{
		// Token: 0x060012E0 RID: 4832 RVA: 0x00033D70 File Offset: 0x00031F70
		public CraftingCardHighlightBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00033D80 File Offset: 0x00031F80
		protected override void OnParallelUpdate(float dt)
		{
			base.OnParallelUpdate(dt);
			if (this._firstFrame && base.IsVisible)
			{
				this._firstFrame = false;
				return;
			}
			if (!this._playingAnimation && !this._firstFrame)
			{
				base.BrushRenderer.RestartAnimation();
				this._playingAnimation = true;
			}
		}

		// Token: 0x04000890 RID: 2192
		private bool _playingAnimation;

		// Token: 0x04000891 RID: 2193
		private bool _firstFrame = true;
	}
}
