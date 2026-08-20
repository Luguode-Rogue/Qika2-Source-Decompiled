using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x02000056 RID: 86
	public class MPLobbyPartyPlayerSuggestionPopupVM : ViewModel
	{
		// Token: 0x060007B9 RID: 1977 RVA: 0x00019253 File Offset: 0x00017453
		public MPLobbyPartyPlayerSuggestionPopupVM()
		{
			this.RefreshValues();
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00019261 File Offset: 0x00017461
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=q2Y7aHSF}Invite Suggestion", null).ToString();
			this.DoYouWantToInviteText = new TextObject("{=VFqoa6vD}Do you want to invite this player to your party?", null).ToString();
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00019298 File Offset: 0x00017498
		public void OpenWith(MPLobbyPartyPlayerSuggestionPopupVM.PlayerPartySuggestionData data)
		{
			this._suggestedPlayerId = data.PlayerId;
			this.SuggestedPlayer = new MPLobbyPlayerBaseVM(data.PlayerId, "", null, null);
			TextObject textObject = new TextObject("{=C7OHivNl}Your friend <a style=\"Strong\"><b>{PLAYER_NAME}</b></a> wants you to invite the player below to your party.", null);
			GameTexts.SetVariable("PLAYER_NAME", data.SuggestingPlayerName);
			this.PlayerSuggestedText = textObject.ToString();
			this.IsEnabled = true;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000192F8 File Offset: 0x000174F8
		public void Close()
		{
			this.IsEnabled = false;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00019301 File Offset: 0x00017501
		private void ExecuteAcceptSuggestion()
		{
			PlatformServices.Instance.CheckPrivilege(Privilege.Communication, true, delegate(bool result)
			{
				if (result)
				{
					PlatformServices.Instance.CheckPermissionWithUser(Permission.PlayMultiplayer, this._suggestedPlayerId, async delegate(bool permissionResult)
					{
						if (permissionResult)
						{
							if (PlatformServices.Instance.UsePlatformInvitationService(this._suggestedPlayerId))
							{
								await NetworkMain.GameClient.InviteToPlatformSession(this._suggestedPlayerId);
							}
							else
							{
								bool dontUseNameForUnknownPlayer = BannerlordConfig.EnableGenericNames && !NetworkMain.GameClient.IsKnownPlayer(this._suggestedPlayerId);
								NetworkMain.GameClient.InviteToParty(this._suggestedPlayerId, dontUseNameForUnknownPlayer);
							}
						}
						this.Close();
					});
					return;
				}
				this.Close();
			});
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0001931B File Offset: 0x0001751B
		private void ExecuteDeclineSuggestion()
		{
			this.Close();
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00019323 File Offset: 0x00017523
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x0001932B File Offset: 0x0001752B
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
					base.OnPropertyChanged("IsEnabled");
				}
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00019348 File Offset: 0x00017548
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00019350 File Offset: 0x00017550
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChanged("TitleText");
				}
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00019372 File Offset: 0x00017572
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x0001937A File Offset: 0x0001757A
		[DataSourceProperty]
		public string DoYouWantToInviteText
		{
			get
			{
				return this._doYouWantToInviteText;
			}
			set
			{
				if (value != this._doYouWantToInviteText)
				{
					this._doYouWantToInviteText = value;
					base.OnPropertyChanged("DoYouWantToInviteText");
				}
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0001939C File Offset: 0x0001759C
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x000193A4 File Offset: 0x000175A4
		[DataSourceProperty]
		public string PlayerSuggestedText
		{
			get
			{
				return this._playerSuggestedText;
			}
			set
			{
				if (value != this._playerSuggestedText)
				{
					this._playerSuggestedText = value;
					base.OnPropertyChanged("PlayerSuggestedText");
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x000193C6 File Offset: 0x000175C6
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x000193CE File Offset: 0x000175CE
		[DataSourceProperty]
		public MPLobbyPlayerBaseVM SuggestedPlayer
		{
			get
			{
				return this._suggestedPlayer;
			}
			set
			{
				if (value != this._suggestedPlayer)
				{
					this._suggestedPlayer = value;
					base.OnPropertyChanged("SuggestedPlayer");
				}
			}
		}

		// Token: 0x0400038D RID: 909
		private PlayerId _suggestedPlayerId;

		// Token: 0x0400038E RID: 910
		private bool _isEnabled;

		// Token: 0x0400038F RID: 911
		private string _titleText;

		// Token: 0x04000390 RID: 912
		private string _doYouWantToInviteText;

		// Token: 0x04000391 RID: 913
		private string _playerSuggestedText;

		// Token: 0x04000392 RID: 914
		private MPLobbyPlayerBaseVM _suggestedPlayer;

		// Token: 0x0200011F RID: 287
		public class PlayerPartySuggestionData
		{
			// Token: 0x170005A4 RID: 1444
			// (get) Token: 0x060011EF RID: 4591 RVA: 0x00037FD7 File Offset: 0x000361D7
			// (set) Token: 0x060011F0 RID: 4592 RVA: 0x00037FDF File Offset: 0x000361DF
			public PlayerId PlayerId { get; private set; }

			// Token: 0x170005A5 RID: 1445
			// (get) Token: 0x060011F1 RID: 4593 RVA: 0x00037FE8 File Offset: 0x000361E8
			// (set) Token: 0x060011F2 RID: 4594 RVA: 0x00037FF0 File Offset: 0x000361F0
			public string PlayerName { get; private set; }

			// Token: 0x170005A6 RID: 1446
			// (get) Token: 0x060011F3 RID: 4595 RVA: 0x00037FF9 File Offset: 0x000361F9
			// (set) Token: 0x060011F4 RID: 4596 RVA: 0x00038001 File Offset: 0x00036201
			public PlayerId SuggestingPlayerId { get; private set; }

			// Token: 0x170005A7 RID: 1447
			// (get) Token: 0x060011F5 RID: 4597 RVA: 0x0003800A File Offset: 0x0003620A
			// (set) Token: 0x060011F6 RID: 4598 RVA: 0x00038012 File Offset: 0x00036212
			public string SuggestingPlayerName { get; private set; }

			// Token: 0x060011F7 RID: 4599 RVA: 0x0003801B File Offset: 0x0003621B
			public PlayerPartySuggestionData(PlayerId playerId, string playerName, PlayerId suggestingPlayerId, string suggestingPlayerName)
			{
				this.PlayerId = playerId;
				this.PlayerName = playerName;
				this.SuggestingPlayerId = suggestingPlayerId;
				this.SuggestingPlayerName = suggestingPlayerName;
			}
		}
	}
}
