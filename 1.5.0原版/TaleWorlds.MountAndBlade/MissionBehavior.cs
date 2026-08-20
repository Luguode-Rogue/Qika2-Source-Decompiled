using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200026A RID: 618
	public abstract class MissionBehavior : IMissionBehavior
	{
		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x0007ABA5 File Offset: 0x00078DA5
		// (set) Token: 0x060022D0 RID: 8912 RVA: 0x0007ABAD File Offset: 0x00078DAD
		public Mission Mission { get; internal set; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060022D1 RID: 8913 RVA: 0x0007ABB6 File Offset: 0x00078DB6
		public IInputContext DebugInput
		{
			get
			{
				return Input.DebugInput;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060022D2 RID: 8914
		public abstract MissionBehaviorType BehaviorType { get; }

		// Token: 0x060022D3 RID: 8915 RVA: 0x0007ABBD File Offset: 0x00078DBD
		public virtual void OnAfterMissionCreated()
		{
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x0007ABBF File Offset: 0x00078DBF
		public virtual void OnBehaviorInitialize()
		{
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x0007ABC1 File Offset: 0x00078DC1
		public virtual void OnCreated()
		{
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x0007ABC3 File Offset: 0x00078DC3
		public virtual void EarlyStart()
		{
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x0007ABC5 File Offset: 0x00078DC5
		public virtual void AfterStart()
		{
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x0007ABC7 File Offset: 0x00078DC7
		public virtual void OnAfterMissionLoadingFinished()
		{
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x0007ABC9 File Offset: 0x00078DC9
		public virtual void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
		{
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x0007ABCB File Offset: 0x00078DCB
		public virtual void OnMeleeHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
		{
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x0007ABCD File Offset: 0x00078DCD
		public virtual void OnMissileCollisionReaction(Mission.MissileCollisionReaction collisionReaction, Agent attackerAgent, Agent attachedAgent, sbyte attachedBoneIndex)
		{
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x0007ABCF File Offset: 0x00078DCF
		public virtual void OnMissionScreenPreLoad()
		{
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x0007ABD1 File Offset: 0x00078DD1
		public virtual void OnAgentCreated(Agent agent)
		{
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x0007ABD3 File Offset: 0x00078DD3
		public virtual void OnAgentBuild(Agent agent, Banner banner)
		{
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x0007ABD5 File Offset: 0x00078DD5
		public virtual void OnAgentTeamChanged(Team prevTeam, Team newTeam, Agent agent)
		{
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x0007ABD7 File Offset: 0x00078DD7
		public virtual void OnAgentControllerSetToPlayer(Agent agent)
		{
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x0007ABD9 File Offset: 0x00078DD9
		public virtual void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon, in Blow blow, in AttackCollisionData attackCollisionData)
		{
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x0007ABDB File Offset: 0x00078DDB
		public virtual void OnScoreHit(Agent affectedAgent, Agent affectorAgent, WeaponComponentData attackerWeapon, bool isBlocked, bool isSiegeEngineHit, in Blow blow, in AttackCollisionData collisionData, float damagedHp, float hitDistance, float shotDifficulty)
		{
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x0007ABDD File Offset: 0x00078DDD
		public virtual void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x0007ABDF File Offset: 0x00078DDF
		public virtual void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x0007ABE1 File Offset: 0x00078DE1
		public virtual void OnAgentDeleted(Agent affectedAgent)
		{
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x0007ABE3 File Offset: 0x00078DE3
		public virtual void OnAgentFleeing(Agent affectedAgent)
		{
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x0007ABE5 File Offset: 0x00078DE5
		public virtual void OnAgentPanicked(Agent affectedAgent)
		{
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x0007ABE7 File Offset: 0x00078DE7
		public virtual void OnFocusGained(Agent agent, IFocusable focusableObject, bool isInteractable)
		{
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x0007ABE9 File Offset: 0x00078DE9
		public virtual void OnFocusLost(Agent agent, IFocusable focusableObject)
		{
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x0007ABEB File Offset: 0x00078DEB
		public virtual void OnAddTeam(Team team)
		{
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x0007ABED File Offset: 0x00078DED
		public virtual void AfterAddTeam(Team team)
		{
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x0007ABEF File Offset: 0x00078DEF
		public virtual void OnAgentInteraction(Agent userAgent, Agent agent, sbyte agentBoneIndex)
		{
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x0007ABF1 File Offset: 0x00078DF1
		public virtual void OnClearScene()
		{
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0007ABF3 File Offset: 0x00078DF3
		public virtual void OnEndMissionInternal()
		{
			this.OnEndMission();
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x0007ABFB File Offset: 0x00078DFB
		protected virtual void OnEndMission()
		{
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x0007ABFD File Offset: 0x00078DFD
		public virtual void OnRemoveBehavior()
		{
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x0007ABFF File Offset: 0x00078DFF
		public virtual void OnFixedMissionTick(float fixedDt)
		{
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x0007AC01 File Offset: 0x00078E01
		public virtual void OnPreMissionTick(float dt)
		{
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x0007AC03 File Offset: 0x00078E03
		public virtual void OnPreDisplayMissionTick(float dt)
		{
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x0007AC05 File Offset: 0x00078E05
		public virtual void OnMissionTick(float dt)
		{
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x0007AC07 File Offset: 0x00078E07
		public virtual void OnAgentMount(Agent agent)
		{
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x0007AC09 File Offset: 0x00078E09
		public virtual void OnAgentDismount(Agent agent)
		{
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x0007AC0B File Offset: 0x00078E0B
		public virtual bool IsThereAgentAction(Agent userAgent, Agent otherAgent)
		{
			return false;
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x0007AC0E File Offset: 0x00078E0E
		public virtual void OnEntityRemoved(GameEntity entity)
		{
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x0007AC10 File Offset: 0x00078E10
		public virtual void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
		{
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x0007AC12 File Offset: 0x00078E12
		public virtual void OnObjectStoppedBeingUsed(Agent userAgent, UsableMissionObject usedObject)
		{
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x0007AC14 File Offset: 0x00078E14
		public virtual void OnRenderingStarted()
		{
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x0007AC16 File Offset: 0x00078E16
		public virtual void OnMissionStateActivated()
		{
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x0007AC18 File Offset: 0x00078E18
		public virtual void OnMissionStateFinalized()
		{
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x0007AC1A File Offset: 0x00078E1A
		public virtual void OnMissionStateDeactivated()
		{
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x0007AC1C File Offset: 0x00078E1C
		public virtual List<CompassItemUpdateParams> GetCompassTargets()
		{
			return null;
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x0007AC1F File Offset: 0x00078E1F
		public virtual void OnAssignPlayerAsSergeantOfFormation(Agent agent)
		{
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x0007AC21 File Offset: 0x00078E21
		public virtual void OnDeploymentFinished()
		{
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x0007AC23 File Offset: 0x00078E23
		public virtual void OnAfterDeploymentFinished()
		{
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x0007AC25 File Offset: 0x00078E25
		public virtual void OnBattleSideSpawned(BattleSideEnum side)
		{
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x0007AC27 File Offset: 0x00078E27
		protected internal virtual void OnGetAgentState(Agent agent, bool usedSurgery)
		{
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x0007AC29 File Offset: 0x00078E29
		public virtual void OnAgentAlarmedStateChanged(Agent agent, Agent.AIStateFlag flag)
		{
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x0007AC2B File Offset: 0x00078E2B
		protected internal virtual void OnObjectDisabled(DestructableComponent destructionComponent)
		{
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x0007AC2D File Offset: 0x00078E2D
		public virtual void OnMissionModeChange(MissionMode oldMissionMode, bool atStart)
		{
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x0007AC2F File Offset: 0x00078E2F
		protected internal virtual void OnAgentControllerChanged(Agent agent, AgentControllerType oldController)
		{
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x0007AC31 File Offset: 0x00078E31
		public virtual void OnRegisterBlow(Agent attacker, Agent victim, WeakGameEntity realHitEntity, Blow b, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon)
		{
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x0007AC33 File Offset: 0x00078E33
		public virtual void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
		{
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x0007AC35 File Offset: 0x00078E35
		public virtual void OnMissileRemoved(int MissileIndex)
		{
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x0007AC37 File Offset: 0x00078E37
		public virtual void OnTutorialCompleted(string completedTutorialIdentifier)
		{
		}
	}
}
