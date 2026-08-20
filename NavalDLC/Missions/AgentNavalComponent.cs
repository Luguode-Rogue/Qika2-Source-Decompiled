using System;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x02000081 RID: 129
	public class AgentNavalComponent : AgentComponent
	{
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x00040073 File Offset: 0x0003E273
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x0004007B File Offset: 0x0003E27B
		public MissionShip SteppedShip { get; private set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x00040084 File Offset: 0x0003E284
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x0004008C File Offset: 0x0003E28C
		public MissionShip FormationShip { get; private set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00040095 File Offset: 0x0003E295
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0004009D File Offset: 0x0003E29D
		public bool BlockDrowning { get; private set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x000400A6 File Offset: 0x0003E2A6
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x000400AE File Offset: 0x0003E2AE
		public bool BlockBurning { get; private set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x000400B7 File Offset: 0x0003E2B7
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x000400BF File Offset: 0x0003E2BF
		public bool BlockCheckingOffShipConsideration { get; private set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x000400C8 File Offset: 0x0003E2C8
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x000400D0 File Offset: 0x0003E2D0
		public bool BlockFormationCleanupOnShipAdabandonment { get; private set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x000400D9 File Offset: 0x0003E2D9
		public bool IsJumpingOffOnCooldown
		{
			get
			{
				return this._lastJumpOffTime >= 0f;
			}
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x000400EC File Offset: 0x0003E2EC
		public AgentNavalComponent(Agent agent) : base(agent)
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
			this._lastMovementMode = AgentMovementMode.None;
			this._lastBreatheTime = agent.Mission.CurrentTime;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00040144 File Offset: 0x0003E344
		public override void Initialize()
		{
			this._breatheHoldMaxDurationFinal = MissionGameModels.Current.AgentStatCalculateModel.GetBreatheHoldMaxDuration(this.Agent, 60f) * (MBRandom.RandomFloat + 0.5f);
			Mission.Current.DeploymentFinishedEvent += this.OnDeploymentFinished;
			this._lastBreatheCheckTime = this.Agent.Mission.CurrentTime + MBRandom.RandomFloat * 5f;
			this._lastOffShipCheckTime = this.Agent.Mission.CurrentTime + MBRandom.RandomFloat * 5f;
			this._lastBurnCheckTime = this.Agent.Mission.CurrentTime + MBRandom.RandomFloat * 1f;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000401F9 File Offset: 0x0003E3F9
		public override void OnComponentRemoved()
		{
			Mission.Current.DeploymentFinishedEvent -= this.OnDeploymentFinished;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00040214 File Offset: 0x0003E414
		public override void OnFormationSet()
		{
			base.OnFormationSet();
			if (this.Agent.Formation == null)
			{
				this.FormationShip = null;
				this._parentShipUniqueBitwiseID = 0UL;
				return;
			}
			Team team = this.Agent.Formation.Team;
			this._teamAINavalComponent = (((team != null) ? team.TeamAI : null) as TeamAINavalComponent);
			MissionShip formationShip;
			if (this._navalShipsLogic.GetShip(this.Agent.Team.TeamSide, this.Agent.Formation.FormationIndex, out formationShip))
			{
				this.FormationShip = formationShip;
				this._parentShipUniqueBitwiseID = this.FormationShip.ShipUniqueBitwiseID;
				return;
			}
			this.FormationShip = null;
			this._parentShipUniqueBitwiseID = 0UL;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000402C4 File Offset: 0x0003E4C4
		public void OnShipCaptured()
		{
			MissionShip formationShip;
			if (this._navalShipsLogic.GetShip(this.Agent.Team.TeamSide, this.Agent.Formation.FormationIndex, out formationShip))
			{
				this.FormationShip = formationShip;
				this._parentShipUniqueBitwiseID = this.FormationShip.ShipUniqueBitwiseID;
				return;
			}
			this.FormationShip = null;
			this._parentShipUniqueBitwiseID = 0UL;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00040328 File Offset: 0x0003E528
		public void SetCanDrown(bool canDrown)
		{
			this.BlockDrowning = !canDrown;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00040334 File Offset: 0x0003E534
		public void SetCanBurn(bool canBurn)
		{
			this.BlockBurning = !canBurn;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00040340 File Offset: 0x0003E540
		public void SetBlockOffShipConsideration(bool canCheckOffShipConsideration)
		{
			this.BlockCheckingOffShipConsideration = !canCheckOffShipConsideration;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0004034C File Offset: 0x0003E54C
		public void SetBlockFormationCleanupOnShipAdabandonment(bool canCleanFormationOnShipAdabandonment)
		{
			this.BlockFormationCleanupOnShipAdabandonment = !canCleanFormationOnShipAdabandonment;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00040358 File Offset: 0x0003E558
		public float GetBreath()
		{
			float num = (this.Agent.Controller != AgentControllerType.AI) ? (this._breatheHoldMaxDurationFinal * 2f) : this._breatheHoldMaxDurationFinal;
			return MBMath.ClampFloat((this._lastBreatheTime + 5f + num - this.Agent.Mission.CurrentTime) / num, 0f, 1f);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000403B8 File Offset: 0x0003E5B8
		public ulong GetSteppedCombinedShipIsland()
		{
			if (this.SteppedShip != null)
			{
				return this.SteppedShip.ShipIslandCombinedID;
			}
			if (this._steppedPlankBridgeSteppedAgentManagerCached != null)
			{
				PlankBridgeSteppedAgentManager steppedPlankBridgeSteppedAgentManagerCached = this._steppedPlankBridgeSteppedAgentManagerCached;
				ShipAttachmentMachine.ShipAttachment shipAttachment;
				if (steppedPlankBridgeSteppedAgentManagerCached == null)
				{
					shipAttachment = null;
				}
				else
				{
					ShipAttachmentMachine.ShipBridgeNavmeshHolder navmeshHolder = steppedPlankBridgeSteppedAgentManagerCached.NavmeshHolder;
					shipAttachment = ((navmeshHolder != null) ? navmeshHolder.CurrentAttachment : null);
				}
				ShipAttachmentMachine.ShipAttachment shipAttachment2 = shipAttachment;
				if (shipAttachment2 != null)
				{
					return shipAttachment2.AttachmentSource.OwnerShip.ShipIslandCombinedID;
				}
			}
			return 0UL;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00040418 File Offset: 0x0003E618
		public override void OnTickParallel(float dt)
		{
			AgentMovementMode agentMovementMode = this.Agent.MovementMode & AgentMovementMode.WaterDiving;
			if (agentMovementMode == AgentMovementMode.WaterSurface || agentMovementMode == AgentMovementMode.WaterDiving)
			{
				if (this._lastMovementMode != AgentMovementMode.WaterSurface && this._lastMovementMode != AgentMovementMode.WaterDiving && this.Agent.IsHuman)
				{
					this.Agent.SaveEquipmentsOnHand();
					if (this.Agent.GetPrimaryWieldedItemIndex() != EquipmentIndex.None)
					{
						this.Agent.Mission.AddTickActionMT(Mission.MissionTickAction.TryToSheathWeaponInHand, this.Agent, 0, 1);
					}
					if (this.Agent.GetOffhandWieldedItemIndex() != EquipmentIndex.None)
					{
						this.Agent.Mission.AddTickActionMT(Mission.MissionTickAction.TryToSheathWeaponInHand, this.Agent, 1, 1);
					}
					if (Mission.Current.MissionResult != null)
					{
						this.Agent.SetAgentFlags(this.Agent.GetAgentFlags() & ~AgentFlag.CanDefend);
					}
					else
					{
						this.Agent.SetAgentFlags(this.Agent.GetAgentFlags() & ~(AgentFlag.CanAttack | AgentFlag.CanDefend));
					}
				}
			}
			else if (this._lastMovementMode != AgentMovementMode.Land && agentMovementMode == AgentMovementMode.Land && this.Agent.IsHuman)
			{
				if (Mission.Current.MissionResult != null)
				{
					this.Agent.SetAgentFlags(this.Agent.GetAgentFlags() | AgentFlag.CanDefend);
				}
				else
				{
					this.Agent.SetAgentFlags(this.Agent.GetAgentFlags() | AgentFlag.CanAttack | AgentFlag.CanDefend);
				}
			}
			if (!this.IsJumpingOffOnCooldown)
			{
				WeakGameEntity steppedEntity = this.Agent.GetSteppedEntity();
				if (steppedEntity != this._steppedEntityCache)
				{
					this._steppedEntityCache = GameEntity.CreateFromWeakEntity(steppedEntity);
					WeakGameEntity root = steppedEntity.Root;
					this.SteppedShip = ((this._steppedEntityCache != null) ? (root.GetFirstScriptWithNameHash(MissionShip.MissionShipScriptNameHash) as MissionShip) : null);
					this._navalAgentsLogic.OnAgentSteppedShipChanged(this.Agent, this.SteppedShip);
					this._steppedNavalPhysicsCached = root.GetFirstScriptOfType<NavalPhysics>();
					this._steppedPlankBridgeSteppedAgentManagerCached = root.GetFirstScriptOfTypeRecursive<PlankBridgeSteppedAgentManager>();
				}
			}
			this._lastMovementMode = agentMovementMode;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000405F8 File Offset: 0x0003E7F8
		public override void OnTick(float dt)
		{
			if (dt > 0f)
			{
				if (this._lastJumpOffTime >= 0f && Mission.Current.CurrentTime - this._lastJumpOffTime >= 2f)
				{
					this._lastJumpOffTime = ((this.Agent.IsOnLand() || this.Agent.IsInWater()) ? -1f : (Mission.Current.CurrentTime - 1.9f));
				}
				if (!this.BlockCheckingOffShipConsideration && this.Agent.IsAIControlled && this._lastOffShipCheckTime + 5f <= this.Agent.Mission.CurrentTime && this._navalAgentsLogic.IsDeploymentFinished)
				{
					this._lastOffShipCheckTime += 5f;
					this.CheckAgentOffShip();
				}
				if (!this.BlockDrowning && !this.Agent.Mission.MissionEnded && this._lastBreatheCheckTime + 5f <= this.Agent.Mission.CurrentTime && this._navalAgentsLogic.IsDeploymentFinished)
				{
					this._lastBreatheCheckTime += 5f;
					this.CheckAgentDrown();
				}
				if (!this.BlockBurning && !this.Agent.Mission.MissionEnded && this._lastBurnCheckTime + 1f <= this.Agent.Mission.CurrentTime && this._navalAgentsLogic.IsDeploymentFinished)
				{
					this._lastBurnCheckTime += 1f;
					this.CheckAgentBurn();
				}
				if (this.SteppedShip != null)
				{
					NavalPhysics steppedNavalPhysicsCached = this._steppedNavalPhysicsCached;
					if (steppedNavalPhysicsCached != null)
					{
						steppedNavalPhysicsCached.AddAgentWeightAndPositionInformation(this.Agent);
					}
					PlankBridgeSteppedAgentManager steppedPlankBridgeSteppedAgentManagerCached = this._steppedPlankBridgeSteppedAgentManagerCached;
					if (steppedPlankBridgeSteppedAgentManagerCached == null)
					{
						return;
					}
					steppedPlankBridgeSteppedAgentManagerCached.AddAgentWeightAndPositionInformation(this.Agent);
				}
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000407B4 File Offset: 0x0003E9B4
		private void CheckAgentOffShip()
		{
			if (this._lastMovementMode == AgentMovementMode.WaterSurface || this._lastMovementMode == AgentMovementMode.WaterDiving)
			{
				if (this.FormationShip != null && (this.FormationShip.Physics.NavalSinkingState != NavalPhysics.SinkingState.Floating || this.FormationShip.BeingAbandoned))
				{
					TeamAINavalComponent teamAINavalComponent = this._teamAINavalComponent;
					Formation formation = (teamAINavalComponent != null) ? teamAINavalComponent.GetNearestAllyShipFormation(this.Agent) : null;
					MissionShip missionShip;
					if (formation != null && this._navalShipsLogic.GetShip(formation, out missionShip) && missionShip != this.FormationShip)
					{
						this._navalAgentsLogic.TransferAgentToShip(this.Agent, missionShip);
						this.FormationShip = missionShip;
						this._parentShipUniqueBitwiseID = missionShip.ShipUniqueBitwiseID;
						return;
					}
					this._navalAgentsLogic.RemoveAgentFromShip(this.Agent, this.FormationShip);
					this.FormationShip = null;
					this._parentShipUniqueBitwiseID = 0UL;
					return;
				}
				else if (this.FormationShip == null)
				{
					TeamAINavalComponent teamAINavalComponent2 = this._teamAINavalComponent;
					Formation formation2 = (teamAINavalComponent2 != null) ? teamAINavalComponent2.GetNearestAllyShipFormation(this.Agent) : null;
					MissionShip missionShip2;
					if (formation2 != null && this._navalShipsLogic.GetShip(formation2, out missionShip2))
					{
						if (this.Agent.IsUsingGameObject || this.Agent.AIMoveToGameObjectIsEnabled())
						{
							this.Agent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						this._navalAgentsLogic.AddAgentToShip(this.Agent, missionShip2);
						this.FormationShip = missionShip2;
						this._parentShipUniqueBitwiseID = missionShip2.ShipUniqueBitwiseID;
						return;
					}
				}
			}
			else if (this.SteppedShip != null && !this.SteppedShip.BeingAbandoned && (this._parentShipUniqueBitwiseID & this.SteppedShip.ShipIslandCombinedID) == 0UL)
			{
				TeamAINavalComponent teamAINavalComponent3 = this._teamAINavalComponent;
				Formation formation3 = (teamAINavalComponent3 != null) ? teamAINavalComponent3.GetConnectedAllyFormation(this.SteppedShip.ShipUniqueBitwiseID) : null;
				MissionShip missionShip3;
				if (formation3 != null && this._navalShipsLogic.GetShip(formation3, out missionShip3) && this._parentShipUniqueBitwiseID != missionShip3.ShipUniqueBitwiseID)
				{
					if (this.FormationShip != null)
					{
						this._navalAgentsLogic.TransferAgentToShip(this.Agent, missionShip3);
					}
					else
					{
						if (this.Agent.IsUsingGameObject || this.Agent.AIMoveToGameObjectIsEnabled())
						{
							this.Agent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						this._navalAgentsLogic.AddAgentToShip(this.Agent, missionShip3);
					}
					this.FormationShip = missionShip3;
					this._parentShipUniqueBitwiseID = missionShip3.ShipUniqueBitwiseID;
					return;
				}
				if (this.FormationShip != null)
				{
					this._navalAgentsLogic.RemoveAgentFromShip(this.Agent, this.FormationShip);
					this.FormationShip = null;
					this._parentShipUniqueBitwiseID = 0UL;
				}
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00040A24 File Offset: 0x0003EC24
		private void CheckAgentDrown()
		{
			AgentMovementMode agentMovementMode = this.Agent.MovementMode & AgentMovementMode.WaterDiving;
			if (agentMovementMode != AgentMovementMode.WaterDiving && (this.Agent.Controller != AgentControllerType.AI || agentMovementMode != AgentMovementMode.WaterSurface))
			{
				this._lastBreatheTime = this.Agent.Mission.CurrentTime;
			}
			if (this.GetBreath() <= 0f)
			{
				this.DrownAgent();
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00040A80 File Offset: 0x0003EC80
		private void CheckAgentBurn()
		{
			if (this.Agent.IsMainAgent && this.SteppedShip != null && this.SteppedShip.FireHitPoints <= 0f)
			{
				this.Agent.Mission.AddTickAction(Mission.MissionTickAction.RegisterBurnBlow, this.Agent, 0, 0);
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00040ACD File Offset: 0x0003ECCD
		public void DrownAgent()
		{
			this.Agent.Mission.AddTickAction(Mission.MissionTickAction.RegisterDrownBlow, this.Agent, 0, 0);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00040AE8 File Offset: 0x0003ECE8
		public void SetupAgentToAbandonShip()
		{
			if (!this.BlockFormationCleanupOnShipAdabandonment && this.FormationShip != null)
			{
				this._navalAgentsLogic.RemoveAgentFromShip(this.Agent, this.FormationShip);
			}
			this.SteppedShip = null;
			this._lastJumpOffTime = Mission.Current.CurrentTime;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00040B28 File Offset: 0x0003ED28
		private void OnDeploymentFinished()
		{
			this._lastBreatheCheckTime = this.Agent.Mission.CurrentTime + MBRandom.RandomFloat * 5f;
			this._lastOffShipCheckTime = this.Agent.Mission.CurrentTime + MBRandom.RandomFloat * 5f;
			this._lastBurnCheckTime = this.Agent.Mission.CurrentTime + MBRandom.RandomFloat * 1f;
		}

		// Token: 0x04000553 RID: 1363
		private const float OffShipCheckInterval = 5f;

		// Token: 0x04000554 RID: 1364
		private const float BreatheCheckInterval = 5f;

		// Token: 0x04000555 RID: 1365
		private const float BurnCheckInterval = 1f;

		// Token: 0x04000556 RID: 1366
		private const float BreatheHoldMaxDurationBase = 60f;

		// Token: 0x04000557 RID: 1367
		private const float JumpOffTimerInSeconds = 2f;

		// Token: 0x04000559 RID: 1369
		private AgentMovementMode _lastMovementMode;

		// Token: 0x0400055A RID: 1370
		private float _lastBreatheTime;

		// Token: 0x0400055B RID: 1371
		private float _lastBreatheCheckTime;

		// Token: 0x0400055C RID: 1372
		private float _lastBurnCheckTime;

		// Token: 0x0400055D RID: 1373
		private float _lastOffShipCheckTime;

		// Token: 0x0400055E RID: 1374
		private float _breatheHoldMaxDurationFinal;

		// Token: 0x0400055F RID: 1375
		private ulong _parentShipUniqueBitwiseID;

		// Token: 0x04000561 RID: 1377
		private TeamAINavalComponent _teamAINavalComponent;

		// Token: 0x04000562 RID: 1378
		private GameEntity _steppedEntityCache;

		// Token: 0x04000563 RID: 1379
		private NavalPhysics _steppedNavalPhysicsCached;

		// Token: 0x04000564 RID: 1380
		private PlankBridgeSteppedAgentManager _steppedPlankBridgeSteppedAgentManagerCached;

		// Token: 0x04000569 RID: 1385
		private readonly NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400056A RID: 1386
		private readonly NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x0400056B RID: 1387
		private float _lastJumpOffTime = -1f;
	}
}
