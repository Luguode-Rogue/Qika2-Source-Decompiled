using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000282 RID: 642
	public class CustomBattleAgentLogic : MissionLogic
	{
		// Token: 0x060023D8 RID: 9176 RVA: 0x0008051C File Offset: 0x0007E71C
		public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
		{
			if (affectedAgent.Character != null && ((affectorAgent != null) ? affectorAgent.Character : null) != null && affectedAgent.State == AgentState.Active)
			{
				bool flag = affectedAgent.Health - (float)blow.InflictedDamage < 1f;
				bool flag2 = affectedAgent.Team.Side == affectorAgent.Team.Side;
				IAgentOriginBase origin = affectorAgent.Origin;
				BasicCharacterObject character = affectedAgent.Character;
				Formation formation = affectorAgent.Formation;
				BasicCharacterObject formationCaptain;
				if (formation == null)
				{
					formationCaptain = null;
				}
				else
				{
					Agent captain = formation.Captain;
					formationCaptain = ((captain != null) ? captain.Character : null);
				}
				int inflictedDamage = blow.InflictedDamage;
				bool isFatal = flag;
				bool isTeamKill = flag2;
				MissionWeapon missionWeapon = affectorWeapon;
				origin.OnScoreHit(character, formationCaptain, inflictedDamage, isFatal, isTeamKill, missionWeapon.CurrentUsageItem);
			}
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000805C4 File Offset: 0x0007E7C4
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			if (affectorAgent == null && affectedAgent.IsMount && agentState == AgentState.Routed)
			{
				return;
			}
			if (affectedAgent.Origin != null)
			{
				if (agentState == AgentState.Unconscious)
				{
					affectedAgent.Origin.SetWounded();
					if (affectedAgent == base.Mission.MainAgent)
					{
						this.BecomeGhost();
						return;
					}
				}
				else
				{
					if (agentState == AgentState.Killed)
					{
						affectedAgent.Origin.SetKilled();
						return;
					}
					affectedAgent.Origin.SetRouted(false);
				}
			}
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0008062C File Offset: 0x0007E82C
		private void BecomeGhost()
		{
			Agent leader = base.Mission.PlayerEnemyTeam.Leader;
			if (leader != null && leader.IsActive())
			{
				leader.Controller = AgentControllerType.AI;
			}
			Agent mainAgent = base.Mission.MainAgent;
			if (mainAgent != null && mainAgent.IsActive())
			{
				base.Mission.MainAgent.Controller = AgentControllerType.AI;
			}
		}
	}
}
