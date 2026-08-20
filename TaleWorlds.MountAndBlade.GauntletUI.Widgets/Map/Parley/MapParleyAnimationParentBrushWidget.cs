using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Parley
{
	// Token: 0x0200011F RID: 287
	public class MapParleyAnimationParentBrushWidget : BrushWidget
	{
		// Token: 0x06000F36 RID: 3894 RVA: 0x00029EEC File Offset: 0x000280EC
		public MapParleyAnimationParentBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00029EFC File Offset: 0x000280FC
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._firstFrame)
			{
				this._firstFrame = false;
				this._targetYOffset = base.PositionYOffset;
				this._minYOffset = this._targetYOffset - 50f;
			}
			this._animationDelta += dt;
			if (this._animationDelta < 0.1f)
			{
				float amount = this._animationDelta / 0.1f;
				base.PositionYOffset = MathF.Lerp(this._minYOffset, this._targetYOffset, amount, 1E-05f);
				this.SetGlobalAlphaRecursively(MathF.Lerp(0f, 1f, amount, 1E-05f));
				return;
			}
			if (this._animationDelta < this.AnimationDuration - 0.1f)
			{
				base.PositionYOffset = this._targetYOffset;
				this.SetGlobalAlphaRecursively(1f);
				return;
			}
			if (this._animationDelta < this.AnimationDuration)
			{
				float amount2 = (this._animationDelta - (this.AnimationDuration - 0.1f)) / 0.1f;
				base.PositionYOffset = MathF.Lerp(this._targetYOffset, this._minYOffset, amount2, 1E-05f);
				this.SetGlobalAlphaRecursively(MathF.Lerp(1f, 0f, amount2, 1E-05f));
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0002A02A File Offset: 0x0002822A
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x0002A032 File Offset: 0x00028232
		[Editor(false)]
		public float AnimationDuration
		{
			get
			{
				return this._animationDuration;
			}
			set
			{
				if (this._animationDuration != value)
				{
					this._animationDuration = value;
					base.OnPropertyChanged(value, "AnimationDuration");
				}
			}
		}

		// Token: 0x040006E6 RID: 1766
		private bool _firstFrame = true;

		// Token: 0x040006E7 RID: 1767
		private const float _fadeInOutDuration = 0.1f;

		// Token: 0x040006E8 RID: 1768
		private float _animationDelta;

		// Token: 0x040006E9 RID: 1769
		private float _targetYOffset;

		// Token: 0x040006EA RID: 1770
		private float _minYOffset;

		// Token: 0x040006EB RID: 1771
		private const float _fadeInOutYMovement = 50f;

		// Token: 0x040006EC RID: 1772
		private float _animationDuration;
	}
}
