using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A5 RID: 165
	public class MultiplayerLobbyGameTypeCardListPanel : ListPanel
	{
		// Token: 0x060008D7 RID: 2263 RVA: 0x000197E7 File Offset: 0x000179E7
		public MultiplayerLobbyGameTypeCardListPanel(UIContext context) : base(context)
		{
			this._cardButtons = new List<MultiplayerLobbyGameTypeCardButtonWidget>();
		}

		// Token: 0x04000400 RID: 1024
		private List<MultiplayerLobbyGameTypeCardButtonWidget> _cardButtons;
	}
}
