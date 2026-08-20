using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200029A RID: 666
	public abstract class SallyOutMissionController : MissionLogic
	{
		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x00087032 File Offset: 0x00085232
		private float BesiegedDeploymentDuration
		{
			get
			{
				return 55f;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x00087039 File Offset: 0x00085239
		private float BesiegerActivationDuration
		{
			get
			{
				return 8f;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06002513 RID: 9491 RVA: 0x00087040 File Offset: 0x00085240
		public MBReadOnlyList<SiegeWeapon> BesiegerSiegeEngines
		{
			get
			{
				return this._besiegerSiegeEngines;
			}
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x00087048 File Offset: 0x00085248
		public SallyOutMissionController(bool isSallyOutAmbush)
		{
			this._isSallyOutAmbush = isSallyOutAmbush;
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x00087057 File Offset: 0x00085257
		public override void OnBehaviorInitialize()
		{
			this.MissionAgentSpawnLogic = base.Mission.GetMissionBehavior<DefaultBattleMissionAgentSpawnLogic>();
			this._sallyOutNotificationsHandler = new SallyOutMissionNotificationsHandler(this.MissionAgentSpawnLogic, this);
			Mission.Current.GetOverriddenFleePositionForAgent += this.GetSallyOutFleePositionForAgent;
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x00087094 File Offset: 0x00085294
		public override void AfterStart()
		{
			this._sallyOutNotificationsHandler.OnAfterStart();
			int besiegedTotalTroopCount;
			int besiegerTotalTroopCount;
			this.GetInitialTroopCounts(out besiegedTotalTroopCount, out besiegerTotalTroopCount);
			this.SetupInitialSpawn(besiegedTotalTroopCount, besiegerTotalTroopCount);
			this._castleGates = base.Mission.MissionObjects.FindAllWithType<CastleGate>().ToList<CastleGate>();
			this._besiegedDeploymentTimer = new BasicMissionTimer();
			TeamAIComponent teamAI = base.Mission.DefenderTeam.TeamAI;
			teamAI.OnNotifyTacticalDecision = (TeamAIComponent.TacticalDecisionDelegate)Delegate.Combine(teamAI.OnNotifyTacticalDecision, new TeamAIComponent.TacticalDecisionDelegate(this.OnDefenderTeamTacticalDecision));
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x00087115 File Offset: 0x00085315
		public override void OnMissionTick(float dt)
		{
			this._sallyOutNotificationsHandler.OnMissionTick(dt);
			this.UpdateTimers();
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x0008712C File Offset: 0x0008532C
		public override void OnDeploymentFinished()
		{
			this._besiegerSiegeEngines = SallyOutMissionController.GetBesiegerSiegeEngines();
			SallyOutMissionController.DisableSiegeEngines();
			if (this._isSallyOutAmbush)
			{
				Mission.Current.AddMissionBehavior(new SallyOutEndLogic());
			}
			this._sallyOutNotificationsHandler.OnDeploymentFinished();
			this._besiegerActivationTimer = new BasicMissionTimer();
			this.DeactivateBesiegers();
			this.ActivateDefenders();
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x00087182 File Offset: 0x00085382
		protected override void OnEndMission()
		{
			this._sallyOutNotificationsHandler.OnMissionEnd();
			Mission.Current.GetOverriddenFleePositionForAgent -= this.GetSallyOutFleePositionForAgent;
		}

		// Token: 0x0600251A RID: 9498
		protected abstract void GetInitialTroopCounts(out int besiegedTotalTroopCount, out int besiegerTotalTroopCount);

		// Token: 0x0600251B RID: 9499 RVA: 0x000871A8 File Offset: 0x000853A8
		private void UpdateTimers()
		{
			if (this._besiegedDeploymentTimer != null)
			{
				if (this._besiegedDeploymentTimer.ElapsedTime >= this.BesiegedDeploymentDuration)
				{
					foreach (CastleGate castleGate in this._castleGates)
					{
						castleGate.SetAutoOpenState(true);
					}
					this._besiegedDeploymentTimer = null;
					goto IL_12B;
				}
				using (List<CastleGate>.Enumerator enumerator = this._castleGates.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CastleGate castleGate2 = enumerator.Current;
						if (!castleGate2.IsDestroyed && !castleGate2.IsGateOpen)
						{
							castleGate2.OpenDoor();
						}
					}
					goto IL_12B;
				}
			}
			Agent mainAgent = base.Mission.MainAgent;
			if (mainAgent != null && mainAgent.IsActive())
			{
				Vec3 eyeGlobalPosition = mainAgent.GetEyeGlobalPosition();
				foreach (CastleGate castleGate3 in this._castleGates)
				{
					if (!castleGate3.IsDestroyed && !castleGate3.IsGateOpen && eyeGlobalPosition.DistanceSquared(castleGate3.GameEntity.GlobalPosition) <= 25f)
					{
						castleGate3.OpenDoor();
					}
				}
			}
			IL_12B:
			if (this._besiegerActivationTimer != null && this._besiegerActivationTimer.ElapsedTime >= this.BesiegerActivationDuration)
			{
				this.ActivateBesiegers();
				this._besiegerActivationTimer = null;
			}
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x00087330 File Offset: 0x00085530
		private void ActivateDefenders()
		{
			if (base.Mission.DefenderAllyTeam != null)
			{
				foreach (Agent agent in base.Mission.DefenderAllyTeam.ActiveAgents.ToList<Agent>())
				{
					FormationClass formationIndex = agent.Formation.FormationIndex;
					agent.SetTeam(base.Mission.DefenderTeam, true);
					agent.Formation = base.Mission.DefenderTeam.GetFormation(formationIndex);
				}
			}
			foreach (Formation formation in base.Mission.DefenderTeam.FormationsIncludingSpecialAndEmpty)
			{
				formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
			}
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x0008741C File Offset: 0x0008561C
		private void AdjustTotalTroopCounts(ref int besiegedTotalTroopCount, ref int besiegerTotalTroopCount)
		{
			float num = 0.25f;
			float num2 = 1f - num;
			int b = (int)((float)this.MissionAgentSpawnLogic.BattleSize * num);
			int b2 = (int)((float)this.MissionAgentSpawnLogic.BattleSize * num2);
			besiegedTotalTroopCount = MathF.Min(besiegedTotalTroopCount, b);
			besiegerTotalTroopCount = MathF.Min(besiegerTotalTroopCount, b2);
			float num3 = num2 / num;
			if ((float)besiegerTotalTroopCount / (float)besiegedTotalTroopCount <= num3)
			{
				int a = (int)((float)besiegerTotalTroopCount / num3);
				besiegedTotalTroopCount = MathF.Min(a, besiegedTotalTroopCount);
				return;
			}
			int a2 = (int)((float)besiegedTotalTroopCount * num3);
			besiegerTotalTroopCount = MathF.Min(a2, besiegerTotalTroopCount);
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000874A4 File Offset: 0x000856A4
		private void SetupInitialSpawn(int besiegedTotalTroopCount, int besiegerTotalTroopCount)
		{
			this.AdjustTotalTroopCounts(ref besiegedTotalTroopCount, ref besiegerTotalTroopCount);
			int num = besiegedTotalTroopCount + besiegerTotalTroopCount;
			int defenderInitialSpawn = MathF.Min(besiegedTotalTroopCount, MathF.Ceiling((float)num * 0.1f));
			int attackerInitialSpawn = MathF.Min(besiegerTotalTroopCount, MathF.Ceiling((float)num * 0.1f));
			this.MissionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Defender, true);
			this.MissionAgentSpawnLogic.SetSpawnHorses(BattleSideEnum.Attacker, false);
			MissionSpawnSettings missionSpawnSettings = SallyOutMissionController.CreateSallyOutSpawnSettings(0.01f, 0.1f);
			this.MissionAgentSpawnLogic.InitWithSinglePhase(besiegedTotalTroopCount, besiegerTotalTroopCount, defenderInitialSpawn, attackerInitialSpawn, false, false, missionSpawnSettings);
			this.MissionAgentSpawnLogic.SetCustomReinforcementSpawnTimer(new SallyOutReinforcementSpawnTimer(1f, 90f, 15f, 5));
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x00087544 File Offset: 0x00085744
		private WorldPosition? GetSallyOutFleePositionForAgent(Agent agent)
		{
			if (!agent.IsHuman)
			{
				return null;
			}
			Formation formation = agent.Formation;
			if (formation == null || formation.Team.Side == BattleSideEnum.Attacker)
			{
				return null;
			}
			bool flag = !agent.HasMount;
			bool isRangedCached = agent.IsRangedCached;
			FormationClass fClass;
			if (flag)
			{
				fClass = (isRangedCached ? FormationClass.Ranged : FormationClass.Infantry);
			}
			else
			{
				fClass = (isRangedCached ? FormationClass.HorseArcher : FormationClass.Cavalry);
			}
			return new WorldPosition?(Mission.Current.DeploymentPlan.GetFormationPlan(formation.Team, fClass, false).CreateNewDeploymentWorldPosition(WorldPosition.WorldPositionEnforcedCache.GroundVec3));
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x000875CC File Offset: 0x000857CC
		private static MissionSpawnSettings CreateSallyOutSpawnSettings(float besiegedReinforcementPercentage, float besiegerReinforcementPercentage)
		{
			return new MissionSpawnSettings(MissionSpawnSettings.InitialSpawnMethod.FreeAllocation, MissionSpawnSettings.ReinforcementTimingMethod.CustomTimer, MissionSpawnSettings.ReinforcementSpawnMethod.Fixed, 0f, 0f, 0f, 0f, 0, besiegedReinforcementPercentage, besiegerReinforcementPercentage, 1f, 0.75f);
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x00087604 File Offset: 0x00085804
		private void OnDefenderTeamTacticalDecision(in TacticalDecision decision)
		{
			TacticalDecision tacticalDecision = decision;
			if (tacticalDecision.DecisionCode == 31)
			{
				this._sallyOutNotificationsHandler.OnBesiegedSideFallsbackToKeep();
			}
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x00087630 File Offset: 0x00085830
		private void DeactivateBesiegers()
		{
			foreach (Formation formation in base.Mission.AttackerTeam.FormationsIncludingSpecialAndEmpty)
			{
				formation.SetMovementOrder(MovementOrder.MovementOrderStop);
				formation.SetFiringOrder(FiringOrder.FiringOrderHoldYourFire);
				formation.SetControlledByAI(false, false);
			}
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x000876A4 File Offset: 0x000858A4
		private void ActivateBesiegers()
		{
			Team attackerTeam = base.Mission.AttackerTeam;
			foreach (Formation formation in base.Mission.AttackerTeam.FormationsIncludingSpecialAndEmpty)
			{
				formation.SetControlledByAI(true, false);
			}
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x0008770C File Offset: 0x0008590C
		public static MBReadOnlyList<SiegeWeapon> GetBesiegerSiegeEngines()
		{
			MBList<SiegeWeapon> mblist = new MBList<SiegeWeapon>();
			using (List<MissionObject>.Enumerator enumerator = Mission.Current.ActiveMissionObjects.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SiegeWeapon siegeWeapon;
					if ((siegeWeapon = (enumerator.Current as SiegeWeapon)) != null && siegeWeapon.DestructionComponent != null && siegeWeapon.Side == BattleSideEnum.Attacker)
					{
						mblist.Add(siegeWeapon);
					}
				}
			}
			return mblist;
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x00087784 File Offset: 0x00085984
		public static void DisableSiegeEngines()
		{
			for (int i = Mission.Current.ActiveMissionObjects.Count - 1; i >= 0; i--)
			{
				SiegeWeapon siegeWeapon;
				if ((siegeWeapon = (Mission.Current.ActiveMissionObjects[i] as SiegeWeapon)) != null && siegeWeapon.DestructionComponent != null && !siegeWeapon.IsDeactivated)
				{
					siegeWeapon.Disable();
					siegeWeapon.Deactivate();
				}
			}
		}

		// Token: 0x04000E51 RID: 3665
		private const float BesiegedTotalTroopRatio = 0.25f;

		// Token: 0x04000E52 RID: 3666
		private const float BesiegedInitialTroopRatio = 0.1f;

		// Token: 0x04000E53 RID: 3667
		private const float BesiegedReinforcementRatio = 0.01f;

		// Token: 0x04000E54 RID: 3668
		private const float BesiegerInitialTroopRatio = 0.1f;

		// Token: 0x04000E55 RID: 3669
		private const float BesiegerReinforcementRatio = 0.1f;

		// Token: 0x04000E56 RID: 3670
		private const float BesiegedInitialInterval = 1f;

		// Token: 0x04000E57 RID: 3671
		private const float BesiegerInitialInterval = 90f;

		// Token: 0x04000E58 RID: 3672
		private const float BesiegerIntervalChange = 15f;

		// Token: 0x04000E59 RID: 3673
		private const int BesiegerIntervalChangeCount = 5;

		// Token: 0x04000E5A RID: 3674
		private const float PlayerToGateSquaredDistanceThreshold = 25f;

		// Token: 0x04000E5B RID: 3675
		private SallyOutMissionNotificationsHandler _sallyOutNotificationsHandler;

		// Token: 0x04000E5C RID: 3676
		private List<CastleGate> _castleGates;

		// Token: 0x04000E5D RID: 3677
		private BasicMissionTimer _besiegedDeploymentTimer;

		// Token: 0x04000E5E RID: 3678
		private BasicMissionTimer _besiegerActivationTimer;

		// Token: 0x04000E5F RID: 3679
		private MBReadOnlyList<SiegeWeapon> _besiegerSiegeEngines;

		// Token: 0x04000E60 RID: 3680
		protected DefaultBattleMissionAgentSpawnLogic MissionAgentSpawnLogic;

		// Token: 0x04000E61 RID: 3681
		private bool _isSallyOutAmbush;
	}
}
