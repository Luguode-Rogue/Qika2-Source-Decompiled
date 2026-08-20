using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000163 RID: 355
	public class CraftedWeaponDesignResultListPanel : ListPanel
	{
		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x000339C0 File Offset: 0x00031BC0
		// (set) Token: 0x060012BF RID: 4799 RVA: 0x000339C8 File Offset: 0x00031BC8
		public CounterTextBrushWidget ChangeValueTextWidget { get; set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x000339D1 File Offset: 0x00031BD1
		// (set) Token: 0x060012C1 RID: 4801 RVA: 0x000339D9 File Offset: 0x00031BD9
		public CounterTextBrushWidget ValueTextWidget { get; set; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x000339E2 File Offset: 0x00031BE2
		// (set) Token: 0x060012C3 RID: 4803 RVA: 0x000339EA File Offset: 0x00031BEA
		public RichTextWidget GoldEffectorTextWidget { get; set; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x000339F3 File Offset: 0x00031BF3
		// (set) Token: 0x060012C5 RID: 4805 RVA: 0x000339FB File Offset: 0x00031BFB
		public Brush PositiveChangeBrush { get; set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x00033A04 File Offset: 0x00031C04
		// (set) Token: 0x060012C7 RID: 4807 RVA: 0x00033A0C File Offset: 0x00031C0C
		public Brush NegativeChangeBrush { get; set; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x00033A15 File Offset: 0x00031C15
		// (set) Token: 0x060012C9 RID: 4809 RVA: 0x00033A1D File Offset: 0x00031C1D
		public Brush NeutralBrush { get; set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x00033A26 File Offset: 0x00031C26
		// (set) Token: 0x060012CB RID: 4811 RVA: 0x00033A2E File Offset: 0x00031C2E
		public float FadeInTimeIndexOffset { get; set; } = 2f;

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x00033A37 File Offset: 0x00031C37
		// (set) Token: 0x060012CD RID: 4813 RVA: 0x00033A3F File Offset: 0x00031C3F
		public float FadeInTime { get; set; } = 0.5f;

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x00033A48 File Offset: 0x00031C48
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x00033A50 File Offset: 0x00031C50
		public float CounterStartTime { get; set; } = 2f;

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x00033A59 File Offset: 0x00031C59
		private bool _hasChange
		{
			get
			{
				return this.ChangeAmount != 0f;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x00033A6B File Offset: 0x00031C6B
		private float _valueTextStartFadeInTime
		{
			get
			{
				return (float)base.GetSiblingIndex() * this.FadeInTimeIndexOffset;
			}
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x00033A7B File Offset: 0x00031C7B
		public CraftedWeaponDesignResultListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00033AA8 File Offset: 0x00031CA8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.ValueTextWidget.FloatTarget = this.InitValue;
				this.ValueTextWidget.ForceSetValue(this.InitValue);
				if (this._hasChange)
				{
					this.ValueTextWidget.Brush = ((this.ChangeAmount > 0f) ? this.PositiveChangeBrush : this.NegativeChangeBrush);
					this.ChangeValueTextWidget.Brush = ((this.ChangeAmount > 0f) ? this.PositiveChangeBrush : this.NegativeChangeBrush);
					this.ChangeValueTextWidget.IsVisible = true;
				}
				else
				{
					this.ChangeValueTextWidget.IsVisible = false;
					this.ValueTextWidget.Brush = this.NeutralBrush;
				}
				this.ChangeValueTextWidget.SetGlobalAlphaRecursively(0f);
				this.ValueTextWidget.SetGlobalAlphaRecursively(0f);
				this.ChangeValueTextWidget.ShowSign = true;
				if (this.InitValue == 0f)
				{
					this.LabelTextWidget.SetState(this._isExceedingBeneficial ? "Bonus" : "Penalty");
				}
				this._initialized = true;
			}
			if (this._totalTime > this._valueTextStartFadeInTime)
			{
				float num = (this._totalTime - this._valueTextStartFadeInTime) / this.FadeInTime;
				if (num >= 0f && num <= 1f)
				{
					float num2 = MathF.Lerp(0f, 1f, num, 1E-05f);
					if (num2 < 1f)
					{
						this.ValueTextWidget.SetGlobalAlphaRecursively(num2);
					}
				}
				if (this._hasChange && this._totalTime > this._valueTextStartFadeInTime + this.CounterStartTime)
				{
					this.ValueTextWidget.FloatTarget = this.InitValue + this.ChangeAmount;
					num = (this._totalTime - this._valueTextStartFadeInTime - this.FadeInTime) / this.FadeInTime;
					if (num >= 0f && num <= 1f)
					{
						float num3 = MathF.Lerp(0f, 1f, num, 1E-05f);
						if (num3 < 1f)
						{
							this.ChangeValueTextWidget.SetGlobalAlphaRecursively(num3);
						}
					}
					this.ChangeValueTextWidget.FloatTarget = this.ChangeAmount;
				}
			}
			this._totalTime += dt;
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00033CD4 File Offset: 0x00031ED4
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x00033CDC File Offset: 0x00031EDC
		public RichTextWidget LabelTextWidget
		{
			get
			{
				return this._labelTextWidget;
			}
			set
			{
				if (this._labelTextWidget != value)
				{
					this._labelTextWidget = value;
				}
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x00033CEE File Offset: 0x00031EEE
		// (set) Token: 0x060012D7 RID: 4823 RVA: 0x00033CF6 File Offset: 0x00031EF6
		public float InitValue
		{
			get
			{
				return this._initValue;
			}
			set
			{
				if (this._initValue != value)
				{
					this._initValue = value;
				}
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x00033D08 File Offset: 0x00031F08
		// (set) Token: 0x060012D9 RID: 4825 RVA: 0x00033D10 File Offset: 0x00031F10
		public float ChangeAmount
		{
			get
			{
				return this._changeAmount;
			}
			set
			{
				if (this._changeAmount != value)
				{
					this._changeAmount = value;
				}
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x00033D22 File Offset: 0x00031F22
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x00033D2A File Offset: 0x00031F2A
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

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x00033D3C File Offset: 0x00031F3C
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x00033D44 File Offset: 0x00031F44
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

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x00033D56 File Offset: 0x00031F56
		// (set) Token: 0x060012DF RID: 4831 RVA: 0x00033D5E File Offset: 0x00031F5E
		public bool IsOrderResult
		{
			get
			{
				return this._isOrderResult;
			}
			set
			{
				if (value != this._isOrderResult)
				{
					this._isOrderResult = value;
				}
			}
		}

		// Token: 0x04000888 RID: 2184
		private bool _initialized;

		// Token: 0x04000889 RID: 2185
		private float _totalTime;

		// Token: 0x0400088A RID: 2186
		private RichTextWidget _labelTextWidget;

		// Token: 0x0400088B RID: 2187
		private float _initValue;

		// Token: 0x0400088C RID: 2188
		private float _changeAmount;

		// Token: 0x0400088D RID: 2189
		private float _targetValue;

		// Token: 0x0400088E RID: 2190
		private bool _isExceedingBeneficial;

		// Token: 0x0400088F RID: 2191
		private bool _isOrderResult;
	}
}
