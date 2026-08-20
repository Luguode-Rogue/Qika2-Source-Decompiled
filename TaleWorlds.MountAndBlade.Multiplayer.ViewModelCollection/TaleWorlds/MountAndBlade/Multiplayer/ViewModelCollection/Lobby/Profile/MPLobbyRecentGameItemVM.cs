using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Profile
{
	// Token: 0x0200003D RID: 61
	public class MPLobbyRecentGameItemVM : ViewModel
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00013688 File Offset: 0x00011888
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00013690 File Offset: 0x00011890
		public MatchHistoryData MatchInfo { get; private set; }

		// Token: 0x060005D9 RID: 1497 RVA: 0x00013699 File Offset: 0x00011899
		public MPLobbyRecentGameItemVM(Action<MPLobbyRecentGamePlayerItemVM> onActivatePlayerActions)
		{
			this._onActivatePlayerActions = onActivatePlayerActions;
			this.PlayersA = new MBBindingList<MPLobbyRecentGamePlayerItemVM>();
			this.PlayersB = new MBBindingList<MPLobbyRecentGamePlayerItemVM>();
			this.RefreshValues();
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x000136C4 File Offset: 0x000118C4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.LastSeenPlayersText = new TextObject("{=NJolh9ye}Recent Games", null).ToString();
			this.Seperator = new TextObject("{=4NaOKslb}-", null).ToString();
			this.PlayersA.ApplyActionOnAllItems(delegate(MPLobbyRecentGamePlayerItemVM x)
			{
				x.RefreshValues();
			});
			this.PlayersB.ApplyActionOnAllItems(delegate(MPLobbyRecentGamePlayerItemVM x)
			{
				x.RefreshValues();
			});
			this.AbandonedHint = new HintViewModel(new TextObject("{=eQPSEUml}Abandoned", null), null);
			this.WonHint = new HintViewModel(new TextObject("{=IS4SifJG}Won", null), null);
			this.LostHint = new HintViewModel(new TextObject("{=b2aqL7T2}Lost", null), null);
			if (this.MatchInfo != null)
			{
				this.FillFrom(this.MatchInfo);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000137B0 File Offset: 0x000119B0
		public void FillFrom(MatchHistoryData match)
		{
			this.MatchInfo = match;
			this.PlayersA.Clear();
			this.PlayersB.Clear();
			this.GameMode = GameTexts.FindText("str_multiplayer_official_game_type_name", match.GameType).ToString();
			this.PlayerResultIndex = ((match.WinnerTeam == -1) ? 0 : 1);
			this.CultureA = match.Faction1;
			this.FactionNameA = MPLobbyRecentGameItemVM.GetLocalizedCultureNameFromStringID(match.Faction1);
			this.ScoreA = match.AttackerScore.ToString();
			this.CultureB = match.Faction2;
			this.FactionNameB = MPLobbyRecentGameItemVM.GetLocalizedCultureNameFromStringID(match.Faction2);
			this.ScoreB = match.DefenderScore.ToString();
			this.MatchResultIndex = ((match.DefenderScore == match.AttackerScore) ? 0 : ((match.DefenderScore > match.AttackerScore) ? 2 : 1));
			this.Date = LocalizedTextManager.GetDateFormattedByLanguage(BannerlordConfig.Language, match.MatchDate);
			foreach (PlayerInfo playerInfo in match.Players)
			{
				PlayerId playerId = PlayerId.FromString(playerInfo.PlayerId);
				if (!MultiplayerPlayerHelper.IsBlocked(playerId))
				{
					MPLobbyRecentGamePlayerItemVM item = new MPLobbyRecentGamePlayerItemVM(playerId, match, this._onActivatePlayerActions);
					if (match.WinnerTeam != -1 && playerId == NetworkMain.GameClient.PlayerID)
					{
						this.PlayerResultIndex = ((playerInfo.TeamNo == match.WinnerTeam) ? 1 : 2);
					}
					if (playerInfo.TeamNo == 1)
					{
						this.PlayersA.Add(item);
					}
					else
					{
						this.PlayersB.Add(item);
					}
				}
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001396C File Offset: 0x00011B6C
		public void OnFriendListUpdated(bool forceUpdate = false)
		{
			foreach (MPLobbyRecentGamePlayerItemVM mplobbyRecentGamePlayerItemVM in this.PlayersA)
			{
				mplobbyRecentGamePlayerItemVM.UpdateNameAndAvatar(forceUpdate);
			}
			foreach (MPLobbyRecentGamePlayerItemVM mplobbyRecentGamePlayerItemVM2 in this.PlayersB)
			{
				mplobbyRecentGamePlayerItemVM2.UpdateNameAndAvatar(forceUpdate);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x000139F4 File Offset: 0x00011BF4
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x000139FC File Offset: 0x00011BFC
		[DataSourceProperty]
		public string LastSeenPlayersText
		{
			get
			{
				return this._lastSeenPlayersText;
			}
			set
			{
				if (value != this._lastSeenPlayersText)
				{
					this._lastSeenPlayersText = value;
					base.OnPropertyChangedWithValue<string>(value, "LastSeenPlayersText");
				}
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00013A1F File Offset: 0x00011C1F
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00013A27 File Offset: 0x00011C27
		[DataSourceProperty]
		public MBBindingList<MPLobbyRecentGamePlayerItemVM> PlayersA
		{
			get
			{
				return this._playersA;
			}
			set
			{
				if (value != this._playersA)
				{
					this._playersA = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyRecentGamePlayerItemVM>>(value, "PlayersA");
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00013A45 File Offset: 0x00011C45
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00013A4D File Offset: 0x00011C4D
		[DataSourceProperty]
		public MBBindingList<MPLobbyRecentGamePlayerItemVM> PlayersB
		{
			get
			{
				return this._playersB;
			}
			set
			{
				if (value != this._playersB)
				{
					this._playersB = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyRecentGamePlayerItemVM>>(value, "PlayersB");
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00013A6B File Offset: 0x00011C6B
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00013A73 File Offset: 0x00011C73
		[DataSourceProperty]
		public string CultureA
		{
			get
			{
				return this._cultureA;
			}
			set
			{
				if (value != this._cultureA)
				{
					this._cultureA = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureA");
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00013A96 File Offset: 0x00011C96
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00013A9E File Offset: 0x00011C9E
		[DataSourceProperty]
		public string CultureB
		{
			get
			{
				return this._cultureB;
			}
			set
			{
				if (value != this._cultureB)
				{
					this._cultureB = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureB");
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00013AC1 File Offset: 0x00011CC1
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00013AC9 File Offset: 0x00011CC9
		[DataSourceProperty]
		public string FactionNameA
		{
			get
			{
				return this._factionNameA;
			}
			set
			{
				if (value != this._factionNameA)
				{
					this._factionNameA = value;
					base.OnPropertyChangedWithValue<string>(value, "FactionNameA");
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00013AEC File Offset: 0x00011CEC
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00013AF4 File Offset: 0x00011CF4
		[DataSourceProperty]
		public string FactionNameB
		{
			get
			{
				return this._factionNameB;
			}
			set
			{
				if (value != this._factionNameB)
				{
					this._factionNameB = value;
					base.OnPropertyChangedWithValue<string>(value, "FactionNameB");
				}
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00013B17 File Offset: 0x00011D17
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x00013B1F File Offset: 0x00011D1F
		[DataSourceProperty]
		public string ScoreA
		{
			get
			{
				return this._scoreA;
			}
			set
			{
				if (value != this._scoreA)
				{
					this._scoreA = value;
					base.OnPropertyChangedWithValue<string>(value, "ScoreA");
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00013B42 File Offset: 0x00011D42
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00013B4A File Offset: 0x00011D4A
		[DataSourceProperty]
		public string ScoreB
		{
			get
			{
				return this._scoreB;
			}
			set
			{
				if (value != this._scoreB)
				{
					this._scoreB = value;
					base.OnPropertyChangedWithValue<string>(value, "ScoreB");
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00013B6D File Offset: 0x00011D6D
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00013B75 File Offset: 0x00011D75
		[DataSourceProperty]
		public string GameMode
		{
			get
			{
				return this._gameMode;
			}
			set
			{
				if (value != this._gameMode)
				{
					this._gameMode = value;
					base.OnPropertyChangedWithValue<string>(value, "GameMode");
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00013B98 File Offset: 0x00011D98
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x00013BA0 File Offset: 0x00011DA0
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

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00013BC3 File Offset: 0x00011DC3
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x00013BCB File Offset: 0x00011DCB
		[DataSourceProperty]
		public string Seperator
		{
			get
			{
				return this._seperator;
			}
			set
			{
				if (value != this._seperator)
				{
					this._seperator = value;
					base.OnPropertyChangedWithValue<string>(value, "Seperator");
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00013BEE File Offset: 0x00011DEE
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x00013BF6 File Offset: 0x00011DF6
		[DataSourceProperty]
		public int MatchResultIndex
		{
			get
			{
				return this._matchResultIndex;
			}
			set
			{
				if (value != this._matchResultIndex)
				{
					this._matchResultIndex = value;
					base.OnPropertyChangedWithValue(value, "MatchResultIndex");
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00013C14 File Offset: 0x00011E14
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x00013C1C File Offset: 0x00011E1C
		[DataSourceProperty]
		public int PlayerResultIndex
		{
			get
			{
				return this._playerResultIndex;
			}
			set
			{
				if (value != this._playerResultIndex)
				{
					this._playerResultIndex = value;
					base.OnPropertyChangedWithValue(value, "PlayerResultIndex");
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00013C3A File Offset: 0x00011E3A
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x00013C42 File Offset: 0x00011E42
		[DataSourceProperty]
		public HintViewModel AbandonedHint
		{
			get
			{
				return this._abandonedHint;
			}
			set
			{
				if (value != this._abandonedHint)
				{
					this._abandonedHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "AbandonedHint");
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00013C60 File Offset: 0x00011E60
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00013C68 File Offset: 0x00011E68
		[DataSourceProperty]
		public HintViewModel WonHint
		{
			get
			{
				return this._wonHint;
			}
			set
			{
				if (value != this._wonHint)
				{
					this._wonHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "WonHint");
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00013C86 File Offset: 0x00011E86
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00013C8E File Offset: 0x00011E8E
		[DataSourceProperty]
		public HintViewModel LostHint
		{
			get
			{
				return this._lostHint;
			}
			set
			{
				if (value != this._lostHint)
				{
					this._lostHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "LostHint");
				}
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00013CAC File Offset: 0x00011EAC
		private static string GetLocalizedCultureNameFromStringID(string cultureID)
		{
			if (cultureID == "sturgia")
			{
				return new TextObject("{=PjO7oY16}Sturgia", null).ToString();
			}
			if (cultureID == "vlandia")
			{
				return new TextObject("{=FjwRsf1C}Vlandia", null).ToString();
			}
			if (cultureID == "battania")
			{
				return new TextObject("{=0B27RrYJ}Battania", null).ToString();
			}
			if (cultureID == "empire")
			{
				return new TextObject("{=empirefaction}Empire", null).ToString();
			}
			if (cultureID == "khuzait")
			{
				return new TextObject("{=sZLd6VHi}Khuzait", null).ToString();
			}
			if (!(cultureID == "aserai"))
			{
				Debug.FailedAssert("Unidentified culture id: " + cultureID, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\Profile\\MPLobbyRecentGameItemVM.cs", "GetLocalizedCultureNameFromStringID", 384);
				return "";
			}
			return new TextObject("{=aseraifaction}Aserai", null).ToString();
		}

		// Token: 0x040002C5 RID: 709
		private readonly Action<MPLobbyRecentGamePlayerItemVM> _onActivatePlayerActions;

		// Token: 0x040002C6 RID: 710
		public MBBindingList<MPLobbyRecentGamePlayerItemVM> _playersA;

		// Token: 0x040002C7 RID: 711
		public MBBindingList<MPLobbyRecentGamePlayerItemVM> _playersB;

		// Token: 0x040002C8 RID: 712
		private string _lastSeenPlayersText;

		// Token: 0x040002C9 RID: 713
		private string _factionNameA;

		// Token: 0x040002CA RID: 714
		private string _factionNameB;

		// Token: 0x040002CB RID: 715
		private string _cultureA;

		// Token: 0x040002CC RID: 716
		private string _cultureB;

		// Token: 0x040002CD RID: 717
		private string _scoreA;

		// Token: 0x040002CE RID: 718
		private string _scoreB;

		// Token: 0x040002CF RID: 719
		private string _gameMode;

		// Token: 0x040002D0 RID: 720
		private string _date;

		// Token: 0x040002D1 RID: 721
		private string _seperator;

		// Token: 0x040002D2 RID: 722
		private int _playerResultIndex;

		// Token: 0x040002D3 RID: 723
		private int _matchResultIndex;

		// Token: 0x040002D4 RID: 724
		private HintViewModel _abandonedHint;

		// Token: 0x040002D5 RID: 725
		private HintViewModel _wonHint;

		// Token: 0x040002D6 RID: 726
		private HintViewModel _lostHint;
	}
}
