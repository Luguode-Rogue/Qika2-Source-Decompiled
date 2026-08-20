using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000153 RID: 339
	public struct FacingOrder
	{
		// Token: 0x060011D8 RID: 4568 RVA: 0x00036E65 File Offset: 0x00035065
		public static FacingOrder FacingOrderLookAtDirection(Vec2 direction)
		{
			return new FacingOrder(FacingOrder.FacingOrderEnum.LookAtDirection, direction);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00036E6E File Offset: 0x0003506E
		private FacingOrder(FacingOrder.FacingOrderEnum orderEnum, Vec2 direction)
		{
			this.OrderEnum = orderEnum;
			this._lookAtDirection = direction;
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00036E7E File Offset: 0x0003507E
		private FacingOrder(FacingOrder.FacingOrderEnum orderEnum)
		{
			this.OrderEnum = orderEnum;
			this._lookAtDirection = Vec2.Invalid;
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00036E94 File Offset: 0x00035094
		private Vec2 GetDirectionAux(Formation f, Agent targetAgent)
		{
			if (f.PhysicalClass.IsMounted() && targetAgent != null && targetAgent.Velocity.LengthSquared > targetAgent.GetMaximumForwardUnlimitedSpeed() * targetAgent.GetMaximumForwardUnlimitedSpeed() * 0.09f)
			{
				return targetAgent.Velocity.AsVec2.Normalized();
			}
			if (this.OrderEnum == FacingOrder.FacingOrderEnum.LookAtDirection)
			{
				return this._lookAtDirection;
			}
			if (f.Arrangement is CircularFormation || f.Arrangement is SquareFormation)
			{
				return f.Direction;
			}
			Vec2 currentPosition = f.CurrentPosition;
			Vec2 weightedAverageEnemyPosition = f.QuerySystem.WeightedAverageEnemyPosition;
			if (!weightedAverageEnemyPosition.IsValid)
			{
				return f.Direction;
			}
			Vec2 vec = (weightedAverageEnemyPosition - currentPosition).Normalized();
			float length = (weightedAverageEnemyPosition - currentPosition).Length;
			int enemyUnitCount = f.QuerySystem.Team.EnemyUnitCount;
			int countOfUnits = f.CountOfUnits;
			Vec2 vec2 = f.Direction;
			bool flag = length >= (float)countOfUnits * 0.2f;
			if (enemyUnitCount == 0 || countOfUnits == 0)
			{
				flag = false;
			}
			float num = (!flag) ? 1f : (MBMath.ClampFloat((float)countOfUnits * 1f / (float)enemyUnitCount, 0.33333334f, 3f) * MBMath.ClampFloat(length / (float)countOfUnits, 0.33333334f, 3f));
			if (flag && MathF.Abs(vec.AngleBetween(vec2)) > 0.17453292f * num)
			{
				vec2 = vec;
			}
			return vec2;
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x00037000 File Offset: 0x00035200
		public OrderType OrderType
		{
			get
			{
				if (this.OrderEnum != FacingOrder.FacingOrderEnum.LookAtDirection)
				{
					return OrderType.LookAtEnemy;
				}
				return OrderType.LookAtDirection;
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x0003700F File Offset: 0x0003520F
		public Vec2 GetDirection(Formation f, Agent targetAgent = null)
		{
			return this.GetDirectionAux(f, targetAgent);
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x0003701C File Offset: 0x0003521C
		public override bool Equals(object obj)
		{
			if (obj is FacingOrder)
			{
				FacingOrder f = (FacingOrder)obj;
				return f == this;
			}
			return false;
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00037048 File Offset: 0x00035248
		public override int GetHashCode()
		{
			return (int)this.OrderEnum;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00037050 File Offset: 0x00035250
		public static bool operator !=(FacingOrder f1, FacingOrder f2)
		{
			return f1.OrderEnum != f2.OrderEnum;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00037063 File Offset: 0x00035263
		public static bool operator ==(FacingOrder f1, FacingOrder f2)
		{
			return f1.OrderEnum == f2.OrderEnum;
		}

		// Token: 0x04000451 RID: 1105
		public readonly FacingOrder.FacingOrderEnum OrderEnum;

		// Token: 0x04000452 RID: 1106
		private readonly Vec2 _lookAtDirection;

		// Token: 0x04000453 RID: 1107
		public static readonly FacingOrder FacingOrderLookAtEnemy = new FacingOrder(FacingOrder.FacingOrderEnum.LookAtEnemy);

		// Token: 0x02000478 RID: 1144
		public enum FacingOrderEnum
		{
			// Token: 0x04001AA8 RID: 6824
			LookAtDirection,
			// Token: 0x04001AA9 RID: 6825
			LookAtEnemy
		}
	}
}
