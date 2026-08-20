using System;
using System.Collections.Generic;
using TaleWorlds.LinQuick;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200014C RID: 332
	public class DetachmentData
	{
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0003164B File Offset: 0x0002F84B
		public int AgentCount
		{
			get
			{
				return this.joinedFormations.SumQ((Formation f) => f.CountOfDetachableNonPlayerUnits) + this.MovingAgentCount + this.DefendingAgentCount;
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00031688 File Offset: 0x0002F888
		public bool IsPrecalculated()
		{
			int count = this.agentScores.Count;
			return count > 0 && count >= this.AgentCount;
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x000316B3 File Offset: 0x0002F8B3
		public DetachmentData()
		{
			this.firstTime = Mission.Current.CurrentTime;
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x000316E4 File Offset: 0x0002F8E4
		public void RemoveScoreOfAgent(Agent agent)
		{
			for (int i = this.agentScores.Count - 1; i >= 0; i--)
			{
				if (this.agentScores[i].Item1 == agent)
				{
					this.agentScores.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x040003FC RID: 1020
		public List<Formation> joinedFormations = new List<Formation>();

		// Token: 0x040003FD RID: 1021
		public List<ValueTuple<Agent, List<float>>> agentScores = new List<ValueTuple<Agent, List<float>>>();

		// Token: 0x040003FE RID: 1022
		public int MovingAgentCount;

		// Token: 0x040003FF RID: 1023
		public int DefendingAgentCount;

		// Token: 0x04000400 RID: 1024
		public float firstTime;
	}
}
