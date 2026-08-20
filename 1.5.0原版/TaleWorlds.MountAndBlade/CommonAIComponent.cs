using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000107 RID: 263
	public class CommonAIComponent : AgentComponent
	{
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x00017EA4 File Offset: 0x000160A4
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x00017EAC File Offset: 0x000160AC
		public bool IsPanicked { get; private set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x00017EB5 File Offset: 0x000160B5
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00017EBD File Offset: 0x000160BD
		public bool IsRetreating { get; private set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00017EC6 File Offset: 0x000160C6
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00017ECE File Offset: 0x000160CE
		public int ReservedRiderAgentIndex { get; private set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00017ED7 File Offset: 0x000160D7
		public float InitialMorale
		{
			get
			{
				return this._initialMorale;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x00017EDF File Offset: 0x000160DF
		public float RecoveryMorale
		{
			get
			{
				return this._recoveryMorale;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x00017EE7 File Offset: 0x000160E7
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x00017EEF File Offset: 0x000160EF
		public float Morale
		{
			get
			{
				return this._morale;
			}
			set
			{
				this._morale = MBMath.ClampFloat(value, 0f, 100f);
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00017F08 File Offset: 0x00016108
		public CommonAIComponent(Agent agent) : base(agent)
		{
			this._fadeOutTimer = new Timer(Mission.Current.CurrentTime, 0.5f + MBRandom.RandomFloat * 0.1f, true);
			float num = agent.Monster.BodyCapsuleRadius * 2f * 7.5f;
			this._retreatDistanceSquared = num * num;
			this.ReservedRiderAgentIndex = -1;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00017F76 File Offset: 0x00016176
		public override void Initialize()
		{
			base.Initialize();
			this.InitializeMorale();
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00017F84 File Offset: 0x00016184
		private void InitializeMorale()
		{
			int num = MBRandom.RandomInt(30);
			float num2 = this.Agent.Components.Sum((AgentComponent c) => c.GetMoraleAddition());
			float num3 = 35f + (float)num + num2;
			num3 = MissionGameModels.Current.BattleMoraleModel.GetEffectiveInitialMorale(this.Agent, num3);
			num3 = MBMath.ClampFloat(num3, 15f, 100f);
			this._initialMorale = num3;
			this._recoveryMorale = this._initialMorale * 0.5f;
			this.Morale = this._initialMorale;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00018024 File Offset: 0x00016224
		public override void OnTickParallel(float dt)
		{
			if (this.Agent.Mission.AllowAiTicking && this.Agent.IsAIControlled)
			{
				if (!this.IsRetreating && this._morale < 0.01f)
				{
					if (this.CanPanic())
					{
						this._panicTriggered = true;
					}
					else
					{
						this.Morale = 0.01f;
					}
				}
				if (!this.IsPanicked && !this._panicTriggered && this._morale < this._recoveryMorale)
				{
					this.Morale = Math.Min(this._morale + 0.4f * dt, this._recoveryMorale);
				}
				if (this._fadeOutTimer.Check(Mission.Current.CurrentTime) && Mission.Current.CanAgentRout(this.Agent) && !this.Agent.IsFadingOut())
				{
					Vec3 position = this.Agent.Position;
					WorldPosition retreatPos = this.Agent.GetRetreatPos();
					this._retreatDistanceSquared = this._fadeOutTimer.Duration * this.Agent.Velocity.AsVec2.LengthSquared + 2f * this.Agent.Monster.BodyCapsuleRadius;
					if ((retreatPos.AsVec2.IsValid && retreatPos.AsVec2.DistanceSquared(position.AsVec2) < this._retreatDistanceSquared && retreatPos.GetGroundVec3MT().DistanceSquared(position) < this._retreatDistanceSquared) || !this.Agent.Mission.IsPositionInsideBoundaries(position.AsVec2) || position.DistanceSquared(this.Agent.Mission.GetClosestBoundaryPosition(position.AsVec2).ToVec3(0f)) < this._retreatDistanceSquared)
					{
						this.Agent.StartFadingOut();
					}
				}
				if (this.IsPanicked && this.Agent.Mission.MissionEnded)
				{
					MissionResult missionResult = this.Agent.Mission.MissionResult;
					if (this.Agent.Team != null && missionResult != null && ((missionResult.PlayerVictory && (this.Agent.Team.IsPlayerTeam || this.Agent.Team.IsPlayerAlly)) || (missionResult.PlayerDefeated && !this.Agent.Team.IsPlayerTeam && !this.Agent.Team.IsPlayerAlly)) && this.Agent != Agent.Main && this.Agent.IsActive())
					{
						this.StopRetreating();
					}
				}
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x000182BA File Offset: 0x000164BA
		public override void OnTick(float dt)
		{
			if (this._panicTriggered)
			{
				this._panicTriggered = false;
				this.Panic();
			}
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x000182D1 File Offset: 0x000164D1
		public void Panic()
		{
			this.Agent.SetAlarmState(Agent.AIStateFlag.Alarmed);
			if (!this.IsPanicked)
			{
				this.IsPanicked = true;
				this.Agent.Mission.OnAgentPanicked(this.Agent);
			}
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00018308 File Offset: 0x00016508
		public void Retreat(bool useCachingSystem = false)
		{
			if (!this.IsRetreating)
			{
				this.IsRetreating = true;
				this.Agent.EnforceShieldUsage(Agent.UsageDirection.None);
				WorldPosition worldPosition = WorldPosition.Invalid;
				if (useCachingSystem)
				{
					worldPosition = this.Agent.Formation.RetreatPositionCache.GetRetreatPositionFromCache(this.Agent.Position.AsVec2);
				}
				if (!worldPosition.IsValid)
				{
					worldPosition = this.Agent.Mission.GetClosestFleePositionForAgent(this.Agent);
					if (useCachingSystem)
					{
						this.Agent.Formation.RetreatPositionCache.AddNewPositionToCache(this.Agent.Position.AsVec2, worldPosition);
					}
				}
				this.Agent.Retreat(worldPosition);
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x000183C0 File Offset: 0x000165C0
		public void StopRetreating()
		{
			if (!this.IsRetreating)
			{
				return;
			}
			this.IsRetreating = false;
			this.IsPanicked = false;
			float morale = MathF.Max(0.02f, this.Morale);
			this.Agent.SetMorale(morale);
			this.Agent.StopRetreating();
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0001840C File Offset: 0x0001660C
		public bool CanPanic()
		{
			if (!MissionGameModels.Current.BattleMoraleModel.CanPanicDueToMorale(this.Agent))
			{
				return false;
			}
			TeamAISiegeComponent teamAISiegeComponent;
			if (Mission.Current.IsSiegeBattle && this.Agent.Team.Side == BattleSideEnum.Attacker && (teamAISiegeComponent = (this.Agent.Team.TeamAI as TeamAISiegeComponent)) != null)
			{
				int currentNavigationFaceId = this.Agent.GetCurrentNavigationFaceId();
				if (currentNavigationFaceId % 10 == 1)
				{
					return false;
				}
				if (teamAISiegeComponent.IsPrimarySiegeWeaponNavmeshFaceId(currentNavigationFaceId))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0001848B File Offset: 0x0001668B
		public override void OnHit(Agent affectorAgent, int damage, in MissionWeapon affectorWeapon, in Blow b, in AttackCollisionData collisionData)
		{
			base.OnHit(affectorAgent, damage, affectorWeapon, b, collisionData);
			if (damage >= 1 && this.Agent.IsMount && this.Agent.IsAIControlled && this.Agent.RiderAgent == null)
			{
				this.Panic();
			}
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000184CC File Offset: 0x000166CC
		public override void OnAgentRemoved()
		{
			base.OnAgentRemoved();
			if (this.Agent.IsMount && this.Agent.RiderAgent == null)
			{
				Agent agent = this.FindReservingAgent();
				if (agent != null)
				{
					agent.HumanAIComponent.UnreserveMount(this.Agent);
				}
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00018514 File Offset: 0x00016714
		public override void OnComponentRemoved()
		{
			base.OnComponentRemoved();
			if (this.Agent.IsMount && this.Agent.RiderAgent == null)
			{
				Agent agent = this.FindReservingAgent();
				if (agent != null)
				{
					agent.HumanAIComponent.UnreserveMount(this.Agent);
				}
			}
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0001855C File Offset: 0x0001675C
		internal void OnMountReserved(int riderAgentIndex)
		{
			this.ReservedRiderAgentIndex = riderAgentIndex;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x00018565 File Offset: 0x00016765
		internal void OnMountUnreserved()
		{
			this.ReservedRiderAgentIndex = -1;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00018570 File Offset: 0x00016770
		private Agent FindReservingAgent()
		{
			Agent result = null;
			if (this.ReservedRiderAgentIndex >= 0)
			{
				foreach (Agent agent in Mission.Current.Agents)
				{
					if (agent.Index == this.ReservedRiderAgentIndex)
					{
						result = agent;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x040002F6 RID: 758
		public const float MoraleThresholdForPanicking = 0.01f;

		// Token: 0x040002F7 RID: 759
		private const float MaxRecoverableMoraleMultiplier = 0.5f;

		// Token: 0x040002F8 RID: 760
		private const float MoraleRecoveryPerSecond = 0.4f;

		// Token: 0x040002FC RID: 764
		private float _recoveryMorale;

		// Token: 0x040002FD RID: 765
		private float _initialMorale;

		// Token: 0x040002FE RID: 766
		private float _morale = 50f;

		// Token: 0x040002FF RID: 767
		private bool _panicTriggered;

		// Token: 0x04000300 RID: 768
		private readonly Timer _fadeOutTimer;

		// Token: 0x04000301 RID: 769
		private float _retreatDistanceSquared;
	}
}
