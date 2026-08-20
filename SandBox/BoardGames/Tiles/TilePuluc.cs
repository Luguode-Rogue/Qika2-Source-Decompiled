using System;
using SandBox.BoardGames.Objects;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SandBox.BoardGames.Tiles
{
	// Token: 0x020000FA RID: 250
	public class TilePuluc : Tile1D
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0005DFF9 File Offset: 0x0005C1F9
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x0005E001 File Offset: 0x0005C201
		public Vec3 PosLeft { get; private set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0005E00A File Offset: 0x0005C20A
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x0005E012 File Offset: 0x0005C212
		public Vec3 PosLeftMid { get; private set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0005E01B File Offset: 0x0005C21B
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x0005E023 File Offset: 0x0005C223
		public Vec3 PosRight { get; private set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x0005E02C File Offset: 0x0005C22C
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x0005E034 File Offset: 0x0005C234
		public Vec3 PosRightMid { get; private set; }

		// Token: 0x06000C9B RID: 3227 RVA: 0x0005E03D File Offset: 0x0005C23D
		public TilePuluc(GameEntity entity, BoardGameDecal decal, int x) : base(entity, decal, x)
		{
			this.UpdateTilePosition();
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0005E050 File Offset: 0x0005C250
		public void UpdateTilePosition()
		{
			MatrixFrame globalFrame = base.Entity.GetGlobalFrame();
			MetaMesh tileMesh = base.Entity.GetFirstScriptOfType<Tile>().TileMesh;
			Vec3 vec = tileMesh.GetBoundingBox().max - tileMesh.GetBoundingBox().min;
			Mat3 mat = globalFrame.rotation.TransformToParent(tileMesh.Frame.rotation);
			Vec3 vec2 = new Vec3(0f, vec.y / 6f, 0f, -1f);
			Vec3 v = mat.TransformToParent(vec2);
			vec2 = new Vec3(0f, vec.y / 3f, 0f, -1f);
			Vec3 v2 = mat.TransformToParent(vec2);
			Vec3 globalPosition = base.Entity.GlobalPosition;
			this.PosLeft = globalPosition + v2;
			this.PosLeftMid = globalPosition + v;
			this.PosRight = globalPosition - v2;
			this.PosRightMid = globalPosition - v;
		}
	}
}
