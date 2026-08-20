using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Friend
{
	// Token: 0x020000B1 RID: 177
	public class MultiplayerLobbyFriendGroupWidget : Widget
	{
		// Token: 0x06000953 RID: 2387 RVA: 0x0001A77A File Offset: 0x0001897A
		public MultiplayerLobbyFriendGroupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0001A783 File Offset: 0x00018983
		private void FriendCountChanged(Widget widget)
		{
			this.Toggle.PlayerCount = this.List.ChildCount;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0001A79B File Offset: 0x0001899B
		private void FriendCountChanged(Widget parentWidget, Widget addedWidget)
		{
			this.Toggle.PlayerCount = this.List.ChildCount;
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0001A7B3 File Offset: 0x000189B3
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0001A7BC File Offset: 0x000189BC
		[Editor(false)]
		public ListPanel List
		{
			get
			{
				return this._list;
			}
			set
			{
				if (this._list != value)
				{
					ListPanel list = this._list;
					if (list != null)
					{
						list.ItemAddEventHandlers.Remove(new Action<Widget, Widget>(this.FriendCountChanged));
					}
					ListPanel list2 = this._list;
					if (list2 != null)
					{
						list2.ItemAfterRemoveEventHandlers.Remove(new Action<Widget>(this.FriendCountChanged));
					}
					this._list = value;
					ListPanel list3 = this._list;
					if (list3 != null)
					{
						list3.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.FriendCountChanged));
					}
					ListPanel list4 = this._list;
					if (list4 != null)
					{
						list4.ItemAfterRemoveEventHandlers.Add(new Action<Widget>(this.FriendCountChanged));
					}
					base.OnPropertyChanged<ListPanel>(value, "List");
				}
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0001A872 File Offset: 0x00018A72
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x0001A87A File Offset: 0x00018A7A
		[Editor(false)]
		public MultiplayerLobbyFriendGroupToggleWidget Toggle
		{
			get
			{
				return this._toggle;
			}
			set
			{
				if (this._toggle != value)
				{
					this._toggle = value;
					base.OnPropertyChanged<MultiplayerLobbyFriendGroupToggleWidget>(value, "Toggle");
				}
			}
		}

		// Token: 0x04000435 RID: 1077
		private ListPanel _list;

		// Token: 0x04000436 RID: 1078
		private MultiplayerLobbyFriendGroupToggleWidget _toggle;
	}
}
