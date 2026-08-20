using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Missions
{
	// Token: 0x020003E4 RID: 996
	public class AgentReadOnlyList : MBReadOnlyList<Agent>
	{
		// Token: 0x06003736 RID: 14134 RVA: 0x000E556D File Offset: 0x000E376D
		public AgentReadOnlyList(int capacity) : base(capacity)
		{
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x000E5576 File Offset: 0x000E3776
		public AgentReadOnlyList(IEnumerable<Agent> collection) : base(collection)
		{
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x000E557F File Offset: 0x000E377F
		public AgentReadOnlyList(List<Agent> collection) : base(collection)
		{
		}
	}
}
