using System;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x02000057 RID: 87
	public class MPLobbyPartyPlayerVM : MPLobbyPlayerBaseVM
	{
		// Token: 0x060007CB RID: 1995 RVA: 0x00019455 File Offset: 0x00017655
		public MPLobbyPartyPlayerVM(PlayerId id, Action<MPLobbyPartyPlayerVM> onActivatePlayerActions) : base(id, "", null, null)
		{
			this._onActivatePlayerActions = onActivatePlayerActions;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0001946C File Offset: 0x0001766C
		private void ExecuteActivatePlayerActions()
		{
			this._onActivatePlayerActions(this);
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x0001947A File Offset: 0x0001767A
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x00019482 File Offset: 0x00017682
		[DataSourceProperty]
		public bool IsWaitingConfirmation
		{
			get
			{
				return this._isWaitingConfirmation;
			}
			set
			{
				if (value != this._isWaitingConfirmation)
				{
					this._isWaitingConfirmation = value;
					base.OnPropertyChangedWithValue(value, "IsWaitingConfirmation");
				}
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x000194A0 File Offset: 0x000176A0
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x000194A8 File Offset: 0x000176A8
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
				}
			}
		}

		// Token: 0x04000393 RID: 915
		private Action<MPLobbyPartyPlayerVM> _onActivatePlayerActions;

		// Token: 0x04000394 RID: 916
		private bool _isWaitingConfirmation;

		// Token: 0x04000395 RID: 917
		private bool _isPartyLeader;
	}
}
