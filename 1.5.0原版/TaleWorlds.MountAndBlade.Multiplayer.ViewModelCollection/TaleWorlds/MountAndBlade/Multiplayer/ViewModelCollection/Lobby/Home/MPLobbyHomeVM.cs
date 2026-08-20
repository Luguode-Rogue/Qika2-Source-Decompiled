using System;
using TaleWorlds.Library;
using TaleWorlds.Library.NewsManager;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Home
{
	// Token: 0x0200004F RID: 79
	public class MPLobbyHomeVM : ViewModel
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060006EA RID: 1770 RVA: 0x000161F4 File Offset: 0x000143F4
		// (remove) Token: 0x060006EB RID: 1771 RVA: 0x0001622C File Offset: 0x0001442C
		public event Action OnFindGameRequested;

		// Token: 0x060006EC RID: 1772 RVA: 0x00016264 File Offset: 0x00014464
		public MPLobbyHomeVM(NewsManager newsManager, Action<MPLobbyVM.LobbyPage> onChangePageRequest)
		{
			this._onChangePageRequest = onChangePageRequest;
			this.HasUnofficialModulesLoaded = NetworkMain.GameClient.HasUnofficialModulesLoaded;
			this.Player = new MPLobbyPlayerBaseVM(NetworkMain.GameClient.PlayerID, "", null, null);
			this.News = new MPNewsVM(newsManager);
			this.IsNewsAvailable = true;
			this.Announcements = new MPAnnouncementsVM(this.IsNewsAvailable ? new float?(30f) : null);
			this.RefreshValues();
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000162EC File Offset: 0x000144EC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.FindGameText = new TextObject("{=yA45PqFc}FIND GAME", null).ToString();
			this.MatchFindNotPossibleText = new TextObject("{=BrYUHFsg}CHOOSE GAME", null).ToString();
			this.OpenProfileText = new TextObject("{=aBCi76ig}Show More", null).ToString();
			this.Player.RefreshValues();
			this.News.RefreshValues();
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00016357 File Offset: 0x00014557
		public void OnTick(float dt)
		{
			this.Announcements.OnTick(dt);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00016365 File Offset: 0x00014565
		public void RefreshPlayerData(PlayerData playerData, bool updateRating = true)
		{
			this.Player.UpdateWith(playerData);
			if (updateRating)
			{
				this.Player.UpdateRating(new Action(this.OnRatingReceived));
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001638D File Offset: 0x0001458D
		private void OnRatingReceived()
		{
			this.Player.RefreshSelectableGameTypes(true, new Action<string>(this.Player.UpdateDisplayedRankInfo), "");
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x000163B1 File Offset: 0x000145B1
		public void OnMatchSelectionChanged(string selectionInfo, bool isMatchFindPossible)
		{
			this.SelectionInfoText = selectionInfo;
			this.IsMatchFindPossible = isMatchFindPossible;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x000163C1 File Offset: 0x000145C1
		private void ExecuteFindGame()
		{
			if (this.IsMatchFindPossible)
			{
				Action onFindGameRequested = this.OnFindGameRequested;
				if (onFindGameRequested == null)
				{
					return;
				}
				onFindGameRequested();
				return;
			}
			else
			{
				Action<MPLobbyVM.LobbyPage> onChangePageRequest = this._onChangePageRequest;
				if (onChangePageRequest == null)
				{
					return;
				}
				onChangePageRequest(MPLobbyVM.LobbyPage.Matchmaking);
				return;
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000163ED File Offset: 0x000145ED
		private void ExecuteOpenMatchmaking()
		{
			Action<MPLobbyVM.LobbyPage> onChangePageRequest = this._onChangePageRequest;
			if (onChangePageRequest == null)
			{
				return;
			}
			onChangePageRequest(MPLobbyVM.LobbyPage.Matchmaking);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00016400 File Offset: 0x00014600
		private void ExecuteOpenProfile()
		{
			Action<MPLobbyVM.LobbyPage> onChangePageRequest = this._onChangePageRequest;
			if (onChangePageRequest == null)
			{
				return;
			}
			onChangePageRequest(MPLobbyVM.LobbyPage.Profile);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00016413 File Offset: 0x00014613
		public void OnClanInfoChanged()
		{
			this.Player.UpdateClanInfo();
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00016420 File Offset: 0x00014620
		public void OnPlayerNameUpdated(string playerName)
		{
			this.Player.UpdateNameAndAvatar(true);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001642E File Offset: 0x0001462E
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.News.OnFinalize();
			this.News = null;
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x00016448 File Offset: 0x00014648
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x00016450 File Offset: 0x00014650
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0001646E File Offset: 0x0001466E
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x00016476 File Offset: 0x00014676
		[DataSourceProperty]
		public bool IsMatchFindPossible
		{
			get
			{
				return this._isMatchFindPossible;
			}
			set
			{
				if (value != this._isMatchFindPossible)
				{
					this._isMatchFindPossible = value;
					base.OnPropertyChangedWithValue(value, "IsMatchFindPossible");
				}
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x00016494 File Offset: 0x00014694
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0001649C File Offset: 0x0001469C
		[DataSourceProperty]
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
					base.OnPropertyChangedWithValue(value, "HasUnofficialModulesLoaded");
				}
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x000164BA File Offset: 0x000146BA
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x000164C2 File Offset: 0x000146C2
		[DataSourceProperty]
		public bool IsNewsAvailable
		{
			get
			{
				return this._isNewsAvailable;
			}
			set
			{
				if (value != this._isNewsAvailable)
				{
					this._isNewsAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsNewsAvailable");
				}
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000164E0 File Offset: 0x000146E0
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x000164E8 File Offset: 0x000146E8
		[DataSourceProperty]
		public string FindGameText
		{
			get
			{
				return this._findGameText;
			}
			set
			{
				if (value != this._findGameText)
				{
					this._findGameText = value;
					base.OnPropertyChangedWithValue<string>(value, "FindGameText");
				}
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0001650B File Offset: 0x0001470B
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x00016513 File Offset: 0x00014713
		[DataSourceProperty]
		public string MatchFindNotPossibleText
		{
			get
			{
				return this._matchFindNotPossibleText;
			}
			set
			{
				if (value != this._matchFindNotPossibleText)
				{
					this._matchFindNotPossibleText = value;
					base.OnPropertyChangedWithValue<string>(value, "MatchFindNotPossibleText");
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00016536 File Offset: 0x00014736
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x0001653E File Offset: 0x0001473E
		[DataSourceProperty]
		public string SelectionInfoText
		{
			get
			{
				return this._selectionInfoText;
			}
			set
			{
				if (value != this._selectionInfoText)
				{
					this._selectionInfoText = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectionInfoText");
				}
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00016561 File Offset: 0x00014761
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00016569 File Offset: 0x00014769
		[DataSourceProperty]
		public string OpenProfileText
		{
			get
			{
				return this._openProfileText;
			}
			set
			{
				if (value != this._openProfileText)
				{
					this._openProfileText = value;
					base.OnPropertyChangedWithValue<string>(value, "OpenProfileText");
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0001658C File Offset: 0x0001478C
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00016594 File Offset: 0x00014794
		[DataSourceProperty]
		public MPLobbyPlayerBaseVM Player
		{
			get
			{
				return this._player;
			}
			set
			{
				if (value != this._player)
				{
					this._player = value;
					base.OnPropertyChangedWithValue<MPLobbyPlayerBaseVM>(value, "Player");
				}
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000165B2 File Offset: 0x000147B2
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x000165BA File Offset: 0x000147BA
		[DataSourceProperty]
		public MPNewsVM News
		{
			get
			{
				return this._news;
			}
			set
			{
				if (value != this._news)
				{
					this._news = value;
					base.OnPropertyChangedWithValue<MPNewsVM>(value, "News");
				}
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x000165D8 File Offset: 0x000147D8
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x000165E0 File Offset: 0x000147E0
		[DataSourceProperty]
		public MPAnnouncementsVM Announcements
		{
			get
			{
				return this._announcements;
			}
			set
			{
				if (value != this._announcements)
				{
					this._announcements = value;
					base.OnPropertyChangedWithValue<MPAnnouncementsVM>(value, "Announcements");
				}
			}
		}

		// Token: 0x0400033C RID: 828
		private const float _announcementUpdateIntervalInSeconds = 30f;

		// Token: 0x0400033D RID: 829
		private readonly Action<MPLobbyVM.LobbyPage> _onChangePageRequest;

		// Token: 0x0400033F RID: 831
		private bool _isEnabled;

		// Token: 0x04000340 RID: 832
		private bool _isMatchFindPossible;

		// Token: 0x04000341 RID: 833
		private bool _hasUnofficialModulesLoaded;

		// Token: 0x04000342 RID: 834
		private bool _isNewsAvailable;

		// Token: 0x04000343 RID: 835
		private string _findGameText;

		// Token: 0x04000344 RID: 836
		private string _matchFindNotPossibleText;

		// Token: 0x04000345 RID: 837
		private string _selectionInfoText;

		// Token: 0x04000346 RID: 838
		private string _openProfileText;

		// Token: 0x04000347 RID: 839
		private MPLobbyPlayerBaseVM _player;

		// Token: 0x04000348 RID: 840
		private MPNewsVM _news;

		// Token: 0x04000349 RID: 841
		private MPAnnouncementsVM _announcements;
	}
}
