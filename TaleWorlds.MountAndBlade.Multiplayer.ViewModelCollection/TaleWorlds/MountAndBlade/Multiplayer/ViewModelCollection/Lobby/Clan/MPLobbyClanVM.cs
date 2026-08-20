using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x02000074 RID: 116
	public class MPLobbyClanVM : ViewModel
	{
		// Token: 0x06000B7C RID: 2940 RVA: 0x000229D1 File Offset: 0x00020BD1
		public MPLobbyClanVM(Action openInviteClanMemberPopup)
		{
			this.ClanOverview = new MPLobbyClanOverviewVM(openInviteClanMemberPopup);
			this.ClanRoster = new MPLobbyClanRosterVM();
			this._activeNotifications = new List<LobbyNotification>();
			this.TrySetClanSubPage(MPLobbyClanVM.ClanSubPages.Overview);
			this.RefreshValues();
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00022A08 File Offset: 0x00020C08
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CloseText = GameTexts.FindText("str_close", null).ToString();
			this.ClanOverview.RefreshValues();
			this.ClanRoster.RefreshValues();
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00022A3C File Offset: 0x00020C3C
		private void OnIsEnabledChanged()
		{
			if (this.IsEnabled)
			{
				this.TrySetClanSubPage(MPLobbyClanVM.ClanSubPages.Overview);
				foreach (LobbyNotification lobbyNotification in this._activeNotifications)
				{
					NetworkMain.GameClient.MarkNotificationAsRead(lobbyNotification.Id);
				}
				this._activeNotifications.Clear();
			}
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00022AB4 File Offset: 0x00020CB4
		public async void OnClanInfoChanged()
		{
			ClanHomeInfo clanHomeInfo = NetworkMain.GameClient.ClanHomeInfo;
			if (clanHomeInfo == null)
			{
				Debug.FailedAssert("Retrieved clan home info is null", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\Clan\\MPLobbyClanVM.cs", "OnClanInfoChanged", 65);
			}
			else
			{
				await this.ClanOverview.RefreshClanInformation(clanHomeInfo);
				this.ClanRoster.RefreshClanInformation(clanHomeInfo);
				if (!clanHomeInfo.IsInClan)
				{
					this.ExecuteClosePopup();
				}
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00022AED File Offset: 0x00020CED
		private void ExecuteChangeEnabledSubPage(int subpageIndex)
		{
			this.TrySetClanSubPage((MPLobbyClanVM.ClanSubPages)subpageIndex);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00022AF8 File Offset: 0x00020CF8
		public async void TrySetClanSubPage(MPLobbyClanVM.ClanSubPages newPage)
		{
			this.ClanOverview.IsSelected = false;
			this.ClanRoster.IsSelected = false;
			this._currentSubPage = newPage;
			this.SelectedSubPageIndex = (int)newPage;
			if (newPage == MPLobbyClanVM.ClanSubPages.Overview)
			{
				this.ClanOverview.IsSelected = true;
				await this.ClanOverview.RefreshClanInformation(NetworkMain.GameClient.ClanHomeInfo);
			}
			else if (newPage == MPLobbyClanVM.ClanSubPages.Roster)
			{
				this.ClanRoster.IsSelected = true;
				this.ClanRoster.RefreshClanInformation(NetworkMain.GameClient.ClanHomeInfo);
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00022B39 File Offset: 0x00020D39
		public void OnNotificationReceived(LobbyNotification notification)
		{
			if (this.IsEnabled)
			{
				NetworkMain.GameClient.MarkNotificationAsRead(notification.Id);
				return;
			}
			this._activeNotifications.Add(notification);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x00022B60 File Offset: 0x00020D60
		public void OnPlayerNameUpdated(string playerName)
		{
			MPLobbyClanRosterVM clanRoster = this.ClanRoster;
			if (clanRoster == null)
			{
				return;
			}
			clanRoster.OnPlayerNameUpdated(playerName);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00022B73 File Offset: 0x00020D73
		public void ExecuteOpenPopup()
		{
			this.IsEnabled = true;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00022B7C File Offset: 0x00020D7C
		public void ExecuteClosePopup()
		{
			this.IsEnabled = false;
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00022B85 File Offset: 0x00020D85
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x00022B8D File Offset: 0x00020D8D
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
					this.OnIsEnabledChanged();
				}
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00022BB0 File Offset: 0x00020DB0
		// (set) Token: 0x06000B89 RID: 2953 RVA: 0x00022BB8 File Offset: 0x00020DB8
		[DataSourceProperty]
		public int SelectedSubPageIndex
		{
			get
			{
				return this._selectedSubPageIndex;
			}
			set
			{
				if (value != this._selectedSubPageIndex)
				{
					this._selectedSubPageIndex = value;
					base.OnPropertyChanged("SelectedSubPageIndex");
				}
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00022BD5 File Offset: 0x00020DD5
		// (set) Token: 0x06000B8B RID: 2955 RVA: 0x00022BDD File Offset: 0x00020DDD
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

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00022C00 File Offset: 0x00020E00
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x00022C08 File Offset: 0x00020E08
		[DataSourceProperty]
		public MPLobbyClanOverviewVM ClanOverview
		{
			get
			{
				return this._clanOverview;
			}
			set
			{
				if (value != this._clanOverview)
				{
					this._clanOverview = value;
					base.OnPropertyChanged("ClanOverview");
				}
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00022C25 File Offset: 0x00020E25
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x00022C2D File Offset: 0x00020E2D
		[DataSourceProperty]
		public MPLobbyClanRosterVM ClanRoster
		{
			get
			{
				return this._clanRoster;
			}
			set
			{
				if (value != this._clanRoster)
				{
					this._clanRoster = value;
					base.OnPropertyChanged("ClanRoster");
				}
			}
		}

		// Token: 0x04000535 RID: 1333
		private MPLobbyClanVM.ClanSubPages _currentSubPage;

		// Token: 0x04000536 RID: 1334
		private List<LobbyNotification> _activeNotifications;

		// Token: 0x04000537 RID: 1335
		private bool _isEnabled;

		// Token: 0x04000538 RID: 1336
		private int _selectedSubPageIndex;

		// Token: 0x04000539 RID: 1337
		private string _closeText;

		// Token: 0x0400053A RID: 1338
		private MPLobbyClanOverviewVM _clanOverview;

		// Token: 0x0400053B RID: 1339
		private MPLobbyClanRosterVM _clanRoster;

		// Token: 0x02000160 RID: 352
		public enum ClanSubPages
		{
			// Token: 0x040009DC RID: 2524
			Overview,
			// Token: 0x040009DD RID: 2525
			Roster
		}
	}
}
