using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Clan
{
	// Token: 0x02000173 RID: 371
	public class ClanFinancePaymentSliderWidget : SliderWidget
	{
		// Token: 0x06001372 RID: 4978 RVA: 0x00034ECA File Offset: 0x000330CA
		public ClanFinancePaymentSliderWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x00034ED4 File Offset: 0x000330D4
		protected override void OnLateUpdate(float dt)
		{
			this.CurrentRatioIndicatorWidget.ScaledPositionXOffset = Mathf.Clamp(base.Size.X * ((float)this.CurrentSize / (float)this.SizeLimit) - this.CurrentRatioIndicatorWidget.Size.X / 2f, 0f, base.Size.X);
			this.InitialFillWidget.ScaledPositionXOffset = this.CurrentRatioIndicatorWidget.PositionXOffset * base._scaleToUse + this.CurrentRatioIndicatorWidget.Size.X / 2f;
			this.InitialFillWidget.ScaledSuggestedWidth = base.Size.X - this.CurrentRatioIndicatorWidget.PositionXOffset * base._scaleToUse - this.CurrentRatioIndicatorWidget.Size.X / 2f;
			if (base.Handle.PositionXOffset > this.CurrentRatioIndicatorWidget.PositionXOffset)
			{
				this.NewIncreaseFillWidget.ScaledPositionXOffset = this.CurrentRatioIndicatorWidget.PositionXOffset * base._scaleToUse + this.CurrentRatioIndicatorWidget.Size.X / 2f;
				this.NewIncreaseFillWidget.ScaledSuggestedWidth = Mathf.Clamp((base.Handle.PositionXOffset - this.CurrentRatioIndicatorWidget.PositionXOffset) * base._scaleToUse, 0f, base.Size.X);
				this.NewDecreaseFillWidget.ScaledSuggestedWidth = 0f;
			}
			else if (base.Handle.PositionXOffset < this.CurrentRatioIndicatorWidget.PositionXOffset)
			{
				this.NewDecreaseFillWidget.ScaledPositionXOffset = base.Handle.PositionXOffset * base._scaleToUse + base.Handle.Size.X / 2f;
				this.NewDecreaseFillWidget.ScaledSuggestedWidth = Mathf.Clamp(this.CurrentRatioIndicatorWidget.PositionXOffset * base._scaleToUse + this.CurrentRatioIndicatorWidget.Size.X / 2f - (base.Handle.PositionXOffset * base._scaleToUse + base.Handle.Size.X / 2f), 0f, base.Size.X);
				this.NewIncreaseFillWidget.ScaledSuggestedWidth = 0f;
			}
			else
			{
				this.NewIncreaseFillWidget.ScaledSuggestedWidth = 0f;
				this.NewDecreaseFillWidget.ScaledSuggestedWidth = 0f;
			}
			base.OnLateUpdate(dt);
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x00035144 File Offset: 0x00033344
		// (set) Token: 0x06001375 RID: 4981 RVA: 0x0003514C File Offset: 0x0003334C
		[Editor(false)]
		public Widget InitialFillWidget
		{
			get
			{
				return this._initialFillWidget;
			}
			set
			{
				if (this._initialFillWidget != value)
				{
					this._initialFillWidget = value;
				}
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001376 RID: 4982 RVA: 0x0003515E File Offset: 0x0003335E
		// (set) Token: 0x06001377 RID: 4983 RVA: 0x00035166 File Offset: 0x00033366
		[Editor(false)]
		public Widget NewIncreaseFillWidget
		{
			get
			{
				return this._newIncreaseFillWidget;
			}
			set
			{
				if (this._newIncreaseFillWidget != value)
				{
					this._newIncreaseFillWidget = value;
				}
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x00035178 File Offset: 0x00033378
		// (set) Token: 0x06001379 RID: 4985 RVA: 0x00035180 File Offset: 0x00033380
		[Editor(false)]
		public Widget NewDecreaseFillWidget
		{
			get
			{
				return this._newDecreaseFillWidget;
			}
			set
			{
				if (this._newDecreaseFillWidget != value)
				{
					this._newDecreaseFillWidget = value;
				}
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x00035192 File Offset: 0x00033392
		// (set) Token: 0x0600137B RID: 4987 RVA: 0x0003519A File Offset: 0x0003339A
		[Editor(false)]
		public Widget CurrentRatioIndicatorWidget
		{
			get
			{
				return this._currentRatioIndicatorWidget;
			}
			set
			{
				if (this._currentRatioIndicatorWidget != value)
				{
					this._currentRatioIndicatorWidget = value;
				}
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x000351AC File Offset: 0x000333AC
		// (set) Token: 0x0600137D RID: 4989 RVA: 0x000351B4 File Offset: 0x000333B4
		[Editor(false)]
		public int CurrentSize
		{
			get
			{
				return this._currentSize;
			}
			set
			{
				if (this._currentSize != value)
				{
					this._currentSize = value;
				}
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x000351C6 File Offset: 0x000333C6
		// (set) Token: 0x0600137F RID: 4991 RVA: 0x000351CE File Offset: 0x000333CE
		[Editor(false)]
		public int TargetSize
		{
			get
			{
				return this._targetSize;
			}
			set
			{
				if (this._targetSize != value)
				{
					this._targetSize = value;
				}
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x000351E0 File Offset: 0x000333E0
		// (set) Token: 0x06001381 RID: 4993 RVA: 0x000351E8 File Offset: 0x000333E8
		[Editor(false)]
		public int SizeLimit
		{
			get
			{
				return this._sizeLimit;
			}
			set
			{
				if (this._sizeLimit != value)
				{
					this._sizeLimit = value;
				}
			}
		}

		// Token: 0x040008D0 RID: 2256
		private Widget _initialFillWidget;

		// Token: 0x040008D1 RID: 2257
		private Widget _newIncreaseFillWidget;

		// Token: 0x040008D2 RID: 2258
		private Widget _newDecreaseFillWidget;

		// Token: 0x040008D3 RID: 2259
		private Widget _currentRatioIndicatorWidget;

		// Token: 0x040008D4 RID: 2260
		private int _currentSize;

		// Token: 0x040008D5 RID: 2261
		private int _targetSize;

		// Token: 0x040008D6 RID: 2262
		private int _sizeLimit;
	}
}
