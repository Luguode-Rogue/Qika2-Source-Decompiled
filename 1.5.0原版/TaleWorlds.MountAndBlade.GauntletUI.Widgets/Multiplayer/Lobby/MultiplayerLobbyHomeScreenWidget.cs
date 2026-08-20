using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A7 RID: 167
	public class MultiplayerLobbyHomeScreenWidget : Widget
	{
		// Token: 0x060008DC RID: 2268 RVA: 0x00019867 File Offset: 0x00017A67
		public MultiplayerLobbyHomeScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00019870 File Offset: 0x00017A70
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				if (base.IsVisible)
				{
					base.OnPropertyChanged(true, "IsVisible");
				}
				this._initialized = true;
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0001989C File Offset: 0x00017A9C
		public void LobbyStateChanged(bool isSearchRequested, bool isSearching, bool isMatchmakingEnabled, bool isCustomBattleEnabled, bool isPartyLeader, bool isInParty)
		{
			this.FindGameButton.IsEnabled = (!this.HasUnofficialModulesLoaded && isMatchmakingEnabled && !isSearchRequested && (isPartyLeader || !isInParty));
			this.FindGameButton.IsVisible = (!this.HasUnofficialModulesLoaded && !isSearching);
			this.SelectionInfo.IsEnabled = (!this.HasUnofficialModulesLoaded && isMatchmakingEnabled);
			this.SelectionInfo.IsVisible = (!this.HasUnofficialModulesLoaded && !isSearching);
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x0001991D File Offset: 0x00017B1D
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00019925 File Offset: 0x00017B25
		[Editor(false)]
		public ButtonWidget FindGameButton
		{
			get
			{
				return this._findGameButton;
			}
			set
			{
				if (this._findGameButton != value)
				{
					this._findGameButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "FindGameButton");
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00019943 File Offset: 0x00017B43
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0001994B File Offset: 0x00017B4B
		[Editor(false)]
		public Widget SelectionInfo
		{
			get
			{
				return this._selectionInfo;
			}
			set
			{
				if (this._selectionInfo != value)
				{
					this._selectionInfo = value;
					base.OnPropertyChanged<Widget>(value, "SelectionInfo");
				}
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00019969 File Offset: 0x00017B69
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x00019971 File Offset: 0x00017B71
		[Editor(false)]
		public bool HasUnofficialModulesLoaded
		{
			get
			{
				return this._hasUnofficialModulesLoaded;
			}
			set
			{
				if (value != this._hasUnofficialModulesLoaded)
				{
					this._hasUnofficialModulesLoaded = value;
					base.OnPropertyChanged(value, "HasUnofficialModulesLoaded");
				}
			}
		}

		// Token: 0x04000402 RID: 1026
		private bool _initialized;

		// Token: 0x04000403 RID: 1027
		private ButtonWidget _findGameButton;

		// Token: 0x04000404 RID: 1028
		private Widget _selectionInfo;

		// Token: 0x04000405 RID: 1029
		private bool _hasUnofficialModulesLoaded;
	}
}
