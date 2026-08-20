using System;

namespace NavalDLC.DWA
{
	// Token: 0x0200014F RID: 335
	internal struct DWAFloatPair
	{
		// Token: 0x06001615 RID: 5653 RVA: 0x0009A5CB File Offset: 0x000987CB
		internal DWAFloatPair(float a, float b)
		{
			this._a = a;
			this._b = b;
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x0009A5DB File Offset: 0x000987DB
		public static bool operator <(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return pair1._a < pair2._a || (pair2._a >= pair1._a && pair1._b < pair2._b);
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x0009A60B File Offset: 0x0009880B
		public static bool operator <=(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return (pair1._a == pair2._a && pair1._b == pair2._b) || pair1 < pair2;
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x0009A632 File Offset: 0x00098832
		public static bool operator >(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return !(pair1 <= pair2);
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0009A63E File Offset: 0x0009883E
		public static bool operator >=(DWAFloatPair pair1, DWAFloatPair pair2)
		{
			return !(pair1 < pair2);
		}

		// Token: 0x04000B89 RID: 2953
		private float _a;

		// Token: 0x04000B8A RID: 2954
		private float _b;
	}
}
