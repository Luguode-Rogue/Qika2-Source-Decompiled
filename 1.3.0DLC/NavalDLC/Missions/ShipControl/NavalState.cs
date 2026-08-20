using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x0200008D RID: 141
	public struct NavalState
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00046D60 File Offset: 0x00044F60
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00046D68 File Offset: 0x00044F68
		public float Orientation
		{
			get
			{
				return this._orientation;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00046D70 File Offset: 0x00044F70
		public Vec2 Direction
		{
			get
			{
				return Vec2.FromRotation(this._orientation);
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00046D7D File Offset: 0x00044F7D
		public float Speed
		{
			get
			{
				return this._speed;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00046D85 File Offset: 0x00044F85
		public static NavalState Zero
		{
			get
			{
				return new NavalState(ref Vec2.Zero, 0f, 0f);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00046D9B File Offset: 0x00044F9B
		public NavalState(in Vec2 position, float orientation, float speed = 0f)
		{
			this._position = position;
			this._orientation = MBMath.WrapAngle(orientation);
			this._speed = speed;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00046DBC File Offset: 0x00044FBC
		public NavalState(in Vec2 position, in Vec2 direction, float speed = 0f)
		{
			this._position = position;
			Vec2 vec = direction;
			this._orientation = vec.RotationInRadians;
			this._speed = speed;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00046DF0 File Offset: 0x00044FF0
		public NavalState(in Vec2 position)
		{
			this._position = position;
			this._orientation = 0f;
			this._speed = 0f;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00046E14 File Offset: 0x00045014
		public static NavalState operator +(in NavalState state, in NavalVec vector)
		{
			Vec2 position = state._position;
			NavalVec navalVec = vector;
			Vec2 vec = position + navalVec.DeltaPosition;
			float orientation = state._orientation;
			navalVec = vector;
			float orientation2 = orientation + navalVec.DeltaOrientation;
			NavalState navalState = state;
			float speed = navalState.Speed;
			navalVec = vector;
			float speed2 = speed + navalVec.DeltaSpeed;
			return new NavalState(ref vec, orientation2, speed2);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00046E7C File Offset: 0x0004507C
		public static NavalState operator -(in NavalState state, in NavalVec vector)
		{
			Vec2 position = state._position;
			NavalVec navalVec = vector;
			Vec2 vec = position - navalVec.DeltaPosition;
			float orientation = state._orientation;
			navalVec = vector;
			float orientation2 = orientation - navalVec.DeltaOrientation;
			NavalState navalState = state;
			float speed = navalState.Speed;
			navalVec = vector;
			float speed2 = speed - navalVec.DeltaSpeed;
			return new NavalState(ref vec, orientation2, speed2);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00046EE4 File Offset: 0x000450E4
		public static NavalVec operator -(in NavalState toState, in NavalState fromState)
		{
			Vec2 vec = toState._position - fromState._position;
			float smallestDifferenceBetweenTwoAngles = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngle(fromState._orientation), MBMath.WrapAngle(toState._orientation));
			NavalState navalState = toState;
			float speed = navalState.Speed;
			navalState = fromState;
			float deltaSpeed = speed - navalState.Speed;
			return new NavalVec(ref vec, smallestDifferenceBetweenTwoAngles, deltaSpeed);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00046F48 File Offset: 0x00045148
		public void SetTargetDirection(in Vec2 targetDirection)
		{
			Vec2 vec = targetDirection;
			this._orientation = vec.RotationInRadians;
		}

		// Token: 0x040005C9 RID: 1481
		private Vec2 _position;

		// Token: 0x040005CA RID: 1482
		private float _orientation;

		// Token: 0x040005CB RID: 1483
		private float _speed;
	}
}
