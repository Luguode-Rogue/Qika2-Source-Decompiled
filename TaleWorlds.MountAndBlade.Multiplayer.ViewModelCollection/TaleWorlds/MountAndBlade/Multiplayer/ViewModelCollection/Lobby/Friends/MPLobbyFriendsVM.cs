using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x02000055 RID: 85
	public class MPLobbyFriendsVM : ViewModel
	{
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00017D44 File Offset: 0x00015F44
		private PlayerId? _partyLeaderId
		{
			get
			{
				PartyPlayerInLobbyClient partyPlayerInLobbyClient = NetworkMain.GameClient.PlayersInParty.SingleOrDefault((PartyPlayerInLobbyClient p) => p.IsPartyLeader);
				if (partyPlayerInLobbyClient == null)
				{
					return null;
				}
				return new PlayerId?(partyPlayerInLobbyClient.PlayerId);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00017D98 File Offset: 0x00015F98
		public MPLobbyFriendsVM()
		{
			this.Player = new MPLobbyPartyPlayerVM(NetworkMain.GameClient.PlayerID, new Action<MPLobbyPartyPlayerVM>(this.ActivatePlayerActions));
			this.PartyFriends = new MBBindingList<MPLobbyPartyPlayerVM>();
			this.PlayerActions = new MBBindingList<StringPairItemWithActionVM>();
			this.FriendServices = new MBBindingList<MPLobbyFriendServiceVM>();
			IFriendListService[] friendListServices = PlatformServices.Instance.GetFriendListServices();
			for (int i = 0; i < friendListServices.Length; i++)
			{
				MPLobbyFriendServiceVM item = new MPLobbyFriendServiceVM(friendListServices[i], new Action<PlayerId>(this.OnFriendRequestAnswered), new Action<MPLobbyPlayerBaseVM>(this.ActivatePlayerActions));
				this.FriendServices.Add(item);
			}
			this._activeServiceIndex = 0;
			this.UpdateActiveService();
			this._activeNotifications = new List<LobbyNotification>();
			this.RefreshValues();
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00017E58 File Offset: 0x00016058
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=abxndmIh}Social", null).ToString();
			this.InGameText = new TextObject("{=uUoSmCBS}In Bannerlord", null).ToString();
			this.OnlineText = new TextObject("{=V305MaOP}Online", null).ToString();
			this.OfflineText = new TextObject("{=Zv1lg272}Offline", null).ToString();
			this.FriendListHint = new HintViewModel(new TextObject("{=tjioq56N}Friend List", null), null);
			this.PartyFriends.ApplyActionOnAllItems(delegate(MPLobbyPartyPlayerVM x)
			{
				x.RefreshValues();
			});
			this.PlayerActions.ApplyActionOnAllItems(delegate(StringPairItemWithActionVM x)
			{
				x.RefreshValues();
			});
			this.FriendServices.ApplyActionOnAllItems(delegate(MPLobbyFriendServiceVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00017F58 File Offset: 0x00016158
		public override void OnFinalize()
		{
			base.OnFinalize();
			foreach (MPLobbyFriendServiceVM mplobbyFriendServiceVM in this.FriendServices)
			{
				mplobbyFriendServiceVM.OnFinalize();
			}
			this.ToggleInputKey.OnFinalize();
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00017FB4 File Offset: 0x000161B4
		public void OnStateActivate()
		{
			this.IsPartyAvailable = NetworkMain.GameClient.PartySystemAvailable;
			this.GetPartyData();
			foreach (MPLobbyFriendServiceVM mplobbyFriendServiceVM in this.FriendServices)
			{
				mplobbyFriendServiceVM.OnStateActivate();
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00018014 File Offset: 0x00016214
		private void IsEnabledUpdated()
		{
			this.GetPartyData();
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001801C File Offset: 0x0001621C
		private void GetPartyData()
		{
			this.PartyFriends.Clear();
			if (NetworkMain.GameClient.IsInParty)
			{
				foreach (PartyPlayerInLobbyClient partyPlayerInLobbyClient in NetworkMain.GameClient.PlayersInParty)
				{
					if (partyPlayerInLobbyClient.WaitingInvitation)
					{
						this.OnPlayerInvitedToParty(partyPlayerInLobbyClient.PlayerId);
					}
					else
					{
						this.OnPlayerAddedToParty(partyPlayerInLobbyClient.PlayerId);
					}
				}
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x000180A8 File Offset: 0x000162A8
		public void OnTick(float dt)
		{
			int num = 0;
			foreach (MPLobbyFriendServiceVM mplobbyFriendServiceVM in this.FriendServices)
			{
				mplobbyFriendServiceVM.OnTick(dt);
				if (mplobbyFriendServiceVM.FriendListService.IncludeInAllFriends)
				{
					num += mplobbyFriendServiceVM.OnlineFriends.FriendList.Count;
					num += mplobbyFriendServiceVM.InGameFriends.FriendList.Count;
				}
			}
			this.TotalOnlineFriendCount = num;
			this.IsInParty = NetworkMain.GameClient.IsInParty;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00018144 File Offset: 0x00016344
		public void OnPlayerInvitedToParty(PlayerId playerId)
		{
			if (playerId != NetworkMain.GameClient.PlayerData.PlayerId)
			{
				MPLobbyPartyPlayerVM mplobbyPartyPlayerVM = new MPLobbyPartyPlayerVM(playerId, new Action<MPLobbyPartyPlayerVM>(this.ActivatePlayerActions));
				mplobbyPartyPlayerVM.IsWaitingConfirmation = true;
				this.PartyFriends.Add(mplobbyPartyPlayerVM);
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00018190 File Offset: 0x00016390
		public void OnPlayerAddedToParty(PlayerId playerId)
		{
			if (playerId != NetworkMain.GameClient.PlayerData.PlayerId)
			{
				MPLobbyPartyPlayerVM mplobbyPartyPlayerVM = this.FindPartyFriend(playerId);
				if (mplobbyPartyPlayerVM == null)
				{
					mplobbyPartyPlayerVM = new MPLobbyPartyPlayerVM(playerId, new Action<MPLobbyPartyPlayerVM>(this.ActivatePlayerActions));
					this.PartyFriends.Add(mplobbyPartyPlayerVM);
				}
				else
				{
					mplobbyPartyPlayerVM.IsWaitingConfirmation = false;
				}
			}
			this.UpdateCanInviteOtherPlayersToParty();
			this.UpdatePartyLeader();
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000181F4 File Offset: 0x000163F4
		public void OnPlayerRemovedFromParty(PlayerId playerId)
		{
			if (playerId == NetworkMain.GameClient.PlayerData.PlayerId)
			{
				this.PartyFriends.Clear();
			}
			else
			{
				int num = -1;
				for (int i = 0; i < this.PartyFriends.Count; i++)
				{
					if (this.PartyFriends[i].ProvidedID == playerId)
					{
						num = i;
						break;
					}
				}
				if (this.PartyFriends.Count > 0 && num > -1 && num < this.PartyFriends.Count)
				{
					this.PartyFriends.RemoveAt(num);
				}
			}
			this.UpdateCanInviteOtherPlayersToParty();
			this.UpdatePartyLeader();
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00018294 File Offset: 0x00016494
		private MPLobbyPartyPlayerVM FindPartyFriend(PlayerId playerId)
		{
			foreach (MPLobbyPartyPlayerVM mplobbyPartyPlayerVM in this.PartyFriends)
			{
				if (mplobbyPartyPlayerVM.ProvidedID == playerId)
				{
					return mplobbyPartyPlayerVM;
				}
			}
			return null;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000182F0 File Offset: 0x000164F0
		internal void OnPlayerAssignedPartyLeader()
		{
			this.UpdatePartyLeader();
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000182F8 File Offset: 0x000164F8
		internal void OnClanInfoChanged()
		{
			MPLobbyFriendServiceVM mplobbyFriendServiceVM = this.FriendServices.FirstOrDefault((MPLobbyFriendServiceVM f) => f.FriendListService.GetServiceCodeName() == "ClanFriends");
			if (NetworkMain.GameClient.IsInClan && mplobbyFriendServiceVM == null)
			{
				IFriendListService[] friendListServices = PlatformServices.Instance.GetFriendListServices();
				IFriendListService friendListService = friendListServices.FirstOrDefault((IFriendListService f) => f.GetServiceCodeName() == "ClanFriends");
				if (friendListService != null)
				{
					MPLobbyFriendServiceVM mplobbyFriendServiceVM2 = new MPLobbyFriendServiceVM(friendListService, new Action<PlayerId>(this.OnFriendRequestAnswered), new Action<MPLobbyPlayerBaseVM>(this.ActivatePlayerActions));
					this.FriendServices.Insert(friendListServices.Length - 2, mplobbyFriendServiceVM2);
					mplobbyFriendServiceVM2.ForceRefresh();
					return;
				}
			}
			else
			{
				if (NetworkMain.GameClient.IsInClan && mplobbyFriendServiceVM != null)
				{
					mplobbyFriendServiceVM.ForceRefresh();
					return;
				}
				if (!NetworkMain.GameClient.IsInClan && mplobbyFriendServiceVM != null)
				{
					for (int i = this.FriendServices.Count - 1; i >= 0; i--)
					{
						IFriendListService friendListService2 = this.FriendServices[i].FriendListService;
						if (!NetworkMain.GameClient.IsInClan && friendListService2.GetServiceCodeName() == "ClanFriends")
						{
							this.FriendServices[i].OnFinalize();
							this.FriendServices.RemoveAt(i);
							return;
						}
					}
				}
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00018444 File Offset: 0x00016644
		private void ActivatePlayerActions(MPLobbyPlayerBaseVM player)
		{
			this.PlayerActions.Clear();
			MPLobbyPartyPlayerVM player2;
			MPLobbyFriendItemVM player3;
			if ((player2 = (player as MPLobbyPartyPlayerVM)) != null)
			{
				this.ActivatePartyPlayerActions(player2);
			}
			else if ((player3 = (player as MPLobbyFriendItemVM)) != null)
			{
				this.ActivateFriendPlayerActions(player3);
			}
			this.IsPlayerActionsActive = false;
			this.IsPlayerActionsActive = (this.PlayerActions.Count > 0);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0001849C File Offset: 0x0001669C
		private void ExecuteSetPlayerAsLeader(object playerObj)
		{
			MPLobbyPlayerBaseVM mplobbyPlayerBaseVM = playerObj as MPLobbyPlayerBaseVM;
			NetworkMain.GameClient.PromotePlayerToPartyLeader(mplobbyPlayerBaseVM.ProvidedID);
			this.UpdatePartyLeader();
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x000184C8 File Offset: 0x000166C8
		private void ExecuteKickPlayerFromParty(object playerObj)
		{
			MPLobbyPlayerBaseVM mplobbyPlayerBaseVM = playerObj as MPLobbyPlayerBaseVM;
			if (NetworkMain.GameClient.IsInParty && NetworkMain.GameClient.IsPartyLeader)
			{
				NetworkMain.GameClient.KickPlayerFromParty(mplobbyPlayerBaseVM.ProvidedID);
			}
			this.UpdatePartyLeader();
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0001850C File Offset: 0x0001670C
		private void ExecuteLeaveParty(object playerObj)
		{
			MPLobbyPlayerBaseVM mplobbyPlayerBaseVM = playerObj as MPLobbyPlayerBaseVM;
			if (NetworkMain.GameClient.IsInParty && mplobbyPlayerBaseVM.ProvidedID == NetworkMain.GameClient.PlayerData.PlayerId)
			{
				NetworkMain.GameClient.KickPlayerFromParty(NetworkMain.GameClient.PlayerData.PlayerId);
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00018564 File Offset: 0x00016764
		private void ExecuteInviteFriend(PlayerId providedId)
		{
			bool dontUseNameForUnknownPlayer = BannerlordConfig.EnableGenericNames && !NetworkMain.GameClient.IsKnownPlayer(providedId);
			PermissionResult <>9__1;
			PlatformServices.Instance.CheckPrivilege(Privilege.Communication, true, delegate(bool result)
			{
				if (result)
				{
					PlayerIdProvidedTypes providedType = providedId.ProvidedType;
					LobbyClient gameClient = NetworkMain.GameClient;
					PlayerIdProvidedTypes? playerIdProvidedTypes = (gameClient != null) ? new PlayerIdProvidedTypes?(gameClient.PlayerID.ProvidedType) : null;
					if (!(providedType == playerIdProvidedTypes.GetValueOrDefault() & playerIdProvidedTypes != null))
					{
						NetworkMain.GameClient.InviteToParty(providedId, dontUseNameForUnknownPlayer);
						return;
					}
					IPlatformServices instance = PlatformServices.Instance;
					Permission permission = Permission.PlayMultiplayer;
					PlayerId providedId2 = providedId;
					PermissionResult callback;
					if ((callback = <>9__1) == null)
					{
						callback = (<>9__1 = delegate(bool permissionResult)
						{
							if (permissionResult)
							{
								NetworkMain.GameClient.InviteToParty(providedId, dontUseNameForUnknownPlayer);
								return;
							}
							string titleText = new TextObject("{=ZwN6rzTC}No permission", null).ToString();
							string text = new TextObject("{=wlz3eQWp}No permission to invite player.", null).ToString();
							InformationManager.ShowInquiry(new InquiryData(titleText, text, false, true, "", new TextObject("{=dismissnotification}Dismiss", null).ToString(), null, delegate()
							{
								InformationManager.HideInquiry();
							}, "event:/ui/notification/quest_update", 0f, null, null, null), false, false);
						});
					}
					instance.CheckPermissionWithUser(permission, providedId2, callback);
				}
			});
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000185BC File Offset: 0x000167BC
		private void ExecuteRequestFriendship(object playerObj)
		{
			MPLobbyPlayerBaseVM mplobbyPlayerBaseVM = playerObj as MPLobbyPlayerBaseVM;
			bool dontUseNameForUnknownPlayer = BannerlordConfig.EnableGenericNames && !NetworkMain.GameClient.IsKnownPlayer(mplobbyPlayerBaseVM.ProvidedID);
			NetworkMain.GameClient.AddFriend(mplobbyPlayerBaseVM.ProvidedID, dontUseNameForUnknownPlayer);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00018600 File Offset: 0x00016800
		private void ExecuteTerminateFriendship(object memberObj)
		{
			MPLobbyPlayerBaseVM mplobbyPlayerBaseVM = memberObj as MPLobbyPlayerBaseVM;
			NetworkMain.GameClient.RemoveFriend(mplobbyPlayerBaseVM.ProvidedID);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00018624 File Offset: 0x00016824
		public void UpdateCanInviteOtherPlayersToParty()
		{
			foreach (MPLobbyFriendServiceVM mplobbyFriendServiceVM in this.FriendServices)
			{
				mplobbyFriendServiceVM.UpdateCanInviteOtherPlayersToParty();
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00018670 File Offset: 0x00016870
		public void UpdatePartyLeader()
		{
			this.Player.IsPartyLeader = (NetworkMain.GameClient.IsInParty && this.Player.ProvidedID == this._partyLeaderId);
			foreach (MPLobbyPartyPlayerVM mplobbyPartyPlayerVM in this.PartyFriends)
			{
				mplobbyPartyPlayerVM.IsPartyLeader = (mplobbyPartyPlayerVM.ProvidedID == this._partyLeaderId);
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00018728 File Offset: 0x00016928
		public void OnFriendRequestNotificationsReceived(List<LobbyNotification> notifications)
		{
			foreach (LobbyNotification item in this._activeNotifications.Except(notifications).ToList<LobbyNotification>())
			{
				this._activeNotifications.Remove(item);
				int notificationCount = this.NotificationCount;
				this.NotificationCount = notificationCount - 1;
			}
			using (List<LobbyNotification>.Enumerator enumerator = notifications.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MPLobbyFriendsVM.<>c__DisplayClass27_0 CS$<>8__locals1 = new MPLobbyFriendsVM.<>c__DisplayClass27_0();
					CS$<>8__locals1.<>4__this = this;
					CS$<>8__locals1.notification = enumerator.Current;
					string notificationPlayerIDString = CS$<>8__locals1.notification.Parameters["friend_requester"];
					if ((from n in this._activeNotifications
					where n.Parameters["friend_requester"].Equals(notificationPlayerIDString)
					select n).IsEmpty<LobbyNotification>())
					{
						PlayerId notificationPlayerID = PlayerId.FromString(notificationPlayerIDString);
						PermissionResult <>9__2;
						PlatformServices.Instance.CheckPrivilege(Privilege.Communication, false, delegate(bool privilegeResult)
						{
							PlayerId notificationPlayerID;
							if (!privilegeResult)
							{
								CS$<>8__locals1.<>4__this.ProcessNotification(CS$<>8__locals1.notification, notificationPlayerID, false);
								return;
							}
							IPlatformServices instance = PlatformServices.Instance;
							Permission permission = Permission.CommunicateUsingText;
							notificationPlayerID = notificationPlayerID;
							PermissionResult callback;
							if ((callback = <>9__2) == null)
							{
								callback = (<>9__2 = delegate(bool permissionResult)
								{
									CS$<>8__locals1.<>4__this.ProcessNotification(CS$<>8__locals1.notification, notificationPlayerID, permissionResult);
								});
							}
							instance.CheckPermissionWithUser(permission, notificationPlayerID, callback);
						});
					}
				}
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0001887C File Offset: 0x00016A7C
		private void ProcessNotification(LobbyNotification notification, PlayerId notificationPlayerID, bool allowed)
		{
			if (!allowed)
			{
				NetworkMain.GameClient.MarkNotificationAsRead(notification.Id);
				return;
			}
			if (MultiplayerPlayerHelper.IsBlocked(notificationPlayerID))
			{
				bool dontUseNameForUnknownPlayer = BannerlordConfig.EnableGenericNames && !NetworkMain.GameClient.IsKnownPlayer(notificationPlayerID);
				NetworkMain.GameClient.RespondToFriendRequest(notificationPlayerID, dontUseNameForUnknownPlayer, false, true);
				NetworkMain.GameClient.MarkNotificationAsRead(notification.Id);
				return;
			}
			this._activeNotifications.Add(notification);
			int notificationCount = this.NotificationCount;
			this.NotificationCount = notificationCount + 1;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000188FC File Offset: 0x00016AFC
		private void OnFriendRequestAnswered(PlayerId playerID)
		{
			IEnumerable<LobbyNotification> enumerable = from n in this._activeNotifications
			where n.Parameters["friend_requester"].Equals(playerID.ToString())
			select n;
			foreach (LobbyNotification lobbyNotification in enumerable)
			{
				int notificationCount = this.NotificationCount;
				this.NotificationCount = notificationCount - 1;
				NetworkMain.GameClient.MarkNotificationAsRead(lobbyNotification.Id);
			}
			this._activeNotifications = this._activeNotifications.Except(enumerable).ToList<LobbyNotification>();
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x0001899C File Offset: 0x00016B9C
		public MBBindingList<MPLobbyPlayerBaseVM> GetAllFriends()
		{
			MBBindingList<MPLobbyPlayerBaseVM> mbbindingList = new MBBindingList<MPLobbyPlayerBaseVM>();
			foreach (MPLobbyFriendServiceVM mplobbyFriendServiceVM in this.FriendServices)
			{
				if (mplobbyFriendServiceVM.FriendListService.IncludeInAllFriends)
				{
					foreach (MPLobbyFriendItemVM item in mplobbyFriendServiceVM.InGameFriends.FriendList)
					{
						mbbindingList.Add(item);
					}
					foreach (MPLobbyFriendItemVM item2 in mplobbyFriendServiceVM.OnlineFriends.FriendList)
					{
						mbbindingList.Add(item2);
					}
				}
			}
			return mbbindingList;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00018A84 File Offset: 0x00016C84
		public void OnSupportedFeaturesRefreshed(SupportedFeatures supportedFeatures)
		{
			if (!supportedFeatures.SupportsFeatures(Features.BannerlordFriendList))
			{
				MPLobbyFriendServiceVM mplobbyFriendServiceVM = this.FriendServices.FirstOrDefault((MPLobbyFriendServiceVM fs) => fs.FriendListService.GetType() == typeof(BannerlordFriendListService));
				if (mplobbyFriendServiceVM != null)
				{
					mplobbyFriendServiceVM.OnFinalize();
				}
				this.FriendServices.Remove(mplobbyFriendServiceVM);
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00018ADC File Offset: 0x00016CDC
		public void OnFriendListUpdated(bool forceUpdate = false)
		{
			foreach (MPLobbyFriendServiceVM mplobbyFriendServiceVM in this.FriendServices)
			{
				mplobbyFriendServiceVM.OnFriendListUpdated(forceUpdate);
			}
			this.Player.UpdateNameAndAvatar(forceUpdate);
			foreach (MPLobbyPartyPlayerVM mplobbyPartyPlayerVM in this.PartyFriends)
			{
				mplobbyPartyPlayerVM.UpdateNameAndAvatar(forceUpdate);
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00018B70 File Offset: 0x00016D70
		public void SetToggleFriendListKey(HotKey hotkey)
		{
			this.ToggleInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00018B80 File Offset: 0x00016D80
		private void ActivatePartyPlayerActions(MPLobbyPartyPlayerVM player)
		{
			if (NetworkMain.GameClient.IsPartyLeader && player.ProvidedID != NetworkMain.GameClient.PlayerData.PlayerId)
			{
				PartyPlayerInLobbyClient partyPlayerInLobbyClient = NetworkMain.GameClient.PlayersInParty.SingleOrDefault((PartyPlayerInLobbyClient p) => p.PlayerId == player.ProvidedID);
				if (partyPlayerInLobbyClient != null && !partyPlayerInLobbyClient.WaitingInvitation && PlatformServices.InvitationServices == null)
				{
					this.PlayerActions.Add(new StringPairItemWithActionVM(new Action<object>(this.ExecuteSetPlayerAsLeader), new TextObject("{=P7moPm3F}Set as party leader", null).ToString(), "PromoteToPartyLeader", player));
				}
				this.PlayerActions.Add(new StringPairItemWithActionVM(new Action<object>(this.ExecuteKickPlayerFromParty), new TextObject("{=partykick}Kick", null).ToString(), "Kick", player));
			}
			if (player.ProvidedID == NetworkMain.GameClient.PlayerData.PlayerId)
			{
				if (NetworkMain.GameClient.IsInParty)
				{
					this.PlayerActions.Add(new StringPairItemWithActionVM(new Action<object>(this.ExecuteLeaveParty), new TextObject("{=9w9JsBYP}Leave party", null).ToString(), "LeaveParty", player));
					return;
				}
			}
			else
			{
				bool flag = false;
				FriendInfo[] friendInfos = NetworkMain.GameClient.FriendInfos;
				for (int i = 0; i < friendInfos.Length; i++)
				{
					if (friendInfos[i].Id == player.ProvidedID)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.PlayerActions.Add(new StringPairItemWithActionVM(new Action<object>(this.ExecuteRequestFriendship), new TextObject("{=UwkpJq9N}Add As Friend", null).ToString(), "RequestFriendship", player));
				}
				else
				{
					this.PlayerActions.Add(new StringPairItemWithActionVM(new Action<object>(this.ExecuteTerminateFriendship), new TextObject("{=2YIVRuRa}Remove From Friends", null).ToString(), "TerminateFriendship", player));
				}
				MultiplayerPlayerContextMenuHelper.AddLobbyViewProfileOptions(player, this.PlayerActions);
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00018D93 File Offset: 0x00016F93
		private void ActivateFriendPlayerActions(MPLobbyFriendItemVM player)
		{
			MultiplayerPlayerContextMenuHelper.AddLobbyViewProfileOptions(player, this.PlayerActions);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00018DA4 File Offset: 0x00016FA4
		private void ExecuteSwitchToNextService()
		{
			if (this.FriendServices.Count == 0)
			{
				Debug.FailedAssert("Friend service list is empty!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\Friends\\MPLobbyFriendsVM.cs", "ExecuteSwitchToNextService", 557);
				return;
			}
			this._activeServiceIndex++;
			if (this._activeServiceIndex >= this.FriendServices.Count)
			{
				this._activeServiceIndex = 0;
			}
			this.UpdateActiveService();
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00018E08 File Offset: 0x00017008
		private void ExecuteSwitchToPreviousService()
		{
			if (this.FriendServices.Count == 0)
			{
				Debug.FailedAssert("Friend service list is empty!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\Friends\\MPLobbyFriendsVM.cs", "ExecuteSwitchToPreviousService", 574);
				return;
			}
			this._activeServiceIndex--;
			if (this._activeServiceIndex < 0)
			{
				this._activeServiceIndex = this.FriendServices.Count - 1;
			}
			this.UpdateActiveService();
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00018E6C File Offset: 0x0001706C
		private void UpdateActiveService()
		{
			if (this._activeServiceIndex < 0 || this._activeServiceIndex >= this.FriendServices.Count)
			{
				Debug.FailedAssert(string.Format("Multiplayer service index is invalid: {0}", this._activeServiceIndex), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\Friends\\MPLobbyFriendsVM.cs", "UpdateActiveService", 591);
				if (this.FriendServices.Count <= 0)
				{
					Debug.FailedAssert("Cancelling service update request.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\Friends\\MPLobbyFriendsVM.cs", "UpdateActiveService", 599);
					return;
				}
				Debug.FailedAssert("Defaulting to first available service: " + this.FriendServices[0].ServiceName, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\Friends\\MPLobbyFriendsVM.cs", "UpdateActiveService", 594);
				this._activeServiceIndex = 0;
			}
			this.ActiveService = this.FriendServices[this._activeServiceIndex];
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00018F38 File Offset: 0x00017138
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00018F40 File Offset: 0x00017140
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
					this.IsEnabledUpdated();
				}
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00018F64 File Offset: 0x00017164
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00018F6C File Offset: 0x0001716C
		[DataSourceProperty]
		public bool IsListEnabled
		{
			get
			{
				return this._isListEnabled;
			}
			set
			{
				if (value != this._isListEnabled)
				{
					this._isListEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsListEnabled");
				}
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00018F8A File Offset: 0x0001718A
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00018F92 File Offset: 0x00017192
		[DataSourceProperty]
		public bool IsPlayerActionsActive
		{
			get
			{
				return this._isPlayerActionsActive;
			}
			set
			{
				if (value != this._isPlayerActionsActive)
				{
					this._isPlayerActionsActive = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerActionsActive");
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00018FB0 File Offset: 0x000171B0
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x00018FB8 File Offset: 0x000171B8
		[DataSourceProperty]
		public bool IsPartyAvailable
		{
			get
			{
				return this._isPartyAvailable;
			}
			set
			{
				if (value != this._isPartyAvailable)
				{
					this._isPartyAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsPartyAvailable");
				}
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00018FD6 File Offset: 0x000171D6
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x00018FDE File Offset: 0x000171DE
		[DataSourceProperty]
		public bool IsPartyFull
		{
			get
			{
				return this._isPartyFull;
			}
			set
			{
				if (value != this._isPartyFull)
				{
					this._isPartyFull = value;
					base.OnPropertyChangedWithValue(value, "IsPartyFull");
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00018FFC File Offset: 0x000171FC
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x00019004 File Offset: 0x00017204
		[DataSourceProperty]
		public bool IsInParty
		{
			get
			{
				return this._isInParty;
			}
			set
			{
				if (value != this._isInParty)
				{
					this._isInParty = value;
					base.OnPropertyChangedWithValue(value, "IsInParty");
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00019022 File Offset: 0x00017222
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x0001902A File Offset: 0x0001722A
		[DataSourceProperty]
		public MPLobbyPartyPlayerVM Player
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
					base.OnPropertyChangedWithValue<MPLobbyPartyPlayerVM>(value, "Player");
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00019048 File Offset: 0x00017248
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00019050 File Offset: 0x00017250
		[DataSourceProperty]
		public MBBindingList<MPLobbyPartyPlayerVM> PartyFriends
		{
			get
			{
				return this._partyFriends;
			}
			set
			{
				if (value != this._partyFriends)
				{
					this._partyFriends = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyPartyPlayerVM>>(value, "PartyFriends");
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0001906E File Offset: 0x0001726E
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00019076 File Offset: 0x00017276
		[DataSourceProperty]
		public MBBindingList<StringPairItemWithActionVM> PlayerActions
		{
			get
			{
				return this._playerActions;
			}
			set
			{
				if (value != this._playerActions)
				{
					this._playerActions = value;
					base.OnPropertyChangedWithValue<MBBindingList<StringPairItemWithActionVM>>(value, "PlayerActions");
				}
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00019094 File Offset: 0x00017294
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0001909C File Offset: 0x0001729C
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
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x000190BF File Offset: 0x000172BF
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x000190C7 File Offset: 0x000172C7
		[DataSourceProperty]
		public string InGameText
		{
			get
			{
				return this._inGameText;
			}
			set
			{
				if (value != this._inGameText)
				{
					this._inGameText = value;
					base.OnPropertyChangedWithValue<string>(value, "InGameText");
				}
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000190EA File Offset: 0x000172EA
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x000190F2 File Offset: 0x000172F2
		[DataSourceProperty]
		public string OnlineText
		{
			get
			{
				return this._onlineText;
			}
			set
			{
				if (value != this._onlineText)
				{
					this._onlineText = value;
					base.OnPropertyChangedWithValue<string>(value, "OnlineText");
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00019115 File Offset: 0x00017315
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x0001911D File Offset: 0x0001731D
		[DataSourceProperty]
		public string OfflineText
		{
			get
			{
				return this._offlineText;
			}
			set
			{
				if (value != this._offlineText)
				{
					this._offlineText = value;
					base.OnPropertyChangedWithValue<string>(value, "OfflineText");
				}
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00019140 File Offset: 0x00017340
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x00019148 File Offset: 0x00017348
		[DataSourceProperty]
		public HintViewModel FriendListHint
		{
			get
			{
				return this._friendListHint;
			}
			set
			{
				if (value != this._friendListHint)
				{
					this._friendListHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FriendListHint");
				}
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00019166 File Offset: 0x00017366
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x0001916E File Offset: 0x0001736E
		[DataSourceProperty]
		public MBBindingList<MPLobbyFriendServiceVM> FriendServices
		{
			get
			{
				return this._friendServices;
			}
			set
			{
				if (value != this._friendServices)
				{
					this._friendServices = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyFriendServiceVM>>(value, "FriendServices");
				}
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0001918C File Offset: 0x0001738C
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00019194 File Offset: 0x00017394
		[DataSourceProperty]
		public MPLobbyFriendServiceVM ActiveService
		{
			get
			{
				return this._activeService;
			}
			set
			{
				if (value != this._activeService)
				{
					this._activeService = value;
					base.OnPropertyChangedWithValue<MPLobbyFriendServiceVM>(value, "ActiveService");
				}
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x000191B2 File Offset: 0x000173B2
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x000191BA File Offset: 0x000173BA
		[DataSourceProperty]
		public int TotalOnlineFriendCount
		{
			get
			{
				return this._totalOnlineFriendCount;
			}
			set
			{
				if (value != this._totalOnlineFriendCount)
				{
					this._totalOnlineFriendCount = value;
					base.OnPropertyChangedWithValue(value, "TotalOnlineFriendCount");
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x000191D8 File Offset: 0x000173D8
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x000191E0 File Offset: 0x000173E0
		[DataSourceProperty]
		public int NotificationCount
		{
			get
			{
				return this._notificationCount;
			}
			set
			{
				if (value != this._notificationCount)
				{
					this._notificationCount = value;
					base.OnPropertyChangedWithValue(value, "NotificationCount");
					this.HasNotification = (value > 0);
				}
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00019208 File Offset: 0x00017408
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00019210 File Offset: 0x00017410
		[DataSourceProperty]
		public bool HasNotification
		{
			get
			{
				return this._hasNotification;
			}
			set
			{
				if (value != this._hasNotification)
				{
					this._hasNotification = value;
					base.OnPropertyChangedWithValue(value, "HasNotification");
				}
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0001922E File Offset: 0x0001742E
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x00019236 File Offset: 0x00017436
		[DataSourceProperty]
		public InputKeyItemVM ToggleInputKey
		{
			get
			{
				return this._toggleInputKey;
			}
			set
			{
				if (value != this._toggleInputKey)
				{
					this._toggleInputKey = value;
					base.OnPropertyChanged("ToggleInputKey");
				}
			}
		}

		// Token: 0x04000376 RID: 886
		private const string _inviteFailedSoundEvent = "event:/ui/notification/quest_update";

		// Token: 0x04000377 RID: 887
		private List<LobbyNotification> _activeNotifications;

		// Token: 0x04000378 RID: 888
		private int _activeServiceIndex;

		// Token: 0x04000379 RID: 889
		private bool _isEnabled;

		// Token: 0x0400037A RID: 890
		private bool _isListEnabled = true;

		// Token: 0x0400037B RID: 891
		private bool _isPartyAvailable;

		// Token: 0x0400037C RID: 892
		private bool _isPartyFull;

		// Token: 0x0400037D RID: 893
		private bool _isPlayerActionsActive;

		// Token: 0x0400037E RID: 894
		private bool _isInParty;

		// Token: 0x0400037F RID: 895
		private MPLobbyPartyPlayerVM _player;

		// Token: 0x04000380 RID: 896
		private MBBindingList<MPLobbyPartyPlayerVM> _partyFriends;

		// Token: 0x04000381 RID: 897
		private MBBindingList<StringPairItemWithActionVM> _playerActions;

		// Token: 0x04000382 RID: 898
		private string _titleText;

		// Token: 0x04000383 RID: 899
		private string _inGameText;

		// Token: 0x04000384 RID: 900
		private string _onlineText;

		// Token: 0x04000385 RID: 901
		private string _offlineText;

		// Token: 0x04000386 RID: 902
		private int _totalOnlineFriendCount;

		// Token: 0x04000387 RID: 903
		private int _notificationCount;

		// Token: 0x04000388 RID: 904
		private bool _hasNotification;

		// Token: 0x04000389 RID: 905
		private HintViewModel _friendListHint;

		// Token: 0x0400038A RID: 906
		private MBBindingList<MPLobbyFriendServiceVM> _friendServices;

		// Token: 0x0400038B RID: 907
		private MPLobbyFriendServiceVM _activeService;

		// Token: 0x0400038C RID: 908
		private InputKeyItemVM _toggleInputKey;
	}
}
