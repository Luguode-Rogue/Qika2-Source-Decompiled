using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate
{
	// Token: 0x0200007E RID: 126
	public class PartyNameplateWidget : Widget
	{
		// Token: 0x060006E7 RID: 1767 RVA: 0x000141FD File Offset: 0x000123FD
		public PartyNameplateWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00014218 File Offset: 0x00012418
		protected float _animSpeedModifier
		{
			get
			{
				return 8f;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0001421F File Offset: 0x0001241F
		protected int _armyFontSizeOffset
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00014223 File Offset: 0x00012423
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x0001422B File Offset: 0x0001242B
		public Widget HeadGroupWidget { get; set; }

		// Token: 0x060006EC RID: 1772 RVA: 0x00014234 File Offset: 0x00012434
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isFirstFrame)
			{
				this.NameplateFullNameTextWidget.Brush.GlobalAlphaFactor = 0f;
				this.NameplateTextWidget.Brush.GlobalAlphaFactor = 0f;
				this.NameplateExtraInfoTextWidget.Brush.GlobalAlphaFactor = 0f;
				this.PartyBannerWidget.Brush.GlobalAlphaFactor = 0f;
				this.SpeedTextWidget.Brush.GlobalAlphaFactor = 0f;
				this.ParleyIconWidget.AlphaFactor = 0f;
				this._defaultNameplateFontSize = this.NameplateTextWidget.ReadOnlyBrush.FontSize;
				this._isFirstFrame = false;
			}
			int num = this.IsArmy ? (this._defaultNameplateFontSize + this._armyFontSizeOffset) : this._defaultNameplateFontSize;
			if (this.NameplateTextWidget.Brush.FontSize != num)
			{
				this.NameplateTextWidget.Brush.FontSize = num;
			}
			this.UpdateNameplatesScreenPosition();
			this.UpdateNameplatesVisibility(dt);
			this.UpdateTutorialStatus();
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00014340 File Offset: 0x00012540
		protected virtual void UpdateNameplatesVisibility(float dt)
		{
			float valueTo = 0f;
			this.PartyBannerWidget.IsVisible = true;
			this.NameplateTextWidget.IsVisible = this.IsVisibleOnMap;
			this.NameplateFullNameTextWidget.IsVisible = this.IsVisibleOnMap;
			this.BloodFeudIconWidget.IsVisible = (this.IsVisibleOnMap && this.HasBloodFeud);
			this.SpeedTextWidget.IsVisible = this.IsVisibleOnMap;
			this.SpeedIconWidget.IsVisible = this.IsVisibleOnMap;
			this.DisorganizedWidget.IsVisible = (this.IsVisibleOnMap && this.IsDisorganized);
			float valueTo2 = (float)(this.IsVisibleOnMap ? 1 : 0);
			this.TrackerFrame.IsVisible = false;
			base.IsEnabled = false;
			if (this.IsVisibleOnMap)
			{
				if (this._initialDelayAmount <= 0f)
				{
					valueTo = (float)(this.ShouldShowFullName ? 1 : 0);
				}
				else
				{
					this._initialDelayAmount -= dt;
					valueTo = 1f;
				}
			}
			this.NameplateTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(this.NameplateTextWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo2, dt * this._animSpeedModifier, 1E-05f);
			this.NameplateFullNameTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(this.NameplateFullNameTextWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo, dt * this._animSpeedModifier, 1E-05f);
			this.SpeedTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(this.SpeedTextWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo, dt * this._animSpeedModifier, 1E-05f);
			float alphaFactor = MathF.Lerp(this.SpeedIconWidget.AlphaFactor, valueTo, dt * this._animSpeedModifier, 1E-05f);
			this.SpeedIconWidget.SetGlobalAlphaRecursively(alphaFactor);
			this.BloodFeudIconWidget.SetGlobalAlphaRecursively(alphaFactor);
			this.NameplateExtraInfoTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(this.NameplateExtraInfoTextWidget.ReadOnlyBrush.GlobalAlphaFactor, (float)(this.ShouldShowFullName ? 1 : 0), dt * this._animSpeedModifier, 1E-05f);
			this.PartyBannerWidget.Brush.GlobalAlphaFactor = MathF.Lerp(this.PartyBannerWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo2, dt * this._animSpeedModifier, 1E-05f);
			this.ParleyIconWidget.AlphaFactor = MathF.Lerp(this.ParleyIconWidget.AlphaFactor, (float)(this.CanParley ? 1 : 0), dt * this._animSpeedModifier, 1E-05f);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000145B4 File Offset: 0x000127B4
		protected virtual void UpdateNameplatesScreenPosition()
		{
			this._screenWidth = base.Context.EventManager.PageSize.X;
			this._screenHeight = base.Context.EventManager.PageSize.Y;
			base.IsVisible = (this.IsVisibleOnMap && !this.IsPositionOutsideScreen());
			if (!base.IsVisible)
			{
				return;
			}
			Widget headGroupWidget = this.HeadGroupWidget;
			float num = (headGroupWidget != null) ? headGroupWidget.Size.Y : 0f;
			this.NameplateLayoutListPanel.ScaledPositionXOffset = base.Size.X / 2f - this.PartyBannerWidget.Size.X;
			this.NameplateLayoutListPanel.ScaledPositionYOffset = this.Position.y - this.HeadPosition.y + num;
			base.ScaledPositionXOffset = this.HeadPosition.x - base.Size.X / 2f;
			base.ScaledPositionYOffset = this.HeadPosition.y - num;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000146BD File Offset: 0x000128BD
		private void UpdateTutorialStatus()
		{
			if (this._tutorialAnimState == PartyNameplateWidget.TutorialAnimState.Start)
			{
				this._tutorialAnimState = PartyNameplateWidget.TutorialAnimState.FirstFrame;
			}
			else
			{
				PartyNameplateWidget.TutorialAnimState tutorialAnimState = this._tutorialAnimState;
			}
			if (this.IsTargetedByTutorial)
			{
				this.SetState("Default");
				return;
			}
			this.SetState("Disabled");
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x000146FC File Offset: 0x000128FC
		protected bool IsPositionOutsideScreen()
		{
			return this.Position.X > this._screenWidth || this.HeadPosition.X > this._screenWidth || this.Position.X < 0f || this.HeadPosition.X < 0f || this.Position.Y > this._screenHeight || this.HeadPosition.Y > this._screenHeight || this.Position.Y < 0f || this.HeadPosition.Y < 0f;
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x000147BD File Offset: 0x000129BD
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x000147C5 File Offset: 0x000129C5
		public ListPanel NameplateLayoutListPanel
		{
			get
			{
				return this._nameplateLayoutListPanel;
			}
			set
			{
				if (this._nameplateLayoutListPanel != value)
				{
					this._nameplateLayoutListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "NameplateLayoutListPanel");
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x000147E3 File Offset: 0x000129E3
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x000147EB File Offset: 0x000129EB
		public MaskedTextureWidget PartyBannerWidget
		{
			get
			{
				return this._partyBannerWidget;
			}
			set
			{
				if (this._partyBannerWidget != value)
				{
					this._partyBannerWidget = value;
					base.OnPropertyChanged<MaskedTextureWidget>(value, "PartyBannerWidget");
				}
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00014809 File Offset: 0x00012A09
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x00014811 File Offset: 0x00012A11
		public Widget TrackerFrame
		{
			get
			{
				return this._trackerFrame;
			}
			set
			{
				if (this._trackerFrame != value)
				{
					this._trackerFrame = value;
					base.OnPropertyChanged<Widget>(value, "TrackerFrame");
				}
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0001482F File Offset: 0x00012A2F
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00014837 File Offset: 0x00012A37
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (this._position != value)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0001485A File Offset: 0x00012A5A
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x00014862 File Offset: 0x00012A62
		public Vec2 HeadPosition
		{
			get
			{
				return this._headPosition;
			}
			set
			{
				if (this._headPosition != value)
				{
					this._headPosition = value;
					base.OnPropertyChanged(value, "HeadPosition");
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00014885 File Offset: 0x00012A85
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x0001488D File Offset: 0x00012A8D
		public bool ShouldShowFullName
		{
			get
			{
				return this._shouldShowFullName;
			}
			set
			{
				if (this._shouldShowFullName != value)
				{
					this._shouldShowFullName = value;
					base.OnPropertyChanged(value, "ShouldShowFullName");
				}
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x000148AB File Offset: 0x00012AAB
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x000148B3 File Offset: 0x00012AB3
		public bool CanParley
		{
			get
			{
				return this._canParley;
			}
			set
			{
				if (this._canParley != value)
				{
					this._canParley = value;
					base.OnPropertyChanged(value, "CanParley");
				}
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x000148D1 File Offset: 0x00012AD1
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x000148D9 File Offset: 0x00012AD9
		public bool IsTargetedByTutorial
		{
			get
			{
				return this._isTargetedByTutorial;
			}
			set
			{
				if (this._isTargetedByTutorial != value)
				{
					this._isTargetedByTutorial = value;
					base.OnPropertyChanged(value, "IsTargetedByTutorial");
					this._tutorialAnimState = PartyNameplateWidget.TutorialAnimState.Start;
				}
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x000148FE File Offset: 0x00012AFE
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x00014906 File Offset: 0x00012B06
		public bool IsInArmy
		{
			get
			{
				return this._isInArmy;
			}
			set
			{
				if (this._isInArmy != value)
				{
					this._isInArmy = value;
					base.OnPropertyChanged(value, "IsInArmy");
				}
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x00014924 File Offset: 0x00012B24
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x0001492C File Offset: 0x00012B2C
		public bool IsInSettlement
		{
			get
			{
				return this._isInSettlement;
			}
			set
			{
				if (this._isInSettlement != value)
				{
					this._isInSettlement = value;
					base.OnPropertyChanged(value, "IsInSettlement");
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0001494A File Offset: 0x00012B4A
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x00014952 File Offset: 0x00012B52
		public bool IsArmy
		{
			get
			{
				return this._isArmy;
			}
			set
			{
				if (this._isArmy != value)
				{
					this._isArmy = value;
					base.OnPropertyChanged(value, "IsArmy");
				}
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00014970 File Offset: 0x00012B70
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x00014978 File Offset: 0x00012B78
		public bool IsVisibleOnMap
		{
			get
			{
				return this._isVisibleOnMap;
			}
			set
			{
				if (this._isVisibleOnMap != value)
				{
					this._isVisibleOnMap = value;
					base.OnPropertyChanged(value, "IsVisibleOnMap");
				}
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00014996 File Offset: 0x00012B96
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0001499E File Offset: 0x00012B9E
		public bool IsInside
		{
			get
			{
				return this._isInside;
			}
			set
			{
				if (this._isInside != value)
				{
					this._isInside = value;
					base.OnPropertyChanged(value, "IsInside");
				}
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x000149BC File Offset: 0x00012BBC
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x000149C4 File Offset: 0x00012BC4
		public bool IsHigh
		{
			get
			{
				return this._isHigh;
			}
			set
			{
				if (this._isHigh != value)
				{
					this._isHigh = value;
					base.OnPropertyChanged(value, "IsHigh");
				}
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x000149E2 File Offset: 0x00012BE2
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x000149EA File Offset: 0x00012BEA
		public bool IsBehind
		{
			get
			{
				return this._isBehind;
			}
			set
			{
				if (this._isBehind != value)
				{
					this._isBehind = value;
					base.OnPropertyChanged(value, "IsBehind");
				}
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00014A08 File Offset: 0x00012C08
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x00014A10 File Offset: 0x00012C10
		public bool IsDisorganized
		{
			get
			{
				return this._isDisorganized;
			}
			set
			{
				if (this._isDisorganized != value)
				{
					this._isDisorganized = value;
					base.OnPropertyChanged(value, "IsDisorganized");
				}
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00014A2E File Offset: 0x00012C2E
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x00014A36 File Offset: 0x00012C36
		public bool HasBloodFeud
		{
			get
			{
				return this._hasBloodFeud;
			}
			set
			{
				if (this._hasBloodFeud != value)
				{
					this._hasBloodFeud = value;
					base.OnPropertyChanged(value, "HasBloodFeud");
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00014A54 File Offset: 0x00012C54
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00014A5C File Offset: 0x00012C5C
		public TextWidget NameplateTextWidget
		{
			get
			{
				return this._nameplateTextWidget;
			}
			set
			{
				if (this._nameplateTextWidget != value)
				{
					this._nameplateTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NameplateTextWidget");
				}
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00014A7A File Offset: 0x00012C7A
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x00014A82 File Offset: 0x00012C82
		public TextWidget NameplateExtraInfoTextWidget
		{
			get
			{
				return this._nameplateExtraInfoTextWidget;
			}
			set
			{
				if (this._nameplateExtraInfoTextWidget != value)
				{
					this._nameplateExtraInfoTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NameplateExtraInfoTextWidget");
				}
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00014AA0 File Offset: 0x00012CA0
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x00014AA8 File Offset: 0x00012CA8
		public TextWidget NameplateFullNameTextWidget
		{
			get
			{
				return this._nameplateFullNameTextWidget;
			}
			set
			{
				if (this._nameplateFullNameTextWidget != value)
				{
					this._nameplateFullNameTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NameplateFullNameTextWidget");
				}
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00014AC6 File Offset: 0x00012CC6
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x00014ACE File Offset: 0x00012CCE
		public TextWidget SpeedTextWidget
		{
			get
			{
				return this._speedTextWidget;
			}
			set
			{
				if (this._speedTextWidget != value)
				{
					this._speedTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "SpeedTextWidget");
				}
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x00014AEC File Offset: 0x00012CEC
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x00014AF4 File Offset: 0x00012CF4
		public Widget SpeedIconWidget
		{
			get
			{
				return this._speedIconWidget;
			}
			set
			{
				if (value != this._speedIconWidget)
				{
					this._speedIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "SpeedIconWidget");
				}
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00014B12 File Offset: 0x00012D12
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x00014B1A File Offset: 0x00012D1A
		public Widget BloodFeudIconWidget
		{
			get
			{
				return this._bloodFeudIconWidget;
			}
			set
			{
				if (value != this._bloodFeudIconWidget)
				{
					this._bloodFeudIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "BloodFeudIconWidget");
				}
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00014B38 File Offset: 0x00012D38
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00014B40 File Offset: 0x00012D40
		public Widget ParleyIconWidget
		{
			get
			{
				return this._parleyIconWidget;
			}
			set
			{
				if (value != this._parleyIconWidget)
				{
					this._parleyIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "ParleyIconWidget");
				}
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00014B5E File Offset: 0x00012D5E
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x00014B66 File Offset: 0x00012D66
		public Widget DisorganizedWidget
		{
			get
			{
				return this._disorganizedWidget;
			}
			set
			{
				if (this._disorganizedWidget != value)
				{
					this._disorganizedWidget = value;
					base.OnPropertyChanged<Widget>(value, "DisorganizedWidget");
				}
			}
		}

		// Token: 0x040002F8 RID: 760
		protected bool _isFirstFrame = true;

		// Token: 0x040002F9 RID: 761
		protected float _screenWidth;

		// Token: 0x040002FA RID: 762
		protected float _screenHeight;

		// Token: 0x040002FB RID: 763
		protected float _initialDelayAmount = 2f;

		// Token: 0x040002FC RID: 764
		protected int _defaultNameplateFontSize;

		// Token: 0x040002FD RID: 765
		protected PartyNameplateWidget.TutorialAnimState _tutorialAnimState;

		// Token: 0x040002FF RID: 767
		private Vec2 _position;

		// Token: 0x04000300 RID: 768
		private Vec2 _headPosition;

		// Token: 0x04000301 RID: 769
		private TextWidget _nameplateTextWidget;

		// Token: 0x04000302 RID: 770
		private TextWidget _nameplateFullNameTextWidget;

		// Token: 0x04000303 RID: 771
		private TextWidget _speedTextWidget;

		// Token: 0x04000304 RID: 772
		private Widget _speedIconWidget;

		// Token: 0x04000305 RID: 773
		private Widget _bloodFeudIconWidget;

		// Token: 0x04000306 RID: 774
		private Widget _parleyIconWidget;

		// Token: 0x04000307 RID: 775
		private TextWidget _nameplateExtraInfoTextWidget;

		// Token: 0x04000308 RID: 776
		private Widget _trackerFrame;

		// Token: 0x04000309 RID: 777
		private Widget _disorganizedWidget;

		// Token: 0x0400030A RID: 778
		private ListPanel _nameplateLayoutListPanel;

		// Token: 0x0400030B RID: 779
		private MaskedTextureWidget _partyBannerWidget;

		// Token: 0x0400030C RID: 780
		private bool _isVisibleOnMap;

		// Token: 0x0400030D RID: 781
		private bool _isInside;

		// Token: 0x0400030E RID: 782
		private bool _isBehind;

		// Token: 0x0400030F RID: 783
		private bool _isHigh;

		// Token: 0x04000310 RID: 784
		private bool _isInArmy;

		// Token: 0x04000311 RID: 785
		private bool _isInSettlement;

		// Token: 0x04000312 RID: 786
		private bool _isArmy;

		// Token: 0x04000313 RID: 787
		private bool _isTargetedByTutorial;

		// Token: 0x04000314 RID: 788
		private bool _shouldShowFullName;

		// Token: 0x04000315 RID: 789
		private bool _canParley;

		// Token: 0x04000316 RID: 790
		private bool _isDisorganized;

		// Token: 0x04000317 RID: 791
		private bool _hasBloodFeud;

		// Token: 0x020001B3 RID: 435
		public enum TutorialAnimState
		{
			// Token: 0x040009EC RID: 2540
			Idle,
			// Token: 0x040009ED RID: 2541
			Start,
			// Token: 0x040009EE RID: 2542
			FirstFrame,
			// Token: 0x040009EF RID: 2543
			Playing
		}
	}
}
