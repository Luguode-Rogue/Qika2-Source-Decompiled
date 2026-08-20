using System;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.GauntletUI.ExtraWidgets
{
	// Token: 0x02000012 RID: 18
	public class SmoothDecreaseIndicatorFillBar : BrushWidget
	{
		// Token: 0x06000115 RID: 277 RVA: 0x0000677D File Offset: 0x0000497D
		public SmoothDecreaseIndicatorFillBar(UIContext context) : base(context)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006794 File Offset: 0x00004994
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			if (base.IsVisible)
			{
				StyleLayer layer = base.Brush.DefaultStyle.GetLayer("DefaultFill");
				StyleLayer layer2 = base.Brush.DefaultStyle.GetLayer("ChangeFill");
				layer.WidthPolicy = BrushLayerSizePolicy.Overriden;
				layer2.WidthPolicy = BrushLayerSizePolicy.Overriden;
				layer.HeightPolicy = BrushLayerSizePolicy.Overriden;
				layer2.HeightPolicy = BrushLayerSizePolicy.Overriden;
				float num = Mathf.Clamp(this.CurrentAmount / this.MaxAmount, 0f, 1f);
				float num2 = Mathf.Clamp(Mathf.Clamp(this._smoothedCurrentAmount - this.CurrentAmount, 0f, this.MaxAmount - this.CurrentAmount) / this.MaxAmount, 0f, 1f);
				if (this._smoothedCurrentAmount > this.CurrentAmount)
				{
					this._smoothedCurrentAmount = Mathf.Lerp(this._smoothedCurrentAmount * 0.99f, this.CurrentAmount, this._localDt);
				}
				else
				{
					this._smoothedCurrentAmount = this.CurrentAmount;
				}
				if (this.IsVertical)
				{
					layer.OverridenHeight = base.Size.Y * num * base._inverseScaleToUse;
					layer.YOffset = base.Size.Y - layer.OverridenHeight;
					layer2.OverridenHeight = base.Size.Y * num2 * base._inverseScaleToUse;
					layer2.YOffset = base.Size.Y - (layer.OverridenHeight + layer2.OverridenHeight);
					layer.OverridenWidth = base.Size.X * base._inverseScaleToUse;
					layer2.OverridenWidth = base.Size.X * base._inverseScaleToUse;
				}
				else
				{
					layer.OverridenWidth = base.Size.X * num * base._inverseScaleToUse;
					layer2.XOffset = layer.OverridenWidth;
					layer2.OverridenWidth = base.Size.X * num2 * base._inverseScaleToUse;
					layer.OverridenHeight = base.Size.Y * base._inverseScaleToUse;
					layer2.OverridenHeight = base.ScaledSuggestedHeight * base._inverseScaleToUse;
				}
				base.OnRender(twoDimensionContext, drawContext);
				return;
			}
			this._smoothedCurrentAmount = this.CurrentAmount;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000069B3 File Offset: 0x00004BB3
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this._localDt = dt * 3f;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000069C9 File Offset: 0x00004BC9
		// (set) Token: 0x06000119 RID: 281 RVA: 0x000069D3 File Offset: 0x00004BD3
		[Editor(false)]
		public float MaxAmount
		{
			get
			{
				return (float)((int)this._maxAmount);
			}
			set
			{
				if (this._maxAmount != value)
				{
					this._maxAmount = value;
					base.OnPropertyChanged(value, "MaxAmount");
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000069F1 File Offset: 0x00004BF1
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000069FB File Offset: 0x00004BFB
		[Editor(false)]
		public float CurrentAmount
		{
			get
			{
				return (float)((int)this._currentAmount);
			}
			set
			{
				if (this._currentAmount != value)
				{
					this._currentAmount = value;
					base.OnPropertyChanged(value, "CurrentAmount");
					if (this._smoothedCurrentAmount == -1f)
					{
						this._smoothedCurrentAmount = this.CurrentAmount;
					}
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00006A32 File Offset: 0x00004C32
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00006A3A File Offset: 0x00004C3A
		[Editor(false)]
		public bool IsVertical
		{
			get
			{
				return this._isVertical;
			}
			set
			{
				if (this._isVertical != value)
				{
					this._isVertical = value;
					base.OnPropertyChanged(value, "IsVertical");
				}
			}
		}

		// Token: 0x04000082 RID: 130
		private float _localDt;

		// Token: 0x04000083 RID: 131
		private float _smoothedCurrentAmount = -1f;

		// Token: 0x04000084 RID: 132
		private float _maxAmount;

		// Token: 0x04000085 RID: 133
		private float _currentAmount;

		// Token: 0x04000086 RID: 134
		private bool _isVertical;
	}
}
