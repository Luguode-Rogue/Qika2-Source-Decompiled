using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.HUD
{
	// Token: 0x020000C5 RID: 197
	public class MoraleArrowBrushWidget : BrushWidget
	{
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0001CD98 File Offset: 0x0001AF98
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x0001CDA0 File Offset: 0x0001AFA0
		public bool LeftSideArrow { get; set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0001CDA9 File Offset: 0x0001AFA9
		public float BaseHorizontalExtendRange
		{
			get
			{
				return 3.3f;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0001CDB0 File Offset: 0x0001AFB0
		private float BaseSpeedModifier
		{
			get
			{
				return 13f;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0001CDB7 File Offset: 0x0001AFB7
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0001CDBF File Offset: 0x0001AFBF
		public bool AreMoralesIndependent { get; set; }

		// Token: 0x06000A48 RID: 2632 RVA: 0x0001CDC8 File Offset: 0x0001AFC8
		public MoraleArrowBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._initialized)
			{
				base.Brush.GlobalAlphaFactor = 0f;
				this._initialized = true;
			}
			base.IsVisible = (this._currentFlow > 0 && !this.AreMoralesIndependent);
			if (base.IsVisible)
			{
				float num = this.BaseSpeedModifier * (float)Math.Sqrt((double)this._currentFlow);
				float num2 = this.BaseHorizontalExtendRange * (float)this._currentFlow;
				if (this._currentAnimState == MoraleArrowBrushWidget.AnimStates.FadeIn)
				{
					if (base.ReadOnlyBrush.GlobalAlphaFactor < 1f)
					{
						this.SetGlobalAlphaRecursively(Mathf.Lerp(base.ReadOnlyBrush.GlobalAlphaFactor, 1f, dt * num));
					}
					if ((double)base.ReadOnlyBrush.GlobalAlphaFactor >= 0.99)
					{
						this._currentAnimState = MoraleArrowBrushWidget.AnimStates.Move;
					}
				}
				else if (this._currentAnimState == MoraleArrowBrushWidget.AnimStates.Move)
				{
					if (Math.Abs(base.PositionXOffset) < num2)
					{
						int num3 = this.LeftSideArrow ? -1 : 1;
						base.PositionXOffset = Mathf.Lerp(base.PositionXOffset, num2 * (float)num3, dt * num);
					}
					if ((double)Math.Abs(base.PositionXOffset) >= (double)num2 - 0.01)
					{
						this._currentAnimState = MoraleArrowBrushWidget.AnimStates.FadeOut;
					}
				}
				else if (this._currentAnimState == MoraleArrowBrushWidget.AnimStates.FadeOut)
				{
					if (base.ReadOnlyBrush.GlobalAlphaFactor > 0f)
					{
						this.SetGlobalAlphaRecursively(Mathf.Lerp(base.ReadOnlyBrush.GlobalAlphaFactor, 0f, dt * num));
					}
					if ((double)base.ReadOnlyBrush.GlobalAlphaFactor <= 0.01)
					{
						this._currentAnimState = MoraleArrowBrushWidget.AnimStates.GoToInitPos;
					}
				}
				else
				{
					base.PositionXOffset = 0f;
					this._currentAnimState = MoraleArrowBrushWidget.AnimStates.FadeIn;
				}
			}
			else
			{
				base.PositionXOffset = 0f;
				this._currentAnimState = MoraleArrowBrushWidget.AnimStates.FadeIn;
			}
			this._timeSinceCreation += dt;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0001CF9E File Offset: 0x0001B19E
		public void SetFlowLevel(int flow)
		{
			this._currentFlow = flow;
			base.IsVisible = (this._currentFlow > 0 && !this.AreMoralesIndependent);
		}

		// Token: 0x040004A4 RID: 1188
		private float _timeSinceCreation;

		// Token: 0x040004A5 RID: 1189
		private bool _initialized;

		// Token: 0x040004A6 RID: 1190
		private int _currentFlow;

		// Token: 0x040004A9 RID: 1193
		private MoraleArrowBrushWidget.AnimStates _currentAnimState;

		// Token: 0x020001BB RID: 443
		private enum AnimStates
		{
			// Token: 0x04000A07 RID: 2567
			FadeIn,
			// Token: 0x04000A08 RID: 2568
			Move,
			// Token: 0x04000A09 RID: 2569
			FadeOut,
			// Token: 0x04000A0A RID: 2570
			GoToInitPos
		}
	}
}
