using System;
using System.Collections.Generic;

namespace TaleWorlds.Library
{
	// Token: 0x0200006E RID: 110
	public class MBReadOnlyList<T> : List<T>
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x0000DE04 File Offset: 0x0000C004
		public MBReadOnlyList()
		{
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000DE0C File Offset: 0x0000C00C
		public MBReadOnlyList(int capacity) : base(capacity)
		{
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000DE15 File Offset: 0x0000C015
		public MBReadOnlyList(IEnumerable<T> collection) : base(collection)
		{
		}
	}
}
