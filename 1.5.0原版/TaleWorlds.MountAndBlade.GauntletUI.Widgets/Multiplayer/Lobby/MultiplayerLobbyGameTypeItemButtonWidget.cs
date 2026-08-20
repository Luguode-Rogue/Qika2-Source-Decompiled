using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A6 RID: 166
	public class MultiplayerLobbyGameTypeItemButtonWidget : ButtonWidget
	{
		// Token: 0x060008D8 RID: 2264 RVA: 0x000197FB File Offset: 0x000179FB
		public MultiplayerLobbyGameTypeItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00019804 File Offset: 0x00017A04
		private void UpdateSprite()
		{
			base.Brush.DefaultLayer.Sprite = base.Context.SpriteData.GetSprite("MPLobby\\GameTypes\\" + this.GameTypeID);
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x00019836 File Offset: 0x00017A36
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x0001983E File Offset: 0x00017A3E
		[Editor(false)]
		public string GameTypeID
		{
			get
			{
				return this._gameTypeID;
			}
			set
			{
				if (value != this._gameTypeID)
				{
					this._gameTypeID = value;
					base.OnPropertyChanged<string>(value, "GameTypeID");
					this.UpdateSprite();
				}
			}
		}

		// Token: 0x04000401 RID: 1025
		private string _gameTypeID;
	}
}
