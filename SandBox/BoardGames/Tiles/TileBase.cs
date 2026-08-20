using System;
using SandBox.BoardGames.Objects;
using SandBox.BoardGames.Pawns;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SandBox.BoardGames.Tiles
{
	// Token: 0x020000F8 RID: 248
	public abstract class TileBase
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0005DF39 File Offset: 0x0005C139
		public GameEntity Entity { get; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0005DF41 File Offset: 0x0005C141
		public BoardGameDecal ValidMoveDecal { get; }

		// Token: 0x06000C8C RID: 3212 RVA: 0x0005DF49 File Offset: 0x0005C149
		protected TileBase(GameEntity entity, BoardGameDecal decal)
		{
			this.Entity = entity;
			this.ValidMoveDecal = decal;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0005DF5F File Offset: 0x0005C15F
		public virtual void Reset()
		{
			this.PawnOnTile = null;
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0005DF68 File Offset: 0x0005C168
		public void Tick(float dt)
		{
			int num = this._showTile ? 1 : -1;
			this._tileFadeTimer += (float)num * dt * 5f;
			this._tileFadeTimer = MBMath.ClampFloat(this._tileFadeTimer, 0f, 1f);
			this.ValidMoveDecal.SetAlpha(this._tileFadeTimer);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0005DFC5 File Offset: 0x0005C1C5
		public void SetVisibility(bool isVisible)
		{
			this._showTile = isVisible;
		}

		// Token: 0x0400055C RID: 1372
		public PawnBase PawnOnTile;

		// Token: 0x0400055D RID: 1373
		private bool _showTile;

		// Token: 0x0400055E RID: 1374
		private float _tileFadeTimer;

		// Token: 0x0400055F RID: 1375
		private const float TileFadeDuration = 0.2f;
	}
}
