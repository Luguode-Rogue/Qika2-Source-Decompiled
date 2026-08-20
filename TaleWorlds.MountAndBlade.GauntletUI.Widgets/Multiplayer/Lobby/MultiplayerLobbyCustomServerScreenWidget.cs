using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A3 RID: 163
	public class MultiplayerLobbyCustomServerScreenWidget : Widget
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x000195A4 File Offset: 0x000177A4
		public MultiplayerLobbyCustomServerScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x000195AD File Offset: 0x000177AD
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x000195B5 File Offset: 0x000177B5
		[Editor(false)]
		public bool IsPartyLeader
		{
			get
			{
				return this._isPartyLeader;
			}
			set
			{
				if (this._isPartyLeader != value)
				{
					this._isPartyLeader = value;
					base.OnPropertyChanged(value, "IsPartyLeader");
				}
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x000195D3 File Offset: 0x000177D3
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x000195DB File Offset: 0x000177DB
		[Editor(false)]
		public bool IsInParty
		{
			get
			{
				return this._isInParty;
			}
			set
			{
				if (this._isInParty != value)
				{
					this._isInParty = value;
					base.OnPropertyChanged(value, "IsInParty");
				}
			}
		}

		// Token: 0x040003FB RID: 1019
		private bool _isPartyLeader;

		// Token: 0x040003FC RID: 1020
		private bool _isInParty;
	}
}
