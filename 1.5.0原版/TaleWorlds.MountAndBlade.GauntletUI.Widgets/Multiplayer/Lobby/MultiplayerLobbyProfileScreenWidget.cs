using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000AA RID: 170
	public class MultiplayerLobbyProfileScreenWidget : Widget
	{
		// Token: 0x060008F6 RID: 2294 RVA: 0x00019AF4 File Offset: 0x00017CF4
		public MultiplayerLobbyProfileScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00019B00 File Offset: 0x00017D00
		public void LobbyStateChanged(bool isSearchRequested, bool isSearching, bool isMatchmakingEnabled, bool isCustomBattleEnabled, bool isPartyLeader, bool isInParty)
		{
			this.FindGameButton.IsEnabled = (!this.HasUnofficialModulesLoaded && isMatchmakingEnabled && !isSearchRequested && (isPartyLeader || !isInParty));
			this.FindGameButton.IsVisible = (!this.HasUnofficialModulesLoaded && !isSearching);
			this.SelectionInfo.IsEnabled = (!this.HasUnofficialModulesLoaded && isMatchmakingEnabled);
			this.SelectionInfo.IsVisible = (!this.HasUnofficialModulesLoaded && !isSearching);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00019B81 File Offset: 0x00017D81
		private void OnSubpageIndexChange()
		{
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00019B83 File Offset: 0x00017D83
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x00019B8B File Offset: 0x00017D8B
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

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00019BAF File Offset: 0x00017DAF
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x00019BB7 File Offset: 0x00017DB7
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

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00019BD5 File Offset: 0x00017DD5
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x00019BDD File Offset: 0x00017DDD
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

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00019BFB File Offset: 0x00017DFB
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x00019C03 File Offset: 0x00017E03
		[Editor(false)]
		public bool HasUnofficialModulesLoaded
		{
			get
			{
				return this._hasUnofficialModulesLoaded;
			}
			set
			{
				if (value != this._hasUnofficialModulesLoaded)
				{
					this._hasUnofficialModulesLoaded = value;
					base.OnPropertyChanged(value, "HasUnofficialModulesLoaded");
				}
			}
		}

		// Token: 0x0400040C RID: 1036
		private ButtonWidget _findGameButton;

		// Token: 0x0400040D RID: 1037
		private Widget _selectionInfo;

		// Token: 0x0400040E RID: 1038
		private int _selectedModeIndex;

		// Token: 0x0400040F RID: 1039
		private bool _hasUnofficialModulesLoaded;
	}
}
