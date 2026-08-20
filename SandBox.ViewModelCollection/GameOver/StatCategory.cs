using System;
using System.Collections.Generic;

namespace SandBox.ViewModelCollection.GameOver
{
	// Token: 0x0200005A RID: 90
	public class StatCategory
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x00014F36 File Offset: 0x00013136
		public StatCategory(string id, IEnumerable<StatItem> items)
		{
			this.ID = id;
			this.Items = items;
		}

		// Token: 0x040002C8 RID: 712
		public readonly IEnumerable<StatItem> Items;

		// Token: 0x040002C9 RID: 713
		public readonly string ID;
	}
}
