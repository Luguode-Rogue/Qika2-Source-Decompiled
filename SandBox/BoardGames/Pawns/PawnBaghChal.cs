using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SandBox.BoardGames.Pawns
{
	// Token: 0x020000FB RID: 251
	public class PawnBaghChal : PawnBase
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0005E155 File Offset: 0x0005C355
		public override bool IsPlaced
		{
			get
			{
				return this.X >= 0 && this.X < BoardGameBaghChal.BoardWidth && this.Y >= 0 && this.Y < BoardGameBaghChal.BoardHeight;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0005E185 File Offset: 0x0005C385
		public MatrixFrame InitialFrame { get; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0005E18D File Offset: 0x0005C38D
		public bool IsTiger { get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0005E195 File Offset: 0x0005C395
		public bool IsGoat
		{
			get
			{
				return !this.IsTiger;
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0005E1A0 File Offset: 0x0005C3A0
		public PawnBaghChal(GameEntity entity, bool playerOne, bool isTiger) : base(entity, playerOne)
		{
			this.X = -1;
			this.Y = -1;
			this.PrevX = -1;
			this.PrevY = -1;
			this.IsTiger = isTiger;
			this.InitialFrame = base.Entity.GetFrame();
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0005E1DE File Offset: 0x0005C3DE
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
			this.Y = -1;
			this.PrevX = -1;
			this.PrevY = -1;
		}

		// Token: 0x04000568 RID: 1384
		public int X;

		// Token: 0x04000569 RID: 1385
		public int Y;

		// Token: 0x0400056A RID: 1386
		public int PrevX;

		// Token: 0x0400056B RID: 1387
		public int PrevY;
	}
}
