using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x0200008E RID: 142
	public struct NavalVec
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00046F69 File Offset: 0x00045169
		public Vec2 DeltaPosition
		{
			get
			{
				return this._deltaPosition;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00046F71 File Offset: 0x00045171
		public float DeltaOrientation
		{
			get
			{
				return this._deltaOrientation;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x00046F79 File Offset: 0x00045179
		public float DeltaSpeed
		{
			get
			{
				return this._deltaSpeed;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00046F81 File Offset: 0x00045181
		public static NavalVec Zero
		{
			get
			{
				return new NavalVec(ref Vec2.Zero, 0f, 0f);
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00046F97 File Offset: 0x00045197
		public NavalVec(in Vec2 deltaPosition, float deltaRotation, float deltaSpeed = 0f)
		{
			this._deltaPosition = deltaPosition;
			this._deltaOrientation = deltaRotation;
			this._deltaSpeed = deltaSpeed;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00046FB3 File Offset: 0x000451B3
		public NavalVec(in Vec2 deltaPosition)
		{
			this._deltaPosition = deltaPosition;
			this._deltaOrientation = 0f;
			this._deltaSpeed = 0f;
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00046FD7 File Offset: 0x000451D7
		public void ClampAngle()
		{
			this._deltaOrientation = MathF.Clamp(this._deltaOrientation, -3.1415927f, 3.1415927f);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00046FF4 File Offset: 0x000451F4
		public static NavalVec operator +(in NavalVec vec1, in NavalVec vec2)
		{
			NavalVec navalVec = vec1;
			Vec2 deltaPosition = navalVec.DeltaPosition;
			navalVec = vec2;
			Vec2 vec3 = deltaPosition + navalVec.DeltaPosition;
			navalVec = vec1;
			float deltaOrientation = navalVec.DeltaOrientation;
			navalVec = vec2;
			float deltaRotation = deltaOrientation + navalVec.DeltaOrientation;
			navalVec = vec1;
			float deltaSpeed = navalVec.DeltaSpeed;
			navalVec = vec2;
			return new NavalVec(ref vec3, deltaRotation, deltaSpeed + navalVec.DeltaSpeed);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00047064 File Offset: 0x00045264
		public static NavalVec operator -(in NavalVec vec1, in NavalVec vec2)
		{
			NavalVec navalVec = vec1;
			Vec2 deltaPosition = navalVec.DeltaPosition;
			navalVec = vec2;
			Vec2 vec3 = deltaPosition - navalVec.DeltaPosition;
			navalVec = vec1;
			float deltaOrientation = navalVec.DeltaOrientation;
			navalVec = vec2;
			float deltaRotation = deltaOrientation - navalVec.DeltaOrientation;
			navalVec = vec1;
			float deltaSpeed = navalVec.DeltaSpeed;
			navalVec = vec2;
			return new NavalVec(ref vec3, deltaRotation, deltaSpeed - navalVec.DeltaSpeed);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000470D4 File Offset: 0x000452D4
		public static NavalVec operator *(in NavalVec vector, float scalar)
		{
			NavalVec navalVec = vector;
			Vec2 vec = navalVec.DeltaPosition * scalar;
			navalVec = vector;
			float deltaRotation = navalVec.DeltaOrientation * scalar;
			navalVec = vector;
			return new NavalVec(ref vec, deltaRotation, navalVec.DeltaSpeed * scalar);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00047120 File Offset: 0x00045320
		public static NavalVec operator *(float scalar, in NavalVec vector)
		{
			NavalVec navalVec = vector;
			Vec2 vec = scalar * navalVec.DeltaPosition;
			navalVec = vector;
			float deltaRotation = scalar * navalVec.DeltaOrientation;
			navalVec = vector;
			return new NavalVec(ref vec, deltaRotation, scalar * navalVec.DeltaSpeed);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0004716C File Offset: 0x0004536C
		public static NavalVec operator *(in Vec3 vector, in NavalVec nVector)
		{
			float x = vector.x;
			NavalVec navalVec = nVector;
			Vec2 vec = x * navalVec.DeltaPosition;
			float y = vector.y;
			navalVec = nVector;
			float deltaRotation = y * navalVec.DeltaOrientation;
			float z = vector.z;
			navalVec = nVector;
			return new NavalVec(ref vec, deltaRotation, z * navalVec.DeltaSpeed);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x000471C4 File Offset: 0x000453C4
		public static NavalVec operator *(in NavalVec nVector, in Vec3 vector)
		{
			NavalVec navalVec = nVector;
			Vec2 vec = navalVec.DeltaPosition * vector.x;
			navalVec = nVector;
			float deltaRotation = navalVec.DeltaOrientation * vector.y;
			navalVec = nVector;
			return new NavalVec(ref vec, deltaRotation, navalVec.DeltaSpeed * vector.z);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0004721C File Offset: 0x0004541C
		public static NavalVec operator /(in NavalVec vector, float scalar)
		{
			NavalVec navalVec = vector;
			Vec2 vec = navalVec.DeltaPosition / scalar;
			navalVec = vector;
			float deltaRotation = navalVec.DeltaOrientation / scalar;
			navalVec = vector;
			return new NavalVec(ref vec, deltaRotation, navalVec.DeltaSpeed / scalar);
		}

		// Token: 0x040005CC RID: 1484
		private Vec2 _deltaPosition;

		// Token: 0x040005CD RID: 1485
		private float _deltaOrientation;

		// Token: 0x040005CE RID: 1486
		private float _deltaSpeed;
	}
}
