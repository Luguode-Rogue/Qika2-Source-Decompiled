using System;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Pawns
{
	// Token: 0x02000101 RID: 257
	public class PawnTablut : PawnBase
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0005EF42 File Offset: 0x0005D142
		public override bool IsPlaced
		{
			get
			{
				return this.X >= 0 && this.X < 9 && this.Y >= 0 && this.Y < 9;
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0005EF6C File Offset: 0x0005D16C
		public PawnTablut(GameEntity entity, bool playerOne) : base(entity, playerOne)
		{
			this.X = -1;
			this.Y = -1;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0005EF84 File Offset: 0x0005D184
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
			this.Y = -1;
		}

		// Token: 0x04000596 RID: 1430
		public int X;

		// Token: 0x04000597 RID: 1431
		public int Y;
	}
}
