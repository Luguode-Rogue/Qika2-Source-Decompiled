using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000165 RID: 357
	public class CraftingItemStatSliderWidget : SliderWidget
	{
		// Token: 0x060012E2 RID: 4834 RVA: 0x00033DCE File Offset: 0x00031FCE
		public CraftingItemStatSliderWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00033DD8 File Offset: 0x00031FD8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			float num = 1f;
			float x = base.SliderArea.Size.X;
			if (MathF.Abs(base.MaxValueFloat - base.MinValueFloat) > 1E-45f)
			{
				num = (base.ValueFloat - base.MinValueFloat) / (base.MaxValueFloat - base.MinValueFloat) * x;
				if (base.ReverseDirection)
				{
					num = 1f - num;
				}
			}
			if (this.HasValidTarget && this.TargetFill != null && base.Handle != null && this.ValueText != null)
			{
				float num2 = base.SliderArea.Size.X / base.MaxValueFloat * this.TargetValue;
				int num3 = MathF.Ceiling(MathF.Min(num, num2));
				int num4 = MathF.Floor(MathF.Max(num, num2));
				base.Filler.ScaledSuggestedWidth = (float)num3;
				this.TargetFill.ScaledPositionXOffset = (float)num3;
				this.TargetFill.ScaledSuggestedWidth = (float)(num4 - num3);
				base.Handle.ScaledPositionXOffset = num2 - base.Handle.Size.X / 2f;
				string state = (this.IsExceedingBeneficial ? (base.ValueFloat >= this.TargetValue) : (base.ValueFloat <= this.TargetValue)) ? "Bonus" : "Penalty";
				this.TargetFill.SetState(state);
				this.ValueText.SetState(state);
				if (!this.HasValidValue)
				{
					this.LabelTextWidget.SetState(state);
					return;
				}
			}
			else
			{
				base.Filler.ScaledSuggestedWidth = num;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x00033F75 File Offset: 0x00032175
		// (set) Token: 0x060012E5 RID: 4837 RVA: 0x00033F7D File Offset: 0x0003217D
		[Editor(false)]
		public TextWidget ValueText
		{
			get
			{
				return this._valueText;
			}
			set
			{
				if (value != this._valueText)
				{
					this._valueText = value;
				}
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x00033F8F File Offset: 0x0003218F
		// (set) Token: 0x060012E7 RID: 4839 RVA: 0x00033F97 File Offset: 0x00032197
		[Editor(false)]
		public TextWidget LabelTextWidget
		{
			get
			{
				return this._labelTextWidget;
			}
			set
			{
				if (value != this._labelTextWidget)
				{
					this._labelTextWidget = value;
				}
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x00033FA9 File Offset: 0x000321A9
		// (set) Token: 0x060012E9 RID: 4841 RVA: 0x00033FB1 File Offset: 0x000321B1
		[Editor(false)]
		public bool HasValidTarget
		{
			get
			{
				return this._hasValidTarget;
			}
			set
			{
				if (value != this._hasValidTarget)
				{
					this._hasValidTarget = value;
				}
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00033FC3 File Offset: 0x000321C3
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x00033FCB File Offset: 0x000321CB
		[Editor(false)]
		public bool HasValidValue
		{
			get
			{
				return this._hasValidValue;
			}
			set
			{
				if (value != this._hasValidValue)
				{
					this._hasValidValue = value;
				}
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x00033FDD File Offset: 0x000321DD
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x00033FE5 File Offset: 0x000321E5
		[Editor(false)]
		public bool IsExceedingBeneficial
		{
			get
			{
				return this._isExceedingBeneficial;
			}
			set
			{
				if (value != this._isExceedingBeneficial)
				{
					this._isExceedingBeneficial = value;
				}
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x00033FF7 File Offset: 0x000321F7
		// (set) Token: 0x060012EF RID: 4847 RVA: 0x00033FFF File Offset: 0x000321FF
		[Editor(false)]
		public float TargetValue
		{
			get
			{
				return this._targetValue;
			}
			set
			{
				if (value != this._targetValue)
				{
					this._targetValue = value;
				}
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x00034011 File Offset: 0x00032211
		// (set) Token: 0x060012F1 RID: 4849 RVA: 0x00034019 File Offset: 0x00032219
		[Editor(false)]
		public BrushWidget TargetFill
		{
			get
			{
				return this._targetFill;
			}
			set
			{
				if (value != this._targetFill)
				{
					this._targetFill = value;
				}
			}
		}

		// Token: 0x04000892 RID: 2194
		private bool _hasValidTarget;

		// Token: 0x04000893 RID: 2195
		private bool _hasValidValue;

		// Token: 0x04000894 RID: 2196
		private bool _isExceedingBeneficial;

		// Token: 0x04000895 RID: 2197
		private float _targetValue;

		// Token: 0x04000896 RID: 2198
		private BrushWidget _targetFill;

		// Token: 0x04000897 RID: 2199
		private TextWidget _valueText;

		// Token: 0x04000898 RID: 2200
		private TextWidget _labelTextWidget;
	}
}
