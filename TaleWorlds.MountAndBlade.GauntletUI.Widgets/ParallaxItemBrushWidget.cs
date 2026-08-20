using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x02000037 RID: 55
	public class ParallaxItemBrushWidget : BrushWidget
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000A5B7 File Offset: 0x000087B7
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000A5BF File Offset: 0x000087BF
		public bool IsEaseInOutEnabled { get; set; } = true;

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000A5C8 File Offset: 0x000087C8
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000A5D0 File Offset: 0x000087D0
		public float OneDirectionDuration { get; set; } = 1f;

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000A5D9 File Offset: 0x000087D9
		// (set) Token: 0x06000340 RID: 832 RVA: 0x0000A5E1 File Offset: 0x000087E1
		public float OneDirectionDistance { get; set; } = 1f;

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000A5EA File Offset: 0x000087EA
		// (set) Token: 0x06000342 RID: 834 RVA: 0x0000A5F2 File Offset: 0x000087F2
		public ParallaxItemBrushWidget.ParallaxMovementDirection InitialDirection { get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000A5FB File Offset: 0x000087FB
		private float _centerOffset
		{
			get
			{
				return this.OneDirectionDuration / 2f;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000A609 File Offset: 0x00008809
		private float _localTime
		{
			get
			{
				return base.Context.EventManager.Time + this._centerOffset;
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000A622 File Offset: 0x00008822
		public ParallaxItemBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000A648 File Offset: 0x00008848
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._initialized)
			{
				this.OneDirectionDuration = MathF.Max(float.Epsilon, this.OneDirectionDuration);
				this._initialized = true;
			}
			if (this.InitialDirection != ParallaxItemBrushWidget.ParallaxMovementDirection.None)
			{
				bool flag = this._localTime % (this.OneDirectionDuration * 4f) > this.OneDirectionDuration * 2f;
				float num2;
				if (this.IsEaseInOutEnabled)
				{
					float num = this._localTime % (this.OneDirectionDuration * 4f);
					float oneDirectionDuration = this.OneDirectionDuration;
					float t = MathF.PingPong(0f, this.OneDirectionDuration * 4f, this._localTime) / (this.OneDirectionDuration * 4f);
					float quadEaseInOut = this.GetQuadEaseInOut(t);
					num2 = MathF.Lerp(-this.OneDirectionDistance, this.OneDirectionDistance, quadEaseInOut, 1E-05f);
				}
				else
				{
					float num3 = MathF.PingPong(0f, this.OneDirectionDuration, this._localTime) / this.OneDirectionDuration;
					num2 = this.OneDirectionDistance * num3;
					num2 = (flag ? (-num2) : num2);
				}
				switch (this.InitialDirection)
				{
				case ParallaxItemBrushWidget.ParallaxMovementDirection.Left:
					base.PositionXOffset = num2;
					return;
				case ParallaxItemBrushWidget.ParallaxMovementDirection.Right:
					base.PositionXOffset = -num2;
					return;
				case ParallaxItemBrushWidget.ParallaxMovementDirection.Up:
					base.PositionYOffset = -num2;
					return;
				case ParallaxItemBrushWidget.ParallaxMovementDirection.Down:
					base.PositionYOffset = num2;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000A79C File Offset: 0x0000899C
		private float GetCubicEaseInOut(float t)
		{
			if (t < 0.5f)
			{
				return 4f * t * t * t;
			}
			float num = 2f * t - 2f;
			return 0.5f * num * num * num + 1f;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000A7DC File Offset: 0x000089DC
		private float GetElasticEaseInOut(float t)
		{
			if (t < 0.5f)
			{
				return (float)(0.5 * Math.Sin(20.420352248333657 * (double)(2f * t)) * Math.Pow(2.0, (double)(10f * (2f * t - 1f))));
			}
			return (float)(0.5 * (Math.Sin(-20.420352248333657 * (double)(2f * t - 1f + 1f)) * Math.Pow(2.0, (double)(-10f * (2f * t - 1f))) + 2.0));
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000A894 File Offset: 0x00008A94
		private float ExponentialEaseInOut(float t)
		{
			if (t == 0f || t == 1f)
			{
				return t;
			}
			if (t < 0.5f)
			{
				return (float)(0.5 * Math.Pow(2.0, (double)(20f * t - 10f)));
			}
			return (float)(-0.5 * Math.Pow(2.0, (double)(-20f * t + 10f)) + 1.0);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000A914 File Offset: 0x00008B14
		private float GetQuadEaseInOut(float t)
		{
			if (t < 0.5f)
			{
				return 2f * t * t;
			}
			return -2f * t * t + 4f * t - 1f;
		}

		// Token: 0x04000153 RID: 339
		private bool _initialized;

		// Token: 0x020001A0 RID: 416
		public enum ParallaxMovementDirection
		{
			// Token: 0x040009B0 RID: 2480
			None,
			// Token: 0x040009B1 RID: 2481
			Left,
			// Token: 0x040009B2 RID: 2482
			Right,
			// Token: 0x040009B3 RID: 2483
			Up,
			// Token: 0x040009B4 RID: 2484
			Down
		}
	}
}
