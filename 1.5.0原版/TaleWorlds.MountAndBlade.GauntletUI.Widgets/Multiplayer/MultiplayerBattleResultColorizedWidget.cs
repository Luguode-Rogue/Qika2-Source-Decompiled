using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x02000087 RID: 135
	public class MultiplayerBattleResultColorizedWidget : Widget
	{
		// Token: 0x0600079C RID: 1948 RVA: 0x000165D7 File Offset: 0x000147D7
		public MultiplayerBattleResultColorizedWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x000165E8 File Offset: 0x000147E8
		private void BattleResultUpdated()
		{
			if (this.BattleResult == 2)
			{
				base.Color = this.DrawColor;
				return;
			}
			if (this.BattleResult == 1)
			{
				base.Color = this.VictoryColor;
				return;
			}
			if (this.BattleResult == 0)
			{
				base.Color = this.DefeatColor;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00016635 File Offset: 0x00014835
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x0001663D File Offset: 0x0001483D
		[Editor(false)]
		public int BattleResult
		{
			get
			{
				return this._battleResult;
			}
			set
			{
				if (this._battleResult != value)
				{
					this._battleResult = value;
					base.OnPropertyChanged(value, "BattleResult");
					this.BattleResultUpdated();
				}
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00016661 File Offset: 0x00014861
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00016669 File Offset: 0x00014869
		[Editor(false)]
		public Color DrawColor
		{
			get
			{
				return this._drawColor;
			}
			set
			{
				if (this._drawColor != value)
				{
					this._drawColor = value;
					base.OnPropertyChanged(value, "DrawColor");
				}
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0001668C File Offset: 0x0001488C
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00016694 File Offset: 0x00014894
		[Editor(false)]
		public Color VictoryColor
		{
			get
			{
				return this._victoryColor;
			}
			set
			{
				if (this._victoryColor != value)
				{
					this._victoryColor = value;
					base.OnPropertyChanged(value, "VictoryColor");
				}
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x000166B7 File Offset: 0x000148B7
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x000166BF File Offset: 0x000148BF
		[Editor(false)]
		public Color DefeatColor
		{
			get
			{
				return this._defeatColor;
			}
			set
			{
				if (this._defeatColor != value)
				{
					this._defeatColor = value;
					base.OnPropertyChanged(value, "DefeatColor");
				}
			}
		}

		// Token: 0x04000352 RID: 850
		private int _battleResult = -1;

		// Token: 0x04000353 RID: 851
		private Color _drawColor;

		// Token: 0x04000354 RID: 852
		private Color _victoryColor;

		// Token: 0x04000355 RID: 853
		private Color _defeatColor;
	}
}
