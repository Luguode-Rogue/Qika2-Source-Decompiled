using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000344 RID: 836
	public class BatteringRam : SiegeWeapon, IPathHolder, IPrimarySiegeWeapon, IMoveableSiegeWeapon, ISpawnable
	{
		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002EF7 RID: 12023 RVA: 0x000B624F File Offset: 0x000B444F
		// (set) Token: 0x06002EF8 RID: 12024 RVA: 0x000B6257 File Offset: 0x000B4457
		public SiegeWeaponMovementComponent MovementComponent { get; private set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002EF9 RID: 12025 RVA: 0x000B6260 File Offset: 0x000B4460
		public FormationAI.BehaviorSide WeaponSide
		{
			get
			{
				return this._weaponSide;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002EFA RID: 12026 RVA: 0x000B6268 File Offset: 0x000B4468
		public string PathEntity
		{
			get
			{
				return this._pathEntityName;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06002EFB RID: 12027 RVA: 0x000B6270 File Offset: 0x000B4470
		public bool EditorGhostEntityMove
		{
			get
			{
				return this.GhostEntityMove;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06002EFC RID: 12028 RVA: 0x000B6278 File Offset: 0x000B4478
		// (set) Token: 0x06002EFD RID: 12029 RVA: 0x000B6280 File Offset: 0x000B4480
		public BatteringRam.RamState State
		{
			get
			{
				return this._state;
			}
			set
			{
				if (this._state != value)
				{
					this._state = value;
				}
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06002EFE RID: 12030 RVA: 0x000B6292 File Offset: 0x000B4492
		public MissionObject TargetCastlePosition
		{
			get
			{
				return this._gate;
			}
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000B629A File Offset: 0x000B449A
		public bool HasCompletedAction()
		{
			return this._gate == null || this._gate.IsDestroyed || (this._gate.State == CastleGate.GateState.Open && this.HasArrivedAtTarget);
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002F00 RID: 12032 RVA: 0x000B62C8 File Offset: 0x000B44C8
		public float SiegeWeaponPriority
		{
			get
			{
				return 25f;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002F01 RID: 12033 RVA: 0x000B62CF File Offset: 0x000B44CF
		public int OverTheWallNavMeshID
		{
			get
			{
				return this.GateNavMeshId;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002F02 RID: 12034 RVA: 0x000B62D7 File Offset: 0x000B44D7
		public bool HoldLadders
		{
			get
			{
				return !this.MovementComponent.HasArrivedAtTarget;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002F03 RID: 12035 RVA: 0x000B62E7 File Offset: 0x000B44E7
		public bool SendLadders
		{
			get
			{
				return this.MovementComponent.HasArrivedAtTarget;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x000B62F4 File Offset: 0x000B44F4
		// (set) Token: 0x06002F05 RID: 12037 RVA: 0x000B62FC File Offset: 0x000B44FC
		public bool HasArrivedAtTarget
		{
			get
			{
				return this._hasArrivedAtTarget;
			}
			set
			{
				if (!GameNetwork.IsClientOrReplay)
				{
					this.MovementComponent.SetDestinationNavMeshIdState(!value);
				}
				if (this._hasArrivedAtTarget != value)
				{
					this._hasArrivedAtTarget = value;
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SetBatteringRamHasArrivedAtTarget(base.Id));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
						return;
					}
					if (GameNetwork.IsClientOrReplay)
					{
						this.MovementComponent.MoveToTargetAsClient();
					}
				}
			}
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x000B6366 File Offset: 0x000B4566
		public override void Disable()
		{
			base.Disable();
			if (!GameNetwork.IsClientOrReplay)
			{
				if (this.DisabledNavMeshID != 0)
				{
					base.Scene.SetAbilityOfFacesWithId(this.DisabledNavMeshID, true);
				}
				base.Scene.SetAbilityOfFacesWithId(this.DynamicNavmeshIdStart + 4, false);
			}
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x000B63A5 File Offset: 0x000B45A5
		public override SiegeEngineType GetSiegeEngineType()
		{
			return DefaultSiegeEngineTypes.Ram;
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000B63AC File Offset: 0x000B45AC
		protected internal override void OnInit()
		{
			base.OnInit();
			DestructableComponent firstScriptOfType = base.GameEntity.GetFirstScriptOfType<DestructableComponent>();
			if (firstScriptOfType != null)
			{
				firstScriptOfType.BattleSide = BattleSideEnum.Attacker;
			}
			this._state = BatteringRam.RamState.Stable;
			IEnumerable<WeakGameEntity> source = from ewgt in base.Scene.FindWeakEntitiesWithTag(this._gateTag).ToList<WeakGameEntity>()
			where ewgt.HasScriptOfType<CastleGate>()
			select ewgt;
			if (!source.IsEmpty<WeakGameEntity>())
			{
				this._gate = source.First<WeakGameEntity>().GetFirstScriptOfType<CastleGate>();
				this._gate.AttackerSiegeWeapon = this;
			}
			this.AddRegularMovementComponent();
			this._batteringRamBody = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("body"));
			this._batteringRamBodySkeleton = this._batteringRamBody.Skeleton;
			this._batteringRamBodySkeleton.SetAnimationAtChannel("batteringram_idle", 0, 1f, 0f, 0f);
			this._pullStandingPoints = new List<StandingPoint>();
			this._pullStandingPointLocalIKFrames = new List<MatrixFrame>();
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			if (base.StandingPoints != null)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					standingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
					if (standingPoint.GameEntity.HasTag("pull"))
					{
						standingPoint.IsDeactivated = true;
						this._pullStandingPoints.Add(standingPoint);
						this._pullStandingPointLocalIKFrames.Add(standingPoint.GameEntity.GetGlobalFrame().TransformToLocal(globalFrame));
						standingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
					}
				}
			}
			string sideTag = this._sideTag;
			if (!(sideTag == "left"))
			{
				if (!(sideTag == "middle"))
				{
					if (!(sideTag == "right"))
					{
						this._weaponSide = FormationAI.BehaviorSide.Middle;
					}
					else
					{
						this._weaponSide = FormationAI.BehaviorSide.Right;
					}
				}
				else
				{
					this._weaponSide = FormationAI.BehaviorSide.Middle;
				}
			}
			else
			{
				this._weaponSide = FormationAI.BehaviorSide.Left;
			}
			this._ditchFillDebris = base.Scene.FindEntitiesWithTag("ditch_filler").FirstOrDefault((GameEntity df) => df.HasTag(this._sideTag));
			base.SetScriptComponentToTick(this.GetTickRequirement());
			Mission.Current.AddToWeaponListForFriendlyFirePreventing(this);
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000B660C File Offset: 0x000B480C
		private void AddRegularMovementComponent()
		{
			this.MovementComponent = new SiegeWeaponMovementComponent
			{
				PathEntityName = this.PathEntity,
				MinSpeed = this.MinSpeed,
				MaxSpeed = this.MaxSpeed,
				MainObject = this,
				WheelDiameter = this.WheelDiameter,
				NavMeshIdToDisableOnDestination = this.NavMeshIdToDisableOnDestination,
				MovementSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/siege/batteringram/move"),
				GhostEntitySpeedMultiplier = this.GhostEntitySpeedMultiplier
			};
			base.AddComponent(this.MovementComponent);
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x000B6690 File Offset: 0x000B4890
		protected internal override void OnDeploymentStateChanged(bool isDeployed)
		{
			base.OnDeploymentStateChanged(isDeployed);
			if (this._ditchFillDebris != null)
			{
				this._ditchFillDebris.SetVisibilityExcludeParents(isDeployed);
				if (!GameNetwork.IsClientOrReplay)
				{
					if (isDeployed)
					{
						Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavMeshID1, true);
						Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavMeshID2, true);
						Mission.Current.Scene.SeparateFacesWithId(this._ditchNavMeshID1, this._groundToBridgeNavMeshID1);
						Mission.Current.Scene.SeparateFacesWithId(this._ditchNavMeshID2, this._groundToBridgeNavMeshID2);
						Mission.Current.Scene.MergeFacesWithId(this._bridgeNavMeshID1, this._groundToBridgeNavMeshID1, 0);
						Mission.Current.Scene.MergeFacesWithId(this._bridgeNavMeshID2, this._groundToBridgeNavMeshID2, 0);
						return;
					}
					Mission.Current.Scene.SeparateFacesWithId(this._bridgeNavMeshID1, this._groundToBridgeNavMeshID1);
					Mission.Current.Scene.SeparateFacesWithId(this._bridgeNavMeshID2, this._groundToBridgeNavMeshID2);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavMeshID1, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavMeshID2, false);
					Mission.Current.Scene.MergeFacesWithId(this._ditchNavMeshID1, this._groundToBridgeNavMeshID1, 0);
					Mission.Current.Scene.MergeFacesWithId(this._ditchNavMeshID2, this._groundToBridgeNavMeshID2, 0);
				}
			}
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x000B680C File Offset: 0x000B4A0C
		public MatrixFrame GetInitialFrame()
		{
			if (this.MovementComponent != null)
			{
				return this.MovementComponent.GetInitialFrame();
			}
			return base.GameEntity.GetGlobalFrame();
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000B683C File Offset: 0x000B4A3C
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x000B686C File Offset: 0x000B4A6C
		protected internal override void OnTickParallel(float dt)
		{
			base.OnTickParallel(dt);
			if (!base.GameEntity.IsVisibleIncludeParents())
			{
				return;
			}
			this.MovementComponent.TickParallelManually(dt);
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			for (int i = 0; i < this._pullStandingPoints.Count; i++)
			{
				StandingPoint standingPoint = this._pullStandingPoints[i];
				if (standingPoint.HasUser)
				{
					if (standingPoint.UserAgent.IsInBeingStruckAction)
					{
						standingPoint.UserAgent.ClearHandInverseKinematics();
					}
					else
					{
						Agent userAgent = standingPoint.UserAgent;
						MatrixFrame matrixFrame = this._pullStandingPointLocalIKFrames[i];
						userAgent.SetHandInverseKinematicsFrameForMissionObjectUsage(matrixFrame, globalFrame, 0f);
					}
				}
			}
			if (this.MovementComponent.HasArrivedAtTarget && !this.IsDeactivated)
			{
				int userCountNotInStruckAction = base.UserCountNotInStruckAction;
				if (userCountNotInStruckAction > 0)
				{
					float animationParameterAtChannel = this._batteringRamBodySkeleton.GetAnimationParameterAtChannel(0);
					this.UpdateHitAnimationWithProgress((userCountNotInStruckAction - 1) / 2, animationParameterAtChannel);
				}
			}
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x000B6954 File Offset: 0x000B4B54
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (!base.GameEntity.IsVisibleIncludeParents())
			{
				return;
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				if (this.MovementComponent.HasArrivedAtTarget && !this.HasArrivedAtTarget)
				{
					this.HasArrivedAtTarget = true;
					foreach (StandingPoint standingPoint in base.StandingPoints)
					{
						standingPoint.SetIsDeactivatedSynched(standingPoint.GameEntity.HasTag("move"));
					}
					if (this.DisabledNavMeshID != 0)
					{
						base.GameEntity.Scene.SetAbilityOfFacesWithId(this.DisabledNavMeshID, false);
					}
				}
				if (this.MovementComponent.HasArrivedAtTarget)
				{
					if (this._gate == null || this._gate.IsDestroyed || this._gate.IsGateOpen)
					{
						if (!this._isAllStandingPointsDisabled)
						{
							foreach (StandingPoint standingPoint2 in base.StandingPoints)
							{
								standingPoint2.SetIsDeactivatedSynched(true);
							}
							this._isAllStandingPointsDisabled = true;
							return;
						}
					}
					else
					{
						if (this._isAllStandingPointsDisabled && !this.IsDeactivated)
						{
							foreach (StandingPoint standingPoint3 in base.StandingPoints)
							{
								standingPoint3.SetIsDeactivatedSynched(false);
							}
							this._isAllStandingPointsDisabled = false;
						}
						int userCountNotInStruckAction = base.UserCountNotInStruckAction;
						switch (this.State)
						{
						case BatteringRam.RamState.Stable:
							if (userCountNotInStruckAction > 0)
							{
								this.State = BatteringRam.RamState.Hitting;
								base.SetAbilityOfConditionalFaces(false);
								this._usedPower = userCountNotInStruckAction;
								this._storedPower = 0f;
								this.StartHitAnimationWithProgress((userCountNotInStruckAction - 1) / 2, 0f);
								return;
							}
							break;
						case BatteringRam.RamState.Hitting:
						{
							if (userCountNotInStruckAction <= 0 || this._gate == null || this._gate.IsGateOpen)
							{
								this._batteringRamBody.GetFirstScriptOfType<SynchedMissionObject>().SetAnimationAtChannelSynched("batteringram_idle", 0, 1f);
								this.State = BatteringRam.RamState.Stable;
								base.SetAbilityOfConditionalFaces(true);
								return;
							}
							int num = (userCountNotInStruckAction - 1) / 2;
							float animationParameterAtChannel = this._batteringRamBodySkeleton.GetAnimationParameterAtChannel(0);
							if ((this._usedPower - 1) / 2 != num)
							{
								this.StartHitAnimationWithProgress(num, animationParameterAtChannel);
							}
							this._usedPower = userCountNotInStruckAction;
							this._storedPower += (float)this._usedPower * dt;
							float num2 = (num == 3) ? 0.5f : ((num == 2) ? 0.56f : 0.58f);
							string animationName = (num == 3) ? "batteringram_fire" : ((num == 2) ? "batteringram_fire_weak" : "batteringram_fire_weakest");
							if (animationParameterAtChannel >= num2)
							{
								MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
								float num3 = this._storedPower * this.DamageMultiplier;
								num3 /= animationParameterAtChannel * MBAnimation.GetAnimationDuration(animationName);
								this._gate.DestructionComponent.TriggerOnHit(base.PilotAgent, (int)num3, globalFrame.origin, globalFrame.rotation.f, MissionWeapon.Invalid, -1, this);
								this.State = BatteringRam.RamState.AfterHit;
								return;
							}
							break;
						}
						case BatteringRam.RamState.AfterHit:
							if (this._batteringRamBodySkeleton.GetAnimationParameterAtChannel(0) > 0.999f)
							{
								this.State = BatteringRam.RamState.Stable;
								base.SetAbilityOfConditionalFaces(true);
							}
							break;
						default:
							return;
						}
					}
				}
			}
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x000B6CB4 File Offset: 0x000B4EB4
		private void StartHitAnimationWithProgress(int powerStage, float progress)
		{
			string animationName = (powerStage == 2) ? "batteringram_fire" : ((powerStage == 1) ? "batteringram_fire_weak" : "batteringram_fire_weakest");
			this._batteringRamBody.GetFirstScriptOfType<SynchedMissionObject>().SetAnimationAtChannelSynched(animationName, 0, 1f);
			if (progress > 0f)
			{
				this._batteringRamBody.GetFirstScriptOfType<SynchedMissionObject>().SetAnimationChannelParameterSynched(0, progress);
			}
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				if (standingPoint.HasUser && standingPoint.GameEntity.HasTag("pull"))
				{
					ActionIndexCache actionCodeForStandingPoint = this.GetActionCodeForStandingPoint(standingPoint, powerStage);
					if (!standingPoint.UserAgent.SetActionChannel(1, actionCodeForStandingPoint, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, progress, false, -0.2f, 0, true) && standingPoint.UserAgent.Controller == AgentControllerType.AI)
					{
						standingPoint.UserAgent.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
			}
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x000B6DC4 File Offset: 0x000B4FC4
		private void UpdateHitAnimationWithProgress(int powerStage, float progress)
		{
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				if (standingPoint.HasUser && standingPoint.GameEntity.HasTag("pull"))
				{
					ActionIndexCache actionCodeForStandingPoint = this.GetActionCodeForStandingPoint(standingPoint, powerStage);
					if (standingPoint.UserAgent.GetCurrentAction(1) == actionCodeForStandingPoint)
					{
						standingPoint.UserAgent.SetCurrentActionProgress(1, progress);
					}
				}
			}
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x000B6E58 File Offset: 0x000B5058
		private ActionIndexCache GetActionCodeForStandingPoint(StandingPoint standingPoint, int powerStage)
		{
			bool flag = standingPoint.GameEntity.HasTag("right");
			ActionIndexCache result = ActionIndexCache.act_none;
			switch (powerStage)
			{
			case 0:
				result = (flag ? ActionIndexCache.act_usage_batteringram_left_slowest : ActionIndexCache.act_usage_batteringram_right_slowest);
				break;
			case 1:
				result = (flag ? ActionIndexCache.act_usage_batteringram_left_slower : ActionIndexCache.act_usage_batteringram_right_slower);
				break;
			case 2:
				result = (flag ? ActionIndexCache.act_usage_batteringram_left : ActionIndexCache.act_usage_batteringram_right);
				break;
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\BatteringRam.cs", "GetActionCodeForStandingPoint", 583);
				break;
			}
			return result;
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x000B6EE3 File Offset: 0x000B50E3
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new BatteringRamAI(this);
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x000B6EEC File Offset: 0x000B50EC
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			this._state = BatteringRam.RamState.Stable;
			if (!GameNetwork.IsClientOrReplay)
			{
				base.SetAbilityOfConditionalFaces(true);
			}
			this._hasArrivedAtTarget = false;
			this._batteringRamBodySkeleton.SetAnimationAtChannel("batteringram_idle", 0, 1f, 0f, 0f);
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				standingPoint.IsDeactivated = !standingPoint.GameEntity.HasTag("move");
			}
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000B6F94 File Offset: 0x000B5194
		public override void WriteToNetwork()
		{
			base.WriteToNetwork();
			GameNetworkMessage.WriteBoolToPacket(this.HasArrivedAtTarget);
			GameNetworkMessage.WriteIntToPacket((int)this.State, CompressionMission.BatteringRamStateCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.MovementComponent.GetTotalDistanceTraveledForPathTracker(), CompressionBasic.PositionCompressionInfo);
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002F15 RID: 12053 RVA: 0x000B6FCC File Offset: 0x000B51CC
		public override bool IsDeactivated
		{
			get
			{
				return this._gate == null || this._gate.IsDestroyed || (this._gate.State == CastleGate.GateState.Open && this.HasArrivedAtTarget) || base.IsDeactivated;
			}
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x000B7000 File Offset: 0x000B5200
		public void HighlightPath()
		{
			this.MovementComponent.HighlightPath();
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x000B7010 File Offset: 0x000B5210
		public void SwitchGhostEntityMovementMode(bool isGhostEnabled)
		{
			if (isGhostEnabled)
			{
				if (!this._isGhostMovementOn)
				{
					base.RemoveComponent(this.MovementComponent);
					this.SetUpGhostEntity();
					this.GhostEntityMove = true;
					SiegeWeaponMovementComponent component = base.GetComponent<SiegeWeaponMovementComponent>();
					component.GhostEntitySpeedMultiplier *= 3f;
					component.SetGhostVisibility(true);
				}
				this._isGhostMovementOn = true;
				return;
			}
			if (this._isGhostMovementOn)
			{
				base.RemoveComponent(this.MovementComponent);
				PathLastNodeFixer component2 = base.GetComponent<PathLastNodeFixer>();
				base.RemoveComponent(component2);
				this.AddRegularMovementComponent();
				this.MovementComponent.SetGhostVisibility(false);
			}
			this._isGhostMovementOn = false;
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x000B70A4 File Offset: 0x000B52A4
		private void SetUpGhostEntity()
		{
			PathLastNodeFixer component = new PathLastNodeFixer
			{
				PathHolder = this
			};
			base.AddComponent(component);
			this.MovementComponent = new SiegeWeaponMovementComponent
			{
				PathEntityName = this.PathEntity,
				MainObject = this,
				GhostEntitySpeedMultiplier = this.GhostEntitySpeedMultiplier
			};
			base.AddComponent(this.MovementComponent);
			this.MovementComponent.SetupGhostEntity();
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x000B7106 File Offset: 0x000B5306
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=MaBSSg7I}Battering Ram", null);
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x000B7114 File Offset: 0x000B5314
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = usableGameObject.GameEntity.HasTag("pull") ? new TextObject("{=1cnJtNTt}{KEY} Pull", null) : new TextObject("{=rwZAZSvX}{KEY} Move", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x000B7170 File Offset: 0x000B5370
		public override OrderType GetOrder(BattleSideEnum side)
		{
			if (base.IsDestroyed)
			{
				return OrderType.None;
			}
			if (side != BattleSideEnum.Attacker)
			{
				return OrderType.AttackEntity;
			}
			if (!this.HasCompletedAction())
			{
				return OrderType.FollowEntity;
			}
			return OrderType.Use;
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x000B7190 File Offset: 0x000B5390
		public override TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.None;
			if (base.UserCountNotInStruckAction > 0)
			{
				targetFlags |= TargetFlags.IsMoving;
			}
			targetFlags |= TargetFlags.IsSiegeEngine;
			targetFlags |= TargetFlags.IsAttacker;
			if (this.Side == BattleSideEnum.Attacker && DebugSiegeBehavior.DebugDefendState == DebugSiegeBehavior.DebugStateDefender.DebugDefendersToRam)
			{
				targetFlags |= TargetFlags.DebugThreat;
			}
			if (this.HasCompletedAction() || base.IsDestroyed || this.IsDeactivated)
			{
				targetFlags |= TargetFlags.NotAThreat;
			}
			return targetFlags;
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x000B71EC File Offset: 0x000B53EC
		public override float GetTargetValue(List<Vec3> weaponPos)
		{
			return 300f * base.GetUserMultiplierOfWeapon() * this.GetDistanceMultiplierOfWeapon(weaponPos[0]) * base.GetHitPointMultiplierOfWeapon();
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x000B7210 File Offset: 0x000B5410
		protected override float GetDistanceMultiplierOfWeapon(Vec3 weaponPos)
		{
			float minimumDistanceBetweenPositions = this.GetMinimumDistanceBetweenPositions(weaponPos);
			if (minimumDistanceBetweenPositions < 100f)
			{
				return 1f;
			}
			if (minimumDistanceBetweenPositions < 625f)
			{
				return 0.8f;
			}
			return 0.6f;
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x000B7246 File Offset: 0x000B5446
		public void SetSpawnedFromSpawner()
		{
			this._spawnedFromSpawner = true;
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x000B7250 File Offset: 0x000B5450
		public void AssignParametersFromSpawner(string gateTag, string sideTag, int bridgeNavMeshID1, int bridgeNavMeshID2, int ditchNavMeshID1, int ditchNavMeshID2, int groundToBridgeNavMeshID1, int groundToBridgeNavMeshID2, string pathEntityName)
		{
			this._gateTag = gateTag;
			this._sideTag = sideTag;
			this._bridgeNavMeshID1 = bridgeNavMeshID1;
			this._bridgeNavMeshID2 = bridgeNavMeshID2;
			this._ditchNavMeshID1 = ditchNavMeshID1;
			this._ditchNavMeshID2 = ditchNavMeshID2;
			this._groundToBridgeNavMeshID1 = groundToBridgeNavMeshID1;
			this._groundToBridgeNavMeshID2 = groundToBridgeNavMeshID2;
			this._pathEntityName = pathEntityName;
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x000B72A4 File Offset: 0x000B54A4
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, allowVisibilityUpdate);
			BatteringRam.BatteringRamRecord batteringRamRecord = (BatteringRam.BatteringRamRecord)synchedMissionObjectReadableRecord.Item2;
			this.HasArrivedAtTarget = batteringRamRecord.HasArrivedAtTarget;
			this._state = (BatteringRam.RamState)batteringRamRecord.State;
			float num = batteringRamRecord.TotalDistanceTraveled;
			num += 0.05f;
			this.MovementComponent.SetTotalDistanceTraveledForPathTracker(num);
			this.MovementComponent.SetTargetFrameForPathTracker();
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x000B7306 File Offset: 0x000B5506
		public bool GetNavmeshFaceIds(out List<int> navmeshFaceIds)
		{
			navmeshFaceIds = null;
			return false;
		}

		// Token: 0x040012CA RID: 4810
		private string _pathEntityName = "Path";

		// Token: 0x040012CB RID: 4811
		private const string PullStandingPointTag = "pull";

		// Token: 0x040012CC RID: 4812
		private const string RightStandingPointTag = "right";

		// Token: 0x040012CD RID: 4813
		private const string IdleAnimation = "batteringram_idle";

		// Token: 0x040012CE RID: 4814
		private const string KnockAnimation = "batteringram_fire";

		// Token: 0x040012CF RID: 4815
		private const string KnockSlowerAnimation = "batteringram_fire_weak";

		// Token: 0x040012D0 RID: 4816
		private const string KnockSlowestAnimation = "batteringram_fire_weakest";

		// Token: 0x040012D1 RID: 4817
		private const float KnockAnimationHitProgress = 0.5f;

		// Token: 0x040012D2 RID: 4818
		private const float KnockSlowerAnimationHitProgress = 0.56f;

		// Token: 0x040012D3 RID: 4819
		private const float KnockSlowestAnimationHitProgress = 0.58f;

		// Token: 0x040012D4 RID: 4820
		private string _gateTag = "gate";

		// Token: 0x040012D5 RID: 4821
		public bool GhostEntityMove = true;

		// Token: 0x040012D6 RID: 4822
		public float GhostEntitySpeedMultiplier = 1f;

		// Token: 0x040012D7 RID: 4823
		private string _sideTag;

		// Token: 0x040012D8 RID: 4824
		private FormationAI.BehaviorSide _weaponSide;

		// Token: 0x040012D9 RID: 4825
		public float WheelDiameter = 1.3f;

		// Token: 0x040012DA RID: 4826
		public int GateNavMeshId = 7;

		// Token: 0x040012DB RID: 4827
		public int DisabledNavMeshID = 8;

		// Token: 0x040012DC RID: 4828
		private int _bridgeNavMeshID1 = 8;

		// Token: 0x040012DD RID: 4829
		private int _bridgeNavMeshID2 = 8;

		// Token: 0x040012DE RID: 4830
		private int _ditchNavMeshID1 = 9;

		// Token: 0x040012DF RID: 4831
		private int _ditchNavMeshID2 = 10;

		// Token: 0x040012E0 RID: 4832
		private int _groundToBridgeNavMeshID1 = 12;

		// Token: 0x040012E1 RID: 4833
		private int _groundToBridgeNavMeshID2 = 13;

		// Token: 0x040012E2 RID: 4834
		public int NavMeshIdToDisableOnDestination = -1;

		// Token: 0x040012E3 RID: 4835
		public float MinSpeed = 0.5f;

		// Token: 0x040012E4 RID: 4836
		public float MaxSpeed = 1f;

		// Token: 0x040012E5 RID: 4837
		public float DamageMultiplier = 10f;

		// Token: 0x040012E6 RID: 4838
		private int _usedPower;

		// Token: 0x040012E7 RID: 4839
		private float _storedPower;

		// Token: 0x040012E8 RID: 4840
		private List<StandingPoint> _pullStandingPoints;

		// Token: 0x040012E9 RID: 4841
		private List<MatrixFrame> _pullStandingPointLocalIKFrames;

		// Token: 0x040012EA RID: 4842
		private GameEntity _ditchFillDebris;

		// Token: 0x040012EB RID: 4843
		private GameEntity _batteringRamBody;

		// Token: 0x040012EC RID: 4844
		private Skeleton _batteringRamBodySkeleton;

		// Token: 0x040012ED RID: 4845
		private bool _isGhostMovementOn;

		// Token: 0x040012EE RID: 4846
		private bool _isAllStandingPointsDisabled;

		// Token: 0x040012EF RID: 4847
		private BatteringRam.RamState _state;

		// Token: 0x040012F0 RID: 4848
		private CastleGate _gate;

		// Token: 0x040012F1 RID: 4849
		private bool _hasArrivedAtTarget;

		// Token: 0x02000613 RID: 1555
		[DefineSynchedMissionObjectType(typeof(BatteringRam))]
		public struct BatteringRamRecord : ISynchedMissionObjectReadableRecord
		{
			// Token: 0x17000ABE RID: 2750
			// (get) Token: 0x06004019 RID: 16409 RVA: 0x000FA3F9 File Offset: 0x000F85F9
			// (set) Token: 0x0600401A RID: 16410 RVA: 0x000FA401 File Offset: 0x000F8601
			public bool HasArrivedAtTarget { get; private set; }

			// Token: 0x17000ABF RID: 2751
			// (get) Token: 0x0600401B RID: 16411 RVA: 0x000FA40A File Offset: 0x000F860A
			// (set) Token: 0x0600401C RID: 16412 RVA: 0x000FA412 File Offset: 0x000F8612
			public int State { get; private set; }

			// Token: 0x17000AC0 RID: 2752
			// (get) Token: 0x0600401D RID: 16413 RVA: 0x000FA41B File Offset: 0x000F861B
			// (set) Token: 0x0600401E RID: 16414 RVA: 0x000FA423 File Offset: 0x000F8623
			public float TotalDistanceTraveled { get; private set; }

			// Token: 0x0600401F RID: 16415 RVA: 0x000FA42C File Offset: 0x000F862C
			public bool ReadFromNetwork(ref bool bufferReadValid)
			{
				this.HasArrivedAtTarget = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				this.State = GameNetworkMessage.ReadIntFromPacket(CompressionMission.BatteringRamStateCompressionInfo, ref bufferReadValid);
				this.TotalDistanceTraveled = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.PositionCompressionInfo, ref bufferReadValid);
				return bufferReadValid;
			}
		}

		// Token: 0x02000614 RID: 1556
		public enum RamState
		{
			// Token: 0x0400208E RID: 8334
			Stable,
			// Token: 0x0400208F RID: 8335
			Hitting,
			// Token: 0x04002090 RID: 8336
			AfterHit,
			// Token: 0x04002091 RID: 8337
			NumberOfStates
		}
	}
}
