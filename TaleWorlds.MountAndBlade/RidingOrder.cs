using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000159 RID: 345
	public struct RidingOrder
	{
		// Token: 0x06001241 RID: 4673 RVA: 0x0003978A File Offset: 0x0003798A
		private RidingOrder(RidingOrder.RidingOrderEnum orderEnum)
		{
			this.OrderEnum = orderEnum;
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x00039793 File Offset: 0x00037993
		public OrderType OrderType
		{
			get
			{
				if (this.OrderEnum == RidingOrder.RidingOrderEnum.Free)
				{
					return OrderType.RideFree;
				}
				if (this.OrderEnum != RidingOrder.RidingOrderEnum.Mount)
				{
					return OrderType.Dismount;
				}
				return OrderType.Mount;
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x000397B0 File Offset: 0x000379B0
		public override bool Equals(object obj)
		{
			if (obj is RidingOrder)
			{
				RidingOrder r = (RidingOrder)obj;
				return r == this;
			}
			return false;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x000397DC File Offset: 0x000379DC
		public override int GetHashCode()
		{
			return (int)this.OrderEnum;
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x000397E4 File Offset: 0x000379E4
		public static bool operator !=(RidingOrder r1, RidingOrder r2)
		{
			return r1.OrderEnum != r2.OrderEnum;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x000397F7 File Offset: 0x000379F7
		public static bool operator ==(RidingOrder r1, RidingOrder r2)
		{
			return r1.OrderEnum == r2.OrderEnum;
		}

		// Token: 0x04000476 RID: 1142
		public readonly RidingOrder.RidingOrderEnum OrderEnum;

		// Token: 0x04000477 RID: 1143
		public static readonly RidingOrder RidingOrderFree = new RidingOrder(RidingOrder.RidingOrderEnum.Free);

		// Token: 0x04000478 RID: 1144
		public static readonly RidingOrder RidingOrderMount = new RidingOrder(RidingOrder.RidingOrderEnum.Mount);

		// Token: 0x04000479 RID: 1145
		public static readonly RidingOrder RidingOrderDismount = new RidingOrder(RidingOrder.RidingOrderEnum.Dismount);

		// Token: 0x02000489 RID: 1161
		public enum RidingOrderEnum
		{
			// Token: 0x04001ADF RID: 6879
			Free,
			// Token: 0x04001AE0 RID: 6880
			Mount,
			// Token: 0x04001AE1 RID: 6881
			Dismount
		}
	}
}
