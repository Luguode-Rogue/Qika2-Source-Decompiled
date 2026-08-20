using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade.Missions
{
	// Token: 0x020003E3 RID: 995
	public class AgentList : AgentReadOnlyList
	{
		// Token: 0x06003733 RID: 14131 RVA: 0x000E5552 File Offset: 0x000E3752
		public AgentList(int capacity) : base(capacity)
		{
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x000E555B File Offset: 0x000E375B
		public AgentList(IEnumerable<Agent> collection) : base(collection)
		{
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x000E5564 File Offset: 0x000E3764
		public AgentList(List<Agent> collection) : base(collection)
		{
		}
	}
}
