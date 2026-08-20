using System;
using System.Collections.Generic;

namespace TaleWorlds.Library
{
	// Token: 0x02000069 RID: 105
	public class MBList<T> : MBReadOnlyList<T>
	{
		// Token: 0x06000353 RID: 851 RVA: 0x0000C23F File Offset: 0x0000A43F
		public MBList()
		{
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000C247 File Offset: 0x0000A447
		public MBList(int capacity) : base(capacity)
		{
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000C250 File Offset: 0x0000A450
		public MBList(IEnumerable<T> collection) : base(collection)
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000C259 File Offset: 0x0000A459
		public MBList(List<T> collection) : base(collection)
		{
		}
	}
}
