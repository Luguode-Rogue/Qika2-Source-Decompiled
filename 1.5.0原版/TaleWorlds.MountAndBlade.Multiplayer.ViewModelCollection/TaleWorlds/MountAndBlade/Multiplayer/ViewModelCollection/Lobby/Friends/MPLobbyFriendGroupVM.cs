using System;
using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x02000052 RID: 82
	public class MPLobbyFriendGroupVM : ViewModel
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x0001693F File Offset: 0x00014B3F
		public MPLobbyFriendGroupVM(MPLobbyFriendGroupVM.FriendGroupType groupType)
		{
			this.GroupType = groupType;
			this._friendOperationQueue = new List<MPLobbyFriendGroupVM.FriendOperation>();
			this.FriendList = new MBBindingList<MPLobbyFriendItemVM>();
			this.RefreshValues();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001696C File Offset: 0x00014B6C
		public override void RefreshValues()
		{
			base.RefreshValues();
			switch (this.GroupType)
			{
			case MPLobbyFriendGroupVM.FriendGroupType.InGame:
				this.Title = new TextObject("{=uUoSmCBS}In Bannerlord", null).ToString();
				break;
			case MPLobbyFriendGroupVM.FriendGroupType.Online:
				this.Title = new TextObject("{=V305MaOP}Online", null).ToString();
				break;
			case MPLobbyFriendGroupVM.FriendGroupType.Offline:
				this.Title = new TextObject("{=Zv1lg272}Offline", null).ToString();
				break;
			case MPLobbyFriendGroupVM.FriendGroupType.FriendRequests:
				this.Title = new TextObject("{=K8CGzQYL}Received Requests", null).ToString();
				break;
			case MPLobbyFriendGroupVM.FriendGroupType.PendingRequests:
				this.Title = new TextObject("{=QwbVdMLi}Sent Requests", null).ToString();
				break;
			}
			this.FriendList.ApplyActionOnAllItems(delegate(MPLobbyFriendItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00016A44 File Offset: 0x00014C44
		public void Tick()
		{
			List<MPLobbyFriendGroupVM.FriendOperation> friendOperationQueue = this._friendOperationQueue;
			lock (friendOperationQueue)
			{
				for (int i = 0; i < this._friendOperationQueue.Count; i++)
				{
					this.HandleFriendOperationAux(this._friendOperationQueue[i]);
				}
				this._friendOperationQueue.Clear();
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00016AB4 File Offset: 0x00014CB4
		private void HandleFriendOperationAux(MPLobbyFriendGroupVM.FriendOperation operation)
		{
			switch (operation.Type)
			{
			case MPLobbyFriendGroupVM.FriendOperation.OperationTypes.Add:
				this.FriendList.Add(operation.Friend);
				operation.Friend.UpdateNameAndAvatar(false);
				return;
			case MPLobbyFriendGroupVM.FriendOperation.OperationTypes.Remove:
				this.FriendList.Remove(operation.Friend);
				return;
			case MPLobbyFriendGroupVM.FriendOperation.OperationTypes.Clear:
				this.FriendList.Clear();
				return;
			default:
				return;
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00016B18 File Offset: 0x00014D18
		private void EnqueueFriendOperation(MPLobbyFriendGroupVM.FriendOperation operation)
		{
			List<MPLobbyFriendGroupVM.FriendOperation> friendOperationQueue = this._friendOperationQueue;
			lock (friendOperationQueue)
			{
				this._friendOperationQueue.Add(operation);
			}
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00016B60 File Offset: 0x00014D60
		public void ClearFriends()
		{
			this.EnqueueFriendOperation(new MPLobbyFriendGroupVM.FriendOperation(MPLobbyFriendGroupVM.FriendOperation.OperationTypes.Clear, null));
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00016B6F File Offset: 0x00014D6F
		public void AddFriend(MPLobbyFriendItemVM player)
		{
			if (player.ProvidedID != NetworkMain.GameClient.PlayerID)
			{
				this.EnqueueFriendOperation(new MPLobbyFriendGroupVM.FriendOperation(MPLobbyFriendGroupVM.FriendOperation.OperationTypes.Add, player));
			}
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00016B95 File Offset: 0x00014D95
		public void RemoveFriend(MPLobbyFriendItemVM player)
		{
			if (player.ProvidedID != NetworkMain.GameClient.PlayerID)
			{
				this.EnqueueFriendOperation(new MPLobbyFriendGroupVM.FriendOperation(MPLobbyFriendGroupVM.FriendOperation.OperationTypes.Remove, player));
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00016BBB File Offset: 0x00014DBB
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x00016BC3 File Offset: 0x00014DC3
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00016BE6 File Offset: 0x00014DE6
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x00016BEE File Offset: 0x00014DEE
		[DataSourceProperty]
		public MPLobbyFriendGroupVM.FriendGroupType GroupType
		{
			get
			{
				return this._groupType;
			}
			set
			{
				if (value != this._groupType)
				{
					this._groupType = value;
					base.OnPropertyChanged("GroupType");
				}
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00016C0B File Offset: 0x00014E0B
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x00016C13 File Offset: 0x00014E13
		[DataSourceProperty]
		public MBBindingList<MPLobbyFriendItemVM> FriendList
		{
			get
			{
				return this._friendList;
			}
			set
			{
				if (value != this._friendList)
				{
					this._friendList = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyFriendItemVM>>(value, "FriendList");
				}
			}
		}

		// Token: 0x04000354 RID: 852
		private readonly List<MPLobbyFriendGroupVM.FriendOperation> _friendOperationQueue;

		// Token: 0x04000355 RID: 853
		private string _title;

		// Token: 0x04000356 RID: 854
		private MPLobbyFriendGroupVM.FriendGroupType _groupType;

		// Token: 0x04000357 RID: 855
		private MBBindingList<MPLobbyFriendItemVM> _friendList;

		// Token: 0x02000102 RID: 258
		private readonly struct FriendOperation
		{
			// Token: 0x0600119C RID: 4508 RVA: 0x00037070 File Offset: 0x00035270
			public FriendOperation(MPLobbyFriendGroupVM.FriendOperation.OperationTypes type, MPLobbyFriendItemVM friend)
			{
				this.Type = type;
				this.Friend = friend;
			}

			// Token: 0x040008C5 RID: 2245
			public readonly MPLobbyFriendItemVM Friend;

			// Token: 0x040008C6 RID: 2246
			public readonly MPLobbyFriendGroupVM.FriendOperation.OperationTypes Type;

			// Token: 0x0200019E RID: 414
			public enum OperationTypes
			{
				// Token: 0x04000A85 RID: 2693
				Add,
				// Token: 0x04000A86 RID: 2694
				Remove,
				// Token: 0x04000A87 RID: 2695
				Clear
			}
		}

		// Token: 0x02000103 RID: 259
		public enum FriendGroupType
		{
			// Token: 0x040008C8 RID: 2248
			InGame,
			// Token: 0x040008C9 RID: 2249
			Online,
			// Token: 0x040008CA RID: 2250
			Offline,
			// Token: 0x040008CB RID: 2251
			FriendRequests,
			// Token: 0x040008CC RID: 2252
			PendingRequests
		}
	}
}
