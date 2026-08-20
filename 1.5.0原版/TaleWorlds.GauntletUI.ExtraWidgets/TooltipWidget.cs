using System;
using System.Numerics;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.GauntletUI.ExtraWidgets
{
	// Token: 0x02000016 RID: 22
	public class TooltipWidget : Widget
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00006BDB File Offset: 0x00004DDB
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00006BE3 File Offset: 0x00004DE3
		public TooltipPositioningType PositioningType { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00006BEC File Offset: 0x00004DEC
		private float _tooltipOffset
		{
			get
			{
				return 30f;
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00006BF3 File Offset: 0x00004DF3
		public TooltipWidget(UIContext context) : base(context)
		{
			base.HorizontalAlignment = HorizontalAlignment.Left;
			base.VerticalAlignment = VerticalAlignment.Top;
			this._lastCheckedVisibility = true;
			base.IsVisible = true;
			this.PositioningType = TooltipPositioningType.FixedMouseMirrored;
			this.ResetAnimationProperties();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00006C30 File Offset: 0x00004E30
		protected override void RefreshState()
		{
			base.RefreshState();
			if (this._lastCheckedVisibility != base.IsVisible)
			{
				this._lastCheckedVisibility = base.IsVisible;
				if (base.IsVisible)
				{
					this.ResetAnimationProperties();
				}
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00006C60 File Offset: 0x00004E60
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._animationState == TooltipWidget.AnimationState.NotStarted)
			{
				if (this._animationDelayTimerInFrames >= this._animationDelayInFrames)
				{
					this._animationState = TooltipWidget.AnimationState.InProgress;
				}
				else
				{
					this._animationDelayTimerInFrames++;
					this.SetGlobalAlphaRecursively(0f);
				}
			}
			if (this._animationState != TooltipWidget.AnimationState.NotStarted)
			{
				if (this._animationState == TooltipWidget.AnimationState.InProgress)
				{
					this._animationProgress += ((this.AnimTime < 1E-05f) ? 1f : (dt / this.AnimTime));
					this._animationProgress = MathF.Clamp(this._animationProgress, 0f, 1f);
					this.SetGlobalAlphaRecursively(this._animationProgress);
					if (this._animationProgress >= 1f)
					{
						this._animationState = TooltipWidget.AnimationState.Finished;
					}
				}
				this.UpdatePosition();
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006D28 File Offset: 0x00004F28
		private void UpdatePosition()
		{
			if (this.PositioningType == TooltipPositioningType.FixedMouse || this.PositioningType == TooltipPositioningType.FixedMouseMirrored)
			{
				if (MathF.Abs(this._lastCheckedSize.X - base.Size.X) > 0.1f || MathF.Abs(this._lastCheckedSize.Y - base.Size.Y) > 0.1f)
				{
					this._lastCheckedSize = base.Size;
					if (this.PositioningType == TooltipPositioningType.FixedMouse)
					{
						this.SetPosition(base.EventManager.MousePosition);
						return;
					}
					this.SetMirroredPosition(base.EventManager.MousePosition);
					return;
				}
			}
			else
			{
				if (this.PositioningType == TooltipPositioningType.FollowMouse)
				{
					this.SetPosition(base.EventManager.MousePosition);
					return;
				}
				if (this.PositioningType == TooltipPositioningType.FollowMouseMirrored)
				{
					this.SetMirroredPosition(base.EventManager.MousePosition);
				}
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006E04 File Offset: 0x00005004
		private void SetPosition(Vector2 position)
		{
			Vector2 vector = position + new Vector2(this._tooltipOffset, this._tooltipOffset);
			bool flag = base.Size.X > base.EventManager.PageSize.X;
			bool flag2 = base.Size.Y > base.EventManager.PageSize.Y;
			base.ScaledPositionXOffset = (flag ? vector.X : MathF.Clamp(vector.X, 0f, base.EventManager.PageSize.X - base.Size.X));
			base.ScaledPositionYOffset = (flag2 ? vector.Y : MathF.Clamp(vector.Y, 0f, base.EventManager.PageSize.Y - base.Size.Y));
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006EE0 File Offset: 0x000050E0
		private void SetMirroredPosition(Vector2 tooltipPosition)
		{
			float x = 0f;
			float y = 0f;
			HorizontalAlignment horizontalAlignment;
			if ((double)tooltipPosition.X < (double)base.EventManager.PageSize.X * 0.5)
			{
				horizontalAlignment = HorizontalAlignment.Left;
				x = this._tooltipOffset;
			}
			else
			{
				horizontalAlignment = HorizontalAlignment.Right;
				tooltipPosition = new Vector2(-(base.EventManager.PageSize.X - tooltipPosition.X), tooltipPosition.Y);
			}
			VerticalAlignment verticalAlignment;
			if ((double)tooltipPosition.Y < (double)base.EventManager.PageSize.Y * 0.5)
			{
				verticalAlignment = VerticalAlignment.Top;
				y = this._tooltipOffset;
			}
			else
			{
				verticalAlignment = VerticalAlignment.Bottom;
				tooltipPosition = new Vector2(tooltipPosition.X, -(base.EventManager.PageSize.Y - tooltipPosition.Y));
			}
			tooltipPosition += new Vector2(x, y);
			if (base.Size.X > base.EventManager.PageSize.X)
			{
				horizontalAlignment = HorizontalAlignment.Left;
				tooltipPosition = new Vector2(0f, tooltipPosition.Y);
			}
			else
			{
				if (horizontalAlignment == HorizontalAlignment.Left && tooltipPosition.X + base.Size.X > base.EventManager.PageSize.X)
				{
					tooltipPosition += new Vector2(-(tooltipPosition.X + base.Size.X - base.EventManager.PageSize.X), 0f);
				}
				if (horizontalAlignment == HorizontalAlignment.Right && tooltipPosition.X - base.Size.X + base.EventManager.PageSize.X < 0f)
				{
					tooltipPosition += new Vector2(-(tooltipPosition.X - base.Size.X + base.EventManager.PageSize.X), 0f);
				}
			}
			if (base.Size.Y > base.EventManager.PageSize.Y)
			{
				verticalAlignment = VerticalAlignment.Top;
				tooltipPosition = new Vector2(tooltipPosition.X, 0f);
			}
			else
			{
				if (verticalAlignment == VerticalAlignment.Top && tooltipPosition.Y + base.Size.Y > base.EventManager.PageSize.Y)
				{
					tooltipPosition += new Vector2(0f, -(tooltipPosition.Y + base.Size.Y - base.EventManager.PageSize.Y));
				}
				if (verticalAlignment == VerticalAlignment.Bottom && tooltipPosition.Y - base.Size.Y + base.EventManager.PageSize.Y < 0f)
				{
					tooltipPosition += new Vector2(0f, -(tooltipPosition.Y - base.Size.Y + base.EventManager.PageSize.Y));
				}
			}
			base.HorizontalAlignment = horizontalAlignment;
			base.VerticalAlignment = verticalAlignment;
			base.ScaledPositionXOffset = tooltipPosition.X - base.EventManager.LeftUsableAreaStart;
			base.ScaledPositionYOffset = tooltipPosition.Y - base.EventManager.TopUsableAreaStart;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000071E4 File Offset: 0x000053E4
		private void ResetAnimationProperties()
		{
			this._animationState = TooltipWidget.AnimationState.NotStarted;
			this._animationProgress = 0f;
			this._animationDelayTimerInFrames = 0;
			this.SetGlobalAlphaRecursively(0f);
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000720A File Offset: 0x0000540A
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00007212 File Offset: 0x00005412
		[Editor(false)]
		public float AnimTime
		{
			get
			{
				return this._animTime;
			}
			set
			{
				if (this._animTime != value)
				{
					this._animTime = value;
					base.OnPropertyChanged(value, "AnimTime");
				}
			}
		}

		// Token: 0x04000093 RID: 147
		protected int _animationDelayInFrames;

		// Token: 0x04000094 RID: 148
		private int _animationDelayTimerInFrames;

		// Token: 0x04000095 RID: 149
		private TooltipWidget.AnimationState _animationState;

		// Token: 0x04000096 RID: 150
		private float _animationProgress;

		// Token: 0x04000097 RID: 151
		private bool _lastCheckedVisibility;

		// Token: 0x04000098 RID: 152
		private Vector2 _lastCheckedSize;

		// Token: 0x04000099 RID: 153
		private float _animTime = 0.2f;

		// Token: 0x0200001F RID: 31
		private enum AnimationState
		{
			// Token: 0x040000CB RID: 203
			NotStarted,
			// Token: 0x040000CC RID: 204
			InProgress,
			// Token: 0x040000CD RID: 205
			Finished
		}
	}
}
