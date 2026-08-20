using System;
using SandBox.BoardGames.Pawns;
using SandBox.BoardGames.Tiles;

namespace SandBox.BoardGames
{
	// Token: 0x020000EE RID: 238
	public struct Move
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00055AF9 File Offset: 0x00053CF9
		public bool IsValid
		{
			get
			{
				return this.Unit != null && this.GoalTile != null;
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00055B0E File Offset: 0x00053D0E
		public Move(PawnBase unit, TileBase goalTile)
		{
			this.Unit = unit;
			this.GoalTile = goalTile;
		}

		// Token: 0x040004FB RID: 1275
		public static readonly Move Invalid = new Move
		{
			Unit = null,
			GoalTile = null
		};

		// Token: 0x040004FC RID: 1276
		public PawnBase Unit;

		// Token: 0x040004FD RID: 1277
		public TileBase GoalTile;
	}
}
