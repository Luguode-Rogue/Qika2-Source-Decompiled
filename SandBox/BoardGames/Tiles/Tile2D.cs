using System;
using SandBox.BoardGames.Objects;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Tiles
{
	// Token: 0x020000F7 RID: 247
	public class Tile2D : TileBase
	{
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0005DF10 File Offset: 0x0005C110
		public int X { get; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0005DF18 File Offset: 0x0005C118
		public int Y { get; }

		// Token: 0x06000C89 RID: 3209 RVA: 0x0005DF20 File Offset: 0x0005C120
		public Tile2D(GameEntity entity, BoardGameDecal decal, int x, int y) : base(entity, decal)
		{
			this.X = x;
			this.Y = y;
		}
	}
}
