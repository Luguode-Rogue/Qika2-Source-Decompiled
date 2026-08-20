using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Tutorial
{
	// Token: 0x02000049 RID: 73
	public class TutorialArrowWidget : Widget
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000CC4B File Offset: 0x0000AE4B
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0000CC53 File Offset: 0x0000AE53
		public bool IsArrowEnabled { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000CC5C File Offset: 0x0000AE5C
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x0000CC64 File Offset: 0x0000AE64
		public float FadeInTime { get; set; } = 1f;

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000CC6D File Offset: 0x0000AE6D
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x0000CC75 File Offset: 0x0000AE75
		public float BigCircleRadius { get; set; } = 2f;

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000CC7E File Offset: 0x0000AE7E
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x0000CC86 File Offset: 0x0000AE86
		public float SmallCircleRadius { get; set; } = 2f;

		// Token: 0x06000413 RID: 1043 RVA: 0x0000CC8F File Offset: 0x0000AE8F
		public TutorialArrowWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000CCBC File Offset: 0x0000AEBC
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this.IsArrowEnabled)
			{
				base.IsVisible = false;
				this.SetGlobalAlphaRecursively(0f);
				return;
			}
			base.IsVisible = true;
			base.ScaledSuggestedWidth = this._localWidth;
			base.ScaledSuggestedHeight = this._localHeight;
			if (this._startTime > -1f)
			{
				float alphaFactor = Mathf.Lerp(0f, 1f, Mathf.Clamp((base.EventManager.Time - this._startTime) / this.FadeInTime, 0f, 1f));
				this.SetGlobalAlphaRecursively(alphaFactor);
				return;
			}
			this.SetGlobalAlphaRecursively(0f);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000CD64 File Offset: 0x0000AF64
		public void SetArrowProperties(float width, float height, bool isDirectionDown, bool isDirectionRight)
		{
			if (this._localWidth != width || this._localHeight != height || this._isDirectionDown != isDirectionDown || this._isDirectionRight != isDirectionRight)
			{
				base.RemoveAllChildren();
				float num = (float)Math.Sqrt((double)(width * width + height * height));
				float num2 = (this.BigCircleRadius + this.SmallCircleRadius) / 2f;
				int num3 = (int)(num / num2);
				float num4 = 0f;
				float start = 0f;
				float num5;
				float end;
				if (isDirectionDown)
				{
					num5 = width;
					end = height;
				}
				else
				{
					num5 = width;
					start = height;
					end = 0f;
				}
				float start2 = isDirectionRight ? this.BigCircleRadius : this.SmallCircleRadius;
				float end2 = isDirectionRight ? this.SmallCircleRadius : this.BigCircleRadius;
				for (int i = 0; i < num3; i++)
				{
					Widget defaultCircleWidgetTemplate = this.GetDefaultCircleWidgetTemplate();
					base.AddChild(defaultCircleWidgetTemplate);
					float amount = num2 * (float)i / MathF.Abs(num4 - num5);
					float num6 = Mathf.Lerp(start2, end2, amount);
					defaultCircleWidgetTemplate.PositionXOffset = Mathf.Lerp(num4, num5, amount);
					defaultCircleWidgetTemplate.PositionYOffset = Mathf.Lerp(start, end, amount);
					defaultCircleWidgetTemplate.SuggestedHeight = num6;
					defaultCircleWidgetTemplate.SuggestedWidth = num6;
				}
				this._localWidth = width;
				this._localHeight = height;
				this._isDirectionDown = isDirectionDown;
				this._isDirectionRight = isDirectionRight;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000CEAD File Offset: 0x0000B0AD
		public void ResetFade()
		{
			this._startTime = base.EventManager.Time;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000CEC0 File Offset: 0x0000B0C0
		public void DisableFade()
		{
			this._startTime = base.EventManager.Time;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000CED3 File Offset: 0x0000B0D3
		private Widget GetDefaultCircleWidgetTemplate()
		{
			return new Widget(base.Context)
			{
				WidthSizePolicy = SizePolicy.Fixed,
				HeightSizePolicy = SizePolicy.Fixed,
				Sprite = base.Context.SpriteData.GetSprite("BlankWhiteCircle"),
				IsEnabled = false
			};
		}

		// Token: 0x040001AD RID: 429
		private float _localWidth;

		// Token: 0x040001AE RID: 430
		private float _localHeight;

		// Token: 0x040001AF RID: 431
		private bool _isDirectionDown;

		// Token: 0x040001B0 RID: 432
		private bool _isDirectionRight;

		// Token: 0x040001B1 RID: 433
		private float _startTime;
	}
}
