using System;
using System.Collections.Generic;

namespace TaleWorlds.Library
{
	// Token: 0x02000035 RID: 53
	public class GenericComparer<T> : Comparer<T> where T : IComparable<T>
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x000070A8 File Offset: 0x000052A8
		public override int Compare(T x, T y)
		{
			if (x != null)
			{
				if (y != null)
				{
					return x.CompareTo(y);
				}
				return 1;
			}
			else
			{
				if (y != null)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000070D6 File Offset: 0x000052D6
		public override bool Equals(object obj)
		{
			return obj is GenericComparer<T>;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000070E1 File Offset: 0x000052E1
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
