using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x02000108 RID: 264
	public class DevelopmentItemButtonWidget : ButtonWidget
	{
		// Token: 0x06000E09 RID: 3593 RVA: 0x00026931 File Offset: 0x00024B31
		public DevelopmentItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0002693C File Offset: 0x00024B3C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			ButtonWidget buttonWidget;
			if (!this._isParentInitialized && (buttonWidget = (base.ParentWidget as ButtonWidget)) != null)
			{
				buttonWidget.ClickEventHandlers.Add(new Action<Widget>(this.OnParentClick));
				this._isParentInitialized = true;
			}
			if (!this.IsDaily)
			{
				this.HandleFocus();
				this.HandleEnabledStates();
				this.DevelopmentFrontVisualWidget.HeightSizePolicy = SizePolicy.Fixed;
				this.DevelopmentFrontVisualWidget.WidthSizePolicy = SizePolicy.Fixed;
				this.DevelopmentFrontVisualWidget.ScaledSuggestedHeight = this.DevelopmentBackVisualWidget.Size.Y;
				this.DevelopmentFrontVisualWidget.ScaledSuggestedWidth = this.DevelopmentBackVisualWidget.Size.X;
				if (this.IsProgressShown)
				{
					if (this.Progress > 0 || this.Level == 0)
					{
						this.ProgressClipWidget.HeightSizePolicy = SizePolicy.Fixed;
						this.ProgressClipWidget.ScaledSuggestedHeight = this.DevelopmentBackVisualWidget.Size.Y * ((float)this.Progress / 100f);
					}
					if (this.Level == 0)
					{
						this.DevelopmentBackVisualWidget.AlphaFactor = 0.8f;
						this.DevelopmentBackVisualWidget.SaturationFactor = -80f;
					}
					else
					{
						this.DevelopmentBackVisualWidget.AlphaFactor = 0.2f;
					}
				}
				else
				{
					this.ProgressClipWidget.HeightSizePolicy = SizePolicy.StretchToParent;
				}
				this.HandleChildrenVisibilities();
			}
			this.DevelopmentBackVisualWidget.CircularClipEnabled = true;
			this.DevelopmentBackVisualWidget.CircularClipRadius = this.DevelopmentBackVisualWidget.Size.X / 2f * base._inverseScaleToUse - 10f * base._scaleToUse;
			this.DevelopmentBackVisualWidget.CircularClipSmoothingRadius = 3f;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00026ADC File Offset: 0x00024CDC
		private void HandleFocus()
		{
			if (this.IsSelectedItem)
			{
				if (base.EventManager.LatestMouseUpWidget != null && base.EventManager.LatestMouseUpWidget != base.ParentWidget)
				{
					DevelopmentItemVisualButtonWidget developmentItemVisualButtonWidget;
					if ((developmentItemVisualButtonWidget = (base.EventManager.LatestMouseUpWidget as DevelopmentItemVisualButtonWidget)) != null)
					{
						string spriteCode = developmentItemVisualButtonWidget.SpriteCode;
						DevelopmentItemVisualButtonWidget developmentItemVisualButtonWidget2 = this.DevelopmentBackVisualWidget as DevelopmentItemVisualButtonWidget;
						if (spriteCode == ((developmentItemVisualButtonWidget2 != null) ? developmentItemVisualButtonWidget2.SpriteCode : null))
						{
							goto IL_67;
						}
					}
					this.IsSelectedItem = false;
				}
				IL_67:
				if (base.EventManager.DraggedWidget != null)
				{
					this.IsSelectedItem = false;
				}
			}
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00026B64 File Offset: 0x00024D64
		private void HandleChildrenVisibilities()
		{
			this.SetAsActiveButtonWidget.IsVisible = this.IsSelectedItem;
			this.AddToQueueButtonWidget.IsVisible = this.IsSelectedItem;
			this.SelectedBlackOverlayWidget.IsVisible = this.IsSelectedItem;
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x00026B99 File Offset: 0x00024D99
		private void HandleEnabledStates()
		{
			base.ParentWidget.DoNotPassEventsToChildren = !this.IsSelectedItem;
			base.DoNotPassEventsToChildren = !this.IsSelectedItem;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x00026BBE File Offset: 0x00024DBE
		private void OnParentClick(Widget widget)
		{
			if (!this.IsSelectedItem && this.CanBuild)
			{
				this.IsSelectedItem = true;
			}
			if (!this.CanBuild)
			{
				DevelopmentNameTextWidget nameTextWidget = this.NameTextWidget;
				if (nameTextWidget == null)
				{
					return;
				}
				nameTextWidget.StartMaxTextAnimation();
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x00026BEF File Offset: 0x00024DEF
		private void OnAddToQueueClick(Widget widget)
		{
			this.IsSelectedItem = false;
			base.EventFired("OnAddToQueue", Array.Empty<object>());
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00026C08 File Offset: 0x00024E08
		private void OnSetAsActiveDevelopmentClick(Widget widget)
		{
			this.IsSelectedItem = false;
			base.EventFired("SetAsActive", Array.Empty<object>());
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00026C21 File Offset: 0x00024E21
		private void UpdateDevelopmentLevelVisual(int level)
		{
			if (!this.IsDaily)
			{
				this.DevelopmentLevelVisualWidget.SetState(level.ToString());
				this.DevelopmentLevelVisualWidget.IsVisible = (level >= 0);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x00026C4F File Offset: 0x00024E4F
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x00026C57 File Offset: 0x00024E57
		[Editor(false)]
		public bool IsSelectedItem
		{
			get
			{
				return this._isSelectedItem;
			}
			set
			{
				if (this._isSelectedItem != value)
				{
					this._isSelectedItem = value;
					base.OnPropertyChanged(value, "IsSelectedItem");
				}
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00026C75 File Offset: 0x00024E75
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x00026C7D File Offset: 0x00024E7D
		[Editor(false)]
		public Widget SelectedBlackOverlayWidget
		{
			get
			{
				return this._selectedBlackOverlayWidget;
			}
			set
			{
				if (this._selectedBlackOverlayWidget != value)
				{
					this._selectedBlackOverlayWidget = value;
					base.OnPropertyChanged<Widget>(value, "SelectedBlackOverlayWidget");
				}
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00026C9B File Offset: 0x00024E9B
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x00026CA3 File Offset: 0x00024EA3
		[Editor(false)]
		public DevelopmentNameTextWidget NameTextWidget
		{
			get
			{
				return this._nameTextWidget;
			}
			set
			{
				if (this._nameTextWidget != value)
				{
					this._nameTextWidget = value;
					base.OnPropertyChanged<DevelopmentNameTextWidget>(value, "NameTextWidget");
				}
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00026CC1 File Offset: 0x00024EC1
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x00026CC9 File Offset: 0x00024EC9
		[Editor(false)]
		public ButtonWidget AddToQueueButtonWidget
		{
			get
			{
				return this._addToQueueButtonWidget;
			}
			set
			{
				if (this._addToQueueButtonWidget != value)
				{
					this._addToQueueButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "AddToQueueButtonWidget");
					value.ClickEventHandlers.Add(new Action<Widget>(this.OnAddToQueueClick));
				}
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x00026CFE File Offset: 0x00024EFE
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x00026D06 File Offset: 0x00024F06
		[Editor(false)]
		public ButtonWidget SetAsActiveButtonWidget
		{
			get
			{
				return this._setAsActiveButtonWidget;
			}
			set
			{
				if (this._setAsActiveButtonWidget != value)
				{
					this._setAsActiveButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "SetAsActiveButtonWidget");
					value.ClickEventHandlers.Add(new Action<Widget>(this.OnSetAsActiveDevelopmentClick));
				}
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x00026D3B File Offset: 0x00024F3B
		// (set) Token: 0x06000E1D RID: 3613 RVA: 0x00026D43 File Offset: 0x00024F43
		[Editor(false)]
		public Widget DevelopmentLevelVisualWidget
		{
			get
			{
				return this._developmentLevelVisualWidget;
			}
			set
			{
				if (this._developmentLevelVisualWidget != value)
				{
					this._developmentLevelVisualWidget = value;
					base.OnPropertyChanged<Widget>(value, "DevelopmentLevelVisualWidget");
					this.UpdateDevelopmentLevelVisual(this.Level);
				}
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x00026D6D File Offset: 0x00024F6D
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x00026D75 File Offset: 0x00024F75
		[Editor(false)]
		public Widget ProgressClipWidget
		{
			get
			{
				return this._progressClipWidget;
			}
			set
			{
				if (this._progressClipWidget != value)
				{
					this._progressClipWidget = value;
					base.OnPropertyChanged<Widget>(value, "ProgressClipWidget");
				}
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x00026D93 File Offset: 0x00024F93
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x00026D9B File Offset: 0x00024F9B
		[Editor(false)]
		public bool IsProgressShown
		{
			get
			{
				return this._isProgressShown;
			}
			set
			{
				if (this._isProgressShown != value)
				{
					this._isProgressShown = value;
					base.OnPropertyChanged(value, "IsProgressShown");
				}
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00026DB9 File Offset: 0x00024FB9
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x00026DC1 File Offset: 0x00024FC1
		[Editor(false)]
		public bool CanBuild
		{
			get
			{
				return this._canBuild;
			}
			set
			{
				if (this._canBuild != value)
				{
					this._canBuild = value;
					base.OnPropertyChanged(value, "CanBuild");
				}
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00026DDF File Offset: 0x00024FDF
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x00026DE7 File Offset: 0x00024FE7
		[Editor(false)]
		public Widget DevelopmentBackVisualWidget
		{
			get
			{
				return this._developmentBackVisualWidget;
			}
			set
			{
				if (this._developmentBackVisualWidget != value)
				{
					this._developmentBackVisualWidget = value;
					base.OnPropertyChanged<Widget>(value, "DevelopmentBackVisualWidget");
				}
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00026E05 File Offset: 0x00025005
		// (set) Token: 0x06000E27 RID: 3623 RVA: 0x00026E0D File Offset: 0x0002500D
		[Editor(false)]
		public Widget DevelopmentFrontVisualWidget
		{
			get
			{
				return this._developmentFrontVisualWidget;
			}
			set
			{
				if (this._developmentFrontVisualWidget != value)
				{
					this._developmentFrontVisualWidget = value;
					base.OnPropertyChanged<Widget>(value, "DevelopmentFrontVisualWidget");
				}
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x00026E2B File Offset: 0x0002502B
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x00026E33 File Offset: 0x00025033
		[Editor(false)]
		public bool IsProgressIndicatorsEnabled
		{
			get
			{
				return this._isProgressIndicatorsEnabled;
			}
			set
			{
				if (this._isProgressIndicatorsEnabled != value)
				{
					this._isProgressIndicatorsEnabled = value;
					base.OnPropertyChanged(value, "IsProgressIndicatorsEnabled");
				}
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x00026E51 File Offset: 0x00025051
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x00026E59 File Offset: 0x00025059
		[Editor(false)]
		public bool IsDaily
		{
			get
			{
				return this._isDaily;
			}
			set
			{
				if (this._isDaily != value)
				{
					this._isDaily = value;
					base.OnPropertyChanged(value, "IsDaily");
				}
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x00026E77 File Offset: 0x00025077
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x00026E7F File Offset: 0x0002507F
		[Editor(false)]
		public int Level
		{
			get
			{
				return this._level;
			}
			set
			{
				if (this._level != value)
				{
					this._level = value;
					base.OnPropertyChanged(value, "Level");
					this.UpdateDevelopmentLevelVisual(value);
				}
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x00026EA4 File Offset: 0x000250A4
		// (set) Token: 0x06000E2F RID: 3631 RVA: 0x00026EAC File Offset: 0x000250AC
		[Editor(false)]
		public int Progress
		{
			get
			{
				return this._progress;
			}
			set
			{
				if (this._progress != value)
				{
					this._progress = value;
					base.OnPropertyChanged(value, "Progress");
				}
			}
		}

		// Token: 0x0400065C RID: 1628
		private bool _isParentInitialized;

		// Token: 0x0400065D RID: 1629
		private bool _isSelectedItem;

		// Token: 0x0400065E RID: 1630
		private int _level;

		// Token: 0x0400065F RID: 1631
		private int _progress;

		// Token: 0x04000660 RID: 1632
		private bool _isDaily;

		// Token: 0x04000661 RID: 1633
		private bool _isProgressIndicatorsEnabled;

		// Token: 0x04000662 RID: 1634
		private Widget _developmentLevelVisualWidget;

		// Token: 0x04000663 RID: 1635
		private Widget _developmentBackVisualWidget;

		// Token: 0x04000664 RID: 1636
		private Widget _developmentFrontVisualWidget;

		// Token: 0x04000665 RID: 1637
		private Widget _selectedBlackOverlayWidget;

		// Token: 0x04000666 RID: 1638
		private ButtonWidget _addToQueueButtonWidget;

		// Token: 0x04000667 RID: 1639
		private ButtonWidget _setAsActiveButtonWidget;

		// Token: 0x04000668 RID: 1640
		private DevelopmentNameTextWidget _nameTextWidget;

		// Token: 0x04000669 RID: 1641
		private Widget _progressClipWidget;

		// Token: 0x0400066A RID: 1642
		private bool _isProgressShown;

		// Token: 0x0400066B RID: 1643
		private bool _canBuild;
	}
}
