using System;
using System.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Source.Missions
{
	// Token: 0x020003D2 RID: 978
	public abstract class BaseBattleMissionController : MissionLogic
	{
		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060036B9 RID: 14009 RVA: 0x000E295B File Offset: 0x000E0B5B
		// (set) Token: 0x060036BA RID: 14010 RVA: 0x000E2963 File Offset: 0x000E0B63
		private protected bool IsPlayerAttacker { protected get; private set; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060036BB RID: 14011 RVA: 0x000E296C File Offset: 0x000E0B6C
		// (set) Token: 0x060036BC RID: 14012 RVA: 0x000E2974 File Offset: 0x000E0B74
		private protected int DeployedAttackerTroopCount { protected get; private set; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060036BD RID: 14013 RVA: 0x000E297D File Offset: 0x000E0B7D
		// (set) Token: 0x060036BE RID: 14014 RVA: 0x000E2985 File Offset: 0x000E0B85
		private protected int DeployedDefenderTroopCount { protected get; private set; }

		// Token: 0x060036BF RID: 14015 RVA: 0x000E298E File Offset: 0x000E0B8E
		protected BaseBattleMissionController(bool isPlayerAttacker)
		{
			this.IsPlayerAttacker = isPlayerAttacker;
			this.game = Game.Current;
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x000E29A8 File Offset: 0x000E0BA8
		public override void EarlyStart()
		{
			this.EarlyStart();
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x000E29B0 File Offset: 0x000E0BB0
		public override void AfterStart()
		{
			base.AfterStart();
			this.CreateTeams();
			base.Mission.SetMissionMode(MissionMode.Battle, true);
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x000E29CB File Offset: 0x000E0BCB
		protected virtual void SetupTeam(Team team)
		{
			if (team.Side == BattleSideEnum.Attacker)
			{
				this.CreateAttackerTroops();
			}
			else
			{
				this.CreateDefenderTroops();
			}
			if (team == base.Mission.PlayerTeam)
			{
				this.CreatePlayer();
			}
		}

		// Token: 0x060036C3 RID: 14019
		protected abstract void CreateDefenderTroops();

		// Token: 0x060036C4 RID: 14020
		protected abstract void CreateAttackerTroops();

		// Token: 0x060036C5 RID: 14021 RVA: 0x000E29F8 File Offset: 0x000E0BF8
		public virtual TeamAIComponent GetTeamAI(Team team, float thinkTimerTime = 5f, float applyTimerTime = 1f)
		{
			return new TeamAIGeneral(base.Mission, team, thinkTimerTime, applyTimerTime);
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x000E2A08 File Offset: 0x000E0C08
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x000E2A11 File Offset: 0x000E0C11
		[Conditional("DEBUG")]
		private void DebugTick()
		{
			if (Input.DebugInput.IsHotKeyPressed("SwapToEnemy"))
			{
				this.BecomeEnemy();
			}
			if (Input.DebugInput.IsHotKeyDown("BaseBattleMissionControllerHotkeyBecomePlayer"))
			{
				this.BecomePlayer();
			}
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x000E2A41 File Offset: 0x000E0C41
		protected bool IsPlayerDead()
		{
			return base.Mission.MainAgent == null || !base.Mission.MainAgent.IsActive();
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x000E2A68 File Offset: 0x000E0C68
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			if (!base.Mission.IsDeploymentFinished)
			{
				return false;
			}
			if (this.IsPlayerDead())
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				return true;
			}
			if (base.Mission.GetMemberCountOfSide(BattleSideEnum.Attacker) == 0)
			{
				missionResult = ((base.Mission.PlayerTeam.Side == BattleSideEnum.Attacker) ? MissionResult.CreateDefeated(base.Mission) : MissionResult.CreateSuccessful(base.Mission, false));
				return true;
			}
			if (base.Mission.GetMemberCountOfSide(BattleSideEnum.Defender) == 0)
			{
				missionResult = ((base.Mission.PlayerTeam.Side == BattleSideEnum.Attacker) ? MissionResult.CreateSuccessful(base.Mission, false) : MissionResult.CreateDefeated(base.Mission));
				return true;
			}
			return false;
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x000E2B18 File Offset: 0x000E0D18
		public override InquiryData OnEndMissionRequest(out bool canPlayerLeave)
		{
			canPlayerLeave = true;
			if (!this.IsPlayerDead() && base.Mission.IsPlayerCloseToAnEnemy(5f))
			{
				canPlayerLeave = false;
				MBInformationManager.AddQuickInformation(GameTexts.FindText("str_can_not_retreat", null), 0, null, null, "");
			}
			else
			{
				MissionResult missionResult = null;
				if (!this.IsPlayerDead() && !this.MissionEnded(ref missionResult))
				{
					return new InquiryData("", GameTexts.FindText("str_retreat_question", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(base.Mission.OnEndMissionResult), null, "", 0f, null, null, null);
				}
			}
			return null;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000E2BD0 File Offset: 0x000E0DD0
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x000E2BD4 File Offset: 0x000E0DD4
		private void CreateTeams()
		{
			if (!base.Mission.Teams.IsEmpty<Team>())
			{
				throw new MBIllegalValueException("Number of teams is not 0.");
			}
			base.Mission.Teams.Add(BattleSideEnum.Defender, 4278190335U, 4278190335U, null, true, false, true);
			base.Mission.Teams.Add(BattleSideEnum.Attacker, 4278255360U, 4278255360U, null, true, false, true);
			if (this.IsPlayerAttacker)
			{
				base.Mission.PlayerTeam = base.Mission.AttackerTeam;
			}
			else
			{
				base.Mission.PlayerTeam = base.Mission.DefenderTeam;
			}
			TeamAIComponent teamAI = this.GetTeamAI(base.Mission.DefenderTeam, 5f, 1f);
			base.Mission.DefenderTeam.AddTeamAI(teamAI, false);
			TeamAIComponent teamAI2 = this.GetTeamAI(base.Mission.AttackerTeam, 5f, 1f);
			base.Mission.AttackerTeam.AddTeamAI(teamAI2, false);
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x000E2CD0 File Offset: 0x000E0ED0
		protected void IncrementDeploymedTroops(BattleSideEnum side)
		{
			int num;
			if (side == BattleSideEnum.Attacker)
			{
				num = this.DeployedAttackerTroopCount;
				this.DeployedAttackerTroopCount = num + 1;
				return;
			}
			num = this.DeployedDefenderTroopCount;
			this.DeployedDefenderTroopCount = num + 1;
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x000E2D04 File Offset: 0x000E0F04
		protected virtual void CreatePlayer()
		{
			this.game.PlayerTroop = Game.Current.ObjectManager.GetObject<BasicCharacterObject>("main_hero");
			FormationClass formationClass = base.Mission.GetFormationSpawnClass(base.Mission.PlayerTeam, FormationClass.NumberOfRegularFormations, false);
			if (formationClass != FormationClass.NumberOfRegularFormations)
			{
				formationClass = this.game.PlayerTroop.DefaultFormationClass;
			}
			WorldPosition worldPosition;
			Vec2 vec;
			base.Mission.GetFormationSpawnFrame(base.Mission.PlayerTeam, formationClass, false, out worldPosition, out vec, true);
			Mission mission = base.Mission;
			AgentBuildData agentBuildData = new AgentBuildData(this.game.PlayerTroop).Team(base.Mission.PlayerTeam);
			Vec3 groundVec = worldPosition.GetGroundVec3();
			Agent agent = mission.SpawnAgent(agentBuildData.InitialPosition(groundVec).InitialDirection(vec).Controller(AgentControllerType.Player), false, null, null);
			agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			base.Mission.MainAgent = agent;
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x000E2DDB File Offset: 0x000E0FDB
		protected void BecomeEnemy()
		{
			base.Mission.MainAgent.Controller = AgentControllerType.AI;
			base.Mission.PlayerEnemyTeam.Leader.Controller = AgentControllerType.Player;
			this.SwapTeams();
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x000E2E0A File Offset: 0x000E100A
		protected void BecomePlayer()
		{
			base.Mission.MainAgent.Controller = AgentControllerType.Player;
			base.Mission.PlayerEnemyTeam.Leader.Controller = AgentControllerType.AI;
			this.SwapTeams();
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x000E2E39 File Offset: 0x000E1039
		protected void SwapTeams()
		{
			base.Mission.PlayerTeam = base.Mission.PlayerEnemyTeam;
			this.IsPlayerAttacker = !this.IsPlayerAttacker;
		}

		// Token: 0x04001783 RID: 6019
		protected readonly Game game;
	}
}
