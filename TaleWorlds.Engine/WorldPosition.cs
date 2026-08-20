using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x020000A0 RID: 160
	[EngineStruct("rglWorld_position::Plain_world_position", false, null)]
	public struct WorldPosition
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00011B28 File Offset: 0x0000FD28
		public Vec2 AsVec2
		{
			get
			{
				return this._position.AsVec2;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x00011B35 File Offset: 0x0000FD35
		public float X
		{
			get
			{
				return this._position.x;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00011B42 File Offset: 0x0000FD42
		public float Y
		{
			get
			{
				return this._position.y;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x00011B50 File Offset: 0x0000FD50
		public bool IsValid
		{
			get
			{
				return this.AsVec2.IsValid && this._scene != UIntPtr.Zero;
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00011B7F File Offset: 0x0000FD7F
		internal WorldPosition(UIntPtr scenePointer, Vec3 position)
		{
			this = new WorldPosition(scenePointer, UIntPtr.Zero, position, false);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00011B90 File Offset: 0x0000FD90
		internal WorldPosition(UIntPtr scenePointer, UIntPtr navMesh, Vec3 position, bool hasValidZ)
		{
			this._scene = scenePointer;
			this._navMesh = navMesh;
			this._nearestNavMesh = this._navMesh;
			this._position = position;
			this.Normal = Vec3.Zero;
			if (hasValidZ)
			{
				this._lastValidZPosition = this._position.AsVec2;
				this.State = ZValidityState.Valid;
				return;
			}
			this._lastValidZPosition = Vec2.Invalid;
			this.State = ZValidityState.Invalid;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		public WorldPosition(Scene scene, Vec3 position)
		{
			this = new WorldPosition((scene != null) ? scene.Pointer : UIntPtr.Zero, UIntPtr.Zero, position, false);
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00011C1D File Offset: 0x0000FE1D
		public WorldPosition(Scene scene, UIntPtr navMesh, Vec3 position, bool hasValidZ)
		{
			this = new WorldPosition((scene != null) ? scene.Pointer : UIntPtr.Zero, navMesh, position, hasValidZ);
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00011C40 File Offset: 0x0000FE40
		public void SetVec3(UIntPtr navMesh, Vec3 position, bool hasValidZ)
		{
			this._navMesh = navMesh;
			this._nearestNavMesh = this._navMesh;
			this._position = position;
			this.Normal = Vec3.Zero;
			if (hasValidZ)
			{
				this._lastValidZPosition = this._position.AsVec2;
				this.State = ZValidityState.Valid;
				return;
			}
			this._lastValidZPosition = Vec2.Invalid;
			this.State = ZValidityState.Invalid;
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00011CA0 File Offset: 0x0000FEA0
		private void ValidateZ(ZValidityState minimumValidityState)
		{
			if (this.State < minimumValidityState)
			{
				EngineApplicationInterface.IScene.WorldPositionValidateZ(ref this, (int)minimumValidityState);
			}
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00011CB8 File Offset: 0x0000FEB8
		private void ValidateZMT(ZValidityState minimumValidityState)
		{
			if (this.State < minimumValidityState)
			{
				using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
				{
					EngineApplicationInterface.IScene.WorldPositionValidateZ(ref this, (int)minimumValidityState);
				}
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00011D08 File Offset: 0x0000FF08
		public UIntPtr GetNavMesh()
		{
			this.ValidateZ(ZValidityState.ValidAccordingToNavMesh);
			return this._navMesh;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00011D17 File Offset: 0x0000FF17
		public UIntPtr GetNavMeshMT()
		{
			this.ValidateZMT(ZValidityState.ValidAccordingToNavMesh);
			return this._navMesh;
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00011D26 File Offset: 0x0000FF26
		public UIntPtr GetNearestNavMesh()
		{
			EngineApplicationInterface.IScene.WorldPositionComputeNearestNavMesh(ref this);
			return this._nearestNavMesh;
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00011D39 File Offset: 0x0000FF39
		public float GetNavMeshZ()
		{
			this.ValidateZ(ZValidityState.ValidAccordingToNavMesh);
			if (this.State >= ZValidityState.ValidAccordingToNavMesh)
			{
				return this._position.z;
			}
			return float.NaN;
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00011D5C File Offset: 0x0000FF5C
		public float GetNavMeshZMT()
		{
			this.ValidateZMT(ZValidityState.ValidAccordingToNavMesh);
			if (this.State >= ZValidityState.ValidAccordingToNavMesh)
			{
				return this._position.z;
			}
			return float.NaN;
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x00011D7F File Offset: 0x0000FF7F
		public float GetGroundZ()
		{
			this.ValidateZ(ZValidityState.Valid);
			if (this.State >= ZValidityState.Valid)
			{
				return this._position.z;
			}
			return float.NaN;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00011DA2 File Offset: 0x0000FFA2
		public float GetGroundZMT()
		{
			this.ValidateZMT(ZValidityState.Valid);
			if (this.State >= ZValidityState.Valid)
			{
				return this._position.z;
			}
			return float.NaN;
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00011DC5 File Offset: 0x0000FFC5
		public Vec3 GetNavMeshVec3()
		{
			return new Vec3(this._position.AsVec2, this.GetNavMeshZ(), -1f);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00011DE2 File Offset: 0x0000FFE2
		public Vec3 GetNavMeshVec3MT()
		{
			return new Vec3(this._position.AsVec2, this.GetNavMeshZMT(), -1f);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00011DFF File Offset: 0x0000FFFF
		public Vec3 GetGroundVec3()
		{
			return new Vec3(this._position.AsVec2, this.GetGroundZ(), -1f);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00011E1C File Offset: 0x0001001C
		public Vec3 GetGroundVec3MT()
		{
			return new Vec3(this._position.AsVec2, this.GetGroundZMT(), -1f);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00011E39 File Offset: 0x00010039
		public Vec3 GetVec3WithoutValidity()
		{
			return this._position;
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00011E44 File Offset: 0x00010044
		public void SetVec2MT(Vec2 value)
		{
			if (this._position.AsVec2 != value)
			{
				if (this.State != ZValidityState.Invalid)
				{
					this.State = ZValidityState.Invalid;
				}
				else if (!this._lastValidZPosition.IsValid)
				{
					this.ValidateZMT(ZValidityState.ValidAccordingToNavMesh);
					this.State = ZValidityState.Invalid;
				}
				this._position.x = value.x;
				this._position.y = value.y;
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00011EB4 File Offset: 0x000100B4
		public void SetVec2(Vec2 value)
		{
			if (this._position.AsVec2 != value)
			{
				if (this.State != ZValidityState.Invalid)
				{
					this.State = ZValidityState.Invalid;
				}
				else if (!this._lastValidZPosition.IsValid)
				{
					this.ValidateZ(ZValidityState.ValidAccordingToNavMesh);
					this.State = ZValidityState.Invalid;
				}
				this._position.x = value.x;
				this._position.y = value.y;
			}
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00011F24 File Offset: 0x00010124
		public float DistanceSquaredWithLimit(in Vec3 targetPoint, float limitSquared)
		{
			Vec2 asVec = this._position.AsVec2;
			Vec3 vec = targetPoint;
			float num = asVec.DistanceSquared(vec.AsVec2);
			if (num <= limitSquared)
			{
				return this.GetGroundVec3().DistanceSquared(targetPoint);
			}
			return num;
		}

		// Token: 0x04000210 RID: 528
		private readonly UIntPtr _scene;

		// Token: 0x04000211 RID: 529
		private UIntPtr _navMesh;

		// Token: 0x04000212 RID: 530
		private UIntPtr _nearestNavMesh;

		// Token: 0x04000213 RID: 531
		private Vec3 _position;

		// Token: 0x04000214 RID: 532
		[CustomEngineStructMemberData("normal_")]
		public Vec3 Normal;

		// Token: 0x04000215 RID: 533
		private Vec2 _lastValidZPosition;

		// Token: 0x04000216 RID: 534
		[CustomEngineStructMemberData("z_validity_state_")]
		public ZValidityState State;

		// Token: 0x04000217 RID: 535
		public static readonly WorldPosition Invalid = new WorldPosition(UIntPtr.Zero, UIntPtr.Zero, Vec3.Invalid, false);

		// Token: 0x020000E1 RID: 225
		public enum WorldPositionEnforcedCache
		{
			// Token: 0x040004DE RID: 1246
			None,
			// Token: 0x040004DF RID: 1247
			NavMeshVec3,
			// Token: 0x040004E0 RID: 1248
			GroundVec3
		}
	}
}
