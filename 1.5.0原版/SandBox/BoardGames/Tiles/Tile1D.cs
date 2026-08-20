using System;
using SandBox.BoardGames.Objects;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Tiles
{
	// Token: 0x020000F6 RID: 246
	public class Tile1D : TileBase
	{
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0005DEF7 File Offset: 0x0005C0F7
		public int X { get; }

		// Token: 0x06000C86 RID: 3206 RVA: 0x0005DEFF File Offset: 0x0005C0FF
		public Tile1D(GameEntity entity, BoardGameDecal decal, int x) : base(entity, decal)
		{
			this.X = x;
		}
	}
}
