using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x0200006A RID: 106
	public class MPLobbyClanInvitationPopupVM : ViewModel
	{
		// Token: 0x06000A5C RID: 2652 RVA: 0x0001FF88 File Offset: 0x0001E188
		public MPLobbyClanInvitationPopupVM()
		{
			this.PartyMembersList = new MBBindingList<MPLobbyClanMemberItemVM>();
			this.RefreshValues();
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0001FFA4 File Offset: 0x0001E1A4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=D9zIAw9y}Clan Invite", null).ToString();
			this.InviteReceivedText = new TextObject("{=wNAl9o4A}You received an invite from", null).ToString();
			this.WantToJoinText = new TextObject("{=qa9aOxLm}Do you want to join this clan?", null).ToString();
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0001FFFC File Offset: 0x0001E1FC
		public void Open(string clanName, string clanTag, bool isCreation)
		{
			GameTexts.SetVariable("STR", clanTag);
			string content = new TextObject("{=uTXYEAOg}[{STR}]", null).ToString();
			GameTexts.SetVariable("STR1", clanName);
			GameTexts.SetVariable("STR2", content);
			this.ClanNameAndTag = GameTexts.FindText("str_STR1_space_STR2", null).ToString();
			this.PartyMembersList.Clear();
			this.IsCreation = isCreation;
			if (isCreation)
			{
				this._invitationMode = MPLobbyClanInvitationPopupVM.InvitationMode.Creation;
				using (List<PartyPlayerInLobbyClient>.Enumerator enumerator = NetworkMain.GameClient.PlayersInParty.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PartyPlayerInLobbyClient partyPlayerInLobbyClient = enumerator.Current;
						if (partyPlayerInLobbyClient.PlayerId != NetworkMain.GameClient.PlayerID)
						{
							MPLobbyClanMemberItemVM mplobbyClanMemberItemVM = new MPLobbyClanMemberItemVM(partyPlayerInLobbyClient.PlayerId);
							mplobbyClanMemberItemVM.InviteAcceptInfo = new TextObject("{=c0ZdKSkn}Waiting", null).ToString();
							this.PartyMembersList.Add(mplobbyClanMemberItemVM);
						}
					}
					goto IL_E3;
				}
			}
			this._invitationMode = MPLobbyClanInvitationPopupVM.InvitationMode.Invitation;
			IL_E3:
			this.WithPlayersText = ((this.PartyMembersList.Count > 1) ? new TextObject("{=iCaRFZpG}along with these players", null).ToString() : string.Empty);
			this.IsEnabled = true;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00020130 File Offset: 0x0001E330
		public void Close()
		{
			this.IsEnabled = false;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0002013C File Offset: 0x0001E33C
		public void UpdateConfirmation(PlayerId playerId, ClanCreationAnswer answer)
		{
			foreach (MPLobbyClanMemberItemVM mplobbyClanMemberItemVM in this.PartyMembersList)
			{
				if (mplobbyClanMemberItemVM.ProvidedID == playerId)
				{
					if (answer == ClanCreationAnswer.Accepted)
					{
						mplobbyClanMemberItemVM.InviteAcceptInfo = new TextObject("{=JTMegIk4}Accepted", null).ToString();
					}
					else if (answer == ClanCreationAnswer.Declined)
					{
						mplobbyClanMemberItemVM.InviteAcceptInfo = new TextObject("{=FgaORzy5}Declined", null).ToString();
					}
				}
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x000201C8 File Offset: 0x0001E3C8
		private async void ExecuteAcceptInvitation()
		{
			if (this._invitationMode == MPLobbyClanInvitationPopupVM.InvitationMode.Creation)
			{
				NetworkMain.GameClient.AcceptClanCreationRequest();
				this.IsEnabled = false;
			}
			else
			{
				TaskAwaiter<bool> taskAwaiter = NetworkMain.GameClient.AcceptClanInvitation().GetAwaiter();
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<bool> taskAwaiter2;
					taskAwaiter = taskAwaiter2;
					taskAwaiter2 = default(TaskAwaiter<bool>);
				}
				if (taskAwaiter.GetResult())
				{
					this.IsEnabled = false;
				}
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00020201 File Offset: 0x0001E401
		private void ExecuteDeclineInvitation()
		{
			this.IsEnabled = false;
			if (this._invitationMode == MPLobbyClanInvitationPopupVM.InvitationMode.Creation)
			{
				NetworkMain.GameClient.DeclineClanCreationRequest();
				return;
			}
			NetworkMain.GameClient.DeclineClanInvitation();
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00020227 File Offset: 0x0001E427
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x0002022F File Offset: 0x0001E42F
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

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0002024C File Offset: 0x0001E44C
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00020254 File Offset: 0x0001E454
		[DataSourceProperty]
		public bool IsCreation
		{
			get
			{
				return this._isCreation;
			}
			set
			{
				if (value != this._isCreation)
				{
					this._isCreation = value;
					base.OnPropertyChanged("IsCreation");
				}
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x00020271 File Offset: 0x0001E471
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x00020279 File Offset: 0x0001E479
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

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0002029B File Offset: 0x0001E49B
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x000202A3 File Offset: 0x0001E4A3
		[DataSourceProperty]
		public string ClanNameAndTag
		{
			get
			{
				return this._clanNameAndTag;
			}
			set
			{
				if (value != this._clanNameAndTag)
				{
					this._clanNameAndTag = value;
					base.OnPropertyChanged("ClanNameAndTag");
				}
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x000202C5 File Offset: 0x0001E4C5
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x000202CD File Offset: 0x0001E4CD
		[DataSourceProperty]
		public string InviteReceivedText
		{
			get
			{
				return this._inviteReceivedText;
			}
			set
			{
				if (value != this._inviteReceivedText)
				{
					this._inviteReceivedText = value;
					base.OnPropertyChanged("InviteReceivedText");
				}
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000202EF File Offset: 0x0001E4EF
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x000202F7 File Offset: 0x0001E4F7
		[DataSourceProperty]
		public string WithPlayersText
		{
			get
			{
				return this._withPlayersText;
			}
			set
			{
				if (value != this._withPlayersText)
				{
					this._withPlayersText = value;
					base.OnPropertyChanged("WithPlayersText");
				}
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00020319 File Offset: 0x0001E519
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00020321 File Offset: 0x0001E521
		[DataSourceProperty]
		public string WantToJoinText
		{
			get
			{
				return this._wantToJoinText;
			}
			set
			{
				if (value != this._wantToJoinText)
				{
					this._wantToJoinText = value;
					base.OnPropertyChanged("WantToJoinText");
				}
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00020343 File Offset: 0x0001E543
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x0002034B File Offset: 0x0001E54B
		[DataSourceProperty]
		public MBBindingList<MPLobbyClanMemberItemVM> PartyMembersList
		{
			get
			{
				return this._partyMembersList;
			}
			set
			{
				if (value != this._partyMembersList)
				{
					this._partyMembersList = value;
					base.OnPropertyChanged("PartyMembersList");
				}
			}
		}

		// Token: 0x040004B9 RID: 1209
		private MPLobbyClanInvitationPopupVM.InvitationMode _invitationMode;

		// Token: 0x040004BA RID: 1210
		private bool _isEnabled;

		// Token: 0x040004BB RID: 1211
		private bool _isCreation;

		// Token: 0x040004BC RID: 1212
		private string _titleText;

		// Token: 0x040004BD RID: 1213
		private string _clanNameAndTag;

		// Token: 0x040004BE RID: 1214
		private string _inviteReceivedText;

		// Token: 0x040004BF RID: 1215
		private string _withPlayersText;

		// Token: 0x040004C0 RID: 1216
		private string _wantToJoinText;

		// Token: 0x040004C1 RID: 1217
		private MBBindingList<MPLobbyClanMemberItemVM> _partyMembersList;

		// Token: 0x0200014A RID: 330
		public enum InvitationMode
		{
			// Token: 0x040009AB RID: 2475
			Creation,
			// Token: 0x040009AC RID: 2476
			Invitation
		}
	}
}
