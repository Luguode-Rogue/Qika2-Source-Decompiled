using System;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Pawns
{
	// Token: 0x020000FE RID: 254
	public class PawnMuTorere : PawnBase
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0005EA15 File Offset: 0x0005CC15
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x0005EA1D File Offset: 0x0005CC1D
		public int X { get; set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x0005EA26 File Offset: 0x0005CC26
		public override bool IsPlaced
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0005EA29 File Offset: 0x0005CC29
		public PawnMuTorere(GameEntity entity, bool playerOne) : base(entity, playerOne)
		{
			this.X = -1;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0005EA3A File Offset: 0x0005CC3A
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
		}
	}
}
