using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard
{
	// Token: 0x02000091 RID: 145
	public class MultiplayerScoreboardAnimatedFillBarWidget : FillBarWidget
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060007EA RID: 2026 RVA: 0x00017034 File Offset: 0x00015234
		// (remove) Token: 0x060007EB RID: 2027 RVA: 0x0001706C File Offset: 0x0001526C
		public event MultiplayerScoreboardAnimatedFillBarWidget.FullFillFinishedHandler OnFullFillFinished;

		// Token: 0x060007EC RID: 2028 RVA: 0x000170A1 File Offset: 0x000152A1
		public MultiplayerScoreboardAnimatedFillBarWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000170C0 File Offset: 0x000152C0
		public void StartAnimation(float animationDelay = 0f)
		{
			if (base.FillWidget == null || base.ChangeWidget == null || MathF.Abs(this.AnimationFillSpeed) <= 1E-45f)
			{
				return;
			}
			this.AnimationDelay = animationDelay;
			this._ratioOfChangePerTick = this.AnimationFillSpeed;
			this._isXPIncreasing = (this.TimesOfFullFill > 0 || (this.TimesOfFullFill == 0 && base.CurrentAmountAsFloat > base.InitialAmountAsFloat));
			if (!this._isStarted)
			{
				base.Context.TwoDimensionContext.CreateSoundEvent(this._xpBarSoundEventName);
				base.Context.TwoDimensionContext.PlaySoundEvent(this._xpBarSoundEventName);
			}
			this._isStarted = true;
			this.CalculateTargetValues();
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00017170 File Offset: 0x00015370
		public void Reset()
		{
			this._normalFillFromValue = 0f;
			this._normalFillToValue = 0f;
			this._highlightedFillFromValue = 0f;
			this._highlightedFillToValue = 0f;
			this._ratioOfChangePerTick = this.AnimationFillSpeed;
			this._animationDelayTimer = 0f;
			this._lerpRatioPerTick = 0f;
			this.AnimationDelay = 0f;
			this._isStarted = false;
			this._shouldStopLerping = false;
			this._isFirstStepCalculated = false;
			this._isProgressCompleted = false;
			base.Context.TwoDimensionContext.StopAndRemoveSoundEvent(this._xpBarSoundEventName);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00017208 File Offset: 0x00015408
		protected override void OnUpdate(float dt)
		{
			if (!this._isStarted || this._isProgressCompleted)
			{
				return;
			}
			this._animationDelayTimer += dt;
			if (this._animationDelayTimer >= this.AnimationDelay)
			{
				this._lerpRatioPerTick += dt * this._ratioOfChangePerTick;
				this._lerpRatioPerTick = Mathf.Clamp(this._lerpRatioPerTick, 0f, 1f);
				if (this._lerpRatioPerTick >= 1f && !this._shouldStopLerping)
				{
					this._lerpRatioPerTick = 0f;
					this.CalculateTargetValues();
					return;
				}
				if (this._lerpRatioPerTick >= 1f)
				{
					this._isProgressCompleted = true;
				}
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x000172B0 File Offset: 0x000154B0
		protected override void OnLateUpdate(float dt)
		{
			if (base.FillWidget != null)
			{
				this.ChangeFillAmountOfWidget(base.FillWidget, this._normalFillFromValue, this._normalFillToValue, this._lerpRatioPerTick);
			}
			if (base.ChangeWidget != null)
			{
				this.ChangeFillAmountOfWidget(base.ChangeWidget, this._highlightedFillFromValue, this._highlightedFillToValue, this._lerpRatioPerTick);
			}
			if (base.DividerWidget != null)
			{
				if (this._isXPIncreasing && base.ChangeWidget != null)
				{
					base.DividerWidget.ScaledPositionXOffset = base.ChangeWidget.ScaledSuggestedWidth;
					base.DividerWidget.Color = Color.FromUint(uint.MaxValue);
				}
				else if (base.FillWidget != null)
				{
					base.DividerWidget.ScaledPositionXOffset = base.FillWidget.ScaledSuggestedWidth;
					base.DividerWidget.Color = Color.FromUint(4293185972U);
				}
				base.DividerWidget.ScaledPositionXOffset -= base.DividerWidget.Size.X;
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000173A4 File Offset: 0x000155A4
		private void CalculateTargetValues()
		{
			this.SetRegularFromValues(0f, false);
			bool isFirstStep = !this._isFirstStepCalculated;
			if (!this._isFirstStepCalculated)
			{
				float inputFromValue = Mathf.Clamp(Mathf.Clamp(base.InitialAmountAsFloat, 0f, base.MaxAmountAsFloat) / base.MaxAmountAsFloat, 0f, 1f);
				this.SetRegularFromValues(inputFromValue, true);
				this._isFirstStepCalculated = true;
			}
			this.DecideNextStep(isFirstStep);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00017412 File Offset: 0x00015612
		private void DecideNextStep(bool isFirstStep)
		{
			if (this.DoHaveFullFillStep())
			{
				this.FullFillStep();
			}
			else
			{
				this.LastFillStep();
			}
			if (!isFirstStep)
			{
				MultiplayerScoreboardAnimatedFillBarWidget.FullFillFinishedHandler onFullFillFinished = this.OnFullFillFinished;
				if (onFullFillFinished == null)
				{
					return;
				}
				onFullFillFinished(this._isXPIncreasing);
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00017444 File Offset: 0x00015644
		private void LastFillStep()
		{
			float num = Mathf.Clamp(Mathf.Clamp(base.CurrentAmountAsFloat, 0f, base.MaxAmountAsFloat) / base.MaxAmountAsFloat, 0f, 1f);
			if (this._isXPIncreasing)
			{
				this._highlightedFillToValue = num;
			}
			else
			{
				this._normalFillToValue = num;
			}
			this._shouldStopLerping = true;
			base.Context.TwoDimensionContext.StopAndRemoveSoundEvent(this._xpBarSoundEventName);
			base.Context.TwoDimensionContext.PlaySound(this._xpBarStopSoundEventName);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000174CC File Offset: 0x000156CC
		private void FullFillStep()
		{
			if (this.DoHaveFullFillStep())
			{
				if (this._isXPIncreasing)
				{
					this._highlightedFillToValue = 1f;
				}
				else
				{
					this._normalFillToValue = 0f;
				}
				this.TimesOfFullFill -= Math.Sign(this.TimesOfFullFill);
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001751C File Offset: 0x0001571C
		private void SetRegularFromValues(float inputFromValue = 0f, bool useInputFromValue = false)
		{
			float num = useInputFromValue ? inputFromValue : ((float)(this._isXPIncreasing ? 0 : 1));
			this._normalFillFromValue = num;
			this._highlightedFillFromValue = num;
			this.StopMovementOfFillAmountAtFromValue(!this._isXPIncreasing);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0001755A File Offset: 0x0001575A
		private bool DoHaveFullFillStep()
		{
			return Math.Abs(this.TimesOfFullFill) > 0;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001756A File Offset: 0x0001576A
		private void StopMovementOfFillAmountAtFromValue(bool stopHighlightedFill)
		{
			if (stopHighlightedFill)
			{
				this._highlightedFillToValue = this._highlightedFillFromValue;
				return;
			}
			this._normalFillToValue = this._normalFillFromValue;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00017588 File Offset: 0x00015788
		private void ChangeFillAmountOfWidget(Widget fillWidget, float fromValue, float toValue, float stepSize)
		{
			float num = Mathf.Lerp(fromValue, toValue, stepSize);
			fillWidget.ScaledSuggestedWidth = num * fillWidget.ParentWidget.Size.X;
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x000175B7 File Offset: 0x000157B7
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x000175BF File Offset: 0x000157BF
		[Editor(false)]
		public bool IsStartRequested
		{
			get
			{
				return this._isStartRequested;
			}
			set
			{
				if (value != this._isStartRequested)
				{
					this._isStartRequested = value;
					if (this._isStartRequested)
					{
						this.Reset();
						this.StartAnimation(0f);
					}
					base.OnPropertyChanged(value, "IsStartRequested");
				}
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x000175F6 File Offset: 0x000157F6
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x000175FE File Offset: 0x000157FE
		[Editor(false)]
		public float AnimationDelay
		{
			get
			{
				return this._animationDelay;
			}
			set
			{
				if (this._animationDelay != value)
				{
					this._animationDelay = value;
					base.OnPropertyChanged(value, "AnimationDelay");
				}
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0001761C File Offset: 0x0001581C
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x00017624 File Offset: 0x00015824
		[Editor(false)]
		public float AnimationFillSpeed
		{
			get
			{
				return this._animationFillSpeed;
			}
			set
			{
				if (this._animationFillSpeed != value)
				{
					this._animationFillSpeed = value;
					base.OnPropertyChanged(value, "AnimationFillSpeed");
				}
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00017642 File Offset: 0x00015842
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0001764A File Offset: 0x0001584A
		[Editor(false)]
		public int TimesOfFullFill
		{
			get
			{
				return this._timesOfFullFill;
			}
			set
			{
				if (this._timesOfFullFill != value)
				{
					this._timesOfFullFill = value;
					base.OnPropertyChanged(value, "TimesOfFullFill");
				}
			}
		}

		// Token: 0x04000379 RID: 889
		private bool _isStarted;

		// Token: 0x0400037A RID: 890
		private bool _shouldStopLerping;

		// Token: 0x0400037B RID: 891
		private bool _isXPIncreasing;

		// Token: 0x0400037C RID: 892
		private bool _isFirstStepCalculated;

		// Token: 0x0400037D RID: 893
		private bool _isProgressCompleted;

		// Token: 0x0400037E RID: 894
		private float _ratioOfChangePerTick;

		// Token: 0x0400037F RID: 895
		private float _lerpRatioPerTick;

		// Token: 0x04000380 RID: 896
		private float _animationDelayTimer;

		// Token: 0x04000381 RID: 897
		private float _highlightedFillFromValue;

		// Token: 0x04000382 RID: 898
		private float _highlightedFillToValue;

		// Token: 0x04000383 RID: 899
		private float _normalFillFromValue;

		// Token: 0x04000384 RID: 900
		private float _normalFillToValue;

		// Token: 0x04000385 RID: 901
		private string _xpBarSoundEventName = "multiplayer/xpbar";

		// Token: 0x04000386 RID: 902
		private string _xpBarStopSoundEventName = "multiplayer/xpbar_stop";

		// Token: 0x04000388 RID: 904
		private bool _isStartRequested;

		// Token: 0x04000389 RID: 905
		private float _animationDelay;

		// Token: 0x0400038A RID: 906
		private float _animationFillSpeed;

		// Token: 0x0400038B RID: 907
		private int _timesOfFullFill;

		// Token: 0x020001B5 RID: 437
		// (Invoke) Token: 0x06001534 RID: 5428
		public delegate void FullFillFinishedHandler(bool isPositive);
	}
}
