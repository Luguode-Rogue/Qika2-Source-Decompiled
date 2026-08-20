using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000AB RID: 171
	public class MultiplayerLobbyRankItemButtonWidget : ButtonWidget
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x00019C21 File Offset: 0x00017E21
		public MultiplayerLobbyRankItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00019C2C File Offset: 0x00017E2C
		private void UpdateSprite()
		{
			string str = "unranked";
			if (this.RankID != string.Empty)
			{
				str = this.RankID;
			}
			base.Brush.DefaultLayer.Sprite = base.Context.SpriteData.GetSprite("MPGeneral\\MPRanks\\" + str);
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00019C83 File Offset: 0x00017E83
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x00019C8B File Offset: 0x00017E8B
		[Editor(false)]
		public string RankID
		{
			get
			{
				return this._rankID;
			}
			set
			{
				if (value != this._rankID)
				{
					this._rankID = value;
					base.OnPropertyChanged<string>(value, "RankID");
					this.UpdateSprite();
				}
			}
		}

		// Token: 0x04000410 RID: 1040
		private const string _defaultRankID = "unranked";

		// Token: 0x04000411 RID: 1041
		private string _rankID;
	}
}
