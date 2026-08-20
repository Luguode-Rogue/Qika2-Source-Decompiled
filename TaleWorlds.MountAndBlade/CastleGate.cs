using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Source.Objects.Siege;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000345 RID: 837
	public class CastleGate : UsableMachine, IPointDefendable, ICastleKeyPosition, ITargetable
	{
		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002F25 RID: 12069 RVA: 0x000B73C4 File Offset: 0x000B55C4
		// (set) Token: 0x06002F26 RID: 12070 RVA: 0x000B73CC File Offset: 0x000B55CC
		public TacticalPosition MiddlePosition { get; private set; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002F27 RID: 12071 RVA: 0x000B73D5 File Offset: 0x000B55D5
		private static int BatteringRamHitSoundIdCache
		{
			get
			{
				if (CastleGate._batteringRamHitSoundId == -1)
				{
					CastleGate._batteringRamHitSoundId = SoundEvent.GetEventIdFromString("event:/mission/siege/door/hit");
				}
				return CastleGate._batteringRamHitSoundId;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06002F28 RID: 12072 RVA: 0x000B73F3 File Offset: 0x000B55F3
		// (set) Token: 0x06002F29 RID: 12073 RVA: 0x000B73FB File Offset: 0x000B55FB
		public TacticalPosition WaitPosition { get; private set; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06002F2A RID: 12074 RVA: 0x000B7404 File Offset: 0x000B5604
		public override FocusableObjectType FocusableObjectType
		{
			get
			{
				return FocusableObjectType.Gate;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002F2B RID: 12075 RVA: 0x000B7407 File Offset: 0x000B5607
		// (set) Token: 0x06002F2C RID: 12076 RVA: 0x000B740F File Offset: 0x000B560F
		public CastleGate.GateState State { get; private set; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002F2D RID: 12077 RVA: 0x000B7418 File Offset: 0x000B5618
		public bool IsGateOpen
		{
			get
			{
				return this.State == CastleGate.GateState.Open || base.IsDestroyed;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002F2E RID: 12078 RVA: 0x000B742A File Offset: 0x000B562A
		// (set) Token: 0x06002F2F RID: 12079 RVA: 0x000B7432 File Offset: 0x000B5632
		public IPrimarySiegeWeapon AttackerSiegeWeapon { get; set; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x000B743B File Offset: 0x000B563B
		// (set) Token: 0x06002F31 RID: 12081 RVA: 0x000B7443 File Offset: 0x000B5643
		public IEnumerable<DefencePoint> DefencePoints { get; protected set; }

		// Token: 0x06002F32 RID: 12082 RVA: 0x000B744C File Offset: 0x000B564C
		public CastleGate()
		{
			this._attackOnlyDoorColliders = new List<GameEntity>();
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x000B750C File Offset: 0x000B570C
		public Vec3 GetPosition()
		{
			return base.GameEntity.GlobalPosition;
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x000B7527 File Offset: 0x000B5727
		public override OrderType GetOrder(BattleSideEnum side)
		{
			if (base.IsDestroyed)
			{
				return OrderType.None;
			}
			if (side != BattleSideEnum.Attacker)
			{
				return OrderType.Use;
			}
			return OrderType.AttackEntity;
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x000B753C File Offset: 0x000B573C
		// (set) Token: 0x06002F36 RID: 12086 RVA: 0x000B7544 File Offset: 0x000B5744
		public FormationAI.BehaviorSide DefenseSide { get; private set; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002F37 RID: 12087 RVA: 0x000B754D File Offset: 0x000B574D
		public WorldFrame MiddleFrame
		{
			get
			{
				return this._middleFrame;
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x000B7555 File Offset: 0x000B5755
		public WorldFrame DefenseWaitFrame
		{
			get
			{
				return this._defenseWaitFrame;
			}
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x000B7560 File Offset: 0x000B5760
		protected internal override void OnInit()
		{
			base.OnInit();
			DestructableComponent firstScriptOfType = base.GameEntity.GetFirstScriptOfType<DestructableComponent>();
			if (firstScriptOfType != null)
			{
				firstScriptOfType.OnNextDestructionState += this.OnNextDestructionState;
				this.DestructibleComponentOnMissionReset = new Action(firstScriptOfType.OnMissionReset);
				if (!GameNetwork.IsClientOrReplay)
				{
					firstScriptOfType.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnDestroyed);
					firstScriptOfType.OnHitTaken += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnHitTaken);
					DestructableComponent destructableComponent = firstScriptOfType;
					destructableComponent.OnCalculateDestructionStateIndex = (Func<int, int, int, int>)Delegate.Combine(destructableComponent.OnCalculateDestructionStateIndex, new Func<int, int, int, int>(this.OnCalculateDestructionStateIndex));
				}
				firstScriptOfType.BattleSide = BattleSideEnum.Defender;
			}
			this.CollectGameEntities(true);
			base.GameEntity.SetAnimationSoundActivation(true);
			if (GameNetwork.IsClientOrReplay)
			{
				return;
			}
			this._queueManager = base.GameEntity.GetFirstScriptOfType<LadderQueueManager>();
			if (this._queueManager == null)
			{
				WeakGameEntity weakGameEntity = base.GameEntity.GetChildren().FirstOrDefault((WeakGameEntity ce) => ce.HasScriptOfType<LadderQueueManager>());
				if (weakGameEntity.IsValid)
				{
					this._queueManager = weakGameEntity.GetFirstScriptOfType<LadderQueueManager>();
				}
			}
			if (this._queueManager != null)
			{
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin.y = identity.origin.y - 2f;
				identity.rotation.RotateAboutSide(-1.5707964f);
				identity.rotation.RotateAboutForward(3.1415927f);
				this._queueManager.Initialize(this._queueManager.ManagedNavigationFaceId, identity, -identity.rotation.u, BattleSideEnum.Defender, 15, 0.62831855f, 3f, 2.2f, 0f, 0f, false, 1f, 2.1474836E+09f, 5f, false, -2, -2, int.MaxValue, 15);
				this._queueManager.Activate();
			}
			string sideTag = this.SideTag;
			if (!(sideTag == "left"))
			{
				if (!(sideTag == "middle"))
				{
					if (!(sideTag == "right"))
					{
						this.DefenseSide = FormationAI.BehaviorSide.BehaviorSideNotSet;
					}
					else
					{
						this.DefenseSide = FormationAI.BehaviorSide.Right;
					}
				}
				else
				{
					this.DefenseSide = FormationAI.BehaviorSide.Middle;
				}
			}
			else
			{
				this.DefenseSide = FormationAI.BehaviorSide.Left;
			}
			List<WeakGameEntity> list = base.GameEntity.CollectChildrenEntitiesWithTag("middle_pos");
			if (list.Count > 0)
			{
				WeakGameEntity weakGameEntity2 = list.FirstOrDefault<WeakGameEntity>();
				this.MiddlePosition = weakGameEntity2.GetFirstScriptOfType<TacticalPosition>();
				MatrixFrame globalFrame = weakGameEntity2.GetGlobalFrame();
				this._middleFrame = new WorldFrame(globalFrame.rotation, globalFrame.origin.ToWorldPosition());
				this._middleFrame.Origin.GetGroundVec3();
			}
			else
			{
				MatrixFrame globalFrame2 = base.GameEntity.GetGlobalFrame();
				this._middleFrame = new WorldFrame(globalFrame2.rotation, globalFrame2.origin.ToWorldPosition());
			}
			List<WeakGameEntity> list2 = base.GameEntity.CollectChildrenEntitiesWithTag("wait_pos");
			if (list2.Count > 0)
			{
				WeakGameEntity weakGameEntity3 = list2.FirstOrDefault<WeakGameEntity>();
				this.WaitPosition = weakGameEntity3.GetFirstScriptOfType<TacticalPosition>();
				MatrixFrame globalFrame3 = weakGameEntity3.GetGlobalFrame();
				this._defenseWaitFrame = new WorldFrame(globalFrame3.rotation, globalFrame3.origin.ToWorldPosition());
				this._defenseWaitFrame.Origin.GetGroundVec3();
			}
			else
			{
				this._defenseWaitFrame = this._middleFrame;
			}
			this._openingAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.OpeningAnimationName);
			this._closingAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.ClosingAnimationName);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.OnCheckForProblems();
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x000B78D4 File Offset: 0x000B5AD4
		public void SetUsableTeam(Team team)
		{
			using (List<StandingPoint>.Enumerator enumerator = base.StandingPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					StandingPointWithTeamLimit standingPointWithTeamLimit;
					if ((standingPointWithTeamLimit = (enumerator.Current as StandingPointWithTeamLimit)) != null)
					{
						standingPointWithTeamLimit.UsableTeam = team;
					}
				}
			}
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x000B7930 File Offset: 0x000B5B30
		public override void AfterMissionStart()
		{
			this._afterMissionStartTriggered = true;
			base.AfterMissionStart();
			this.SetInitialStateOfGate();
			this.InitializeExtraColliderPositions();
			if (!GameNetwork.IsClientOrReplay)
			{
				this.SetAutoOpenState(Mission.Current.IsSallyOutBattle);
			}
			if (this.OwningTeam == CastleGate.DoorOwnership.Attackers)
			{
				this.SetUsableTeam(Mission.Current.AttackerTeam);
			}
			else if (this.OwningTeam == CastleGate.DoorOwnership.Defenders)
			{
				this.SetUsableTeam(Mission.Current.DefenderTeam);
			}
			this._pathChecker = new AgentPathNavMeshChecker(Mission.Current, base.GameEntity.GetGlobalFrame(), 2f, this.NavigationMeshId, BattleSideEnum.Defender, AgentPathNavMeshChecker.Direction.BothDirections, 14f, 3f);
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x000B79D8 File Offset: 0x000B5BD8
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			DestructableComponent firstScriptOfType = base.GameEntity.GetFirstScriptOfType<DestructableComponent>();
			if (firstScriptOfType != null)
			{
				firstScriptOfType.OnNextDestructionState -= this.OnNextDestructionState;
				if (!GameNetwork.IsClientOrReplay)
				{
					firstScriptOfType.OnDestroyed -= new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnDestroyed);
					firstScriptOfType.OnHitTaken -= new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnHitTaken);
					DestructableComponent destructableComponent = firstScriptOfType;
					destructableComponent.OnCalculateDestructionStateIndex = (Func<int, int, int, int>)Delegate.Remove(destructableComponent.OnCalculateDestructionStateIndex, new Func<int, int, int, int>(this.OnCalculateDestructionStateIndex));
				}
			}
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x000B7A60 File Offset: 0x000B5C60
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			if (base.GameEntity.HasTag("outer_gate") && base.GameEntity.HasTag("inner_gate"))
			{
				MBDebug.ShowWarning("Castle gate has both the outer gate tag and the inner gate tag.");
			}
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000B7AA7 File Offset: 0x000B5CA7
		protected internal override void OnMissionReset()
		{
			Action destructibleComponentOnMissionReset = this.DestructibleComponentOnMissionReset;
			if (destructibleComponentOnMissionReset != null)
			{
				destructibleComponentOnMissionReset();
			}
			this.CollectGameEntities(false);
			base.OnMissionReset();
			this.SetInitialStateOfGate();
			this._previousAnimationProgress = -1f;
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000B7AD8 File Offset: 0x000B5CD8
		private void SetInitialStateOfGate()
		{
			if (!GameNetwork.IsClientOrReplay && this.NavigationMeshIdToDisableOnOpen != -1)
			{
				this._openNavMeshIdDisabled = false;
				base.Scene.SetAbilityOfFacesWithId(this.NavigationMeshIdToDisableOnOpen, true);
			}
			if (!this._civilianMission)
			{
				this._doorSkeleton.SetAnimationAtChannel(this._closingAnimationIndex, 0, 1f, -1f, 0f);
				this._doorSkeleton.SetAnimationParameterAtChannel(0, 0.99f);
				this._doorSkeleton.Freeze(false);
				this.State = CastleGate.GateState.Closed;
				return;
			}
			this.OpenDoor();
			if (this._doorSkeleton != null)
			{
				this._door.SetAnimationChannelParameterSynched(0, 1f);
			}
			this.SetGateNavMeshState(true);
			base.SetDisabled(true);
			DestructableComponent firstScriptOfType = base.GameEntity.GetFirstScriptOfType<DestructableComponent>();
			if (firstScriptOfType == null)
			{
				return;
			}
			firstScriptOfType.SetDisabled(false);
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000B7BA9 File Offset: 0x000B5DA9
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=6wZUG0ev}Gate", null);
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000B7BB8 File Offset: 0x000B5DB8
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			if (!this.IsDeactivated)
			{
				TextObject textObject = new TextObject(usableGameObject.GameEntity.HasTag("open") ? "{=5oozsaIb}{KEY} Open" : "{=TJj71hPO}{KEY} Close", null);
				textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
				return textObject;
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000B7C1C File Offset: 0x000B5E1C
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new CastleGateAI(this);
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000B7C24 File Offset: 0x000B5E24
		public void OpenDoorAndDisableGateForCivilianMission()
		{
			this._civilianMission = true;
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000B7C30 File Offset: 0x000B5E30
		public void OpenDoor()
		{
			if (!base.IsDisabled)
			{
				this.State = CastleGate.GateState.Open;
				if (!this.AutoOpen)
				{
					this.SetGateNavMeshState(true);
				}
				else
				{
					this.SetGateNavMeshStateForEnemies(true);
				}
				int animationIndexAtChannel = this._doorSkeleton.GetAnimationIndexAtChannel(0);
				float animationParameterAtChannel = this._doorSkeleton.GetAnimationParameterAtChannel(0);
				this._door.SetAnimationAtChannelSynched(this._openingAnimationIndex, 0, 1f);
				if (animationIndexAtChannel == this._closingAnimationIndex)
				{
					this._door.SetAnimationChannelParameterSynched(0, 1f - animationParameterAtChannel);
				}
				SynchedMissionObject plank = this._plank;
				if (plank == null)
				{
					return;
				}
				plank.SetVisibleSynched(false, false);
			}
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x000B7CC4 File Offset: 0x000B5EC4
		public void CloseDoor()
		{
			if (!base.IsDisabled)
			{
				this.State = CastleGate.GateState.Closed;
				if (!this.AutoOpen)
				{
					this.SetGateNavMeshState(false);
				}
				else
				{
					this.SetGateNavMeshStateForEnemies(false);
				}
				int animationIndexAtChannel = this._doorSkeleton.GetAnimationIndexAtChannel(0);
				float animationParameterAtChannel = this._doorSkeleton.GetAnimationParameterAtChannel(0);
				this._door.SetAnimationAtChannelSynched(this._closingAnimationIndex, 0, 1f);
				if (animationIndexAtChannel == this._openingAnimationIndex)
				{
					this._door.SetAnimationChannelParameterSynched(0, 1f - animationParameterAtChannel);
				}
			}
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000B7D44 File Offset: 0x000B5F44
		private void UpdateDoorBodies(bool updateAnyway)
		{
			if (this._attackOnlyDoorColliders.Count == 2)
			{
				float animationParameterAtChannel = this._doorSkeleton.GetAnimationParameterAtChannel(0);
				if (this._previousAnimationProgress != animationParameterAtChannel || updateAnyway)
				{
					this._previousAnimationProgress = animationParameterAtChannel;
					MatrixFrame matrixFrame = this._doorSkeleton.GetBoneEntitialFrameWithIndex(this._leftDoorBoneIndex);
					MatrixFrame matrixFrame2 = this._doorSkeleton.GetBoneEntitialFrameWithIndex(this._rightDoorBoneIndex);
					this._attackOnlyDoorColliders[0].SetFrame(ref matrixFrame2, true);
					this._attackOnlyDoorColliders[1].SetFrame(ref matrixFrame, true);
					GameEntity agentColliderLeft = this._agentColliderLeft;
					if (agentColliderLeft != null)
					{
						agentColliderLeft.SetFrame(ref matrixFrame, true);
					}
					GameEntity agentColliderRight = this._agentColliderRight;
					if (agentColliderRight != null)
					{
						agentColliderRight.SetFrame(ref matrixFrame2, true);
					}
					if (this._extraColliderLeft != null && this._extraColliderRight != null)
					{
						if (this.State == CastleGate.GateState.Closed)
						{
							if (!this._leftExtraColliderDisabled)
							{
								this._extraColliderLeft.SetBodyFlags(this._extraColliderLeft.BodyFlag | BodyFlags.Disabled);
								this._leftExtraColliderDisabled = true;
							}
							if (!this._rightExtraColliderDisabled)
							{
								this._extraColliderRight.SetBodyFlags(this._extraColliderRight.BodyFlag | BodyFlags.Disabled);
								this._rightExtraColliderDisabled = true;
								return;
							}
						}
						else
						{
							float num = (matrixFrame2.origin - matrixFrame.origin).Length * 0.5f;
							float num2 = Vec3.DotProduct(matrixFrame2.rotation.s, Vec3.Side) / (matrixFrame2.rotation.s.Length * 1f);
							float num3 = MathF.Sqrt(1f - num2 * num2);
							float num4 = num * 1.1f;
							float num5 = MBMath.Map(num2, 0.3f, 1f, 0f, 1f) * (num * 0.2f);
							this._extraColliderLeft.SetLocalPosition(matrixFrame.origin - new Vec3(num4 - num + num5, num * num3, 0f, -1f));
							this._extraColliderRight.SetLocalPosition(matrixFrame2.origin - new Vec3(-(num4 - num) - num5, num * num3, 0f, -1f));
							float num6;
							if (num2 < 0f)
							{
								num6 = num;
								num6 += num * -num2;
							}
							else
							{
								num6 = num - num * num2;
							}
							num6 = (num4 - num6) / num;
							if (num6 <= 0.0001f)
							{
								if (!this._leftExtraColliderDisabled)
								{
									this._extraColliderLeft.SetBodyFlags(this._extraColliderLeft.BodyFlag | BodyFlags.Disabled);
									this._leftExtraColliderDisabled = true;
								}
							}
							else
							{
								if (this._leftExtraColliderDisabled)
								{
									this._extraColliderLeft.SetBodyFlags(this._extraColliderLeft.BodyFlag & ~BodyFlags.Disabled);
									this._leftExtraColliderDisabled = false;
								}
								matrixFrame = this._extraColliderLeft.GetFrame();
								matrixFrame.rotation.Orthonormalize();
								matrixFrame.origin -= new Vec3(num4 - num4 * num6, 0f, 0f, -1f);
								this._extraColliderLeft.SetFrame(ref matrixFrame, true);
							}
							matrixFrame2 = this._extraColliderRight.GetFrame();
							matrixFrame2.rotation.Orthonormalize();
							float num7;
							if (num2 < 0f)
							{
								num7 = num;
								num7 += num * -num2;
							}
							else
							{
								num7 = num - num * num2;
							}
							num7 = (num4 - num7) / num;
							if (num7 > 0.0001f)
							{
								if (this._rightExtraColliderDisabled)
								{
									this._extraColliderRight.SetBodyFlags(this._extraColliderRight.BodyFlag & ~BodyFlags.Disabled);
									this._rightExtraColliderDisabled = false;
								}
								matrixFrame2.origin += new Vec3(num4 - num4 * num7, 0f, 0f, -1f);
								this._extraColliderRight.SetFrame(ref matrixFrame2, true);
								return;
							}
							if (!this._rightExtraColliderDisabled)
							{
								this._extraColliderRight.SetBodyFlags(this._extraColliderRight.BodyFlag | BodyFlags.Disabled);
								this._rightExtraColliderDisabled = true;
								return;
							}
						}
					}
				}
			}
			else if (this._attackOnlyDoorColliders.Count == 1)
			{
				MatrixFrame boneEntitialFrameWithName = this._doorSkeleton.GetBoneEntitialFrameWithName(this.RightDoorBoneName);
				this._attackOnlyDoorColliders[0].SetFrame(ref boneEntitialFrameWithName, true);
				GameEntity agentColliderRight2 = this._agentColliderRight;
				if (agentColliderRight2 == null)
				{
					return;
				}
				agentColliderRight2.SetFrame(ref boneEntitialFrameWithName, true);
			}
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000B8184 File Offset: 0x000B6384
		private void SetGateNavMeshState(bool isEnabled)
		{
			if (!GameNetwork.IsClientOrReplay)
			{
				base.Scene.SetAbilityOfFacesWithId(this.NavigationMeshId, isEnabled);
				if (this._queueManager != null)
				{
					this._queueManager.Activate();
					base.Scene.SetAbilityOfFacesWithId(this._queueManager.ManagedNavigationFaceId, isEnabled);
				}
			}
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000B81D8 File Offset: 0x000B63D8
		private void SetGateNavMeshStateForEnemies(bool isEnabled)
		{
			Team attackerTeam = Mission.Current.AttackerTeam;
			if (attackerTeam != null)
			{
				foreach (Agent agent in attackerTeam.ActiveAgents)
				{
					if (agent.IsAIControlled)
					{
						agent.SetAgentExcludeStateForFaceGroupId(this.NavigationMeshId, !isEnabled);
					}
				}
			}
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000B824C File Offset: 0x000B644C
		public void SetAutoOpenState(bool isEnabled)
		{
			this.AutoOpen = isEnabled;
			if (this.AutoOpen)
			{
				this.SetGateNavMeshState(true);
				this.SetGateNavMeshStateForEnemies(this.State == CastleGate.GateState.Open);
				return;
			}
			if (this.State == CastleGate.GateState.Open)
			{
				this.CloseDoor();
			}
			else
			{
				this.SetGateNavMeshState(false);
			}
			this.SetGateNavMeshStateForEnemies(true);
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000B82A0 File Offset: 0x000B64A0
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x000B82CC File Offset: 0x000B64CC
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (!base.GameEntity.IsVisibleIncludeParents())
			{
				return;
			}
			if (!GameNetwork.IsClientOrReplay && this.NavigationMeshIdToDisableOnOpen != -1)
			{
				if (this._openNavMeshIdDisabled)
				{
					if (base.IsDestroyed)
					{
						base.Scene.SetAbilityOfFacesWithId(this.NavigationMeshIdToDisableOnOpen, true);
						this._openNavMeshIdDisabled = false;
					}
					else if (this.State == CastleGate.GateState.Closed)
					{
						int animationIndexAtChannel = this._doorSkeleton.GetAnimationIndexAtChannel(0);
						float animationParameterAtChannel = this._doorSkeleton.GetAnimationParameterAtChannel(0);
						if (animationIndexAtChannel != this._closingAnimationIndex || animationParameterAtChannel > 0.4f)
						{
							base.Scene.SetAbilityOfFacesWithId(this.NavigationMeshIdToDisableOnOpen, true);
							this._openNavMeshIdDisabled = false;
						}
					}
				}
				else if (this.State == CastleGate.GateState.Open && !base.IsDestroyed)
				{
					base.Scene.SetAbilityOfFacesWithId(this.NavigationMeshIdToDisableOnOpen, false);
					this._openNavMeshIdDisabled = true;
				}
			}
			if (this._afterMissionStartTriggered)
			{
				this.UpdateDoorBodies(false);
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				this.ServerTick(dt);
			}
			if (base.Ai.HasActionCompleted)
			{
				bool flag = false;
				for (int i = 0; i < base.StandingPoints.Count; i++)
				{
					if (base.StandingPoints[i].HasUser || base.StandingPoints[i].HasAIMovingTo)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					bool flag2 = false;
					for (int j = 0; j < base.UserFormations.Count; j++)
					{
						if (base.UserFormations[j].CountOfDetachableNonPlayerUnits > 0)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						((CastleGateAI)base.Ai).ResetInitialGateState(this.State);
					}
				}
			}
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x000B8470 File Offset: 0x000B6670
		protected override bool IsAgentOnInconvenientNavmesh(Agent agent, StandingPoint standingPoint)
		{
			if (Mission.Current.MissionTeamAIType != Mission.MissionTeamAITypeEnum.Siege)
			{
				return false;
			}
			int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
			TeamAISiegeComponent teamAISiegeComponent;
			if ((teamAISiegeComponent = (agent.Team.TeamAI as TeamAISiegeComponent)) != null && currentNavigationFaceId % 10 != 1)
			{
				if (base.GameEntity.HasTag("inner_gate"))
				{
					return true;
				}
				if (base.GameEntity.HasTag("outer_gate"))
				{
					CastleGate innerGate = teamAISiegeComponent.InnerGate;
					if (innerGate != null)
					{
						Vec3 vec = base.GameEntity.GlobalPosition - agent.Position;
						Vec3 vec2 = innerGate.GameEntity.GlobalPosition - agent.Position;
						if (vec.AsVec2.DotProduct(vec2.AsVec2) > 0f)
						{
							return true;
						}
					}
				}
				foreach (int num in (Mission.Current.DefenderTeam.TeamAI as TeamAISiegeDefender).DifficultNavmeshIDs)
				{
					if (currentNavigationFaceId == num)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000B85A4 File Offset: 0x000B67A4
		private void ServerTick(float dt)
		{
			if (!this.IsDeactivated)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					if (standingPoint.HasUser)
					{
						WeakGameEntity gameEntity = standingPoint.GameEntity;
						if (gameEntity.HasTag("open"))
						{
							this.OpenDoor();
							if (this.AutoOpen)
							{
								this.SetAutoOpenState(false);
							}
						}
						else
						{
							this.CloseDoor();
							if (Mission.Current.IsSallyOutBattle)
							{
								this.SetAutoOpenState(true);
							}
						}
					}
				}
				if (this.AutoOpen && this._pathChecker != null)
				{
					this._pathChecker.Tick(dt);
					if (this._pathChecker.HasAgentsUsingPath())
					{
						if (this.State != CastleGate.GateState.Open)
						{
							this.OpenDoor();
						}
					}
					else if (this.State != CastleGate.GateState.Closed)
					{
						this.CloseDoor();
					}
				}
				if (this._doorSkeleton != null && !base.IsDestroyed)
				{
					float animationParameterAtChannel = this._doorSkeleton.GetAnimationParameterAtChannel(0);
					foreach (StandingPoint standingPoint2 in base.StandingPoints)
					{
						bool flag;
						if (animationParameterAtChannel >= 1f)
						{
							WeakGameEntity gameEntity = standingPoint2.GameEntity;
							flag = gameEntity.HasTag((this.State == CastleGate.GateState.Open) ? "open" : "close");
						}
						else
						{
							flag = true;
						}
						bool isDeactivatedSynched = flag;
						standingPoint2.SetIsDeactivatedSynched(isDeactivatedSynched);
					}
					if (animationParameterAtChannel >= 1f && this.State == CastleGate.GateState.Open)
					{
						if (this._extraColliderRight != null)
						{
							this._extraColliderRight.SetBodyFlags(this._extraColliderRight.BodyFlag | BodyFlags.Disabled);
							this._rightExtraColliderDisabled = true;
						}
						if (this._extraColliderLeft != null)
						{
							this._extraColliderLeft.SetBodyFlags(this._extraColliderLeft.BodyFlag | BodyFlags.Disabled);
							this._leftExtraColliderDisabled = true;
						}
					}
					if (this._plank != null && this.State == CastleGate.GateState.Closed && animationParameterAtChannel > 0.9f)
					{
						this._plank.SetVisibleSynched(true, false);
					}
				}
			}
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000B87C0 File Offset: 0x000B69C0
		public TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.None;
			targetFlags |= TargetFlags.IsStructure;
			if (base.IsDestroyed)
			{
				targetFlags |= TargetFlags.NotAThreat;
			}
			if (DebugSiegeBehavior.DebugAttackState == DebugSiegeBehavior.DebugStateAttacker.DebugAttackersToBattlements)
			{
				targetFlags |= TargetFlags.DebugThreat;
			}
			return targetFlags;
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000B87F1 File Offset: 0x000B69F1
		public float GetTargetValue(List<Vec3> weaponPos)
		{
			return 10f;
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000B87F8 File Offset: 0x000B69F8
		public WeakGameEntity GetTargetEntity()
		{
			return base.GameEntity;
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000B8800 File Offset: 0x000B6A00
		public BattleSideEnum GetSide()
		{
			return BattleSideEnum.Defender;
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000B8803 File Offset: 0x000B6A03
		public Vec3 GetTargetGlobalVelocity()
		{
			return Vec3.Zero;
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000B880C File Offset: 0x000B6A0C
		public bool IsDestructable()
		{
			return base.GameEntity.HasScriptOfType<DestructableComponent>();
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000B8827 File Offset: 0x000B6A27
		public WeakGameEntity Entity()
		{
			return base.GameEntity;
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000B8830 File Offset: 0x000B6A30
		public ValueTuple<Vec3, Vec3> ComputeGlobalPhysicsBoundingBoxMinMax()
		{
			return base.GameEntity.ComputeGlobalPhysicsBoundingBoxMinMax();
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x000B884C File Offset: 0x000B6A4C
		protected void CollectGameEntities(bool calledFromOnInit)
		{
			this.CollectDynamicGameEntities(calledFromOnInit);
			if (!GameNetwork.IsClientOrReplay)
			{
				List<WeakGameEntity> list = base.GameEntity.CollectChildrenEntitiesWithTag("plank");
				if (list.Count > 0)
				{
					this._plank = list.FirstOrDefault<WeakGameEntity>().GetFirstScriptOfType<SynchedMissionObject>();
				}
			}
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x000B8898 File Offset: 0x000B6A98
		protected void OnNextDestructionState()
		{
			this.CollectDynamicGameEntities(false);
			this.UpdateDoorBodies(true);
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x000B88A8 File Offset: 0x000B6AA8
		protected void CollectDynamicGameEntities(bool calledFromOnInit)
		{
			this._attackOnlyDoorColliders.Clear();
			List<WeakGameEntity> list;
			if (calledFromOnInit)
			{
				list = base.GameEntity.CollectChildrenEntitiesWithTag("gate").ToList<WeakGameEntity>();
				this._leftExtraColliderDisabled = false;
				this._rightExtraColliderDisabled = false;
				this._agentColliderLeft = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("collider_agent_l"));
				this._agentColliderRight = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("collider_agent_r"));
			}
			else
			{
				list = (from x in base.GameEntity.CollectChildrenEntitiesWithTag("gate")
				where x.IsVisibleIncludeParents()
				select x).ToList<WeakGameEntity>();
			}
			if (list.Count == 0)
			{
				return;
			}
			if (list.Count > 1)
			{
				int num = int.MinValue;
				int num2 = int.MaxValue;
				WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
				WeakGameEntity weakGameEntity2 = WeakGameEntity.Invalid;
				foreach (WeakGameEntity weakGameEntity3 in list)
				{
					int num3 = int.Parse(weakGameEntity3.Tags.FirstOrDefault((string x) => x.Contains("state_")).Split(new char[]
					{
						'_'
					}).Last<string>());
					if (num3 > num)
					{
						num = num3;
						weakGameEntity = weakGameEntity3;
					}
					if (num3 < num2)
					{
						num2 = num3;
						weakGameEntity2 = weakGameEntity3;
					}
				}
				this._door = (calledFromOnInit ? weakGameEntity2.GetFirstScriptOfType<SynchedMissionObject>() : weakGameEntity.GetFirstScriptOfType<SynchedMissionObject>());
			}
			else
			{
				this._door = list[0].GetFirstScriptOfType<SynchedMissionObject>();
			}
			this._doorSkeleton = this._door.GameEntity.Skeleton;
			WeakGameEntity weakEntity = this._door.GameEntity.CollectChildrenEntitiesWithTag("collider_r").FirstOrDefault<WeakGameEntity>();
			if (weakEntity.IsValid)
			{
				this._attackOnlyDoorColliders.Add(TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity));
			}
			WeakGameEntity weakEntity2 = this._door.GameEntity.CollectChildrenEntitiesWithTag("collider_l").FirstOrDefault<WeakGameEntity>();
			if (weakEntity2.IsValid)
			{
				this._attackOnlyDoorColliders.Add(TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity2));
			}
			if (!weakEntity.IsValid || !weakEntity2.IsValid)
			{
				GameEntity agentColliderLeft = this._agentColliderLeft;
				if (agentColliderLeft != null)
				{
					agentColliderLeft.SetVisibilityExcludeParents(false);
				}
				GameEntity agentColliderRight = this._agentColliderRight;
				if (agentColliderRight != null)
				{
					agentColliderRight.SetVisibilityExcludeParents(false);
				}
			}
			WeakGameEntity weakGameEntity4 = this._door.GameEntity.CollectChildrenEntitiesWithTag(this.ExtraCollisionObjectTagLeft).FirstOrDefault<WeakGameEntity>();
			if (weakGameEntity4.IsValid)
			{
				if (!this.ActivateExtraColliders)
				{
					weakGameEntity4.RemovePhysics(false);
				}
				else
				{
					if (!calledFromOnInit)
					{
						MatrixFrame matrixFrame = (this._extraColliderLeft != null) ? this._extraColliderLeft.GetFrame() : this._doorSkeleton.GetBoneEntitialFrameWithName(this.LeftDoorBoneName);
						this._extraColliderLeft = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakGameEntity4);
						this._extraColliderLeft.SetFrame(ref matrixFrame, true);
					}
					else
					{
						this._extraColliderLeft = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakGameEntity4);
					}
					if (this._leftExtraColliderDisabled)
					{
						this._extraColliderLeft.SetBodyFlags(this._extraColliderLeft.BodyFlag | BodyFlags.Disabled);
					}
					else
					{
						this._extraColliderLeft.SetBodyFlags(this._extraColliderLeft.BodyFlag & ~BodyFlags.Disabled);
					}
				}
			}
			WeakGameEntity weakGameEntity5 = this._door.GameEntity.CollectChildrenEntitiesWithTag(this.ExtraCollisionObjectTagRight).FirstOrDefault<WeakGameEntity>();
			if (weakGameEntity5.IsValid)
			{
				if (!this.ActivateExtraColliders)
				{
					weakGameEntity5.RemovePhysics(false);
				}
				else
				{
					if (!calledFromOnInit)
					{
						MatrixFrame matrixFrame2 = (this._extraColliderRight != null) ? this._extraColliderRight.GetFrame() : this._doorSkeleton.GetBoneEntitialFrameWithName(this.RightDoorBoneName);
						this._extraColliderRight = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakGameEntity5);
						this._extraColliderRight.SetFrame(ref matrixFrame2, true);
					}
					else
					{
						this._extraColliderRight = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakGameEntity5);
					}
					if (this._rightExtraColliderDisabled)
					{
						this._extraColliderRight.SetBodyFlags(this._extraColliderRight.BodyFlag | BodyFlags.Disabled);
					}
					else
					{
						this._extraColliderRight.SetBodyFlags(this._extraColliderRight.BodyFlag & ~BodyFlags.Disabled);
					}
				}
			}
			if (this._door != null && this._doorSkeleton != null)
			{
				this._leftDoorBoneIndex = Skeleton.GetBoneIndexFromName(this._doorSkeleton.GetName(), this.LeftDoorBoneName);
				this._rightDoorBoneIndex = Skeleton.GetBoneIndexFromName(this._doorSkeleton.GetName(), this.RightDoorBoneName);
			}
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x000B8D28 File Offset: 0x000B6F28
		private void InitializeExtraColliderPositions()
		{
			if (this._extraColliderLeft != null)
			{
				MatrixFrame boneEntitialFrameWithName = this._doorSkeleton.GetBoneEntitialFrameWithName(this.LeftDoorBoneName);
				this._extraColliderLeft.SetFrame(ref boneEntitialFrameWithName, true);
				this._extraColliderLeft.SetVisibilityExcludeParents(true);
			}
			if (this._extraColliderRight != null)
			{
				MatrixFrame boneEntitialFrameWithName2 = this._doorSkeleton.GetBoneEntitialFrameWithName(this.RightDoorBoneName);
				this._extraColliderRight.SetFrame(ref boneEntitialFrameWithName2, true);
				this._extraColliderRight.SetVisibilityExcludeParents(true);
			}
			this.UpdateDoorBodies(true);
			foreach (GameEntity gameEntity in this._attackOnlyDoorColliders)
			{
				gameEntity.SetVisibilityExcludeParents(true);
			}
			if (this._agentColliderLeft != null)
			{
				this._agentColliderLeft.SetVisibilityExcludeParents(true);
			}
			if (this._agentColliderRight != null)
			{
				this._agentColliderRight.SetVisibilityExcludeParents(true);
			}
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x000B8E28 File Offset: 0x000B7028
		private void OnHitTaken(DestructableComponent hitComponent, Agent hitterAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			if (!GameNetwork.IsClientOrReplay && inflictedDamage >= 200 && this.State == CastleGate.GateState.Closed && attackerScriptComponentBehavior is BatteringRam)
			{
				SynchedMissionObject plank = this._plank;
				if (plank != null)
				{
					plank.SetAnimationAtChannelSynched(this.PlankHitAnimationName, 0, 1f);
				}
				this._door.SetAnimationAtChannelSynched(this.HitAnimationName, 0, 1f);
				Mission.Current.MakeSound(CastleGate.BatteringRamHitSoundIdCache, base.GameEntity.GlobalPosition, false, true, -1, -1);
			}
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x000B8EAC File Offset: 0x000B70AC
		private void OnDestroyed(DestructableComponent destroyedComponent, Agent destroyerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			if (!GameNetwork.IsClientOrReplay)
			{
				SynchedMissionObject plank = this._plank;
				if (plank != null)
				{
					plank.SetVisibleSynched(false, false);
				}
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					standingPoint.SetIsDeactivatedSynched(true);
				}
				if (attackerScriptComponentBehavior is BatteringRam)
				{
					this._door.SetAnimationAtChannelSynched(this.DestroyAnimationName, 0, 1f);
				}
				this.SetGateNavMeshState(true);
			}
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x000B8F40 File Offset: 0x000B7140
		private int OnCalculateDestructionStateIndex(int destructionStateIndex, int inflictedDamage, int destructionStateCount)
		{
			if (inflictedDamage < 200)
			{
				return destructionStateIndex;
			}
			return MathF.Min(destructionStateIndex, destructionStateCount - 1);
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x000B8F58 File Offset: 0x000B7158
		protected internal override bool OnCheckForProblems()
		{
			bool result = base.OnCheckForProblems();
			if (base.GameEntity.HasTag("outer_gate") && base.GameEntity.HasTag("inner_gate"))
			{
				MBEditor.AddEntityWarning(base.GameEntity, "This castle gate has both outer and inner tag at the same time.");
				result = true;
			}
			if (base.GameEntity.CollectChildrenEntitiesWithTag("wait_pos").Count != 1)
			{
				MBEditor.AddEntityWarning(base.GameEntity, "There must be one entity with wait position tag under castle gate.");
				result = true;
			}
			if (base.GameEntity.HasTag("outer_gate"))
			{
				uint visibilityMask = base.GameEntity.GetVisibilityLevelMaskIncludingParents();
				WeakGameEntity weakGameEntity = base.GameEntity.GetChildren().FirstOrDefault((WeakGameEntity x) => x.HasTag("middle_pos") && x.GetVisibilityLevelMaskIncludingParents() == visibilityMask);
				if (weakGameEntity.IsValid)
				{
					WeakGameEntity weakGameEntity2 = base.Scene.FindWeakEntitiesWithTag("inner_gate").FirstOrDefault((WeakGameEntity x) => x.GetVisibilityLevelMaskIncludingParents() == visibilityMask);
					if (weakGameEntity2 != null)
					{
						if (weakGameEntity2.HasScriptOfType<CastleGate>())
						{
							Vec2 va = weakGameEntity2.GlobalPosition.AsVec2 - weakGameEntity.GlobalPosition.AsVec2;
							Vec2 vb = base.GameEntity.GlobalPosition.AsVec2 - weakGameEntity.GlobalPosition.AsVec2;
							if (Vec2.DotProduct(va, vb) <= 0f)
							{
								MBEditor.AddEntityWarning(base.GameEntity, "Outer gate's middle position must not be between outer and inner gate.");
								result = true;
							}
						}
						else
						{
							MBEditor.AddEntityWarning(base.GameEntity, weakGameEntity2.Name + " this entity has inner gate tag but doesn't have castle gate script.");
							result = true;
						}
					}
					else
					{
						MBEditor.AddEntityWarning(base.GameEntity, "There is no entity with inner gate tag.");
						result = true;
					}
				}
				else
				{
					MBEditor.AddEntityWarning(base.GameEntity, "Outer gate doesn't have any middle positions");
					result = true;
				}
			}
			Vec3 scaleVector = base.GameEntity.GetGlobalFrame().rotation.GetScaleVector();
			if (MathF.Abs(scaleVector.x - scaleVector.y) > 1E-05f || MathF.Abs(scaleVector.x - scaleVector.z) > 1E-05f || MathF.Abs(scaleVector.y - scaleVector.z) > 1E-05f)
			{
				MBEditor.AddEntityWarning(base.GameEntity, "$$$ Non uniform scale on CastleGate at scene " + base.GameEntity.Scene.GetName());
				result = true;
			}
			return result;
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x000B91C1 File Offset: 0x000B73C1
		public Vec3 GetTargetingOffset()
		{
			return Vec3.Zero;
		}

		// Token: 0x040012F2 RID: 4850
		public const string OuterGateTag = "outer_gate";

		// Token: 0x040012F3 RID: 4851
		public const string InnerGateTag = "inner_gate";

		// Token: 0x040012F4 RID: 4852
		private const float ExtraColliderScaleFactor = 1.1f;

		// Token: 0x040012F5 RID: 4853
		private const string LeftDoorBodyTag = "collider_l";

		// Token: 0x040012F6 RID: 4854
		private const string RightDoorBodyTag = "collider_r";

		// Token: 0x040012F7 RID: 4855
		private const string RightDoorAgentOnlyBodyTag = "collider_agent_r";

		// Token: 0x040012F8 RID: 4856
		private const string OpenTag = "open";

		// Token: 0x040012F9 RID: 4857
		private const string CloseTag = "close";

		// Token: 0x040012FA RID: 4858
		private const string MiddlePositionTag = "middle_pos";

		// Token: 0x040012FB RID: 4859
		private const string WaitPositionTag = "wait_pos";

		// Token: 0x040012FC RID: 4860
		private const string LeftDoorAgentOnlyBodyTag = "collider_agent_l";

		// Token: 0x040012FD RID: 4861
		private const int HeavyBlowDamageLimit = 200;

		// Token: 0x040012FF RID: 4863
		private static int _batteringRamHitSoundId = -1;

		// Token: 0x04001301 RID: 4865
		public CastleGate.DoorOwnership OwningTeam;

		// Token: 0x04001302 RID: 4866
		public string OpeningAnimationName = "castle_gate_a_opening";

		// Token: 0x04001303 RID: 4867
		public string ClosingAnimationName = "castle_gate_a_closing";

		// Token: 0x04001304 RID: 4868
		public string HitAnimationName = "castle_gate_a_hit";

		// Token: 0x04001305 RID: 4869
		public string PlankHitAnimationName = "castle_gate_a_plank_hit";

		// Token: 0x04001306 RID: 4870
		public string HitMeleeAnimationName = "castle_gate_a_hit_melee";

		// Token: 0x04001307 RID: 4871
		public string DestroyAnimationName = "castle_gate_a_break";

		// Token: 0x04001308 RID: 4872
		public int NavigationMeshId = 1000;

		// Token: 0x04001309 RID: 4873
		public int NavigationMeshIdToDisableOnOpen = -1;

		// Token: 0x0400130A RID: 4874
		public string LeftDoorBoneName = "bn_bottom_l";

		// Token: 0x0400130B RID: 4875
		public string RightDoorBoneName = "bn_bottom_r";

		// Token: 0x0400130C RID: 4876
		public string ExtraCollisionObjectTagRight = "extra_collider_r";

		// Token: 0x0400130D RID: 4877
		public string ExtraCollisionObjectTagLeft = "extra_collider_l";

		// Token: 0x0400130E RID: 4878
		private int _openingAnimationIndex = -1;

		// Token: 0x0400130F RID: 4879
		private int _closingAnimationIndex = -1;

		// Token: 0x04001310 RID: 4880
		private bool _leftExtraColliderDisabled;

		// Token: 0x04001311 RID: 4881
		private bool _rightExtraColliderDisabled;

		// Token: 0x04001312 RID: 4882
		private bool _civilianMission;

		// Token: 0x04001313 RID: 4883
		public bool ActivateExtraColliders = true;

		// Token: 0x04001314 RID: 4884
		public string SideTag;

		// Token: 0x04001316 RID: 4886
		private bool _openNavMeshIdDisabled;

		// Token: 0x04001317 RID: 4887
		private SynchedMissionObject _door;

		// Token: 0x04001318 RID: 4888
		private Skeleton _doorSkeleton;

		// Token: 0x04001319 RID: 4889
		private GameEntity _extraColliderRight;

		// Token: 0x0400131A RID: 4890
		private GameEntity _extraColliderLeft;

		// Token: 0x0400131B RID: 4891
		private readonly List<GameEntity> _attackOnlyDoorColliders;

		// Token: 0x0400131C RID: 4892
		private float _previousAnimationProgress = -1f;

		// Token: 0x0400131D RID: 4893
		private GameEntity _agentColliderRight;

		// Token: 0x0400131E RID: 4894
		private GameEntity _agentColliderLeft;

		// Token: 0x0400131F RID: 4895
		private LadderQueueManager _queueManager;

		// Token: 0x04001320 RID: 4896
		private bool _afterMissionStartTriggered;

		// Token: 0x04001321 RID: 4897
		private sbyte _rightDoorBoneIndex;

		// Token: 0x04001322 RID: 4898
		private sbyte _leftDoorBoneIndex;

		// Token: 0x04001325 RID: 4901
		private AgentPathNavMeshChecker _pathChecker;

		// Token: 0x04001326 RID: 4902
		public bool AutoOpen;

		// Token: 0x04001327 RID: 4903
		private SynchedMissionObject _plank;

		// Token: 0x04001329 RID: 4905
		private WorldFrame _middleFrame;

		// Token: 0x0400132A RID: 4906
		private WorldFrame _defenseWaitFrame;

		// Token: 0x0400132B RID: 4907
		private Action DestructibleComponentOnMissionReset;

		// Token: 0x02000616 RID: 1558
		public enum DoorOwnership
		{
			// Token: 0x04002095 RID: 8341
			Defenders,
			// Token: 0x04002096 RID: 8342
			Attackers
		}

		// Token: 0x02000617 RID: 1559
		public enum GateState
		{
			// Token: 0x04002098 RID: 8344
			Open,
			// Token: 0x04002099 RID: 8345
			Closed
		}
	}
}
