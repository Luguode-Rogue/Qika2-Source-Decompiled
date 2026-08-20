using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200035D RID: 861
	public class StandingPointWithAgentLimit : StandingPoint
	{
		// Token: 0x060031A9 RID: 12713 RVA: 0x000CA43F File Offset: 0x000C863F
		public void AddValidAgent(Agent agent)
		{
			if (agent != null)
			{
				this._validAgents.Add(agent);
			}
		}

		// Token: 0x060031AA RID: 12714 RVA: 0x000CA450 File Offset: 0x000C8650
		public void ClearValidAgents()
		{
			this._validAgents.Clear();
		}

		// Token: 0x060031AB RID: 12715 RVA: 0x000CA45D File Offset: 0x000C865D
		public override bool IsDisabledForAgent(Agent agent)
		{
			return !this._validAgents.Contains(agent) || base.IsDisabledForAgent(agent);
		}

		// Token: 0x040014D6 RID: 5334
		private readonly List<Agent> _validAgents = new List<Agent>();
	}
}
