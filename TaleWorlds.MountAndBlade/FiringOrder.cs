using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000154 RID: 340
	public struct FiringOrder
	{
		// Token: 0x060011E3 RID: 4579 RVA: 0x00037080 File Offset: 0x00035280
		private FiringOrder(FiringOrder.RangedWeaponUsageOrderEnum orderEnum)
		{
			this.OrderEnum = orderEnum;
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x00037089 File Offset: 0x00035289
		public OrderType OrderType
		{
			get
			{
				if (this.OrderEnum != FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill)
				{
					return OrderType.HoldFire;
				}
				return OrderType.FireAtWill;
			}
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00037098 File Offset: 0x00035298
		public override bool Equals(object obj)
		{
			if (obj is FiringOrder)
			{
				FiringOrder f = (FiringOrder)obj;
				return f == this;
			}
			return false;
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000370C4 File Offset: 0x000352C4
		public override int GetHashCode()
		{
			return (int)this.OrderEnum;
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x000370CC File Offset: 0x000352CC
		public static bool operator !=(FiringOrder f1, FiringOrder f2)
		{
			return f1.OrderEnum != f2.OrderEnum;
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x000370DF File Offset: 0x000352DF
		public static bool operator ==(FiringOrder f1, FiringOrder f2)
		{
			return f1.OrderEnum == f2.OrderEnum;
		}

		// Token: 0x04000454 RID: 1108
		public readonly FiringOrder.RangedWeaponUsageOrderEnum OrderEnum;

		// Token: 0x04000455 RID: 1109
		public static readonly FiringOrder FiringOrderFireAtWill = new FiringOrder(FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill);

		// Token: 0x04000456 RID: 1110
		public static readonly FiringOrder FiringOrderHoldYourFire = new FiringOrder(FiringOrder.RangedWeaponUsageOrderEnum.HoldYourFire);

		// Token: 0x02000479 RID: 1145
		public enum RangedWeaponUsageOrderEnum
		{
			// Token: 0x04001AAB RID: 6827
			FireAtWill,
			// Token: 0x04001AAC RID: 6828
			HoldYourFire
		}
	}
}
