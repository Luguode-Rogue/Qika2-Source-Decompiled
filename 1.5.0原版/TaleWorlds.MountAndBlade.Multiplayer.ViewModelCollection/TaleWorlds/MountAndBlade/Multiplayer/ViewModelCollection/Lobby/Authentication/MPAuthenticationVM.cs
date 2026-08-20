using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Authentication
{
	// Token: 0x02000076 RID: 118
	public class MPAuthenticationVM : ViewModel
	{
		// Token: 0x06000BA3 RID: 2979 RVA: 0x00022E4C File Offset: 0x0002104C
		public MPAuthenticationVM(LobbyState lobbyState)
		{
			this._lobbyState = lobbyState;
			this._hasPrivilege = this._lobbyState.HasMultiplayerPrivilege;
			LobbyState lobbyState2 = this._lobbyState;
			lobbyState2.OnMultiplayerPrivilegeUpdated = (Action<bool>)Delegate.Combine(lobbyState2.OnMultiplayerPrivilegeUpdated, new Action<bool>(this.OnMultiplayerPrivilegeUpdated));
			InternetAvailabilityChecker.OnInternetConnectionAvailabilityChanged = (Action<bool>)Delegate.Combine(InternetAvailabilityChecker.OnInternetConnectionAvailabilityChanged, new Action<bool>(this.OnInternetConnectionAvailabilityChanged));
			this.AuthenticationDebug = new MPAuthenticationDebugVM();
			this.AuthenticationDebug.IsEnabled = this.IsDebugAuthenticationEnabled();
			this.RefreshValues();
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00022F38 File Offset: 0x00021138
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ExitText = new TextObject("{=exitMenuOption}Exit", null).ToString();
			this.LoginText = new TextObject("{=lugGPVOb}Login", null).ToString();
			this.TitleText = this._idleTitle.ToString();
			this.MessageText = this._idleMessage.ToString();
			this.CommunityGamesText = new TextObject("{=SIIgjILk}Community Games", null).ToString();
			this.AuthenticationDebug.RefreshValues();
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00022FBC File Offset: 0x000211BC
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.OnFinalize();
			}
			LobbyState lobbyState = this._lobbyState;
			lobbyState.OnMultiplayerPrivilegeUpdated = (Action<bool>)Delegate.Remove(lobbyState.OnMultiplayerPrivilegeUpdated, new Action<bool>(this.OnMultiplayerPrivilegeUpdated));
			InternetAvailabilityChecker.OnInternetConnectionAvailabilityChanged = (Action<bool>)Delegate.Remove(InternetAvailabilityChecker.OnInternetConnectionAvailabilityChanged, new Action<bool>(this.OnInternetConnectionAvailabilityChanged));
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00023038 File Offset: 0x00021238
		private bool IsDebugAuthenticationEnabled()
		{
			return Utilities.CommandLineArgumentExists("/forceMultiplayerDebugLogin") || (MBCommon.IsDebugMode && Module.CurrentModule.StartupInfo.StartupType != GameStartupType.Multiplayer);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00023068 File Offset: 0x00021268
		public void OnTick(float dt)
		{
			if (!this.IsEnabled || this._lobbyState == null)
			{
				return;
			}
			LobbyClient.State currentState = NetworkMain.GameClient.CurrentState;
			if (currentState != LobbyClient.State.Working && currentState != LobbyClient.State.Connected)
			{
				bool flag = currentState == LobbyClient.State.SessionRequested;
			}
			if (this._hasPrivilege != null && !this._hasPrivilege.Value)
			{
				this.TitleText = this._idleTitle.ToString();
				this.MessageText = this._noAccessMessage.ToString();
				return;
			}
			if (this._lobbyState.IsLoggingIn)
			{
				this.IsLoginRequestActive = true;
				this.TitleText = this._loggingInTitle.ToString();
				this.MessageText = this._loggingInMessage.ToString();
				return;
			}
			this.IsLoginRequestActive = false;
			this.TitleText = this._idleTitle.ToString();
			this.MessageText = this._idleMessage.ToString();
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00023140 File Offset: 0x00021340
		public void ExecuteExit()
		{
			LobbyClient.State currentState = NetworkMain.GameClient.CurrentState;
			if (currentState == LobbyClient.State.Idle)
			{
				InformationManager.ShowInquiry(new InquiryData(GameTexts.FindText("str_exit", null).ToString(), GameTexts.FindText("str_mp_exit_query", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), delegate()
				{
					this.OnExit();
				}, null, "", 0f, null, null, null), false, false);
				return;
			}
			TextObject textObject = MPAuthenticationVM.CantLogoutSearchingForMatchTextObject;
			if (currentState == LobbyClient.State.Working || currentState == LobbyClient.State.Connected || currentState == LobbyClient.State.SessionRequested)
			{
				textObject = MPAuthenticationVM.CantLogoutLoggingInTextObject;
			}
			InformationManager.ShowInquiry(new InquiryData(GameTexts.FindText("str_exit", null).ToString(), textObject.ToString(), true, false, GameTexts.FindText("str_ok", null).ToString(), null, null, null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00023220 File Offset: 0x00021420
		private void OnExit()
		{
			LobbyState lobbyState = this._lobbyState;
			if (lobbyState == null || !lobbyState.IsLoggingIn)
			{
				if (Module.CurrentModule.StartupInfo.StartupType == GameStartupType.Multiplayer)
				{
					MBInitialScreenBase.DoExitButtonAction();
					return;
				}
				Game.Current.GameStateManager.PopState(0);
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0002326C File Offset: 0x0002146C
		public async void ExecuteLogin()
		{
			LobbyState lobbyState = this._lobbyState;
			if (lobbyState == null || !lobbyState.IsLoggingIn)
			{
				try
				{
					await this._lobbyState.TryLogin();
				}
				catch (Exception ex)
				{
					Debug.Print(ex.StackTrace ?? "", 0, Debug.DebugColor.White, 17592186044416UL);
				}
			}
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x000232A5 File Offset: 0x000214A5
		private void OnMultiplayerPrivilegeUpdated(bool hasPrivilege)
		{
			this._hasPrivilege = new bool?(hasPrivilege);
			this.UpdateCanTryLogin();
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000232B9 File Offset: 0x000214B9
		private void OnInternetConnectionAvailabilityChanged(bool isInternetAvailable)
		{
			this.UpdatePrivilegeInformation();
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x000232C1 File Offset: 0x000214C1
		private void UpdateCanTryLogin()
		{
			this.CanTryLogin = (this._hasPrivilege.GetValueOrDefault() && !this._lobbyState.IsLoggingIn);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000232E7 File Offset: 0x000214E7
		private void UpdatePrivilegeInformation()
		{
			LobbyState lobbyState = this._lobbyState;
			if (lobbyState == null)
			{
				return;
			}
			lobbyState.UpdateHasMultiplayerPrivilege();
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x000232FA File Offset: 0x000214FA
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x00023302 File Offset: 0x00021502
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00023320 File Offset: 0x00021520
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x00023328 File Offset: 0x00021528
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x00023346 File Offset: 0x00021546
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x0002334E File Offset: 0x0002154E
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
					if (this.IsEnabled)
					{
						this.UpdatePrivilegeInformation();
					}
				}
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x0002337A File Offset: 0x0002157A
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x00023382 File Offset: 0x00021582
		[DataSourceProperty]
		public bool IsLoginRequestActive
		{
			get
			{
				return this._isLoginRequestActive;
			}
			set
			{
				if (value != this._isLoginRequestActive)
				{
					this._isLoginRequestActive = value;
					base.OnPropertyChangedWithValue(value, "IsLoginRequestActive");
					this.UpdateCanTryLogin();
				}
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x000233A6 File Offset: 0x000215A6
		// (set) Token: 0x06000BB8 RID: 3000 RVA: 0x000233AE File Offset: 0x000215AE
		[DataSourceProperty]
		public bool CanTryLogin
		{
			get
			{
				return this._canTryLogin;
			}
			set
			{
				if (value != this._canTryLogin)
				{
					this._canTryLogin = value;
					base.OnPropertyChangedWithValue(value, "CanTryLogin");
				}
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x000233CC File Offset: 0x000215CC
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x000233D4 File Offset: 0x000215D4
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

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x000233F7 File Offset: 0x000215F7
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x000233FF File Offset: 0x000215FF
		[DataSourceProperty]
		public string MessageText
		{
			get
			{
				return this._messageText;
			}
			set
			{
				if (value != this._messageText)
				{
					this._messageText = value;
					base.OnPropertyChangedWithValue<string>(value, "MessageText");
				}
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00023422 File Offset: 0x00021622
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x0002342A File Offset: 0x0002162A
		[DataSourceProperty]
		public string ExitText
		{
			get
			{
				return this._exitText;
			}
			set
			{
				if (value != this._exitText)
				{
					this._exitText = value;
					base.OnPropertyChangedWithValue<string>(value, "ExitText");
				}
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0002344D File Offset: 0x0002164D
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00023455 File Offset: 0x00021655
		[DataSourceProperty]
		public string LoginText
		{
			get
			{
				return this._loginText;
			}
			set
			{
				if (value != this._loginText)
				{
					this._loginText = value;
					base.OnPropertyChangedWithValue<string>(value, "LoginText");
				}
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00023478 File Offset: 0x00021678
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00023480 File Offset: 0x00021680
		[DataSourceProperty]
		public string CommunityGamesText
		{
			get
			{
				return this._communityGamesText;
			}
			set
			{
				if (value != this._communityGamesText)
				{
					this._communityGamesText = value;
					base.OnPropertyChangedWithValue<string>(value, "CommunityGamesText");
				}
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x000234A3 File Offset: 0x000216A3
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x000234AB File Offset: 0x000216AB
		[DataSourceProperty]
		public MPAuthenticationDebugVM AuthenticationDebug
		{
			get
			{
				return this._authenticationDebug;
			}
			set
			{
				if (value != this._authenticationDebug)
				{
					this._authenticationDebug = value;
					base.OnPropertyChangedWithValue<MPAuthenticationDebugVM>(value, "AuthenticationDebug");
				}
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x000234C9 File Offset: 0x000216C9
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x000234D8 File Offset: 0x000216D8
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x04000544 RID: 1348
		private readonly LobbyState _lobbyState;

		// Token: 0x04000545 RID: 1349
		private bool? _hasPrivilege;

		// Token: 0x04000546 RID: 1350
		private readonly TextObject _idleTitle = new TextObject("{=g1lgiwn1}Not Logged In", null);

		// Token: 0x04000547 RID: 1351
		private readonly TextObject _idleMessage = new TextObject("{=saZ1OvPt}You can press the login button to establish connection", null);

		// Token: 0x04000548 RID: 1352
		private readonly TextObject _noAccessMessage = new TextObject("{=9P0VL49j}You don't have access to multiplayer.", null);

		// Token: 0x04000549 RID: 1353
		private readonly TextObject _loggingInTitle = new TextObject("{=iNqucBor}Logging In", null);

		// Token: 0x0400054A RID: 1354
		private readonly TextObject _loggingInMessage = new TextObject("{=U4dzbzNb}Please wait while you are being connected to the server", null);

		// Token: 0x0400054B RID: 1355
		private static readonly TextObject CantLogoutLoggingInTextObject = new TextObject("{=E0q43haK}Please wait until you are logged in.", null);

		// Token: 0x0400054C RID: 1356
		private static readonly TextObject CantLogoutSearchingForMatchTextObject = new TextObject("{=DyeaObj5}Please cancel game search request before logging out.", null);

		// Token: 0x0400054D RID: 1357
		private bool _isEnabled;

		// Token: 0x0400054E RID: 1358
		private InputKeyItemVM _doneInputKey;

		// Token: 0x0400054F RID: 1359
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000550 RID: 1360
		private bool _isLoginRequestActive;

		// Token: 0x04000551 RID: 1361
		private bool _canTryLogin;

		// Token: 0x04000552 RID: 1362
		private string _titleText;

		// Token: 0x04000553 RID: 1363
		private string _messageText;

		// Token: 0x04000554 RID: 1364
		private string _exitText;

		// Token: 0x04000555 RID: 1365
		private string _loginText;

		// Token: 0x04000556 RID: 1366
		private string _communityGamesText;

		// Token: 0x04000557 RID: 1367
		private MPAuthenticationDebugVM _authenticationDebug;
	}
}
