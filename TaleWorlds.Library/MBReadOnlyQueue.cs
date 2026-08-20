using System;
using System.Collections.Generic;

namespace TaleWorlds.Library
{
	// Token: 0x0200006F RID: 111
	public class MBReadOnlyQueue<T> : Queue<T>
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0000DE1E File Offset: 0x0000C01E
		public MBReadOnlyQueue()
		{
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000DE26 File Offset: 0x0000C026
		public MBReadOnlyQueue(int capacity) : base(capacity)
		{
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000DE2F File Offset: 0x0000C02F
		public MBReadOnlyQueue(Queue<T> queue) : base(queue)
		{
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000DE38 File Offset: 0x0000C038
		public MBReadOnlyQueue(IEnumerable<T> collection) : base(collection)
		{
		}
	}
}
