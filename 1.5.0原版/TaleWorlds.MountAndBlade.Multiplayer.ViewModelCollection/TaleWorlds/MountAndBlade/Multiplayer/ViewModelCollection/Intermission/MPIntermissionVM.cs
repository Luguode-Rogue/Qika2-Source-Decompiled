using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Missions.Multiplayer;
using TaleWorlds.MountAndBlade.Multiplayer.NetworkComponents;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Intermission
{
	// Token: 0x02000090 RID: 144
	public class MPIntermissionVM : ViewModel
	{
		// Token: 0x06000DC1 RID: 3521 RVA: 0x0002A19C File Offset: 0x0002839C
		public MPIntermissionVM()
		{
			this.AvailableMaps = new MBBindingList<MPIntermissionMapItemVM>();
			this.AvailableCultures = new MBBindingList<MPIntermissionCultureItemVM>();
			this.RefreshValues();
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0002A220 File Offset: 0x00028420
		public override void RefreshValues()
		{
			this.QuitText = new TextObject("{=3sRdGQou}Leave", null).ToString();
			this.PlayersLabel = new TextObject("{=RfXJdNye}Players", null).ToString();
			this.MapVoteText = new TextObject("{=DraJ6bxq}Vote for the Next Map", null).ToString();
			this.CultureVoteText = new TextObject("{=oF27vprQ}Vote for the Next Culture", null).ToString();
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0002A288 File Offset: 0x00028488
		public void Tick()
		{
			if (!this._hasBaseNetworkComponentSet)
			{
				this._baseNetworkComponent = GameNetwork.GetNetworkComponent<BaseNetworkComponent>();
				if (this._baseNetworkComponent != null)
				{
					this._hasBaseNetworkComponentSet = true;
					BaseNetworkComponent baseNetworkComponent = this._baseNetworkComponent;
					baseNetworkComponent.OnIntermissionStateUpdated = (Action)Delegate.Combine(baseNetworkComponent.OnIntermissionStateUpdated, new Action(this.OnIntermissionStateUpdated));
					return;
				}
			}
			else if (this._baseNetworkComponent.ClientIntermissionState == MultiplayerIntermissionState.Idle)
			{
				this.NextGameStateTimerLabel = this._serverIdleLabelText.ToString();
				this.NextGameStateTimerValue = string.Empty;
				this.IsMissionTimerEnabled = false;
				this.IsEndGameTimerEnabled = false;
				this.IsNextMapInfoEnabled = false;
				this.IsMapVoteEnabled = false;
				this.IsCultureVoteEnabled = false;
				this.IsPlayerCountEnabled = false;
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0002A335 File Offset: 0x00028535
		public override void OnFinalize()
		{
			if (this._baseNetworkComponent != null)
			{
				BaseNetworkComponent baseNetworkComponent = this._baseNetworkComponent;
				baseNetworkComponent.OnIntermissionStateUpdated = (Action)Delegate.Remove(baseNetworkComponent.OnIntermissionStateUpdated, new Action(this.OnIntermissionStateUpdated));
			}
			MultiplayerIntermissionVotingManager.Instance.ClearItems();
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0002A370 File Offset: 0x00028570
		private void OnIntermissionStateUpdated()
		{
			this._currentIntermissionState = this._baseNetworkComponent.ClientIntermissionState;
			bool flag = true;
			if (this._currentIntermissionState == MultiplayerIntermissionState.CountingForMapVote)
			{
				int num = (int)this._baseNetworkComponent.CurrentIntermissionTimer;
				this.NextGameStateTimerLabel = this._voteLabelText.ToString();
				this.NextGameStateTimerValue = num.ToString();
				this.IsMissionTimerEnabled = true;
				this.IsEndGameTimerEnabled = false;
				this.IsNextMapInfoEnabled = false;
				this.IsCultureVoteEnabled = false;
				this.IsPlayerCountEnabled = true;
				flag = false;
				List<IntermissionVoteItem> mapVoteItems = MultiplayerIntermissionVotingManager.Instance.MapVoteItems;
				if (mapVoteItems.Count > 0)
				{
					this.IsMapVoteEnabled = true;
					using (List<IntermissionVoteItem>.Enumerator enumerator = mapVoteItems.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IntermissionVoteItem mapItem = enumerator.Current;
							if (this.AvailableMaps.FirstOrDefault((MPIntermissionMapItemVM m) => m.MapID == mapItem.Id) == null)
							{
								this.AvailableMaps.Add(new MPIntermissionMapItemVM(mapItem.Id, new Action<MPIntermissionMapItemVM>(this.OnPlayerVotedForMap)));
							}
							int voteCount = mapItem.VoteCount;
							this.AvailableMaps.First((MPIntermissionMapItemVM m) => m.MapID == mapItem.Id).Votes = voteCount;
						}
					}
				}
			}
			if (this._baseNetworkComponent.ClientIntermissionState == MultiplayerIntermissionState.CountingForCultureVote)
			{
				int num2 = (int)this._baseNetworkComponent.CurrentIntermissionTimer;
				this.NextGameStateTimerLabel = this._voteLabelText.ToString();
				this.NextGameStateTimerValue = num2.ToString();
				this.IsMissionTimerEnabled = true;
				this.IsEndGameTimerEnabled = false;
				this.IsNextMapInfoEnabled = false;
				this.IsMapVoteEnabled = false;
				this.IsPlayerCountEnabled = true;
				flag = false;
				List<IntermissionVoteItem> cultureVoteItems = MultiplayerIntermissionVotingManager.Instance.CultureVoteItems;
				if (cultureVoteItems.Count > 0)
				{
					this.IsCultureVoteEnabled = true;
					using (List<IntermissionVoteItem>.Enumerator enumerator = cultureVoteItems.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IntermissionVoteItem cultureItem = enumerator.Current;
							if (this.AvailableCultures.FirstOrDefault((MPIntermissionCultureItemVM c) => c.CultureCode == cultureItem.Id) == null)
							{
								this.AvailableCultures.Add(new MPIntermissionCultureItemVM(cultureItem.Id, new Action<MPIntermissionCultureItemVM>(this.OnPlayerVotedForCulture)));
							}
							int voteCount2 = cultureItem.VoteCount;
							this.AvailableCultures.FirstOrDefault((MPIntermissionCultureItemVM c) => c.CultureCode == cultureItem.Id).Votes = voteCount2;
						}
					}
				}
				string nextFactionACultureID;
				MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.CultureTeam1, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out nextFactionACultureID);
				string nextFactionBCultureID;
				MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.CultureTeam2, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out nextFactionBCultureID);
				this.NextFactionACultureID = nextFactionACultureID;
				this.NextFactionBCultureID = nextFactionBCultureID;
				BasicCultureObject attackerCulture = string.IsNullOrEmpty(this.NextFactionACultureID) ? null : MBObjectManager.Instance.GetObject<BasicCultureObject>(this.NextFactionACultureID);
				BasicCultureObject defenderCulture = string.IsNullOrEmpty(this.NextFactionACultureID) ? null : MBObjectManager.Instance.GetObject<BasicCultureObject>(this.NextFactionBCultureID);
				MultiplayerBattleColors multiplayerBattleColors = MultiplayerBattleColors.CreateWith(attackerCulture, defenderCulture);
				this.NextFactionACultureColor1 = multiplayerBattleColors.AttackerColors.Color1;
				this.NextFactionACultureColor2 = multiplayerBattleColors.AttackerColors.Color2;
				this.NextFactionBCultureColor1 = multiplayerBattleColors.DefenderColors.Color1;
				this.NextFactionBCultureColor2 = multiplayerBattleColors.DefenderColors.Color2;
			}
			if (this._currentIntermissionState == MultiplayerIntermissionState.CountingForMission)
			{
				int num3 = (int)this._baseNetworkComponent.CurrentIntermissionTimer;
				this.NextGameStateTimerLabel = this._nextGameLabelText.ToString();
				this.NextGameStateTimerValue = num3.ToString();
				this.IsMissionTimerEnabled = true;
				this.IsEndGameTimerEnabled = false;
				this.IsNextMapInfoEnabled = true;
				this.IsMapVoteEnabled = false;
				this.IsCultureVoteEnabled = false;
				this.IsPlayerCountEnabled = true;
				flag = true;
				this.AvailableMaps.Clear();
				this.AvailableCultures.Clear();
				MultiplayerIntermissionVotingManager.Instance.ClearVotes();
				this._votedMapItem = null;
				this._votedCultureItem = null;
			}
			if (this._currentIntermissionState == MultiplayerIntermissionState.CountingForEnd)
			{
				TextObject textObject = GameTexts.FindText("str_string_newline_string", null);
				textObject.SetTextVariable("STR1", this._matchFinishedText.ToString());
				textObject.SetTextVariable("STR2", this._returningToLobbyText.ToString());
				this.NextGameStateTimerLabel = textObject.ToString();
				this.NextGameStateTimerValue = string.Empty;
				this.IsMissionTimerEnabled = false;
				this.IsEndGameTimerEnabled = false;
				this.IsNextMapInfoEnabled = false;
				this.IsMapVoteEnabled = false;
				this.IsCultureVoteEnabled = false;
				this.IsPlayerCountEnabled = false;
				flag = false;
			}
			string text;
			MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.Map, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out text);
			this.NextMapID = (this.IsEndGameTimerEnabled ? string.Empty : text);
			TextObject textObject2;
			string text2;
			if (GameTexts.TryGetText("str_multiplayer_scene_name", out textObject2, text))
			{
				text2 = textObject2.ToString();
			}
			else
			{
				text2 = text;
			}
			this.NextMapName = (this.IsEndGameTimerEnabled ? string.Empty : text2);
			if (flag)
			{
				string text3;
				MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.CultureTeam1, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out text3);
				this.IsFactionAValid = (!this.IsEndGameTimerEnabled && !string.IsNullOrEmpty(text3) && this._currentIntermissionState != MultiplayerIntermissionState.CountingForMapVote);
				this.NextFactionACultureID = (this.IsEndGameTimerEnabled ? string.Empty : text3);
				BasicCultureObject attackerCulture2 = string.IsNullOrEmpty(this.NextFactionACultureID) ? null : MBObjectManager.Instance.GetObject<BasicCultureObject>(this.NextFactionACultureID);
				BasicCultureObject defenderCulture2 = string.IsNullOrEmpty(this.NextFactionACultureID) ? null : MBObjectManager.Instance.GetObject<BasicCultureObject>(this.NextFactionBCultureID);
				MultiplayerBattleColors multiplayerBattleColors2 = MultiplayerBattleColors.CreateWith(attackerCulture2, defenderCulture2);
				this.NextFactionACultureColor1 = multiplayerBattleColors2.AttackerColors.Color1;
				this.NextFactionACultureColor2 = multiplayerBattleColors2.AttackerColors.Color2;
				this.NextFactionBCultureColor1 = multiplayerBattleColors2.DefenderColors.Color1;
				this.NextFactionBCultureColor2 = multiplayerBattleColors2.DefenderColors.Color2;
				if (!string.IsNullOrEmpty(this.NextFactionACultureID))
				{
					this.NextFactionACultureColor1 = multiplayerBattleColors2.AttackerColors.Color1;
					this.NextFactionACultureColor2 = multiplayerBattleColors2.AttackerColors.Color2;
				}
				string text4;
				MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.CultureTeam2, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out text4);
				this.IsFactionBValid = (!this.IsEndGameTimerEnabled && !string.IsNullOrEmpty(text4) && this._currentIntermissionState != MultiplayerIntermissionState.CountingForMapVote);
				this.NextFactionBCultureID = (this.IsEndGameTimerEnabled ? string.Empty : text4);
				if (!string.IsNullOrEmpty(this.NextFactionBCultureID))
				{
					this.NextFactionBCultureColor1 = multiplayerBattleColors2.DefenderColors.Color1;
					this.NextFactionBCultureColor2 = multiplayerBattleColors2.DefenderColors.Color2;
				}
			}
			else
			{
				this.IsFactionAValid = false;
				this.IsFactionBValid = false;
			}
			string serverName;
			MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.ServerName, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out serverName);
			this.ServerName = serverName;
			string variation;
			MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.GameType, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out variation);
			this.NextGameType = (this.IsEndGameTimerEnabled ? string.Empty : GameTexts.FindText("str_multiplayer_game_type", variation).ToString());
			string text5;
			MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.WelcomeMessage, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out text5);
			this.WelcomeMessage = (this.IsEndGameTimerEnabled ? string.Empty : text5);
			int num4;
			MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.MaxNumberOfPlayers, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out num4);
			this.MaxNumPlayersValueText = num4.ToString();
			this.ConnectedPlayersCountValueText = GameNetwork.NetworkPeers.Count.ToString();
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0002AAB4 File Offset: 0x00028CB4
		public void ExecuteQuitServer()
		{
			LobbyClient gameClient = NetworkMain.GameClient;
			if (gameClient.CurrentState == LobbyClient.State.InCustomGame)
			{
				gameClient.QuitFromCustomGame();
			}
			MultiplayerIntermissionVotingManager.Instance.ClearItems();
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0002AAE4 File Offset: 0x00028CE4
		private void OnPlayerVotedForMap(MPIntermissionMapItemVM mapItem)
		{
			int votes;
			if (this._votedMapItem != null)
			{
				this._baseNetworkComponent.IntermissionCastVote(this._votedMapItem.MapID, -1);
				this._votedMapItem.IsSelected = false;
				MPIntermissionMapItemVM votedMapItem = this._votedMapItem;
				votes = votedMapItem.Votes;
				votedMapItem.Votes = votes - 1;
			}
			this._baseNetworkComponent.IntermissionCastVote(mapItem.MapID, 1);
			this._votedMapItem = mapItem;
			this._votedMapItem.IsSelected = true;
			MPIntermissionMapItemVM votedMapItem2 = this._votedMapItem;
			votes = votedMapItem2.Votes;
			votedMapItem2.Votes = votes + 1;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0002AB6C File Offset: 0x00028D6C
		private void OnPlayerVotedForCulture(MPIntermissionCultureItemVM cultureItem)
		{
			int votes;
			if (this._votedCultureItem != null)
			{
				this._baseNetworkComponent.IntermissionCastVote(this._votedCultureItem.CultureCode, -1);
				this._votedCultureItem.IsSelected = false;
				MPIntermissionCultureItemVM votedCultureItem = this._votedCultureItem;
				votes = votedCultureItem.Votes;
				votedCultureItem.Votes = votes - 1;
			}
			this._baseNetworkComponent.IntermissionCastVote(cultureItem.CultureCode, 1);
			this._votedCultureItem = cultureItem;
			this._votedCultureItem.IsSelected = true;
			MPIntermissionCultureItemVM votedCultureItem2 = this._votedCultureItem;
			votes = votedCultureItem2.Votes;
			votedCultureItem2.Votes = votes + 1;
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0002ABF3 File Offset: 0x00028DF3
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x0002ABFB File Offset: 0x00028DFB
		[DataSourceProperty]
		public string ConnectedPlayersCountValueText
		{
			get
			{
				return this._connectedPlayersCountValueText;
			}
			set
			{
				if (value != this._connectedPlayersCountValueText)
				{
					this._connectedPlayersCountValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "ConnectedPlayersCountValueText");
				}
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0002AC1E File Offset: 0x00028E1E
		// (set) Token: 0x06000DCC RID: 3532 RVA: 0x0002AC26 File Offset: 0x00028E26
		[DataSourceProperty]
		public string MaxNumPlayersValueText
		{
			get
			{
				return this._maxNumPlayersValueText;
			}
			set
			{
				if (value != this._maxNumPlayersValueText)
				{
					this._maxNumPlayersValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "MaxNumPlayersValueText");
				}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0002AC49 File Offset: 0x00028E49
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x0002AC51 File Offset: 0x00028E51
		[DataSourceProperty]
		public bool IsFactionAValid
		{
			get
			{
				return this._isFactionAValid;
			}
			set
			{
				if (value != this._isFactionAValid)
				{
					this._isFactionAValid = value;
					base.OnPropertyChangedWithValue(value, "IsFactionAValid");
				}
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0002AC6F File Offset: 0x00028E6F
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x0002AC77 File Offset: 0x00028E77
		[DataSourceProperty]
		public bool IsFactionBValid
		{
			get
			{
				return this._isFactionBValid;
			}
			set
			{
				if (value != this._isFactionBValid)
				{
					this._isFactionBValid = value;
					base.OnPropertyChangedWithValue(value, "IsFactionBValid");
				}
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0002AC95 File Offset: 0x00028E95
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0002AC9D File Offset: 0x00028E9D
		[DataSourceProperty]
		public bool IsMissionTimerEnabled
		{
			get
			{
				return this._isMissionTimerEnabled;
			}
			set
			{
				if (value != this._isMissionTimerEnabled)
				{
					this._isMissionTimerEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsMissionTimerEnabled");
				}
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0002ACBB File Offset: 0x00028EBB
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x0002ACC3 File Offset: 0x00028EC3
		[DataSourceProperty]
		public bool IsEndGameTimerEnabled
		{
			get
			{
				return this._isEndGameTimerEnabled;
			}
			set
			{
				if (value != this._isEndGameTimerEnabled)
				{
					this._isEndGameTimerEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEndGameTimerEnabled");
				}
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0002ACE1 File Offset: 0x00028EE1
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x0002ACE9 File Offset: 0x00028EE9
		[DataSourceProperty]
		public bool IsNextMapInfoEnabled
		{
			get
			{
				return this._isNextMapInfoEnabled;
			}
			set
			{
				if (value != this._isNextMapInfoEnabled)
				{
					this._isNextMapInfoEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsNextMapInfoEnabled");
				}
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0002AD07 File Offset: 0x00028F07
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x0002AD0F File Offset: 0x00028F0F
		[DataSourceProperty]
		public bool IsMapVoteEnabled
		{
			get
			{
				return this._isMapVoteEnabled;
			}
			set
			{
				if (value != this._isMapVoteEnabled)
				{
					this._isMapVoteEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsMapVoteEnabled");
				}
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0002AD2D File Offset: 0x00028F2D
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x0002AD35 File Offset: 0x00028F35
		[DataSourceProperty]
		public bool IsCultureVoteEnabled
		{
			get
			{
				return this._isCultureVoteEnabled;
			}
			set
			{
				if (value != this._isCultureVoteEnabled)
				{
					this._isCultureVoteEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsCultureVoteEnabled");
				}
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0002AD53 File Offset: 0x00028F53
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x0002AD5B File Offset: 0x00028F5B
		[DataSourceProperty]
		public bool IsPlayerCountEnabled
		{
			get
			{
				return this._isPlayerCountEnabled;
			}
			set
			{
				if (value != this._isPlayerCountEnabled)
				{
					this._isPlayerCountEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerCountEnabled");
				}
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0002AD79 File Offset: 0x00028F79
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x0002AD81 File Offset: 0x00028F81
		[DataSourceProperty]
		public string NextMapID
		{
			get
			{
				return this._nextMapId;
			}
			set
			{
				if (value != this._nextMapId)
				{
					this._nextMapId = value;
					base.OnPropertyChangedWithValue<string>(value, "NextMapID");
				}
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0002ADA4 File Offset: 0x00028FA4
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x0002ADAC File Offset: 0x00028FAC
		[DataSourceProperty]
		public string NextFactionACultureID
		{
			get
			{
				return this._nextFactionACultureId;
			}
			set
			{
				if (value != this._nextFactionACultureId)
				{
					this._nextFactionACultureId = value;
					base.OnPropertyChangedWithValue<string>(value, "NextFactionACultureID");
				}
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0002ADCF File Offset: 0x00028FCF
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x0002ADD7 File Offset: 0x00028FD7
		[DataSourceProperty]
		public Color NextFactionACultureColor1
		{
			get
			{
				return this._nextFactionACultureColor1;
			}
			set
			{
				if (value != this._nextFactionACultureColor1)
				{
					this._nextFactionACultureColor1 = value;
					base.OnPropertyChangedWithValue(value, "NextFactionACultureColor1");
				}
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0002ADFA File Offset: 0x00028FFA
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x0002AE02 File Offset: 0x00029002
		[DataSourceProperty]
		public Color NextFactionACultureColor2
		{
			get
			{
				return this._nextFactionACultureColor2;
			}
			set
			{
				if (value != this._nextFactionACultureColor2)
				{
					this._nextFactionACultureColor2 = value;
					base.OnPropertyChangedWithValue(value, "NextFactionACultureColor2");
				}
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0002AE25 File Offset: 0x00029025
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x0002AE2D File Offset: 0x0002902D
		[DataSourceProperty]
		public string NextFactionBCultureID
		{
			get
			{
				return this._nextFactionBCultureId;
			}
			set
			{
				if (value != this._nextFactionBCultureId)
				{
					this._nextFactionBCultureId = value;
					base.OnPropertyChangedWithValue<string>(value, "NextFactionBCultureID");
				}
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0002AE50 File Offset: 0x00029050
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x0002AE58 File Offset: 0x00029058
		[DataSourceProperty]
		public Color NextFactionBCultureColor1
		{
			get
			{
				return this._nextFactionBCultureColor1;
			}
			set
			{
				if (value != this._nextFactionBCultureColor1)
				{
					this._nextFactionBCultureColor1 = value;
					base.OnPropertyChangedWithValue(value, "NextFactionBCultureColor1");
				}
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0002AE7B File Offset: 0x0002907B
		// (set) Token: 0x06000DEA RID: 3562 RVA: 0x0002AE83 File Offset: 0x00029083
		[DataSourceProperty]
		public Color NextFactionBCultureColor2
		{
			get
			{
				return this._nextFactionBCultureColor2;
			}
			set
			{
				if (value != this._nextFactionBCultureColor2)
				{
					this._nextFactionBCultureColor2 = value;
					base.OnPropertyChangedWithValue(value, "NextFactionBCultureColor2");
				}
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0002AEA6 File Offset: 0x000290A6
		// (set) Token: 0x06000DEC RID: 3564 RVA: 0x0002AEAE File Offset: 0x000290AE
		[DataSourceProperty]
		public string PlayersLabel
		{
			get
			{
				return this._playersLabel;
			}
			set
			{
				if (value != this._playersLabel)
				{
					this._playersLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "PlayersLabel");
				}
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0002AED1 File Offset: 0x000290D1
		// (set) Token: 0x06000DEE RID: 3566 RVA: 0x0002AED9 File Offset: 0x000290D9
		[DataSourceProperty]
		public string MapVoteText
		{
			get
			{
				return this._mapVoteText;
			}
			set
			{
				if (value != this._mapVoteText)
				{
					this._mapVoteText = value;
					base.OnPropertyChangedWithValue<string>(value, "MapVoteText");
				}
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0002AEFC File Offset: 0x000290FC
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x0002AF04 File Offset: 0x00029104
		[DataSourceProperty]
		public string CultureVoteText
		{
			get
			{
				return this._cultureVoteText;
			}
			set
			{
				if (value != this._cultureVoteText)
				{
					this._cultureVoteText = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureVoteText");
				}
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0002AF27 File Offset: 0x00029127
		// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x0002AF2F File Offset: 0x0002912F
		[DataSourceProperty]
		public string NextGameStateTimerLabel
		{
			get
			{
				return this._nextGameStateTimerLabel;
			}
			set
			{
				if (value != this._nextGameStateTimerLabel)
				{
					this._nextGameStateTimerLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "NextGameStateTimerLabel");
				}
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0002AF52 File Offset: 0x00029152
		// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x0002AF5A File Offset: 0x0002915A
		[DataSourceProperty]
		public string NextGameStateTimerValue
		{
			get
			{
				return this._nextGameStateTimerValue;
			}
			set
			{
				if (value != this._nextGameStateTimerValue)
				{
					this._nextGameStateTimerValue = value;
					base.OnPropertyChangedWithValue<string>(value, "NextGameStateTimerValue");
				}
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0002AF7D File Offset: 0x0002917D
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x0002AF85 File Offset: 0x00029185
		[DataSourceProperty]
		public string WelcomeMessage
		{
			get
			{
				return this._welcomeMessage;
			}
			set
			{
				if (value != this._welcomeMessage)
				{
					this._welcomeMessage = value;
					base.OnPropertyChangedWithValue<string>(value, "WelcomeMessage");
				}
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0002AFA8 File Offset: 0x000291A8
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[DataSourceProperty]
		public string ServerName
		{
			get
			{
				return this._serverName;
			}
			set
			{
				if (value != this._serverName)
				{
					this._serverName = value;
					base.OnPropertyChangedWithValue<string>(value, "ServerName");
				}
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0002AFD3 File Offset: 0x000291D3
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x0002AFDB File Offset: 0x000291DB
		[DataSourceProperty]
		public string NextGameType
		{
			get
			{
				return this._nextGameType;
			}
			set
			{
				if (value != this._nextGameType)
				{
					this._nextGameType = value;
					base.OnPropertyChangedWithValue<string>(value, "NextGameType");
				}
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0002AFFE File Offset: 0x000291FE
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x0002B006 File Offset: 0x00029206
		[DataSourceProperty]
		public string NextMapName
		{
			get
			{
				return this._nextMapName;
			}
			set
			{
				if (value != this._nextMapName)
				{
					this._nextMapName = value;
					base.OnPropertyChangedWithValue<string>(value, "NextMapName");
				}
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0002B029 File Offset: 0x00029229
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x0002B031 File Offset: 0x00029231
		[DataSourceProperty]
		public MBBindingList<MPIntermissionMapItemVM> AvailableMaps
		{
			get
			{
				return this._availableMaps;
			}
			set
			{
				if (value != this._availableMaps)
				{
					this._availableMaps = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPIntermissionMapItemVM>>(value, "AvailableMaps");
				}
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0002B04F File Offset: 0x0002924F
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0002B057 File Offset: 0x00029257
		[DataSourceProperty]
		public MBBindingList<MPIntermissionCultureItemVM> AvailableCultures
		{
			get
			{
				return this._availableCultures;
			}
			set
			{
				if (value != this._availableCultures)
				{
					this._availableCultures = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPIntermissionCultureItemVM>>(value, "AvailableCultures");
				}
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0002B075 File Offset: 0x00029275
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0002B07D File Offset: 0x0002927D
		[DataSourceProperty]
		public string QuitText
		{
			get
			{
				return this._quitText;
			}
			set
			{
				if (value != this._quitText)
				{
					this._quitText = value;
					base.OnPropertyChangedWithValue<string>(value, "QuitText");
				}
			}
		}

		// Token: 0x04000644 RID: 1604
		private bool _hasBaseNetworkComponentSet;

		// Token: 0x04000645 RID: 1605
		private BaseNetworkComponent _baseNetworkComponent;

		// Token: 0x04000646 RID: 1606
		private MultiplayerIntermissionState _currentIntermissionState;

		// Token: 0x04000647 RID: 1607
		private readonly TextObject _voteLabelText = new TextObject("{=KOVHgkVq}Voting Ends In:", null);

		// Token: 0x04000648 RID: 1608
		private readonly TextObject _nextGameLabelText = new TextObject("{=lX9Qx7Wo}Next Game Starts In:", null);

		// Token: 0x04000649 RID: 1609
		private readonly TextObject _serverIdleLabelText = new TextObject("{=Rhcberxf}Awaiting Server", null);

		// Token: 0x0400064A RID: 1610
		private readonly TextObject _matchFinishedText = new TextObject("{=RbazQjFt}Match is Finished", null);

		// Token: 0x0400064B RID: 1611
		private readonly TextObject _returningToLobbyText = new TextObject("{=1UaxKbn6}Returning to the Lobby...", null);

		// Token: 0x0400064C RID: 1612
		private MPIntermissionMapItemVM _votedMapItem;

		// Token: 0x0400064D RID: 1613
		private MPIntermissionCultureItemVM _votedCultureItem;

		// Token: 0x0400064E RID: 1614
		private string _connectedPlayersCountValueText;

		// Token: 0x0400064F RID: 1615
		private string _maxNumPlayersValueText;

		// Token: 0x04000650 RID: 1616
		private bool _isFactionAValid;

		// Token: 0x04000651 RID: 1617
		private bool _isFactionBValid;

		// Token: 0x04000652 RID: 1618
		private bool _isMissionTimerEnabled;

		// Token: 0x04000653 RID: 1619
		private bool _isEndGameTimerEnabled;

		// Token: 0x04000654 RID: 1620
		private bool _isNextMapInfoEnabled;

		// Token: 0x04000655 RID: 1621
		private bool _isMapVoteEnabled;

		// Token: 0x04000656 RID: 1622
		private bool _isCultureVoteEnabled;

		// Token: 0x04000657 RID: 1623
		private bool _isPlayerCountEnabled;

		// Token: 0x04000658 RID: 1624
		private string _nextMapId;

		// Token: 0x04000659 RID: 1625
		private string _nextFactionACultureId;

		// Token: 0x0400065A RID: 1626
		private string _nextFactionBCultureId;

		// Token: 0x0400065B RID: 1627
		private string _nextGameStateTimerLabel;

		// Token: 0x0400065C RID: 1628
		private string _nextGameStateTimerValue;

		// Token: 0x0400065D RID: 1629
		private string _playersLabel;

		// Token: 0x0400065E RID: 1630
		private string _mapVoteText;

		// Token: 0x0400065F RID: 1631
		private string _cultureVoteText;

		// Token: 0x04000660 RID: 1632
		private string _serverName;

		// Token: 0x04000661 RID: 1633
		private string _welcomeMessage;

		// Token: 0x04000662 RID: 1634
		private string _nextGameType;

		// Token: 0x04000663 RID: 1635
		private string _nextMapName;

		// Token: 0x04000664 RID: 1636
		private Color _nextFactionACultureColor1;

		// Token: 0x04000665 RID: 1637
		private Color _nextFactionACultureColor2;

		// Token: 0x04000666 RID: 1638
		private Color _nextFactionBCultureColor1;

		// Token: 0x04000667 RID: 1639
		private Color _nextFactionBCultureColor2;

		// Token: 0x04000668 RID: 1640
		private string _quitText;

		// Token: 0x04000669 RID: 1641
		private MBBindingList<MPIntermissionMapItemVM> _availableMaps;

		// Token: 0x0400066A RID: 1642
		private MBBindingList<MPIntermissionCultureItemVM> _availableCultures;
	}
}
