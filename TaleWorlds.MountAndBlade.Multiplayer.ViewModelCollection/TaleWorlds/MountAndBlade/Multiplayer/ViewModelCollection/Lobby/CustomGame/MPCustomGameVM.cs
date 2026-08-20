using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Diamond.Lobby;
using TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData;
using TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.HostGame;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.HostGame.HostGameOptions;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.CustomGame
{
	// Token: 0x02000061 RID: 97
	public class MPCustomGameVM : ViewModel
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600092C RID: 2348 RVA: 0x0001D028 File Offset: 0x0001B228
		// (remove) Token: 0x0600092D RID: 2349 RVA: 0x0001D05C File Offset: 0x0001B25C
		public static event Action<bool> OnMapCheckingStateChanged;

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0001D08F File Offset: 0x0001B28F
		public static bool IsPingInfoAvailable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0001D094 File Offset: 0x0001B294
		public MPCustomGameVM(LobbyState lobbyState, MPCustomGameVM.CustomGameMode customGameMode)
		{
			this._lobbyState = lobbyState;
			this._currentCustomGameList = new List<GameServerEntry>();
			this._customGameMode = customGameMode;
			this.HostGame = new MPHostGameVM(this._lobbyState, this._customGameMode);
			this.FiltersData = new MPCustomGameFiltersVM();
			this.GameList = new MBBindingList<MPCustomGameItemVM>();
			this.SortController = new MPCustomGameSortControllerVM(ref this._gameList, this._customGameMode);
			this.CustomServerActionsList = new MBBindingList<StringPairItemWithActionVM>();
			this._currentCustomGameList = new List<GameServerEntry>();
			if (customGameMode == MPCustomGameVM.CustomGameMode.CustomServer)
			{
				this._lobbyState.RegisterForCustomServerAction(new Func<GameServerEntry, List<CustomServerAction>>(this.OnServerActionRequested));
			}
			this.UpdateCanJoinOfficialServersAsAdmin();
			this.InitializeCallbacks();
			this.RefreshValues();
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0001D148 File Offset: 0x0001B348
		private async void UpdateCanJoinOfficialServersAsAdmin()
		{
			Badge[] source = await NetworkMain.GameClient.GetPlayerBadges();
			this._canJoinOfficialServersAsAdmin = source.Any((Badge b) => b.StringId == "badge_official_server_admin");
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0001D181 File Offset: 0x0001B381
		private void InitializeCallbacks()
		{
			MPCustomGameFiltersVM filtersData = this.FiltersData;
			filtersData.OnFiltersApplied = (Action)Delegate.Combine(filtersData.OnFiltersApplied, new Action(this.RefreshFiltersAndSort));
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0001D1AA File Offset: 0x0001B3AA
		private void FinalizeCallbacks()
		{
			MPCustomGameFiltersVM filtersData = this.FiltersData;
			filtersData.OnFiltersApplied = (Action)Delegate.Remove(filtersData.OnFiltersApplied, new Action(this.RefreshFiltersAndSort));
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0001D1D4 File Offset: 0x0001B3D4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.IsPasswordProtectedHint = new HintViewModel(new TextObject("{=dMdmyb3Y}Password Protected", null), null);
			this.CreateServerText = new TextObject("{=gzdNEM76}Create a Game", null).ToString();
			this.CloseText = new TextObject("{=6MQaCah5}Join a Game", null).ToString();
			this.RefreshText = new TextObject("{=qFPBhVh4}Refresh", null).ToString();
			this.JoinText = new TextObject("{=lWDq0Uss}JOIN", null).ToString();
			this.PasswordText = new TextObject("{=8nJFaJio}Password", null).ToString();
			this.ServerNameText = new TextObject("{=OVcoYxj1}Server Name", null).ToString();
			this.GameTypeText = new TextObject("{=JPimShCw}Game Type", null).ToString();
			this.MapText = new TextObject("{=w9m11T1y}Map", null).ToString();
			this.PlayerCountText = new TextObject("{=RfXJdNye}Players", null).ToString();
			this.PingText = new TextObject("{=7qySRF2T}Ping", null).ToString();
			this.FirstFactionText = new TextObject("{=FhnKJODX}Faction A", null).ToString();
			this.SecondFactionText = new TextObject("{=a9TcHtVw}Faction B", null).ToString();
			this.RegionText = new TextObject("{=uoVKchoC}Region", null).ToString();
			this.PremadeMatchTypeText = new TextObject("{=OzifZbSB}Match Type", null).ToString();
			this.HostText = new TextObject("{=2baWg4Gq}Host", null).ToString();
			this.GameList.ApplyActionOnAllItems(delegate(MPCustomGameItemVM x)
			{
				x.RefreshValues();
			});
			this.SortController.RefreshValues();
			this.FiltersData.RefreshValues();
			MPHostGameVM hostGame = this.HostGame;
			if (hostGame == null)
			{
				return;
			}
			hostGame.RefreshValues();
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0001D398 File Offset: 0x0001B598
		public override void OnFinalize()
		{
			base.OnFinalize();
			if (this._lobbyState != null)
			{
				this._lobbyState.UnregisterForCustomServerAction(new Func<GameServerEntry, List<CustomServerAction>>(this.OnServerActionRequested));
			}
			InputKeyItemVM refreshInputKey = this.RefreshInputKey;
			if (refreshInputKey != null)
			{
				refreshInputKey.OnFinalize();
			}
			this.FinalizeCallbacks();
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0001D3D8 File Offset: 0x0001B5D8
		public void OnTick(float dt)
		{
			for (int i = 0; i < this.GameList.Count; i++)
			{
				this.GameList[i].UpdateIsFavorite();
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0001D40C File Offset: 0x0001B60C
		public void SetPremadeGameList(PremadeGameEntry[] entries)
		{
			this.OnGameSelected(null);
			this.GameList.Clear();
			if (entries != null)
			{
				foreach (PremadeGameEntry premadeGameInfo in entries)
				{
					this.GameList.Add(new MPCustomGameItemVM(premadeGameInfo, new Action<MPCustomGameItemVM>(this.OnJoinGame)));
				}
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0001D45D File Offset: 0x0001B65D
		public void SetCustomGameServerList(AvailableCustomGames availableCustomGames)
		{
			this.OnGameSelected(null);
			this._currentCustomGameList = availableCustomGames.CustomGameServerInfos;
			this.RefreshFiltersAndSort();
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0001D478 File Offset: 0x0001B678
		private void RefreshFiltersAndSort()
		{
			this.OnGameSelected(null);
			this.GameList.Clear();
			List<GameServerEntry> filteredServerList = this.FiltersData.GetFilteredServerList(this._currentCustomGameList);
			bool? hasCrossplayPrivilege = this._lobbyState.HasCrossplayPrivilege;
			bool flag = true;
			GameServerEntry.FilterGameServerEntriesBasedOnCrossplay(ref filteredServerList, hasCrossplayPrivilege.GetValueOrDefault() == flag & hasCrossplayPrivilege != null);
			foreach (GameServerEntry gameServerInfo in filteredServerList)
			{
				this.GameList.Add(new MPCustomGameItemVM(gameServerInfo, new Action<MPCustomGameItemVM>(this.OnGameSelected), new Action<MPCustomGameItemVM>(this.OnJoinGame), new Action<MPCustomGameItemVM>(this.OnShowActionsForEntry), new Action<MPCustomGameItemVM>(this.OnToggleFavoriteServer)));
			}
			this.SortController.SortByCurrentState();
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0001D558 File Offset: 0x0001B758
		public async void ExecuteRefresh()
		{
			if (this.IsEnabled)
			{
				if (this.IsRefreshing)
				{
					Debug.FailedAssert("Trying to refresh game list but list is already being refreshed", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\CustomGame\\MPCustomGameVM.cs", "ExecuteRefresh", 198);
				}
				else
				{
					this.IsRefreshing = true;
					this.OnGameSelected(null);
					this.GameList.Clear();
					Task task = null;
					if (this._customGameMode == MPCustomGameVM.CustomGameMode.CustomServer)
					{
						task = NetworkMain.GameClient.GetCustomGameServerList();
						MultiplayerOptions.Instance.CurrentOptionsCategory = MultiplayerOptions.OptionsCategory.Default;
					}
					else if (this._customGameMode == MPCustomGameVM.CustomGameMode.PremadeGame)
					{
						task = NetworkMain.GameClient.GetPremadeGameList();
						MultiplayerOptions.Instance.CurrentOptionsCategory = MultiplayerOptions.OptionsCategory.PremadeMatch;
					}
					if (task != null)
					{
						DateTime refreshBeginTime = DateTime.Now;
						await Task.WhenAny(new Task[]
						{
							task,
							Task.Delay(10000)
						});
						TimeSpan timeSpan = DateTime.Now - refreshBeginTime;
						if (timeSpan.TotalSeconds < 3.0)
						{
							await Task.Delay((int)((3.0 - timeSpan.TotalSeconds) * 1000.0));
						}
					}
					MultiplayerOptions.Instance.OnGameTypeChanged(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
					foreach (GenericHostGameOptionDataVM genericHostGameOptionDataVM in this.HostGame.HostGameOptions.GeneralOptions)
					{
						MultipleSelectionHostGameOptionDataVM multipleSelectionHostGameOptionDataVM = genericHostGameOptionDataVM as MultipleSelectionHostGameOptionDataVM;
						if (multipleSelectionHostGameOptionDataVM != null)
						{
							multipleSelectionHostGameOptionDataVM.RefreshList();
						}
					}
					this.IsRefreshing = false;
				}
			}
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0001D594 File Offset: 0x0001B794
		private void OnShowActionsForEntry(MPCustomGameItemVM serverVM)
		{
			if (((serverVM != null) ? serverVM.GameServerInfo : null) == null)
			{
				return;
			}
			this.CustomServerActionsList.Clear();
			List<CustomServerAction> customActionsForServer = this._lobbyState.GetCustomActionsForServer(serverVM.GameServerInfo);
			if (customActionsForServer.Count > 0)
			{
				for (int i = 0; i < customActionsForServer.Count; i++)
				{
					CustomServerAction customServerAction = customActionsForServer[i];
					this.CustomServerActionsList.Add(new StringPairItemWithActionVM(new Action<object>(this.ExecuteSelectCustomServerAction), customServerAction.Name, customServerAction.Name, customServerAction));
				}
			}
			if (this.CustomServerActionsList.Count > 0)
			{
				this.IsCustomServerActionsActive = false;
				this.IsCustomServerActionsActive = true;
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0001D634 File Offset: 0x0001B834
		private void OnGameSelected(MPCustomGameItemVM gameItem)
		{
			if (this.SelectedGame != null)
			{
				this.SelectedGame.IsSelected = false;
			}
			this.SelectedGame = gameItem;
			if (this.SelectedGame != null)
			{
				this.SelectedGame.IsSelected = true;
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0001D665 File Offset: 0x0001B865
		public void ExecuteJoinSelectedGame()
		{
			if (this.IsJoinEnabled)
			{
				this.OnJoinGame(this.SelectedGame);
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0001D67C File Offset: 0x0001B87C
		public void OnJoinGame(MPCustomGameItemVM gameItem)
		{
			if (gameItem == null)
			{
				Debug.FailedAssert("Server to join is null.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\CustomGame\\MPCustomGameVM.cs", "OnJoinGame", 299);
				return;
			}
			if (gameItem.IsPasswordProtected)
			{
				string titleText = GameTexts.FindText("str_password_required", null).ToString();
				string text = GameTexts.FindText("str_enter_password", null).ToString();
				string affirmativeText = GameTexts.FindText("str_ok", null).ToString();
				string negativeText = GameTexts.FindText("str_cancel", null).ToString();
				InformationManager.ShowTextInquiry(new TextInquiryData(titleText, text, true, true, affirmativeText, negativeText, this.GetOnTryPasswordForServerAction(gameItem), null, true, null, "", ""), false, false);
				return;
			}
			if (this._customGameMode == MPCustomGameVM.CustomGameMode.CustomServer)
			{
				this.JoinCustomGame(gameItem.GameServerInfo, "", false);
				return;
			}
			if (this._customGameMode == MPCustomGameVM.CustomGameMode.PremadeGame)
			{
				this.JoinPremadeGame(gameItem.PremadeGameInfo, "");
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0001D74C File Offset: 0x0001B94C
		private void OnToggleFavoriteServer(MPCustomGameItemVM gameItem)
		{
			GameServerEntry gameServerInfo = gameItem.GameServerInfo;
			FavoriteServerData item;
			if (MultiplayerLocalDataManager.Instance.FavoriteServers.TryGetServerData(gameServerInfo, out item))
			{
				MultiplayerLocalDataManager.Instance.FavoriteServers.RemoveEntry(item);
				return;
			}
			FavoriteServerData item2 = FavoriteServerData.CreateFrom(gameServerInfo);
			MultiplayerLocalDataManager.Instance.FavoriteServers.AddEntry(item2);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0001D79C File Offset: 0x0001B99C
		private Action<string> GetOnTryPasswordForServerAction(MPCustomGameItemVM serverItem)
		{
			if (this._customGameMode == MPCustomGameVM.CustomGameMode.CustomServer)
			{
				GameServerEntry serverInfo = serverItem.GameServerInfo;
				return delegate(string passwordInput)
				{
					this.JoinCustomGame(serverInfo, passwordInput, false);
				};
			}
			if (this._customGameMode == MPCustomGameVM.CustomGameMode.PremadeGame)
			{
				PremadeGameEntry serverInfo = serverItem.PremadeGameInfo;
				return delegate(string passwordInput)
				{
					this.JoinPremadeGame(serverInfo, passwordInput);
				};
			}
			return delegate(string _)
			{
				Debug.FailedAssert("Fell through game modes, should never happen", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\CustomGame\\MPCustomGameVM.cs", "GetOnTryPasswordForServerAction", 353);
			};
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0001D824 File Offset: 0x0001BA24
		private List<CustomServerAction> OnServerActionRequested(GameServerEntry serverEntry)
		{
			List<CustomServerAction> list = new List<CustomServerAction>();
			if (this._canJoinOfficialServersAsAdmin || !serverEntry.IsOfficial)
			{
				Action<string> <>9__1;
				CustomServerAction item = new CustomServerAction(delegate()
				{
					string titleText = new TextObject("{=FzG3CmEe}Join as Admin", null).ToString();
					string text = new TextObject("{=MNXyaVCT}Enter Admin Password", null).ToString();
					bool isAffirmativeOptionShown = true;
					bool isNegativeOptionShown = true;
					string affirmativeText = new TextObject("{=es0Y3Bxc}Join", null).ToString();
					string negativeText = new TextObject("{=3CpNUnVl}Cancel", null).ToString();
					Action<string> affirmativeAction;
					if ((affirmativeAction = <>9__1) == null)
					{
						affirmativeAction = (<>9__1 = delegate(string passwordInput)
						{
							this.JoinCustomGame(serverEntry, passwordInput, true);
						});
					}
					InformationManager.ShowTextInquiry(new TextInquiryData(titleText, text, isAffirmativeOptionShown, isNegativeOptionShown, affirmativeText, negativeText, affirmativeAction, null, true, null, "", ""), false, false);
				}, serverEntry, new TextObject("{=FzG3CmEe}Join as Admin", null).ToString());
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0001D890 File Offset: 0x0001BA90
		private async void JoinCustomGame(GameServerEntry selectedServer, string passwordInput = "", bool isJoinAsAdmin = false)
		{
			Action<bool> onMapCheckingStateChanged = MPCustomGameVM.OnMapCheckingStateChanged;
			if (onMapCheckingStateChanged != null)
			{
				onMapCheckingStateChanged(true);
			}
			ValueTuple<bool, string> valueTuple = await MapCheckHelpers.CheckMaps(selectedServer);
			Action<bool> onMapCheckingStateChanged2 = MPCustomGameVM.OnMapCheckingStateChanged;
			if (onMapCheckingStateChanged2 != null)
			{
				onMapCheckingStateChanged2(false);
			}
			if (valueTuple.Item1)
			{
				this._lobbyState.OnClientRefusedToJoinCustomServer(selectedServer);
				string text = new TextObject("{=sVVaMyvb}You don't have at least one map ({MAP_NAME}) being played on the server or the local map is not identical. Download all missing maps from the server if you would like to join it.", null).SetTextVariable("MAP_NAME", valueTuple.Item2).ToString();
				InformationManager.ShowInquiry(new InquiryData(GameTexts.FindText("str_couldnt_join_server", null).ToString(), text, false, true, "", GameTexts.FindText("str_dismiss", null).ToString(), null, null, "", 0f, null, null, null), false, false);
			}
			else
			{
				TaskAwaiter<bool> taskAwaiter = NetworkMain.GameClient.RequestJoinCustomGame(selectedServer.Id, passwordInput, isJoinAsAdmin).GetAwaiter();
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<bool> taskAwaiter2;
					taskAwaiter = taskAwaiter2;
					taskAwaiter2 = default(TaskAwaiter<bool>);
				}
				if (!taskAwaiter.GetResult())
				{
					InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_couldnt_join_server", null).ToString(), true, false, GameTexts.FindText("str_ok", null).ToString(), "", null, null, "", 0f, null, null, null), false, false);
				}
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0001D8E1 File Offset: 0x0001BAE1
		private void JoinPremadeGame(PremadeGameEntry selectedGame, string passwordInput = "")
		{
			NetworkMain.GameClient.RequestToJoinPremadeGame(selectedGame.Id, passwordInput);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0001D8F4 File Offset: 0x0001BAF4
		private void ExecuteSelectCustomServerAction(object actionParam)
		{
			(actionParam as CustomServerAction).Execute();
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0001D906 File Offset: 0x0001BB06
		public void ExecuteOpenCreateGamePanel()
		{
			if (this.CanPlayerCreateGame)
			{
				this.IsCreateGamePanelActive = true;
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0001D917 File Offset: 0x0001BB17
		public void ExecuteCloseCreateGamePanel()
		{
			this.IsCreateGamePanelActive = false;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0001D920 File Offset: 0x0001BB20
		private void UpdateCanPlayerCreateGame()
		{
			this.CanPlayerCreateGame = ((this.IsPlayerBasedCustomBattleEnabled || this.IsPremadeGameEnabled) && (this.IsPartyLeader || !this.IsInParty));
			if (!this.CanPlayerCreateGame)
			{
				this.IsCreateGamePanelActive = false;
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0001D95E File Offset: 0x0001BB5E
		private void UpdateIsJoinEnabled()
		{
			this.IsJoinEnabled = (this.IsAnyGameSelected && (this.IsPartyLeader || !this.IsInParty));
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0001D985 File Offset: 0x0001BB85
		public void SetRefreshInputKey(HotKey hotKey)
		{
			this.RefreshInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0001D994 File Offset: 0x0001BB94
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x0001D99C File Offset: 0x0001BB9C
		public InputKeyItemVM RefreshInputKey
		{
			get
			{
				return this._refreshInputKey;
			}
			set
			{
				if (value != this._refreshInputKey)
				{
					this._refreshInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "RefreshInputKey");
				}
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0001D9BA File Offset: 0x0001BBBA
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x0001D9C2 File Offset: 0x0001BBC2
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
					if (this.IsEnabled && !this.IsRefreshing)
					{
						this.ExecuteRefresh();
					}
				}
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0001D9F6 File Offset: 0x0001BBF6
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x0001D9FE File Offset: 0x0001BBFE
		[DataSourceProperty]
		public bool IsAnyGameSelected
		{
			get
			{
				return this._isAnyGameSelected;
			}
			set
			{
				if (value != this._isAnyGameSelected)
				{
					this._isAnyGameSelected = value;
					base.OnPropertyChangedWithValue(value, "IsAnyGameSelected");
					this.UpdateIsJoinEnabled();
				}
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x0001DA22 File Offset: 0x0001BC22
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x0001DA2A File Offset: 0x0001BC2A
		[DataSourceProperty]
		public bool IsCreateGamePanelActive
		{
			get
			{
				return this._isCreateGamePanelActive;
			}
			set
			{
				if (value != this._isCreateGamePanelActive)
				{
					this._isCreateGamePanelActive = value;
					base.OnPropertyChangedWithValue(value, "IsCreateGamePanelActive");
				}
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x0001DA48 File Offset: 0x0001BC48
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x0001DA50 File Offset: 0x0001BC50
		[DataSourceProperty]
		public bool CanPlayerCreateGame
		{
			get
			{
				return this._canPlayerCreateGame;
			}
			set
			{
				if (value != this._canPlayerCreateGame)
				{
					this._canPlayerCreateGame = value;
					base.OnPropertyChangedWithValue(value, "CanPlayerCreateGame");
				}
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x0001DA6E File Offset: 0x0001BC6E
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x0001DA76 File Offset: 0x0001BC76
		[DataSourceProperty]
		public bool IsJoinEnabled
		{
			get
			{
				return this._isJoinEnabled;
			}
			set
			{
				if (value != this._isJoinEnabled)
				{
					this._isJoinEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsJoinEnabled");
				}
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0001DA94 File Offset: 0x0001BC94
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x0001DA9C File Offset: 0x0001BC9C
		[DataSourceProperty]
		public MPCustomGameItemVM SelectedGame
		{
			get
			{
				return this._selectedGame;
			}
			set
			{
				if (value != this._selectedGame)
				{
					this._selectedGame = value;
					base.OnPropertyChangedWithValue<MPCustomGameItemVM>(value, "SelectedGame");
					this.IsAnyGameSelected = (this._selectedGame != null);
				}
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0001DAC9 File Offset: 0x0001BCC9
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x0001DAD1 File Offset: 0x0001BCD1
		[DataSourceProperty]
		public MPCustomGameFiltersVM FiltersData
		{
			get
			{
				return this._filtersData;
			}
			set
			{
				if (value != this._filtersData)
				{
					this._filtersData = value;
					base.OnPropertyChangedWithValue<MPCustomGameFiltersVM>(value, "FiltersData");
				}
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0001DAEF File Offset: 0x0001BCEF
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x0001DAF7 File Offset: 0x0001BCF7
		[DataSourceProperty]
		public MPHostGameVM HostGame
		{
			get
			{
				return this._hostGame;
			}
			set
			{
				if (value != this._hostGame)
				{
					this._hostGame = value;
					base.OnPropertyChangedWithValue<MPHostGameVM>(value, "HostGame");
				}
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0001DB15 File Offset: 0x0001BD15
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x0001DB1D File Offset: 0x0001BD1D
		[DataSourceProperty]
		public MPCustomGameSortControllerVM SortController
		{
			get
			{
				return this._sortController;
			}
			set
			{
				if (value != this._sortController)
				{
					this._sortController = value;
					base.OnPropertyChangedWithValue<MPCustomGameSortControllerVM>(value, "SortController");
				}
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0001DB3B File Offset: 0x0001BD3B
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x0001DB43 File Offset: 0x0001BD43
		[DataSourceProperty]
		public MBBindingList<MPCustomGameItemVM> GameList
		{
			get
			{
				return this._gameList;
			}
			set
			{
				if (value != this._gameList)
				{
					this._gameList = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPCustomGameItemVM>>(value, "GameList");
				}
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0001DB61 File Offset: 0x0001BD61
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x0001DB69 File Offset: 0x0001BD69
		[DataSourceProperty]
		public HintViewModel IsPasswordProtectedHint
		{
			get
			{
				return this._isPasswordProtectedHint;
			}
			set
			{
				if (value != this._isPasswordProtectedHint)
				{
					this._isPasswordProtectedHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "IsPasswordProtectedHint");
				}
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0001DB87 File Offset: 0x0001BD87
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x0001DB8F File Offset: 0x0001BD8F
		[DataSourceProperty]
		public bool IsRefreshing
		{
			get
			{
				return this._isRefreshing;
			}
			set
			{
				if (value != this._isRefreshing)
				{
					this._isRefreshing = value;
					base.OnPropertyChangedWithValue(value, "IsRefreshing");
				}
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0001DBAD File Offset: 0x0001BDAD
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x0001DBB5 File Offset: 0x0001BDB5
		[DataSourceProperty]
		public bool IsPartyLeader
		{
			get
			{
				return this._isPartyLeader;
			}
			set
			{
				if (value != this._isPartyLeader)
				{
					this._isPartyLeader = value;
					base.OnPropertyChangedWithValue(value, "IsPartyLeader");
					this.UpdateCanPlayerCreateGame();
					this.UpdateIsJoinEnabled();
				}
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x0001DBDF File Offset: 0x0001BDDF
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x0001DBE7 File Offset: 0x0001BDE7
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
					this.UpdateCanPlayerCreateGame();
					this.UpdateIsJoinEnabled();
				}
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0001DC11 File Offset: 0x0001BE11
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x0001DC19 File Offset: 0x0001BE19
		[DataSourceProperty]
		public string CreateServerText
		{
			get
			{
				return this._createServerText;
			}
			set
			{
				if (value != this._createServerText)
				{
					this._createServerText = value;
					base.OnPropertyChangedWithValue<string>(value, "CreateServerText");
				}
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x0001DC3C File Offset: 0x0001BE3C
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x0001DC44 File Offset: 0x0001BE44
		[DataSourceProperty]
		public bool IsCustomServerActionsActive
		{
			get
			{
				return this._isCustomServerActionsActive;
			}
			set
			{
				if (value != this._isCustomServerActionsActive)
				{
					this._isCustomServerActionsActive = value;
					base.OnPropertyChangedWithValue(value, "IsCustomServerActionsActive");
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0001DC62 File Offset: 0x0001BE62
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0001DC6A File Offset: 0x0001BE6A
		[DataSourceProperty]
		public string CloseText
		{
			get
			{
				return this._closeText;
			}
			set
			{
				if (value != this._closeText)
				{
					this._closeText = value;
					base.OnPropertyChangedWithValue<string>(value, "CloseText");
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x0001DC8D File Offset: 0x0001BE8D
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x0001DC95 File Offset: 0x0001BE95
		[DataSourceProperty]
		public string RefreshText
		{
			get
			{
				return this._refreshText;
			}
			set
			{
				if (value != this._refreshText)
				{
					this._refreshText = value;
					base.OnPropertyChangedWithValue<string>(value, "RefreshText");
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x0001DCB8 File Offset: 0x0001BEB8
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x0001DCC0 File Offset: 0x0001BEC0
		[DataSourceProperty]
		public string JoinText
		{
			get
			{
				return this._joinText;
			}
			set
			{
				if (value != this._joinText)
				{
					this._joinText = value;
					base.OnPropertyChangedWithValue<string>(value, "JoinText");
				}
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0001DCE3 File Offset: 0x0001BEE3
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x0001DCEB File Offset: 0x0001BEEB
		[DataSourceProperty]
		public string ServerNameText
		{
			get
			{
				return this._serverNameText;
			}
			set
			{
				if (value != this._serverNameText)
				{
					this._serverNameText = value;
					base.OnPropertyChangedWithValue<string>(value, "ServerNameText");
				}
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x0001DD0E File Offset: 0x0001BF0E
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x0001DD16 File Offset: 0x0001BF16
		[DataSourceProperty]
		public string GameTypeText
		{
			get
			{
				return this._gameTypeText;
			}
			set
			{
				if (value != this._gameTypeText)
				{
					this._gameTypeText = value;
					base.OnPropertyChangedWithValue<string>(value, "GameTypeText");
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x0001DD39 File Offset: 0x0001BF39
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x0001DD41 File Offset: 0x0001BF41
		[DataSourceProperty]
		public string MapText
		{
			get
			{
				return this._mapText;
			}
			set
			{
				if (value != this._mapText)
				{
					this._mapText = value;
					base.OnPropertyChangedWithValue<string>(value, "MapText");
				}
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x0001DD64 File Offset: 0x0001BF64
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x0001DD6C File Offset: 0x0001BF6C
		[DataSourceProperty]
		public string PlayerCountText
		{
			get
			{
				return this._playerCountText;
			}
			set
			{
				if (value != this._playerCountText)
				{
					this._playerCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "PlayerCountText");
				}
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0001DD8F File Offset: 0x0001BF8F
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x0001DD97 File Offset: 0x0001BF97
		[DataSourceProperty]
		public string PingText
		{
			get
			{
				return this._pingText;
			}
			set
			{
				if (value != this._pingText)
				{
					this._pingText = value;
					base.OnPropertyChangedWithValue<string>(value, "PingText");
				}
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x0001DDBA File Offset: 0x0001BFBA
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x0001DDC2 File Offset: 0x0001BFC2
		[DataSourceProperty]
		public string PasswordText
		{
			get
			{
				return this._passwordText;
			}
			set
			{
				if (value != this._passwordText)
				{
					this._passwordText = value;
					base.OnPropertyChangedWithValue<string>(value, "PasswordText");
				}
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x0001DDE5 File Offset: 0x0001BFE5
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x0001DDED File Offset: 0x0001BFED
		[DataSourceProperty]
		public string FirstFactionText
		{
			get
			{
				return this._firstFactionText;
			}
			set
			{
				if (value != this._firstFactionText)
				{
					this._firstFactionText = value;
					base.OnPropertyChanged("FirstFactionText");
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x0001DE0F File Offset: 0x0001C00F
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x0001DE17 File Offset: 0x0001C017
		[DataSourceProperty]
		public string SecondFactionText
		{
			get
			{
				return this._secondFactionText;
			}
			set
			{
				if (value != this._secondFactionText)
				{
					this._secondFactionText = value;
					base.OnPropertyChanged("SecondFactionText");
				}
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x0001DE39 File Offset: 0x0001C039
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x0001DE41 File Offset: 0x0001C041
		[DataSourceProperty]
		public string RegionText
		{
			get
			{
				return this._regionText;
			}
			set
			{
				if (value != this._regionText)
				{
					this._regionText = value;
					base.OnPropertyChanged("RegionText");
				}
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x0001DE63 File Offset: 0x0001C063
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x0001DE6B File Offset: 0x0001C06B
		[DataSourceProperty]
		public string PremadeMatchTypeText
		{
			get
			{
				return this._premadeMatchTypeText;
			}
			set
			{
				if (value != this._premadeMatchTypeText)
				{
					this._premadeMatchTypeText = value;
					base.OnPropertyChanged("PremadeMatchTypeText");
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0001DE8D File Offset: 0x0001C08D
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x0001DE95 File Offset: 0x0001C095
		[DataSourceProperty]
		public string HostText
		{
			get
			{
				return this._hostText;
			}
			set
			{
				if (value != this._hostText)
				{
					this._hostText = value;
					base.OnPropertyChanged("HostText");
				}
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0001DEB7 File Offset: 0x0001C0B7
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x0001DEC0 File Offset: 0x0001C0C0
		[DataSourceProperty]
		public bool IsPlayerBasedCustomBattleEnabled
		{
			get
			{
				return this._isPlayerBasedCustomBattleEnabled;
			}
			set
			{
				if (this._customGameMode == MPCustomGameVM.CustomGameMode.CustomServer)
				{
					this.CreateServerText = (value ? new TextObject("{=gzdNEM76}Create a Game", null).ToString() : new TextObject("{=LrE2cUnG}Currently Disabled", null).ToString());
					if (value != this._isPlayerBasedCustomBattleEnabled)
					{
						this._isPlayerBasedCustomBattleEnabled = value;
						base.OnPropertyChangedWithValue(value, "IsPlayerBasedCustomBattleEnabled");
						this.UpdateCanPlayerCreateGame();
					}
				}
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0001DF22 File Offset: 0x0001C122
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x0001DF2C File Offset: 0x0001C12C
		public bool IsPremadeGameEnabled
		{
			get
			{
				return this._isPremadeGameEnabled;
			}
			set
			{
				if (this._customGameMode == MPCustomGameVM.CustomGameMode.PremadeGame)
				{
					this.CreateServerText = (value ? new TextObject("{=gzdNEM76}Create a Game", null).ToString() : new TextObject("{=LrE2cUnG}Currently Disabled", null).ToString());
					if (value != this._isPremadeGameEnabled)
					{
						this._isPremadeGameEnabled = value;
						base.OnPropertyChangedWithValue(value, "IsPremadeGameEnabled");
						this.UpdateCanPlayerCreateGame();
					}
				}
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0001DF8F File Offset: 0x0001C18F
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x0001DF97 File Offset: 0x0001C197
		[DataSourceProperty]
		public MBBindingList<StringPairItemWithActionVM> CustomServerActionsList
		{
			get
			{
				return this._customServerActionsList;
			}
			set
			{
				if (value != this._customServerActionsList)
				{
					this._customServerActionsList = value;
					base.OnPropertyChangedWithValue<MBBindingList<StringPairItemWithActionVM>>(value, "CustomServerActionsList");
				}
			}
		}

		// Token: 0x04000441 RID: 1089
		private readonly LobbyState _lobbyState;

		// Token: 0x04000442 RID: 1090
		private List<GameServerEntry> _currentCustomGameList;

		// Token: 0x04000443 RID: 1091
		private MPCustomGameVM.CustomGameMode _customGameMode;

		// Token: 0x04000444 RID: 1092
		private bool _canJoinOfficialServersAsAdmin;

		// Token: 0x04000445 RID: 1093
		private const string _officialServerAdminBadgeName = "badge_official_server_admin";

		// Token: 0x04000446 RID: 1094
		private InputKeyItemVM _refreshInputKey;

		// Token: 0x04000447 RID: 1095
		private bool _isEnabled;

		// Token: 0x04000448 RID: 1096
		private bool _isRefreshing;

		// Token: 0x04000449 RID: 1097
		private bool _isPlayerBasedCustomBattleEnabled;

		// Token: 0x0400044A RID: 1098
		private bool _isPremadeGameEnabled;

		// Token: 0x0400044B RID: 1099
		private bool _isInParty;

		// Token: 0x0400044C RID: 1100
		private bool _isPartyLeader;

		// Token: 0x0400044D RID: 1101
		private bool _isCustomServerActionsActive;

		// Token: 0x0400044E RID: 1102
		private bool _isAnyGameSelected;

		// Token: 0x0400044F RID: 1103
		private bool _isCreateGamePanelActive;

		// Token: 0x04000450 RID: 1104
		private bool _canPlayerCreateGame;

		// Token: 0x04000451 RID: 1105
		private bool _isJoinEnabled;

		// Token: 0x04000452 RID: 1106
		private MPCustomGameItemVM _selectedGame;

		// Token: 0x04000453 RID: 1107
		private MPCustomGameFiltersVM _filtersData;

		// Token: 0x04000454 RID: 1108
		private MPHostGameVM _hostGame;

		// Token: 0x04000455 RID: 1109
		private MPCustomGameSortControllerVM _sortController;

		// Token: 0x04000456 RID: 1110
		private MBBindingList<MPCustomGameItemVM> _gameList;

		// Token: 0x04000457 RID: 1111
		private MBBindingList<StringPairItemWithActionVM> _customServerActionsList;

		// Token: 0x04000458 RID: 1112
		private string _createServerText;

		// Token: 0x04000459 RID: 1113
		private string _closeText;

		// Token: 0x0400045A RID: 1114
		private string _refreshText;

		// Token: 0x0400045B RID: 1115
		private string _joinText;

		// Token: 0x0400045C RID: 1116
		private string _serverNameText;

		// Token: 0x0400045D RID: 1117
		private string _gameTypeText;

		// Token: 0x0400045E RID: 1118
		private string _mapText;

		// Token: 0x0400045F RID: 1119
		private string _playerCountText;

		// Token: 0x04000460 RID: 1120
		private string _pingText;

		// Token: 0x04000461 RID: 1121
		private string _passwordText;

		// Token: 0x04000462 RID: 1122
		private string _firstFactionText;

		// Token: 0x04000463 RID: 1123
		private string _secondFactionText;

		// Token: 0x04000464 RID: 1124
		private string _regionText;

		// Token: 0x04000465 RID: 1125
		private string _premadeMatchTypeText;

		// Token: 0x04000466 RID: 1126
		private string _hostText;

		// Token: 0x04000467 RID: 1127
		private HintViewModel _isPasswordProtectedHint;

		// Token: 0x0200013D RID: 317
		public enum CustomGameMode
		{
			// Token: 0x04000978 RID: 2424
			CustomServer,
			// Token: 0x04000979 RID: 2425
			PremadeGame
		}
	}
}
