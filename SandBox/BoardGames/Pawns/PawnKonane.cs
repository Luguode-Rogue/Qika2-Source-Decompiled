using System;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Pawns
{
	// Token: 0x020000FD RID: 253
	public class PawnKonane : PawnBase
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0005E99B File Offset: 0x0005CB9B
		public override bool IsPlaced
		{
			get
			{
				return this.X >= 0 && this.X < BoardGameKonane.BoardWidth && this.Y >= 0 && this.Y < BoardGameKonane.BoardHeight;
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0005E9CB File Offset: 0x0005CBCB
		public PawnKonane(GameEntity entity, bool playerOne) : base(entity, playerOne)
		{
			this.X = -1;
			this.Y = -1;
			this.PrevX = -1;
			this.PrevY = -1;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0005E9F1 File Offset: 0x0005CBF1
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
			this.Y = -1;
			this.PrevX = -1;
			this.PrevY = -1;
		}

		// Token: 0x04000584 RID: 1412
		public int X;

		// Token: 0x04000585 RID: 1413
		public int Y;

		// Token: 0x04000586 RID: 1414
		public int PrevX;

		// Token: 0x04000587 RID: 1415
		public int PrevY;
	}
}
