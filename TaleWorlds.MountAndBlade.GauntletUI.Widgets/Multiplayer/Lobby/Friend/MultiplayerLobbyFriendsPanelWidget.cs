using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Friend
{
	// Token: 0x020000B2 RID: 178
	public class MultiplayerLobbyFriendsPanelWidget : Widget
	{
		// Token: 0x0600095A RID: 2394 RVA: 0x0001A898 File Offset: 0x00018A98
		public MultiplayerLobbyFriendsPanelWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0001A8A1 File Offset: 0x00018AA1
		private void OnShowListTogglePropertyChanged(PropertyOwnerObject owner, string propertyName, bool value)
		{
			if (propertyName == "IsSelected")
			{
				this.FriendsListPanel.IsVisible = this.ShowListToggle.IsSelected;
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0001A8C6 File Offset: 0x00018AC6
		private void IsForcedOpenUpdated()
		{
			this.FriendsListPanel.IsVisible = this.IsForcedOpen;
			this.ShowListToggle.IsSelected = this.IsForcedOpen;
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0001A8EA File Offset: 0x00018AEA
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x0001A8F2 File Offset: 0x00018AF2
		[Editor(false)]
		public bool IsForcedOpen
		{
			get
			{
				return this._isForcedOpen;
			}
			set
			{
				if (this._isForcedOpen != value)
				{
					this._isForcedOpen = value;
					base.OnPropertyChanged(value, "IsForcedOpen");
					this.IsForcedOpenUpdated();
				}
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0001A916 File Offset: 0x00018B16
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x0001A91E File Offset: 0x00018B1E
		[Editor(false)]
		public Widget FriendsListPanel
		{
			get
			{
				return this._friendsListPanel;
			}
			set
			{
				if (this._friendsListPanel != value)
				{
					this._friendsListPanel = value;
					base.OnPropertyChanged<Widget>(value, "FriendsListPanel");
				}
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0001A93C File Offset: 0x00018B3C
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x0001A944 File Offset: 0x00018B44
		[Editor(false)]
		public ToggleStateButtonWidget ShowListToggle
		{
			get
			{
				return this._showListToggle;
			}
			set
			{
				if (this._showListToggle != value)
				{
					if (this._showListToggle != null)
					{
						this._showListToggle.boolPropertyChanged -= this.OnShowListTogglePropertyChanged;
					}
					this._showListToggle = value;
					if (this._showListToggle != null)
					{
						this._showListToggle.boolPropertyChanged += this.OnShowListTogglePropertyChanged;
					}
					base.OnPropertyChanged<ToggleStateButtonWidget>(value, "ShowListToggle");
				}
			}
		}

		// Token: 0x04000437 RID: 1079
		private bool _isForcedOpen;

		// Token: 0x04000438 RID: 1080
		private Widget _friendsListPanel;

		// Token: 0x04000439 RID: 1081
		private ToggleStateButtonWidget _showListToggle;
	}
}
