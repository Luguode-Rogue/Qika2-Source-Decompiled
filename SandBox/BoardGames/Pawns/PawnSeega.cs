using System;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Pawns
{
	// Token: 0x02000100 RID: 256
	public class PawnSeega : PawnBase
	{
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0005EE38 File Offset: 0x0005D038
		public override bool IsPlaced
		{
			get
			{
				return this.X >= 0 && this.X < BoardGameSeega.BoardWidth && this.Y >= 0 && this.Y < BoardGameSeega.BoardHeight;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0005EE68 File Offset: 0x0005D068
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x0005EE70 File Offset: 0x0005D070
		public bool MovedThisTurn { get; private set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0005EE79 File Offset: 0x0005D079
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0005EE81 File Offset: 0x0005D081
		public int PrevX
		{
			get
			{
				return this._prevX;
			}
			set
			{
				this._prevX = value;
				if (value >= 0)
				{
					this.MovedThisTurn = true;
					return;
				}
				this.MovedThisTurn = false;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0005EE9D File Offset: 0x0005D09D
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x0005EEA5 File Offset: 0x0005D0A5
		public int PrevY
		{
			get
			{
				return this._prevY;
			}
			set
			{
				this._prevY = value;
				if (value >= 0)
				{
					this.MovedThisTurn = true;
					return;
				}
				this.MovedThisTurn = false;
			}
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0005EEC1 File Offset: 0x0005D0C1
		public PawnSeega(GameEntity entity, bool playerOne) : base(entity, playerOne)
		{
			this.X = -1;
			this.Y = -1;
			this.PrevX = -1;
			this.PrevY = -1;
			this.MovedThisTurn = false;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0005EEEE File Offset: 0x0005D0EE
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
			this.Y = -1;
			this.PrevX = -1;
			this.PrevY = -1;
			this.MovedThisTurn = false;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0005EF19 File Offset: 0x0005D119
		public void UpdateMoveBackAvailable()
		{
			if (this.MovedThisTurn)
			{
				this.MovedThisTurn = false;
				return;
			}
			this.PrevX = -1;
			this.PrevY = -1;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0005EF39 File Offset: 0x0005D139
		public void AISetMovedThisTurn(bool moved)
		{
			this.MovedThisTurn = moved;
		}

		// Token: 0x04000591 RID: 1425
		public int X;

		// Token: 0x04000592 RID: 1426
		public int Y;

		// Token: 0x04000593 RID: 1427
		private int _prevX;

		// Token: 0x04000594 RID: 1428
		private int _prevY;
	}
}
