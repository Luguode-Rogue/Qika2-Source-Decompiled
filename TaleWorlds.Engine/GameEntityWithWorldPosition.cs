using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200004F RID: 79
	public class GameEntityWithWorldPosition
	{
		// Token: 0x06000867 RID: 2151 RVA: 0x0000684C File Offset: 0x00004A4C
		public GameEntityWithWorldPosition(WeakGameEntity gameEntity)
		{
			this._customLocalFrame = MatrixFrame.Identity;
			this._gameEntity = gameEntity;
			Scene scene = gameEntity.Scene;
			float groundHeightAtPosition = scene.GetGroundHeightAtPosition(gameEntity.GlobalPosition, BodyFlags.CommonCollisionExcludeFlags);
			this._worldPosition = new WorldPosition(scene, UIntPtr.Zero, new Vec3(gameEntity.GlobalPosition.AsVec2, groundHeightAtPosition, -1f), false);
			this._worldPosition.GetGroundVec3();
			this._orthonormalRotation = gameEntity.GetGlobalFrame().rotation;
			this._orthonormalRotation.Orthonormalize();
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x000068E1 File Offset: 0x00004AE1
		public WeakGameEntity GameEntity
		{
			get
			{
				return this._gameEntity;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x000068E9 File Offset: 0x00004AE9
		public WorldPosition WorldPosition
		{
			get
			{
				this.ValidateWorldPosition();
				return this._worldPosition;
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x000068F8 File Offset: 0x00004AF8
		private void ValidateWorldPosition()
		{
			Vec3 position = this._customLocalFrame.IsIdentity ? this.GameEntity.GetGlobalFrame().origin : this.GameEntity.GetGlobalFrame().TransformToParent(this._customLocalFrame).origin;
			if (!this._worldPosition.AsVec2.NearlyEquals(position.AsVec2, 1E-05f))
			{
				this._worldPosition.SetVec3(UIntPtr.Zero, position, false);
			}
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0000697C File Offset: 0x00004B7C
		public void InvalidateWorldPosition()
		{
			this._worldPosition.State = ZValidityState.Invalid;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0000698C File Offset: 0x00004B8C
		public WorldFrame WorldFrame
		{
			get
			{
				Mat3 orthonormalRotation = this._customLocalFrame.rotation.IsIdentity() ? this.GameEntity.GetGlobalFrame().rotation : this.GameEntity.GetGlobalFrame().rotation.TransformToParent(this._customLocalFrame.rotation);
				if (!orthonormalRotation.NearlyEquals(this._orthonormalRotation, 1E-05f))
				{
					this._orthonormalRotation = orthonormalRotation;
					this._orthonormalRotation.Orthonormalize();
				}
				return new WorldFrame(this._orthonormalRotation, this.WorldPosition);
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00006A1E File Offset: 0x00004C1E
		public void SetCustomLocalFrame(in MatrixFrame customLocalFrame)
		{
			this._customLocalFrame = customLocalFrame;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00006A2C File Offset: 0x00004C2C
		public Vec2 AsVec2
		{
			get
			{
				this.ValidateWorldPosition();
				return this._worldPosition.AsVec2;
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00006A3F File Offset: 0x00004C3F
		public UIntPtr GetNavMesh()
		{
			this.ValidateWorldPosition();
			return this._worldPosition.GetNavMesh();
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00006A52 File Offset: 0x00004C52
		public Vec3 GetNavMeshVec3()
		{
			this.ValidateWorldPosition();
			return this._worldPosition.GetNavMeshVec3();
		}

		// Token: 0x040000B2 RID: 178
		private MatrixFrame _customLocalFrame;

		// Token: 0x040000B3 RID: 179
		private readonly WeakGameEntity _gameEntity;

		// Token: 0x040000B4 RID: 180
		private WorldPosition _worldPosition;

		// Token: 0x040000B5 RID: 181
		private Mat3 _orthonormalRotation;
	}
}
