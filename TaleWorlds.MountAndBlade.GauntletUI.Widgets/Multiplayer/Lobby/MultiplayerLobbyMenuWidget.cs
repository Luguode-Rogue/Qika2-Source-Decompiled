using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A9 RID: 169
	public class MultiplayerLobbyMenuWidget : Widget
	{
		// Token: 0x060008ED RID: 2285 RVA: 0x00019A3E File Offset: 0x00017C3E
		public MultiplayerLobbyMenuWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00019A47 File Offset: 0x00017C47
		public void LobbyStateChanged(bool isSearchRequested, bool isSearching, bool isMatchmakingEnabled, bool isCustomBattleEnabled, bool isPartyLeader, bool isInParty)
		{
			this.MatchmakingButtonWidget.IsEnabled = (isMatchmakingEnabled || isCustomBattleEnabled);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00019A58 File Offset: 0x00017C58
		private void SelectedItemIndexChanged()
		{
			if (this.MenuItemListPanel == null)
			{
				return;
			}
			this.MenuItemListPanel.IntValue = this.SelectedItemIndex - 3;
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00019A76 File Offset: 0x00017C76
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x00019A7E File Offset: 0x00017C7E
		[Editor(false)]
		public int SelectedItemIndex
		{
			get
			{
				return this._selectedItemIndex;
			}
			set
			{
				if (this._selectedItemIndex != value)
				{
					this._selectedItemIndex = value;
					base.OnPropertyChanged(value, "SelectedItemIndex");
					this.SelectedItemIndexChanged();
				}
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00019AA2 File Offset: 0x00017CA2
		// (set) Token: 0x060008F3 RID: 2291 RVA: 0x00019AAA File Offset: 0x00017CAA
		[Editor(false)]
		public ListPanel MenuItemListPanel
		{
			get
			{
				return this._menuItemListPanel;
			}
			set
			{
				if (this._menuItemListPanel != value)
				{
					this._menuItemListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "MenuItemListPanel");
					this.SelectedItemIndexChanged();
				}
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00019ACE File Offset: 0x00017CCE
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x00019AD6 File Offset: 0x00017CD6
		[Editor(false)]
		public ButtonWidget MatchmakingButtonWidget
		{
			get
			{
				return this._matchmakingButtonWidget;
			}
			set
			{
				if (this._matchmakingButtonWidget != value)
				{
					this._matchmakingButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "MatchmakingButtonWidget");
				}
			}
		}

		// Token: 0x04000409 RID: 1033
		private int _selectedItemIndex;

		// Token: 0x0400040A RID: 1034
		private ListPanel _menuItemListPanel;

		// Token: 0x0400040B RID: 1035
		private ButtonWidget _matchmakingButtonWidget;
	}
}
