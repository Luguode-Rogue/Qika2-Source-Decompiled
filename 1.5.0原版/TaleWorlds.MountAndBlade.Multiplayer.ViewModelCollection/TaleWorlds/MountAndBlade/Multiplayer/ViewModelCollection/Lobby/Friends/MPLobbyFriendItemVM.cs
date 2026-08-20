using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x02000053 RID: 83
	public class MPLobbyFriendItemVM : MPLobbyPlayerBaseVM
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x00016C31 File Offset: 0x00014E31
		public MPLobbyFriendItemVM(PlayerId ID, Action<MPLobbyPlayerBaseVM> onActivatePlayerActions, Action<PlayerId> onInviteToClan = null, Action<PlayerId> onFriendRequestAnswered = null) : base(ID, string.Empty, onInviteToClan, onFriendRequestAnswered)
		{
			this._onActivatePlayerActions = onActivatePlayerActions;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00016C49 File Offset: 0x00014E49
		private void ExecuteActivatePlayerActions()
		{
			this._onActivatePlayerActions(this);
		}

		// Token: 0x04000358 RID: 856
		private Action<MPLobbyPlayerBaseVM> _onActivatePlayerActions;
	}
}
