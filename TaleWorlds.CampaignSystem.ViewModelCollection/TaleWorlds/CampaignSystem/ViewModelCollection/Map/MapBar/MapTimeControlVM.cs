using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar
{
	// Token: 0x02000065 RID: 101
	public class MapTimeControlVM : ViewModel
	{
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00022964 File Offset: 0x00020B64
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x0002296C File Offset: 0x00020B6C
		public bool IsInBattleSimulation { get; set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x00022975 File Offset: 0x00020B75
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x0002297D File Offset: 0x00020B7D
		public bool IsInRecruitment { get; set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00022986 File Offset: 0x00020B86
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x0002298E File Offset: 0x00020B8E
		public bool IsEncyclopediaOpen { get; set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00022997 File Offset: 0x00020B97
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x0002299F File Offset: 0x00020B9F
		public bool IsInArmyManagement { get; set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x000229A8 File Offset: 0x00020BA8
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x000229B0 File Offset: 0x00020BB0
		public bool IsInTownManagement { get; set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x000229B9 File Offset: 0x00020BB9
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x000229C1 File Offset: 0x00020BC1
		public bool IsInHideoutTroopManage { get; set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x000229CA File Offset: 0x00020BCA
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x000229D2 File Offset: 0x00020BD2
		public bool IsInMap { get; set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x000229DB File Offset: 0x00020BDB
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x000229E3 File Offset: 0x00020BE3
		public bool IsInCampaignOptions { get; set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x000229EC File Offset: 0x00020BEC
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x000229F4 File Offset: 0x00020BF4
		public bool IsEscapeMenuOpened { get; set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x000229FD File Offset: 0x00020BFD
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x00022A05 File Offset: 0x00020C05
		public bool IsMarriageOfferPopupActive { get; set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00022A0E File Offset: 0x00020C0E
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x00022A16 File Offset: 0x00020C16
		public bool IsHeirSelectionPopupActive { get; set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00022A1F File Offset: 0x00020C1F
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x00022A27 File Offset: 0x00020C27
		public bool IsMapCheatsActive { get; set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00022A30 File Offset: 0x00020C30
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00022A38 File Offset: 0x00020C38
		public bool IsMapIncidentActive { get; set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00022A41 File Offset: 0x00020C41
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x00022A49 File Offset: 0x00020C49
		public bool IsOverlayContextMenuEnabled { get; set; }

		// Token: 0x06000717 RID: 1815 RVA: 0x00022A54 File Offset: 0x00020C54
		public MapTimeControlVM(Func<MapBarShortcuts> getMapBarShortcuts, Action onTimeFlowStateChange, Action onCameraResetted)
		{
			this._onTimeFlowStateChange = onTimeFlowStateChange;
			this._getMapBarShortcuts = getMapBarShortcuts;
			this._onCameraReset = onCameraResetted;
			this.IsCenterPanelEnabled = false;
			this._lastSetDate = CampaignTime.Zero;
			this.PlayHint = new BasicTooltipViewModel();
			this.FastForwardHint = new BasicTooltipViewModel();
			this.PauseHint = new BasicTooltipViewModel();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			CampaignEvents.OnSaveStartedEvent.AddNonSerializedListener(this, new Action(this.OnSaveStarted));
			CampaignEvents.OnSaveOverEvent.AddNonSerializedListener(this, new Action<bool, string>(this.OnSaveOver));
			this.RefreshValues();
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00022B0C File Offset: 0x00020D0C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this._shortcuts = this._getMapBarShortcuts();
			if (Input.IsGamepadActive)
			{
				this.PlayHint.SetHintCallback(() => GameTexts.FindText("str_play", null).ToString());
				this.FastForwardHint.SetHintCallback(() => GameTexts.FindText("str_fast_forward", null).ToString());
				this.PauseHint.SetHintCallback(() => GameTexts.FindText("str_pause", null).ToString());
			}
			else
			{
				this.PlayHint.SetHintCallback(delegate
				{
					GameTexts.SetVariable("TEXT", GameTexts.FindText("str_play", null).ToString());
					GameTexts.SetVariable("HOTKEY", this._shortcuts.PlayHotkey);
					return GameTexts.FindText("str_hotkey_with_hint", null).ToString();
				});
				this.FastForwardHint.SetHintCallback(delegate
				{
					GameTexts.SetVariable("TEXT", GameTexts.FindText("str_fast_forward", null).ToString());
					GameTexts.SetVariable("HOTKEY", this._shortcuts.FastForwardHotkey);
					return GameTexts.FindText("str_hotkey_with_hint", null).ToString();
				});
				this.PauseHint.SetHintCallback(delegate
				{
					GameTexts.SetVariable("TEXT", GameTexts.FindText("str_pause", null).ToString());
					GameTexts.SetVariable("HOTKEY", this._shortcuts.PauseHotkey);
					return GameTexts.FindText("str_hotkey_with_hint", null).ToString();
				});
			}
			this.RefreshPausedText();
			this.Date = CampaignTime.Now.ToString();
			this._lastSetDate = CampaignTime.Now;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00022C2C File Offset: 0x00020E2C
		private void RefreshPausedText()
		{
			MobileParty mainParty = MobileParty.MainParty;
			if (mainParty == null)
			{
				Debug.FailedAssert("Main party is null when refreshing pause text", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem.ViewModelCollection\\Map\\MapBar\\MapTimeControlVM.cs", "RefreshPausedText", 107);
				this.PausedText = GameTexts.FindText("str_paused_capital", null).ToString();
				return;
			}
			if (this.IsCurrentlyPausedOnMap)
			{
				this.PausedText = GameTexts.FindText("str_paused_capital", null).ToString();
				return;
			}
			if (!MobileParty.MainParty.IsTransitionInProgress)
			{
				this.PausedText = string.Empty;
				return;
			}
			if (mainParty.IsCurrentlyAtSea)
			{
				this.PausedText = new TextObject("{=g1op0Thi}DISEMBARKING", null).ToString();
				return;
			}
			this.PausedText = new TextObject("{=Lt0PzKHN}EMBARKING", null).ToString();
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00022CDC File Offset: 0x00020EDC
		public override void OnFinalize()
		{
			base.OnFinalize();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Remove(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			this._onTimeFlowStateChange = null;
			this._getMapBarShortcuts = null;
			this._onCameraReset = null;
			CampaignEvents.OnSaveStartedEvent.ClearListeners(this);
			CampaignEvents.OnSaveOverEvent.ClearListeners(this);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00022D3A File Offset: 0x00020F3A
		private void OnGamepadActiveStateChanged()
		{
			this.RefreshValues();
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00022D42 File Offset: 0x00020F42
		private void OnSaveStarted()
		{
			this._isSaving = true;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00022D4B File Offset: 0x00020F4B
		private void OnSaveOver(bool wasSuccessful, string saveName)
		{
			this._isSaving = false;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00022D54 File Offset: 0x00020F54
		public void Tick()
		{
			this.TimeFlowState = (int)Campaign.Current.GetSimplifiedTimeControlMode();
			this.IsCurrentlyPausedOnMap = ((this.TimeFlowState == 0 || this.TimeFlowState == 6) && this.IsCenterPanelEnabled && !this.IsEscapeMenuOpened && !this._isSaving);
			this.IsCenterPanelEnabled = (!this.IsInBattleSimulation && !this.IsInRecruitment && !this.IsEncyclopediaOpen && !this.IsInTownManagement && !this.IsInArmyManagement && this.IsInMap && !this.IsInCampaignOptions && !this.IsInHideoutTroopManage && !this.IsMarriageOfferPopupActive && !this.IsHeirSelectionPopupActive && !this.IsMapCheatsActive && !this.IsMapIncidentActive && !this.IsOverlayContextMenuEnabled);
			if (MobileParty.MainParty.IsTransitionInProgress != this._mainPartyPreviousTransitioning)
			{
				this._mainPartyPreviousTransitioning = MobileParty.MainParty.IsTransitionInProgress;
				this.RefreshPausedText();
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00022E40 File Offset: 0x00021040
		public void Refresh()
		{
			if (!this._lastSetDate.StringSameAs(CampaignTime.Now))
			{
				this.Date = CampaignTime.Now.ToString();
				this._lastSetDate = CampaignTime.Now;
			}
			this.Time = CampaignTime.Now.ToHours % (double)CampaignTime.HoursInDay;
			this.TimeOfDayHint = new BasicTooltipViewModel(() => CampaignUIHelper.GetTimeOfDayAndResetCameraTooltip());
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00022EC7 File Offset: 0x000210C7
		private void SetTimeSpeed(int speed)
		{
			Campaign.Current.SetTimeSpeed(speed);
			this._onTimeFlowStateChange();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00022EE0 File Offset: 0x000210E0
		public void ExecuteTimeControlChange(int selectedTimeSpeed)
		{
			if (Campaign.Current.CurrentMenuContext == null || (Campaign.Current.CurrentMenuContext.GameMenu.IsWaitActive && !Campaign.Current.TimeControlModeLock))
			{
				int num = selectedTimeSpeed;
				if (this._timeFlowState == 3 && num == 2)
				{
					num = 4;
				}
				else if (this._timeFlowState == 4 && num == 1)
				{
					num = 3;
				}
				else if (this._timeFlowState == 2 && num == 0)
				{
					num = 6;
				}
				if (num != this._timeFlowState)
				{
					this.TimeFlowState = num;
					this.SetTimeSpeed(selectedTimeSpeed);
				}
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00022F64 File Offset: 0x00021164
		public void ExecuteResetCamera()
		{
			this._onCameraReset();
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00022F71 File Offset: 0x00021171
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00022F79 File Offset: 0x00021179
		[DataSourceProperty]
		public BasicTooltipViewModel TimeOfDayHint
		{
			get
			{
				return this._timeOfDayHint;
			}
			set
			{
				if (value != this._timeOfDayHint)
				{
					this._timeOfDayHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "TimeOfDayHint");
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00022F97 File Offset: 0x00021197
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x00022F9F File Offset: 0x0002119F
		[DataSourceProperty]
		public bool IsCurrentlyPausedOnMap
		{
			get
			{
				return this._isCurrentlyPausedOnMap;
			}
			set
			{
				if (value != this._isCurrentlyPausedOnMap)
				{
					this._isCurrentlyPausedOnMap = value;
					base.OnPropertyChangedWithValue(value, "IsCurrentlyPausedOnMap");
					this.RefreshPausedText();
				}
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00022FC3 File Offset: 0x000211C3
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x00022FCB File Offset: 0x000211CB
		[DataSourceProperty]
		public bool IsCenterPanelEnabled
		{
			get
			{
				return this._isCenterPanelEnabled;
			}
			set
			{
				if (value != this._isCenterPanelEnabled)
				{
					this._isCenterPanelEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsCenterPanelEnabled");
				}
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00022FE9 File Offset: 0x000211E9
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x00022FF1 File Offset: 0x000211F1
		[DataSourceProperty]
		public double Time
		{
			get
			{
				return this._time;
			}
			set
			{
				if (this._time != value)
				{
					this._time = value;
					base.OnPropertyChangedWithValue(value, "Time");
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0002300F File Offset: 0x0002120F
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x00023017 File Offset: 0x00021217
		[DataSourceProperty]
		public string PausedText
		{
			get
			{
				return this._pausedText;
			}
			set
			{
				if (this._pausedText != value)
				{
					this._pausedText = value;
					base.OnPropertyChangedWithValue<string>(value, "PausedText");
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0002303A File Offset: 0x0002123A
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x00023042 File Offset: 0x00021242
		[DataSourceProperty]
		public string Date
		{
			get
			{
				return this._date;
			}
			set
			{
				if (value != this._date)
				{
					this._date = value;
					base.OnPropertyChangedWithValue<string>(value, "Date");
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00023065 File Offset: 0x00021265
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x0002306D File Offset: 0x0002126D
		[DataSourceProperty]
		public int TimeFlowState
		{
			get
			{
				return this._timeFlowState;
			}
			set
			{
				if (value != this._timeFlowState)
				{
					this._timeFlowState = value;
					base.OnPropertyChangedWithValue(value, "TimeFlowState");
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0002308B File Offset: 0x0002128B
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00023093 File Offset: 0x00021293
		[DataSourceProperty]
		public BasicTooltipViewModel PauseHint
		{
			get
			{
				return this._pauseHint;
			}
			set
			{
				if (value != this._pauseHint)
				{
					this._pauseHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "PauseHint");
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x000230B1 File Offset: 0x000212B1
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x000230B9 File Offset: 0x000212B9
		[DataSourceProperty]
		public BasicTooltipViewModel PlayHint
		{
			get
			{
				return this._playHint;
			}
			set
			{
				if (value != this._playHint)
				{
					this._playHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "PlayHint");
				}
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x000230D7 File Offset: 0x000212D7
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x000230DF File Offset: 0x000212DF
		[DataSourceProperty]
		public BasicTooltipViewModel FastForwardHint
		{
			get
			{
				return this._fastForwardHint;
			}
			set
			{
				if (value != this._fastForwardHint)
				{
					this._fastForwardHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "FastForwardHint");
				}
			}
		}

		// Token: 0x0400030B RID: 779
		private bool _mainPartyPreviousTransitioning;

		// Token: 0x0400030C RID: 780
		private Action _onTimeFlowStateChange;

		// Token: 0x0400030D RID: 781
		private Func<MapBarShortcuts> _getMapBarShortcuts;

		// Token: 0x0400030E RID: 782
		private MapBarShortcuts _shortcuts;

		// Token: 0x0400030F RID: 783
		private Action _onCameraReset;

		// Token: 0x04000310 RID: 784
		private CampaignTime _lastSetDate;

		// Token: 0x04000311 RID: 785
		private bool _isSaving;

		// Token: 0x04000312 RID: 786
		private int _timeFlowState = -1;

		// Token: 0x04000313 RID: 787
		private double _time;

		// Token: 0x04000314 RID: 788
		private string _date;

		// Token: 0x04000315 RID: 789
		private string _pausedText;

		// Token: 0x04000316 RID: 790
		private bool _isCurrentlyPausedOnMap;

		// Token: 0x04000317 RID: 791
		private bool _isCenterPanelEnabled;

		// Token: 0x04000318 RID: 792
		private BasicTooltipViewModel _pauseHint;

		// Token: 0x04000319 RID: 793
		private BasicTooltipViewModel _playHint;

		// Token: 0x0400031A RID: 794
		private BasicTooltipViewModel _fastForwardHint;

		// Token: 0x0400031B RID: 795
		private BasicTooltipViewModel _timeOfDayHint;
	}
}
