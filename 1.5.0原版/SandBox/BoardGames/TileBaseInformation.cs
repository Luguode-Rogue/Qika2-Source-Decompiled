using System;
using SandBox.BoardGames.Pawns;

namespace SandBox.BoardGames
{
	// Token: 0x020000ED RID: 237
	public struct TileBaseInformation
	{
		// Token: 0x06000B89 RID: 2953 RVA: 0x00055AEF File Offset: 0x00053CEF
		public TileBaseInformation(ref PawnBase pawnOnTile)
		{
			this.PawnOnTile = pawnOnTile;
		}

		// Token: 0x040004FA RID: 1274
		public PawnBase PawnOnTile;
	}
}
