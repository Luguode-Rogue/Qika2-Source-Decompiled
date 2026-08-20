using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000281 RID: 641
	public class CasualtyHandler : MissionLogic
	{
		// Token: 0x060023D2 RID: 9170 RVA: 0x000803ED File Offset: 0x0007E5ED
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			this.RegisterCasualty(affectedAgent);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000803F6 File Offset: 0x0007E5F6
		public override void OnAgentFleeing(Agent affectedAgent)
		{
			this.RegisterCasualty(affectedAgent);
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x00080400 File Offset: 0x0007E600
		public int GetCasualtyCountOfFormation(Formation formation)
		{
			int result;
			if (!this._casualtyCounts.TryGetValue(formation, out result))
			{
				result = 0;
				this._casualtyCounts[formation] = 0;
			}
			return result;
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00080430 File Offset: 0x0007E630
		public float GetCasualtyPowerLossOfFormation(Formation formation)
		{
			float result;
			if (!this._powerLoss.TryGetValue(formation, out result))
			{
				result = 0f;
				this._powerLoss[formation] = 0f;
			}
			return result;
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00080468 File Offset: 0x0007E668
		private void RegisterCasualty(Agent agent)
		{
			Formation formation = agent.Formation;
			if (formation != null)
			{
				if (this._casualtyCounts.ContainsKey(formation))
				{
					Dictionary<Formation, int> casualtyCounts = this._casualtyCounts;
					Formation key = formation;
					int num = casualtyCounts[key];
					casualtyCounts[key] = num + 1;
				}
				else
				{
					this._casualtyCounts[formation] = 1;
				}
				if (this._powerLoss.ContainsKey(formation))
				{
					Dictionary<Formation, float> powerLoss = this._powerLoss;
					Formation key = formation;
					powerLoss[key] += agent.Character.GetPower();
					return;
				}
				this._powerLoss[formation] = agent.Character.GetPower();
			}
		}

		// Token: 0x04000DCA RID: 3530
		private readonly Dictionary<Formation, int> _casualtyCounts = new Dictionary<Formation, int>();

		// Token: 0x04000DCB RID: 3531
		private readonly Dictionary<Formation, float> _powerLoss = new Dictionary<Formation, float>();
	}
}
