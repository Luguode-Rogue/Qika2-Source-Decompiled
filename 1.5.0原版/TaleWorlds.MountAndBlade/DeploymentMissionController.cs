using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000285 RID: 645
	public abstract class DeploymentMissionController : MissionLogic
	{
		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x0008262C File Offset: 0x0008082C
		// (set) Token: 0x0600242E RID: 9262 RVA: 0x00082634 File Offset: 0x00080834
		public bool TeamSetupOver { get; private set; }

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x0600242F RID: 9263 RVA: 0x00082640 File Offset: 0x00080840
		// (remove) Token: 0x06002430 RID: 9264 RVA: 0x00082678 File Offset: 0x00080878
		public event Action OnAfterSetupTeams;

		// Token: 0x06002431 RID: 9265 RVA: 0x000826AD File Offset: 0x000808AD
		public DeploymentMissionController(bool isPlayerAttacker)
		{
			this.IsPlayerAttacker = isPlayerAttacker;
			this.PlayerSide = (this.IsPlayerAttacker ? BattleSideEnum.Attacker : BattleSideEnum.Defender);
			this.EnemySide = (this.IsPlayerAttacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000826E0 File Offset: 0x000808E0
		public override void AfterStart()
		{
			base.Mission.AllowAiTicking = false;
			this.OnAfterStart();
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x000826F4 File Offset: 0x000808F4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			base.Mission.AreOrderGesturesEnabled_AdditionalCondition += this.AreOrderGesturesEnabled_AdditionalCondition;
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x00082714 File Offset: 0x00080914
		public void FinishDeployment()
		{
			this.BeforeDeploymentFinished();
			if (this.IsPlayerAttacker)
			{
				this.UnhideAgentsOfSide(BattleSideEnum.Defender);
			}
			base.Mission.OnDeploymentFinished();
			foreach (Team team in base.Mission.Teams)
			{
				foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						formation.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							if (agent.IsAIControlled)
							{
								agent.SetAlarmState(Agent.AIStateFlag.Alarmed);
								agent.SetIsAIPaused(false);
								if (agent.GetAgentFlags().HasAnyFlag(AgentFlag.CanWieldWeapon))
								{
									agent.ResetEnemyCaches();
								}
								HumanAIComponent humanAIComponent = agent.HumanAIComponent;
								if (humanAIComponent == null)
								{
									return;
								}
								humanAIComponent.SyncBehaviorParamsIfNecessary();
							}
						}, null);
					}
				}
			}
			Agent initialPlayerAgent = base.Mission.InitialPlayerAgent;
			initialPlayerAgent.SetDetachableFromFormation(true);
			initialPlayerAgent.Controller = AgentControllerType.Player;
			base.Mission.AllowAiTicking = true;
			base.Mission.DisableDying = false;
			base.Mission.SetFallAvoidSystemActive(false);
			base.Mission.OnAfterDeploymentFinished();
			this.AfterDeploymentFinished();
			base.Mission.RemoveMissionBehavior(this);
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x00082848 File Offset: 0x00080A48
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (!this.TeamSetupOver && base.Mission.Scene != null)
			{
				this.SetupTeams();
				this.TeamSetupOver = true;
			}
			if (this.TeamSetupOver && !this.AfterSetupTeamsCalled)
			{
				Action onAfterSetupTeams = this.OnAfterSetupTeams;
				if (onAfterSetupTeams != null)
				{
					onAfterSetupTeams();
				}
				this.AfterSetupTeamsCalled = true;
			}
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x000828AC File Offset: 0x00080AAC
		protected void SetupAgentAIStatesForSide(BattleSideEnum battleSide)
		{
			foreach (Team team in Mission.GetTeamsOfSide(battleSide))
			{
				foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						formation.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							if (agent.IsAIControlled)
							{
								agent.SetAlarmState(Agent.AIStateFlag.None);
								agent.SetIsAIPaused(true);
							}
						}, null);
					}
				}
			}
		}

		// Token: 0x06002437 RID: 9271
		protected abstract void OnAfterStart();

		// Token: 0x06002438 RID: 9272
		protected abstract void OnSetupTeamsOfSide(BattleSideEnum side);

		// Token: 0x06002439 RID: 9273
		protected abstract void OnSetupTeamsFinished();

		// Token: 0x0600243A RID: 9274
		protected abstract void BeforeDeploymentFinished();

		// Token: 0x0600243B RID: 9275
		protected abstract void AfterDeploymentFinished();

		// Token: 0x0600243C RID: 9276 RVA: 0x0008295C File Offset: 0x00080B5C
		protected virtual void SetupAIOfEnemySide(BattleSideEnum enemySide)
		{
			Team team = (enemySide == BattleSideEnum.Attacker) ? base.Mission.AttackerTeam : base.Mission.DefenderTeam;
			this.SetupAIOfEnemyTeam(team);
			Team team2 = (enemySide == BattleSideEnum.Attacker) ? base.Mission.AttackerAllyTeam : base.Mission.DefenderAllyTeam;
			if (team2 != null)
			{
				this.SetupAIOfEnemyTeam(team2);
			}
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x000829B4 File Offset: 0x00080BB4
		protected virtual void SetupAIOfEnemyTeam(Team team)
		{
			foreach (Formation formation in team.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.SetControlledByAI(true, false);
				}
			}
			team.QuerySystem.Expire();
			base.Mission.AllowAiTicking = true;
			base.Mission.ForceTickOccasionally = true;
			team.ResetTactic();
			bool isTeleportingAgents = Mission.Current.IsTeleportingAgents;
			base.Mission.IsTeleportingAgents = true;
			team.Tick(0f);
			base.Mission.IsTeleportingAgents = isTeleportingAgents;
			base.Mission.AllowAiTicking = false;
			base.Mission.ForceTickOccasionally = false;
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x00082A80 File Offset: 0x00080C80
		private void SetupTeams()
		{
			Utilities.SetLoadingScreenPercentage(0.92f);
			base.Mission.DisableDying = true;
			base.Mission.SetFallAvoidSystemActive(true);
			this.OnSetupTeamsOfSide(this.EnemySide);
			this.SetupAIOfEnemySide(this.EnemySide);
			if (this.IsPlayerAttacker)
			{
				this.HideAgentsOfSide(BattleSideEnum.Defender);
			}
			this.OnSetupTeamsOfSide(this.PlayerSide);
			Agent initialPlayerAgent = base.Mission.InitialPlayerAgent;
			initialPlayerAgent.Controller = AgentControllerType.None;
			initialPlayerAgent.SetIsAIPaused(true);
			initialPlayerAgent.SetDetachableFromFormation(false);
			this.OnSetupTeamsFinished();
			base.Mission.AreOrderGesturesEnabled_AdditionalCondition -= this.AreOrderGesturesEnabled_AdditionalCondition;
			Utilities.SetLoadingScreenPercentage(0.96f);
			if (!MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle())
			{
				this.FinishDeployment();
			}
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x00082B40 File Offset: 0x00080D40
		private void HideAgentsOfSide(BattleSideEnum side)
		{
			foreach (Agent agent in base.Mission.Agents)
			{
				if (agent.IsHuman && agent.Team != null && agent.Team.Side == side)
				{
					agent.SetRenderCheckEnabled(false);
					agent.AgentVisuals.SetVisible(false);
					Agent mountAgent = agent.MountAgent;
					if (mountAgent != null)
					{
						mountAgent.SetRenderCheckEnabled(false);
					}
					Agent mountAgent2 = agent.MountAgent;
					if (mountAgent2 != null)
					{
						mountAgent2.AgentVisuals.SetVisible(false);
					}
				}
			}
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x00082BEC File Offset: 0x00080DEC
		private void UnhideAgentsOfSide(BattleSideEnum side)
		{
			foreach (Agent agent in base.Mission.Agents)
			{
				if (agent.IsHuman && agent.Team != null && agent.Team.Side == side)
				{
					agent.SetRenderCheckEnabled(true);
					agent.AgentVisuals.SetVisible(true);
					Agent mountAgent = agent.MountAgent;
					if (mountAgent != null)
					{
						mountAgent.SetRenderCheckEnabled(true);
					}
					Agent mountAgent2 = agent.MountAgent;
					if (mountAgent2 != null)
					{
						mountAgent2.AgentVisuals.SetVisible(true);
					}
				}
			}
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x00082C98 File Offset: 0x00080E98
		private bool AreOrderGesturesEnabled_AdditionalCondition()
		{
			return false;
		}

		// Token: 0x04000DE7 RID: 3559
		protected readonly bool IsPlayerAttacker;

		// Token: 0x04000DE8 RID: 3560
		protected BattleSideEnum PlayerSide;

		// Token: 0x04000DE9 RID: 3561
		protected BattleSideEnum EnemySide;

		// Token: 0x04000DEA RID: 3562
		protected bool AfterSetupTeamsCalled;
	}
}
