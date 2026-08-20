using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200027E RID: 638
	public class BattleObserverMissionLogic : MissionLogic
	{
		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060023BB RID: 9147 RVA: 0x0007FBE3 File Offset: 0x0007DDE3
		// (set) Token: 0x060023BC RID: 9148 RVA: 0x0007FBEB File Offset: 0x0007DDEB
		public IBattleObserver BattleObserver { get; private set; }

		// Token: 0x060023BD RID: 9149 RVA: 0x0007FBF4 File Offset: 0x0007DDF4
		public void SetObserver(IBattleObserver observer)
		{
			this.BattleObserver = observer;
			foreach (Agent agent in this._onAgentBuildCache)
			{
				this.BattleObserver.TroopNumberChanged(agent.Team.Side, agent.Origin.BattleCombatant, agent.Character, 1, 0, 0, 0, 0, 0);
				this._builtAgentCountForSides[(int)agent.Team.Side]++;
			}
			this._onAgentBuildCache.Clear();
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x0007FC9C File Offset: 0x0007DE9C
		public override void EarlyStart()
		{
			base.EarlyStart();
			this._builtAgentCountForSides = new int[2];
			this._removedAgentCountForSides = new int[2];
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x0007FCBC File Offset: 0x0007DEBC
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			if (agent.IsHuman)
			{
				if (this.BattleObserver != null && agent.Team != Team.Invalid)
				{
					BattleSideEnum side = agent.Team.Side;
					this.BattleObserver.TroopNumberChanged(side, agent.Origin.BattleCombatant, agent.Character, 1, 0, 0, 0, 0, 0);
					this._builtAgentCountForSides[(int)side]++;
					return;
				}
				this._onAgentBuildCache.Add(agent);
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x0007FD34 File Offset: 0x0007DF34
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent.IsHuman && affectedAgent.Team != Team.Invalid)
			{
				BattleSideEnum side = affectedAgent.Team.Side;
				switch (agentState)
				{
				case AgentState.Routed:
					this.BattleObserver.TroopNumberChanged(side, affectedAgent.Origin.BattleCombatant, affectedAgent.Character, -1, 0, 0, 1, 0, 0);
					break;
				case AgentState.Unconscious:
					this.BattleObserver.TroopNumberChanged(side, affectedAgent.Origin.BattleCombatant, affectedAgent.Character, -1, 0, 1, 0, 0, 0);
					break;
				case AgentState.Killed:
					this.BattleObserver.TroopNumberChanged(side, affectedAgent.Origin.BattleCombatant, affectedAgent.Character, -1, 1, 0, 0, 0, 0);
					break;
				default:
					throw new ArgumentOutOfRangeException("agentState", agentState, null);
				}
				this._removedAgentCountForSides[(int)side]++;
				if (affectorAgent != null && affectorAgent.IsHuman && (agentState == AgentState.Unconscious || agentState == AgentState.Killed))
				{
					this.BattleObserver.TroopNumberChanged(affectorAgent.Team.Side, affectorAgent.Origin.BattleCombatant, affectorAgent.Character, 0, 0, 0, 0, 1, 0);
				}
			}
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x0007FE50 File Offset: 0x0007E050
		public override void OnAgentTeamChanged(Team prevTeam, Team newTeam, Agent agent)
		{
			if (prevTeam == Team.Invalid && agent.IsHuman && newTeam != null && newTeam != Team.Invalid)
			{
				this.BattleObserver.TroopNumberChanged(agent.Team.Side, agent.Origin.BattleCombatant, agent.Character, 1, 0, 0, 0, 0, 0);
				this._builtAgentCountForSides[(int)agent.Team.Side]++;
			}
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x0007FEC0 File Offset: 0x0007E0C0
		public override void OnMissionResultReady(MissionResult missionResult)
		{
			if (missionResult.PlayerVictory)
			{
				this.BattleObserver.BattleResultsReady();
			}
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x0007FED5 File Offset: 0x0007E0D5
		public float GetDeathToBuiltAgentRatioForSide(BattleSideEnum side)
		{
			return (float)this._removedAgentCountForSides[(int)side] / (float)this._builtAgentCountForSides[(int)side];
		}

		// Token: 0x04000DC2 RID: 3522
		private int[] _builtAgentCountForSides;

		// Token: 0x04000DC3 RID: 3523
		private int[] _removedAgentCountForSides;

		// Token: 0x04000DC4 RID: 3524
		private List<Agent> _onAgentBuildCache = new List<Agent>();
	}
}
