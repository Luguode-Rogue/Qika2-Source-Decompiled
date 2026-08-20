using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Authentication
{
	// Token: 0x02000075 RID: 117
	public class MPAuthenticationDebugVM : ViewModel
	{
		// Token: 0x06000B90 RID: 2960 RVA: 0x00022C4A File Offset: 0x00020E4A
		public MPAuthenticationDebugVM()
		{
			this.RefreshValues();
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00022C58 File Offset: 0x00020E58
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=!}For Debug Purposes", null).ToString();
			this.UsernameText = new TextObject("{=!}Username:", null).ToString();
			this.PasswordText = new TextObject("{=!}Password:", null).ToString();
			this.LoginText = new TextObject("{=!}Login", null).ToString();
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00022CC4 File Offset: 0x00020EC4
		private async void ExecuteLogin()
		{
			LobbyState lobbyState = Game.Current.GameStateManager.ActiveState as LobbyState;
			this.IsLoginRequestActive = true;
			await lobbyState.TryLogin(this.Username, this.Password);
			this.IsLoginRequestActive = false;
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x00022CFD File Offset: 0x00020EFD
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x00022D05 File Offset: 0x00020F05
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

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00022D23 File Offset: 0x00020F23
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x00022D2B File Offset: 0x00020F2B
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
				}
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00022D49 File Offset: 0x00020F49
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x00022D51 File Offset: 0x00020F51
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

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00022D74 File Offset: 0x00020F74
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x00022D7C File Offset: 0x00020F7C
		[DataSourceProperty]
		public string UsernameText
		{
			get
			{
				return this._usernameText;
			}
			set
			{
				if (value != this._usernameText)
				{
					this._usernameText = value;
					base.OnPropertyChangedWithValue<string>(value, "UsernameText");
				}
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00022D9F File Offset: 0x00020F9F
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x00022DA7 File Offset: 0x00020FA7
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

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00022DCA File Offset: 0x00020FCA
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x00022DD2 File Offset: 0x00020FD2
		[DataSourceProperty]
		public string Username
		{
			get
			{
				return this._username;
			}
			set
			{
				if (value != this._username)
				{
					this._username = value;
					base.OnPropertyChangedWithValue<string>(value, "Username");
				}
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00022DF5 File Offset: 0x00020FF5
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x00022DFD File Offset: 0x00020FFD
		[DataSourceProperty]
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				if (value != this._password)
				{
					this._password = value;
					base.OnPropertyChangedWithValue<string>(value, "Password");
				}
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00022E20 File Offset: 0x00021020
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x00022E28 File Offset: 0x00021028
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

		// Token: 0x0400053C RID: 1340
		private bool _isEnabled;

		// Token: 0x0400053D RID: 1341
		private bool _isLoginRequestActive;

		// Token: 0x0400053E RID: 1342
		private string _titleText;

		// Token: 0x0400053F RID: 1343
		private string _usernameText;

		// Token: 0x04000540 RID: 1344
		private string _passwordText;

		// Token: 0x04000541 RID: 1345
		private string _username;

		// Token: 0x04000542 RID: 1346
		private string _password;

		// Token: 0x04000543 RID: 1347
		private string _loginText;
	}
}
