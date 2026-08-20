using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Friend;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Matchmaking;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000AC RID: 172
	public class MultiplayerLobbyScreenWidget : Widget
	{
		// Token: 0x06000905 RID: 2309 RVA: 0x00019CB4 File Offset: 0x00017EB4
		public MultiplayerLobbyScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00019CC0 File Offset: 0x00017EC0
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this.IsLoggedIn)
			{
				foreach (TextureWidget textureWidget in base.GetAllChildrenOfTypeRecursive<TextureWidget>(null))
				{
					if (((textureWidget != null) ? textureWidget.TextureProvider : null) != null && !textureWidget.SetForClearNextFrame)
					{
						textureWidget.OnClearTextureProvider();
					}
				}
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00019D38 File Offset: 0x00017F38
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.OnLobbyStateChanged();
				this._initialized = true;
			}
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00019D58 File Offset: 0x00017F58
		private void OnLoggedInChanged()
		{
			if (!this._isLoggedIn)
			{
				this._stateChangeLocked = true;
				this.IsSearchGameRequested = false;
				this.IsSearchingGame = false;
				this.IsCustomBattleEnabled = false;
				this.IsMatchmakingEnabled = false;
				this.IsPartyLeader = false;
				this.IsInParty = false;
				this._stateChangeLocked = false;
				this.OnLobbyStateChanged();
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00019DAC File Offset: 0x00017FAC
		private void OnLobbyStateChanged()
		{
			if (!this._stateChangeLocked)
			{
				this.MenuWidget.LobbyStateChanged(this.IsSearchGameRequested, this.IsSearchingGame, this.IsMatchmakingEnabled, this.IsCustomBattleEnabled, this.IsPartyLeader, this.IsInParty);
				this.HomeScreenWidget.LobbyStateChanged(this.IsSearchGameRequested, this.IsSearchingGame, this.IsMatchmakingEnabled, this.IsCustomBattleEnabled, this.IsPartyLeader, this.IsInParty);
				this.MatchmakingScreenWidget.LobbyStateChanged(this.IsSearchGameRequested, this.IsSearchingGame, this.IsMatchmakingEnabled, this.IsCustomBattleEnabled, this.IsPartyLeader, this.IsInParty);
				this.ProfileScreenWidget.LobbyStateChanged(this.IsSearchGameRequested, this.IsSearchingGame, this.IsMatchmakingEnabled, this.IsCustomBattleEnabled, this.IsPartyLeader, this.IsInParty);
			}
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00019E80 File Offset: 0x00018080
		private void HomeScreenWidgetPropertyChanged(PropertyOwnerObject owner, string property, bool value)
		{
			this.ToggleFriendListOnTabToggled(property, value);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00019E8A File Offset: 0x0001808A
		private void SocialScreenWidgetPropertyChanged(PropertyOwnerObject owner, string property, bool value)
		{
			this.ToggleFriendListOnTabToggled(property, value);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00019E94 File Offset: 0x00018094
		private void ToggleFriendListOnTabToggled(string property, bool value)
		{
			if (this.FriendsPanelWidget != null && property == "IsVisible")
			{
				bool flag = value;
				if (!flag)
				{
					MultiplayerLobbyHomeScreenWidget homeScreenWidget = this.HomeScreenWidget;
					if (homeScreenWidget == null || !homeScreenWidget.IsVisible)
					{
						MultiplayerLobbyProfileScreenWidget profileScreenWidget = this.ProfileScreenWidget;
						if (profileScreenWidget == null || !profileScreenWidget.IsVisible)
						{
							goto IL_44;
						}
					}
					flag = true;
				}
				IL_44:
				this.FriendsPanelWidget.IsForcedOpen = flag;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00019EF1 File Offset: 0x000180F1
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00019EF9 File Offset: 0x000180F9
		[Editor(false)]
		public bool IsLoggedIn
		{
			get
			{
				return this._isLoggedIn;
			}
			set
			{
				if (value != this._isLoggedIn)
				{
					this._isLoggedIn = value;
					base.OnPropertyChanged(value, "IsLoggedIn");
					this.OnLoggedInChanged();
				}
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00019F1D File Offset: 0x0001811D
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x00019F25 File Offset: 0x00018125
		[Editor(false)]
		public bool IsSearchGameRequested
		{
			get
			{
				return this._isSearchGameRequested;
			}
			set
			{
				if (this._isSearchGameRequested != value)
				{
					this._isSearchGameRequested = value;
					base.OnPropertyChanged(value, "IsSearchGameRequested");
					this.OnLobbyStateChanged();
				}
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00019F49 File Offset: 0x00018149
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x00019F51 File Offset: 0x00018151
		[Editor(false)]
		public bool IsSearchingGame
		{
			get
			{
				return this._isSearchingGame;
			}
			set
			{
				if (this._isSearchingGame != value)
				{
					this._isSearchingGame = value;
					base.OnPropertyChanged(value, "IsSearchingGame");
					this.OnLobbyStateChanged();
				}
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00019F75 File Offset: 0x00018175
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x00019F7D File Offset: 0x0001817D
		[Editor(false)]
		public bool IsCustomBattleEnabled
		{
			get
			{
				return this._isCustomBattleEnabled;
			}
			set
			{
				if (this._isCustomBattleEnabled != value)
				{
					this._isCustomBattleEnabled = value;
					base.OnPropertyChanged(value, "IsCustomBattleEnabled");
					this.OnLobbyStateChanged();
				}
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00019FA1 File Offset: 0x000181A1
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x00019FA9 File Offset: 0x000181A9
		[Editor(false)]
		public bool IsMatchmakingEnabled
		{
			get
			{
				return this._isMatchmakingEnabled;
			}
			set
			{
				if (this._isMatchmakingEnabled != value)
				{
					this._isMatchmakingEnabled = value;
					base.OnPropertyChanged(value, "IsMatchmakingEnabled");
					this.OnLobbyStateChanged();
				}
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00019FCD File Offset: 0x000181CD
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x00019FD5 File Offset: 0x000181D5
		[Editor(false)]
		public bool IsPartyLeader
		{
			get
			{
				return this._isPartyLeader;
			}
			set
			{
				if (this._isPartyLeader != value)
				{
					this._isPartyLeader = value;
					base.OnPropertyChanged(value, "IsPartyLeader");
					this.OnLobbyStateChanged();
				}
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x00019FF9 File Offset: 0x000181F9
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0001A001 File Offset: 0x00018201
		[Editor(false)]
		public bool IsInParty
		{
			get
			{
				return this._isInParty;
			}
			set
			{
				if (this._isInParty != value)
				{
					this._isInParty = value;
					base.OnPropertyChanged(value, "IsInParty");
					this.OnLobbyStateChanged();
				}
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0001A025 File Offset: 0x00018225
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0001A02D File Offset: 0x0001822D
		[Editor(false)]
		public MultiplayerLobbyMenuWidget MenuWidget
		{
			get
			{
				return this._menuWidget;
			}
			set
			{
				if (this._menuWidget != value)
				{
					this._menuWidget = value;
					base.OnPropertyChanged<MultiplayerLobbyMenuWidget>(value, "MenuWidget");
				}
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0001A04B File Offset: 0x0001824B
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0001A054 File Offset: 0x00018254
		[Editor(false)]
		public MultiplayerLobbyHomeScreenWidget HomeScreenWidget
		{
			get
			{
				return this._homeScreenWidget;
			}
			set
			{
				if (this._homeScreenWidget != value)
				{
					if (this._homeScreenWidget != null)
					{
						this._homeScreenWidget.boolPropertyChanged -= this.HomeScreenWidgetPropertyChanged;
					}
					this._homeScreenWidget = value;
					if (this._homeScreenWidget != null)
					{
						this._homeScreenWidget.boolPropertyChanged += this.HomeScreenWidgetPropertyChanged;
					}
					base.OnPropertyChanged<MultiplayerLobbyHomeScreenWidget>(value, "HomeScreenWidget");
				}
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0001A0BB File Offset: 0x000182BB
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x0001A0C3 File Offset: 0x000182C3
		[Editor(false)]
		public MultiplayerLobbyMatchmakingScreenWidget MatchmakingScreenWidget
		{
			get
			{
				return this._matchmakingScreenWidget;
			}
			set
			{
				if (this._matchmakingScreenWidget != value)
				{
					this._matchmakingScreenWidget = value;
					base.OnPropertyChanged<MultiplayerLobbyMatchmakingScreenWidget>(value, "MatchmakingScreenWidget");
				}
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0001A0E1 File Offset: 0x000182E1
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0001A0EC File Offset: 0x000182EC
		[Editor(false)]
		public MultiplayerLobbyProfileScreenWidget ProfileScreenWidget
		{
			get
			{
				return this._profileScreenWidget;
			}
			set
			{
				if (this._profileScreenWidget != value)
				{
					if (this._profileScreenWidget != null)
					{
						this._profileScreenWidget.boolPropertyChanged -= this.SocialScreenWidgetPropertyChanged;
					}
					this._profileScreenWidget = value;
					if (this._profileScreenWidget != null)
					{
						this._profileScreenWidget.boolPropertyChanged += this.SocialScreenWidgetPropertyChanged;
					}
					base.OnPropertyChanged<MultiplayerLobbyProfileScreenWidget>(value, "ProfileScreenWidget");
				}
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0001A153 File Offset: 0x00018353
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x0001A15B File Offset: 0x0001835B
		[Editor(false)]
		public MultiplayerLobbyFriendsPanelWidget FriendsPanelWidget
		{
			get
			{
				return this._friendsPanelWidget;
			}
			set
			{
				if (this._friendsPanelWidget != value)
				{
					this._friendsPanelWidget = value;
					base.OnPropertyChanged<MultiplayerLobbyFriendsPanelWidget>(value, "FriendsPanelWidget");
				}
			}
		}

		// Token: 0x04000412 RID: 1042
		private bool _initialized;

		// Token: 0x04000413 RID: 1043
		private bool _stateChangeLocked;

		// Token: 0x04000414 RID: 1044
		private bool _isLoggedIn;

		// Token: 0x04000415 RID: 1045
		private bool _isSearchGameRequested;

		// Token: 0x04000416 RID: 1046
		private bool _isSearchingGame;

		// Token: 0x04000417 RID: 1047
		private bool _isMatchmakingEnabled;

		// Token: 0x04000418 RID: 1048
		private bool _isPartyLeader;

		// Token: 0x04000419 RID: 1049
		private bool _isInParty;

		// Token: 0x0400041A RID: 1050
		private bool _isCustomBattleEnabled;

		// Token: 0x0400041B RID: 1051
		private MultiplayerLobbyMenuWidget _menuWidget;

		// Token: 0x0400041C RID: 1052
		private MultiplayerLobbyHomeScreenWidget _homeScreenWidget;

		// Token: 0x0400041D RID: 1053
		private MultiplayerLobbyMatchmakingScreenWidget _matchmakingScreenWidget;

		// Token: 0x0400041E RID: 1054
		private MultiplayerLobbyFriendsPanelWidget _friendsPanelWidget;

		// Token: 0x0400041F RID: 1055
		private MultiplayerLobbyProfileScreenWidget _profileScreenWidget;
	}
}
