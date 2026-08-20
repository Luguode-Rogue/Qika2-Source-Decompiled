using System;
using SandBox.BoardGames.Objects;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Tiles
{
	// Token: 0x020000F9 RID: 249
	public class TileMuTorere : Tile1D
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0005DFCE File Offset: 0x0005C1CE
		public int XLeftTile { get; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0005DFD6 File Offset: 0x0005C1D6
		public int XRightTile { get; }

		// Token: 0x06000C92 RID: 3218 RVA: 0x0005DFDE File Offset: 0x0005C1DE
		public TileMuTorere(GameEntity entity, BoardGameDecal decal, int x, int xLeft, int xRight) : base(entity, decal, x)
		{
			this.XLeftTile = xLeft;
			this.XRightTile = xRight;
		}
	}
}
