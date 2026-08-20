using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Matchmaking
{
	// Token: 0x020000AE RID: 174
	public class MultiplayerLobbyMatchmakingScreenWidget : Widget
	{
		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0001A22F File Offset: 0x0001842F
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x0001A237 File Offset: 0x00018437
		public MultiplayerLobbyCustomServerScreenWidget CustomServerParentWidget { get; set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001A240 File Offset: 0x00018440
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0001A248 File Offset: 0x00018448
		public MultiplayerLobbyCustomServerScreenWidget PremadeMatchesParentWidget { get; set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0001A251 File Offset: 0x00018451
		private MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages _selectedMode
		{
			get
			{
				return (MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages)this.SelectedModeIndex;
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0001A259 File Offset: 0x00018459
		public MultiplayerLobbyMatchmakingScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0001A264 File Offset: 0x00018464
		public void LobbyStateChanged(bool isSearchRequested, bool isSearching, bool isMatchmakingEnabled, bool isCustomBattleEnabled, bool isPartyLeader, bool isInParty)
		{
			this._latestIsSearchRequested = isSearchRequested;
			this._latestIsSearching = isSearching;
			this._latestIsMatchmakingEnabled = isMatchmakingEnabled;
			this._latestIsCustomBattleEnabled = isCustomBattleEnabled;
			this._latestIsPartyLeader = isPartyLeader;
			this._latestIsInParty = isInParty;
			if (this.CustomServerParentWidget != null)
			{
				this.CustomServerParentWidget.IsInParty = isInParty;
				this.CustomServerParentWidget.IsPartyLeader = isPartyLeader;
			}
			if (this.PremadeMatchesParentWidget != null)
			{
				this.PremadeMatchesParentWidget.IsInParty = isInParty;
				this.PremadeMatchesParentWidget.IsPartyLeader = isPartyLeader;
			}
			this.UpdateStates();
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0001A2E8 File Offset: 0x000184E8
		private void UpdateStates()
		{
			this.FindGameButton.IsEnabled = (((this._selectedMode != MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages.CustomGame && this._latestIsMatchmakingEnabled && this.IsMatchFindPossible) || (this._selectedMode == MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages.CustomGame && this.IsCustomGameFindEnabled)) && (this._latestIsPartyLeader || !this._latestIsInParty) && !this._latestIsSearchRequested);
			this.FindGameButton.IsVisible = (!this._latestIsSearching && ((this._latestIsCustomBattleEnabled && this._selectedMode == MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages.CustomGame) || (this._latestIsMatchmakingEnabled && this._selectedMode == MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages.QuickPlay)));
			this.SelectionInfo.IsEnabled = this._latestIsMatchmakingEnabled;
			this.SelectionInfo.IsVisible = (!this._latestIsSearching && !this._latestIsCustomBattleEnabled);
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0001A3B4 File Offset: 0x000185B4
		private void OnSubpageIndexChange()
		{
			this.FindGameButton.IsVisible = (!this._latestIsSearching && ((this._latestIsCustomBattleEnabled && this._selectedMode == MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages.CustomGame) || (this._latestIsMatchmakingEnabled && this._selectedMode == MultiplayerLobbyMatchmakingScreenWidget.MatchmakingSubPages.QuickPlay)));
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0001A3F4 File Offset: 0x000185F4
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x0001A3FC File Offset: 0x000185FC
		[Editor(false)]
		public bool IsMatchFindPossible
		{
			get
			{
				return this._isMatchFindPossible;
			}
			set
			{
				if (this._isMatchFindPossible != value)
				{
					this._isMatchFindPossible = value;
					base.OnPropertyChanged(value, "IsMatchFindPossible");
					this.UpdateStates();
				}
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0001A420 File Offset: 0x00018620
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x0001A428 File Offset: 0x00018628
		[Editor(false)]
		public bool IsCustomGameFindEnabled
		{
			get
			{
				return this._isCustomGameFindEnabled;
			}
			set
			{
				if (this._isCustomGameFindEnabled != value)
				{
					this._isCustomGameFindEnabled = value;
					base.OnPropertyChanged(value, "IsCustomGameFindEnabled");
					this.UpdateStates();
				}
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0001A44C File Offset: 0x0001864C
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x0001A454 File Offset: 0x00018654
		[Editor(false)]
		public int SelectedModeIndex
		{
			get
			{
				return this._selectedModeIndex;
			}
			set
			{
				if (this._selectedModeIndex != value)
				{
					this._selectedModeIndex = value;
					base.OnPropertyChanged(value, "SelectedModeIndex");
					this.OnSubpageIndexChange();
				}
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0001A478 File Offset: 0x00018678
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x0001A480 File Offset: 0x00018680
		[Editor(false)]
		public ButtonWidget FindGameButton
		{
			get
			{
				return this._findGameButton;
			}
			set
			{
				if (this._findGameButton != value)
				{
					this._findGameButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "FindGameButton");
				}
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0001A49E File Offset: 0x0001869E
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x0001A4A6 File Offset: 0x000186A6
		[Editor(false)]
		public Widget SelectionInfo
		{
			get
			{
				return this._selectionInfo;
			}
			set
			{
				if (this._selectionInfo != value)
				{
					this._selectionInfo = value;
					base.OnPropertyChanged<Widget>(value, "SelectionInfo");
				}
			}
		}

		// Token: 0x04000423 RID: 1059
		private bool _latestIsSearchRequested;

		// Token: 0x04000424 RID: 1060
		private bool _latestIsSearching;

		// Token: 0x04000425 RID: 1061
		private bool _latestIsMatchmakingEnabled;

		// Token: 0x04000426 RID: 1062
		private bool _latestIsCustomBattleEnabled;

		// Token: 0x04000427 RID: 1063
		private bool _latestIsPartyLeader;

		// Token: 0x04000428 RID: 1064
		private bool _latestIsInParty;

		// Token: 0x04000429 RID: 1065
		private ButtonWidget _findGameButton;

		// Token: 0x0400042A RID: 1066
		private Widget _selectionInfo;

		// Token: 0x0400042B RID: 1067
		private int _selectedModeIndex;

		// Token: 0x0400042C RID: 1068
		private bool _isMatchFindPossible;

		// Token: 0x0400042D RID: 1069
		private bool _isCustomGameFindEnabled;

		// Token: 0x020001B8 RID: 440
		private enum MatchmakingSubPages
		{
			// Token: 0x040009FA RID: 2554
			QuickPlay,
			// Token: 0x040009FB RID: 2555
			CustomGame,
			// Token: 0x040009FC RID: 2556
			CustomGameList,
			// Token: 0x040009FD RID: 2557
			PremadeMatchList,
			// Token: 0x040009FE RID: 2558
			Default
		}
	}
}
