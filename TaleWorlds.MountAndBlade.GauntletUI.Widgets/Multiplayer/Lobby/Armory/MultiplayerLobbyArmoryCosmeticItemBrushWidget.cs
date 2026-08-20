using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000B7 RID: 183
	public class MultiplayerLobbyArmoryCosmeticItemBrushWidget : BrushWidget
	{
		// Token: 0x060009A7 RID: 2471 RVA: 0x0001B48D File Offset: 0x0001968D
		public MultiplayerLobbyArmoryCosmeticItemBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0001B496 File Offset: 0x00019696
		public override void SetState(string stateName)
		{
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0001B498 File Offset: 0x00019698
		private void OnUsageChanged()
		{
			base.SetState(this.IsUsed ? "Selected" : "Default");
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0001B4B4 File Offset: 0x000196B4
		private void OnRarityChanged()
		{
			switch (this.Rarity)
			{
			case 0:
			case 1:
				base.Brush = base.Context.GetBrush("MPLobby.Armory.CosmeticButton.Common");
				return;
			case 2:
				base.Brush = base.Context.GetBrush("MPLobby.Armory.CosmeticButton.Rare");
				return;
			case 3:
				base.Brush = base.Context.GetBrush("MPLobby.Armory.CosmeticButton.Unique");
				return;
			default:
				return;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0001B523 File Offset: 0x00019723
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x0001B52B File Offset: 0x0001972B
		[Editor(false)]
		public bool IsUsed
		{
			get
			{
				return this._isUsed;
			}
			set
			{
				if (value != this._isUsed)
				{
					this._isUsed = value;
					base.OnPropertyChanged(value, "IsUsed");
					this.OnUsageChanged();
				}
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0001B54F File Offset: 0x0001974F
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x0001B557 File Offset: 0x00019757
		[Editor(false)]
		public int Rarity
		{
			get
			{
				return this._rarity;
			}
			set
			{
				if (value != this._rarity)
				{
					this._rarity = value;
					base.OnPropertyChanged(value, "Rarity");
					this.OnRarityChanged();
				}
			}
		}

		// Token: 0x0400045B RID: 1115
		private const string BaseBrushName = "MPLobby.Armory.CosmeticButton";

		// Token: 0x0400045C RID: 1116
		private bool _isUsed;

		// Token: 0x0400045D RID: 1117
		private int _rarity;
	}
}
