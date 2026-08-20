using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Friend
{
	// Token: 0x020000B0 RID: 176
	public class MultiplayerLobbyFriendGroupToggleWidget : ToggleButtonWidget
	{
		// Token: 0x06000942 RID: 2370 RVA: 0x0001A5C5 File Offset: 0x000187C5
		public MultiplayerLobbyFriendGroupToggleWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0001A5CE File Offset: 0x000187CE
		protected override void OnClick(Widget widget)
		{
			base.OnClick(widget);
			this.UpdateCollapseIndicator();
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0001A5DD File Offset: 0x000187DD
		protected override void RefreshState()
		{
			base.RefreshState();
			Widget titleContainer = this.TitleContainer;
			if (titleContainer == null)
			{
				return;
			}
			titleContainer.SetState(base.CurrentState);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0001A5FB File Offset: 0x000187FB
		private void CollapseIndicatorUpdated()
		{
			this.CollapseIndicator.AddState("Collapsed");
			this.CollapseIndicator.AddState("Expanded");
			this.UpdateCollapseIndicator();
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0001A623 File Offset: 0x00018823
		private void UpdateCollapseIndicator()
		{
			if (base.WidgetToClose != null && this.CollapseIndicator != null)
			{
				if (base.WidgetToClose.IsVisible)
				{
					this.CollapseIndicator.SetState("Expanded");
					return;
				}
				this.CollapseIndicator.SetState("Collapsed");
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0001A663 File Offset: 0x00018863
		private void PlayerCountUpdated()
		{
			if (this.PlayerCountText == null)
			{
				return;
			}
			this.PlayerCountText.Text = "(" + this.PlayerCount + ")";
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0001A693 File Offset: 0x00018893
		private void InitialClosedStateUpdated()
		{
			base.IsSelected = !this.InitialClosedState;
			this.CollapseIndicatorUpdated();
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0001A6AA File Offset: 0x000188AA
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x0001A6B2 File Offset: 0x000188B2
		[Editor(false)]
		public Widget CollapseIndicator
		{
			get
			{
				return this._collapseIndicator;
			}
			set
			{
				if (this._collapseIndicator != value)
				{
					this._collapseIndicator = value;
					base.OnPropertyChanged<Widget>(value, "CollapseIndicator");
					this.CollapseIndicatorUpdated();
				}
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0001A6D6 File Offset: 0x000188D6
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x0001A6DE File Offset: 0x000188DE
		[Editor(false)]
		public Widget TitleContainer
		{
			get
			{
				return this._titleContainer;
			}
			set
			{
				if (this._titleContainer != value)
				{
					this._titleContainer = value;
					base.OnPropertyChanged<Widget>(value, "TitleContainer");
				}
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0001A6FC File Offset: 0x000188FC
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x0001A704 File Offset: 0x00018904
		[Editor(false)]
		public TextWidget PlayerCountText
		{
			get
			{
				return this._playerCountText;
			}
			set
			{
				if (this._playerCountText != value)
				{
					this._playerCountText = value;
					base.OnPropertyChanged<TextWidget>(value, "PlayerCountText");
				}
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x0001A722 File Offset: 0x00018922
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x0001A72A File Offset: 0x0001892A
		[Editor(false)]
		public int PlayerCount
		{
			get
			{
				return this._playerCount;
			}
			set
			{
				if (this._playerCount != value)
				{
					this._playerCount = value;
					base.OnPropertyChanged(value, "PlayerCount");
					this.PlayerCountUpdated();
				}
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x0001A74E File Offset: 0x0001894E
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x0001A756 File Offset: 0x00018956
		[Editor(false)]
		public bool InitialClosedState
		{
			get
			{
				return this._initialClosedState;
			}
			set
			{
				if (this._initialClosedState != value)
				{
					this._initialClosedState = value;
					base.OnPropertyChanged(value, "InitialClosedState");
					this.InitialClosedStateUpdated();
				}
			}
		}

		// Token: 0x04000430 RID: 1072
		private Widget _collapseIndicator;

		// Token: 0x04000431 RID: 1073
		private Widget _titleContainer;

		// Token: 0x04000432 RID: 1074
		private TextWidget _playerCountText;

		// Token: 0x04000433 RID: 1075
		private int _playerCount;

		// Token: 0x04000434 RID: 1076
		private bool _initialClosedState;
	}
}
