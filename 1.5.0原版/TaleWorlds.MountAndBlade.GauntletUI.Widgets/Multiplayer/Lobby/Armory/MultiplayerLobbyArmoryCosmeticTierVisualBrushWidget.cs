using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000BA RID: 186
	public class MultiplayerLobbyArmoryCosmeticTierVisualBrushWidget : BrushWidget
	{
		// Token: 0x060009D4 RID: 2516 RVA: 0x0001BADF File Offset: 0x00019CDF
		public MultiplayerLobbyArmoryCosmeticTierVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0001BAF0 File Offset: 0x00019CF0
		private void UpdateVisual()
		{
			switch (this._rarity)
			{
			case 0:
			case 1:
				this.SetState("Common");
				return;
			case 2:
				this.SetState("Rare");
				return;
			case 3:
				this.SetState("Unique");
				return;
			default:
				return;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0001BB3E File Offset: 0x00019D3E
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0001BB46 File Offset: 0x00019D46
		[Editor(false)]
		public int Rarity
		{
			get
			{
				return this._rarity;
			}
			set
			{
				if (this._rarity != value)
				{
					this._rarity = value;
					base.OnPropertyChanged(value, "Rarity");
					this.UpdateVisual();
				}
			}
		}

		// Token: 0x0400046F RID: 1135
		private int _rarity = -1;
	}
}
