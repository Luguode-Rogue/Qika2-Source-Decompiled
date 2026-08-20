using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x0200006B RID: 107
	public class MPLobbyClanInviteFriendsPopupVM : ViewModel
	{
		// Token: 0x06000A73 RID: 2675 RVA: 0x00020368 File Offset: 0x0001E568
		public MPLobbyClanInviteFriendsPopupVM(Func<MBBindingList<MPLobbyPlayerBaseVM>> getAllFriends)
		{
			this._getAllFriends = getAllFriends;
			this.OnlineFriends = new MBBindingList<MPLobbyPlayerBaseVM>();
			this.RefreshValues();
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00020388 File Offset: 0x0001E588
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=v4hVLpap}Invite Players to Clan", null).ToString();
			this.InviteText = new TextObject("{=aZnS9ECC}Invite", null).ToString();
			this.CloseText = new TextObject("{=yQtzabbe}Close", null).ToString();
			this.SelectPlayersText = new TextObject("{=ZAejS7WF}Select players to invite to your clan", null).ToString();
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000203F4 File Offset: 0x0001E5F4
		public void Open()
		{
			if (NetworkMain.GameClient.ClanID == Guid.Empty || NetworkMain.GameClient.ClanInfo == null)
			{
				return;
			}
			IEnumerable<PlayerId> source = from c in NetworkMain.GameClient.ClanInfo.Players
			select c.PlayerId;
			this.OnlineFriends.Clear();
			using (IEnumerator<MPLobbyPlayerBaseVM> enumerator = this._getAllFriends().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MPLobbyPlayerBaseVM onlineFriend = enumerator.Current;
					if (!source.Contains(onlineFriend.ProvidedID) && !this.OnlineFriends.Any((MPLobbyPlayerBaseVM f) => f.ProvidedID == onlineFriend.ProvidedID))
					{
						this.OnlineFriends.Add(onlineFriend);
					}
				}
			}
			this.IsEnabled = true;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000204F0 File Offset: 0x0001E6F0
		private void ExecuteSendInvitation()
		{
			foreach (MPLobbyPlayerBaseVM mplobbyPlayerBaseVM in this.OnlineFriends)
			{
				if (mplobbyPlayerBaseVM.IsSelected)
				{
					mplobbyPlayerBaseVM.ExecuteInviteToClan();
				}
			}
			this.ExecuteClosePopup();
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0002054C File Offset: 0x0001E74C
		private void ResetSelection()
		{
			foreach (MPLobbyPlayerBaseVM mplobbyPlayerBaseVM in this.OnlineFriends)
			{
				mplobbyPlayerBaseVM.IsSelected = false;
			}
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00020598 File Offset: 0x0001E798
		public void ExecuteClosePopup()
		{
			if (this.IsEnabled)
			{
				this.ResetSelection();
				this.IsEnabled = false;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x000205AF File Offset: 0x0001E7AF
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x000205B7 File Offset: 0x0001E7B7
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

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x000205D4 File Offset: 0x0001E7D4
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x000205DC File Offset: 0x0001E7DC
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

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000205FE File Offset: 0x0001E7FE
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00020606 File Offset: 0x0001E806
		[DataSourceProperty]
		public string InviteText
		{
			get
			{
				return this._inviteText;
			}
			set
			{
				if (value != this._inviteText)
				{
					this._inviteText = value;
					base.OnPropertyChanged("InviteText");
				}
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00020628 File Offset: 0x0001E828
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00020630 File Offset: 0x0001E830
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
					base.OnPropertyChanged("CloseText");
				}
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00020652 File Offset: 0x0001E852
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0002065A File Offset: 0x0001E85A
		[DataSourceProperty]
		public string SelectPlayersText
		{
			get
			{
				return this._selectPlayersText;
			}
			set
			{
				if (value != this._selectPlayersText)
				{
					this._selectPlayersText = value;
					base.OnPropertyChanged("SelectPlayersText");
				}
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0002067C File Offset: 0x0001E87C
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00020684 File Offset: 0x0001E884
		[DataSourceProperty]
		public MBBindingList<MPLobbyPlayerBaseVM> OnlineFriends
		{
			get
			{
				return this._onlineFriends;
			}
			set
			{
				if (value != this._onlineFriends)
				{
					this._onlineFriends = value;
					base.OnPropertyChanged("OnlineFriends");
				}
			}
		}

		// Token: 0x040004C2 RID: 1218
		private Func<MBBindingList<MPLobbyPlayerBaseVM>> _getAllFriends;

		// Token: 0x040004C3 RID: 1219
		private bool _isEnabled;

		// Token: 0x040004C4 RID: 1220
		private string _titleText;

		// Token: 0x040004C5 RID: 1221
		private string _inviteText;

		// Token: 0x040004C6 RID: 1222
		private string _closeText;

		// Token: 0x040004C7 RID: 1223
		private string _selectPlayersText;

		// Token: 0x040004C8 RID: 1224
		private MBBindingList<MPLobbyPlayerBaseVM> _onlineFriends;
	}
}
