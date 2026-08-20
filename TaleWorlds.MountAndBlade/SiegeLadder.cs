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
	// Token: 0x02000353 RID: 851
	public class SiegeLadder : SiegeWeapon, IPrimarySiegeWeapon, IOrderableWithInteractionArea, IOrderable, ISpawnable
	{
		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x000C1982 File Offset: 0x000BFB82
		// (set) Token: 0x06003098 RID: 12440 RVA: 0x000C198A File Offset: 0x000BFB8A
		public GameEntity InitialWaitPosition { get; private set; }

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x000C1993 File Offset: 0x000BFB93
		// (set) Token: 0x0600309A RID: 12442 RVA: 0x000C199B File Offset: 0x000BFB9B
		public int OnWallNavMeshId { get; private set; }

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x000C19A4 File Offset: 0x000BFBA4
		public MissionObject TargetCastlePosition
		{
			get
			{
				return this._targetWallSegment;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x000C19AC File Offset: 0x000BFBAC
		// (set) Token: 0x0600309D RID: 12445 RVA: 0x000C19B4 File Offset: 0x000BFBB4
		public FormationAI.BehaviorSide WeaponSide { get; private set; }

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x000C19BD File Offset: 0x000BFBBD
		public float SiegeWeaponPriority
		{
			get
			{
				return 8f;
			}
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000C19C4 File Offset: 0x000BFBC4
		public override SiegeEngineType GetSiegeEngineType()
		{
			return DefaultSiegeEngineTypes.Ladder;
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000C19CC File Offset: 0x000BFBCC
		protected internal override void OnInit()
		{
			base.OnInit();
			this._tickOccasionallyTimer = new Timer(0f, 0.2f + MBRandom.RandomFloat * 0.05f, true);
			this._aiBarriers = base.Scene.FindEntitiesWithTag(this.BarrierTagToRemove).ToList<GameEntity>();
			if (this.IndestructibleMerlonsTag != string.Empty)
			{
				foreach (WeakGameEntity weakGameEntity in base.Scene.FindWeakEntitiesWithTag(this.IndestructibleMerlonsTag))
				{
					DestructableComponent firstScriptOfType = weakGameEntity.GetFirstScriptOfType<DestructableComponent>();
					firstScriptOfType.SetDisabled(false);
					firstScriptOfType.CanBeDestroyedInitially = false;
				}
			}
			this._attackerStandingPoints = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.AttackerTag);
			this._pushingWithForkStandingPoint = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.DefenderTag).FirstOrDefault<StandingPointWithWeaponRequirement>();
			this._pushingWithForkStandingPoint.AddComponent(new DropExtraWeaponOnStopUsageComponent());
			this._forkPickUpStandingPoint = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.AmmoPickUpTag).FirstOrDefault<StandingPointWithWeaponRequirement>();
			StandingPointWithWeaponRequirement forkPickUpStandingPoint = this._forkPickUpStandingPoint;
			if (forkPickUpStandingPoint != null)
			{
				forkPickUpStandingPoint.SetUsingBattleSide(BattleSideEnum.Defender);
			}
			this._ladderParticleObject = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("particles").FirstOrDefault<SynchedMissionObject>();
			this._forkEntity = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("push_fork").FirstOrDefault<SynchedMissionObject>();
			if (base.StandingPoints != null)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					if (!standingPoint.GameEntity.HasTag(this.AmmoPickUpTag))
					{
						standingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
						standingPoint.IsDeactivated = true;
					}
				}
			}
			this._forkItem = Game.Current.ObjectManager.GetObject<ItemObject>(this.PushForkItemID);
			this._pushingWithForkStandingPoint.InitRequiredWeapon(this._forkItem);
			this._forkPickUpStandingPoint.InitGivenWeapon(this._forkItem);
			WeakGameEntity weakGameEntity2 = base.GameEntity.CollectChildrenEntitiesWithTag(this.upStateEntityTag)[0];
			List<SynchedMissionObject> list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.downStateEntityTag);
			this._ladderObject = list[0];
			this._ladderSkeleton = this._ladderObject.GameEntity.Skeleton;
			list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.BodyTag);
			this._ladderBodyObject = list[0];
			list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.CollisionBodyTag);
			this._ladderCollisionBodyObject = list[0];
			this._ladderDownFrame = this._ladderObject.GameEntity.GetFrame();
			this._turningAngle = this._downStateRotationRadian - this._ladderDownFrame.rotation.GetEulerAngles().x;
			this._ladderDownFrame.rotation.RotateAboutSide(this._turningAngle);
			this._ladderObject.GameEntity.SetFrame(ref this._ladderDownFrame, true);
			MatrixFrame frame = weakGameEntity2.GetFrame();
			frame.rotation = Mat3.Identity;
			frame.rotation.RotateAboutSide(this._upStateRotationRadian);
			this._ladderUpFrame = frame;
			this._ladderUpFrame = this._ladderObject.GameEntity.Parent.GetFrame().TransformToLocal(this._ladderUpFrame);
			this._ladderInitialGlobalFrame = this._ladderObject.GameEntity.GetGlobalFrame();
			this._attackerStandingPointLocalIKFrames = new MatrixFrame[this._attackerStandingPoints.Count];
			MatrixFrame frame2 = this._ladderObject.GameEntity.Parent.GetFrame();
			MatrixFrame matrixFrame = frame2;
			matrixFrame.rotation.RotateAboutForward(this._turningAngle);
			this.State = this.initialState;
			for (int i = 0; i < this._attackerStandingPoints.Count; i++)
			{
				MatrixFrame matrixFrame2 = this._attackerStandingPoints[i].GameEntity.GetFrame();
				matrixFrame2 = matrixFrame.TransformToParent(matrixFrame2);
				matrixFrame2 = frame2.TransformToLocal(matrixFrame2);
				this._attackerStandingPoints[i].GameEntity.SetFrame(ref matrixFrame2, true);
				this._attackerStandingPointLocalIKFrames[i] = this._attackerStandingPoints[i].GameEntity.GetGlobalFrame().TransformToLocal(this._ladderInitialGlobalFrame);
				this._attackerStandingPoints[i].AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
			}
			this.CalculateNavigationAndPhysics();
			this.InitialWaitPosition = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag(this.InitialWaitPositionTag));
			foreach (WeakGameEntity weakGameEntity3 in base.Scene.FindWeakEntitiesWithTag(this._targetWallSegmentTag))
			{
				WallSegment firstScriptOfType2 = weakGameEntity3.GetFirstScriptOfType<WallSegment>();
				if (firstScriptOfType2 != null)
				{
					this._targetWallSegment = firstScriptOfType2;
					this._targetWallSegment.AttackerSiegeWeapon = this;
					break;
				}
			}
			string sideTag = this._sideTag;
			if (!(sideTag == "left"))
			{
				if (!(sideTag == "middle"))
				{
					if (!(sideTag == "right"))
					{
						this.WeaponSide = FormationAI.BehaviorSide.Middle;
					}
					else
					{
						this.WeaponSide = FormationAI.BehaviorSide.Right;
					}
				}
				else
				{
					this.WeaponSide = FormationAI.BehaviorSide.Middle;
				}
			}
			else
			{
				this.WeaponSide = FormationAI.BehaviorSide.Left;
			}
			base.SetForcedUse(false);
			LadderQueueManager[] array = base.GameEntity.GetScriptComponents<LadderQueueManager>().ToArray<LadderQueueManager>();
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			MatrixFrame globalFrame2 = this._ladderObject.GameEntity.GetGlobalFrame();
			MatrixFrame matrixFrame3 = globalFrame.TransformToLocal(globalFrame2);
			int num = 0;
			int num2 = 1;
			for (int j = base.GameEntity.Name.Length - 1; j >= 0; j--)
			{
				if (char.IsDigit(base.GameEntity.Name[j]))
				{
					num += (int)(base.GameEntity.Name[j] - '0') * num2;
					num2 *= 10;
				}
				else if (num > 0)
				{
					break;
				}
			}
			if (array.Length != 0)
			{
				this._queueManagerForAttackers = array[0];
				this._queueManagerForAttackers.Initialize(this.OnWallNavMeshId, matrixFrame3, -matrixFrame3.rotation.f, BattleSideEnum.Attacker, 3, 2.3561945f, 2f, 0.8f, 6f, 5f, false, 0.8f, (float)num, 5f, false, -2, -2, num, 2);
			}
			if (array.Length > 1 && this._pushingWithForkStandingPoint != null)
			{
				this._queueManagerForDefenders = array[1];
				MatrixFrame matrixFrame4 = this._pushingWithForkStandingPoint.GameEntity.GetGlobalFrame();
				matrixFrame4.rotation.RotateAboutSide(1.5707964f);
				matrixFrame4.origin -= matrixFrame4.rotation.u;
				globalFrame2 = base.GameEntity.GetGlobalFrame();
				matrixFrame4 = globalFrame2.TransformToLocal(matrixFrame4);
				this._queueManagerForDefenders.Initialize(this.OnWallNavMeshId, matrixFrame4, matrixFrame3.rotation.f, BattleSideEnum.Defender, 1, 2.8274333f, 0.5f, 0.8f, 6f, 5f, true, 0.8f, float.MaxValue, 5f, false, -2, -2, 0, 0);
			}
			base.GameEntity.Scene.MarkFacesWithIdAsLadder(this.OnWallNavMeshId, true);
			this.EnemyRangeToStopUsing = 0f;
			this._idleAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.IdleAnimation);
			this._raiseAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.RaiseAnimation);
			this._raiseAnimationWithoutRootBoneIndex = MBAnimation.GetAnimationIndexWithName(this.RaiseAnimationWithoutRootBone);
			this._pushBackAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.PushBackAnimation);
			this._pushBackAnimationWithoutRootBoneIndex = MBAnimation.GetAnimationIndexWithName(this.PushBackAnimationWithoutRootBone);
			this._trembleWallHeavyAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.TrembleWallHeavyAnimation);
			this._trembleWallLightAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.TrembleWallLightAnimation);
			this._trembleGroundAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.TrembleGroundAnimation);
			this.SetUpStateVisibility(false);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			bool flag = false;
			foreach (WeakGameEntity gameEntity in this._ladderObject.GameEntity.GetEntityAndChildren())
			{
				PhysicsShape bodyShape = gameEntity.GetBodyShape();
				if (bodyShape != null)
				{
					PhysicsShape.AddPreloadQueueWithName(bodyShape.GetName(), gameEntity.GetGlobalScale());
					flag = true;
				}
			}
			if (flag)
			{
				PhysicsShape.ProcessPreloadQueue();
			}
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000C229C File Offset: 0x000C049C
		private float GetCurrentLadderAngularSpeed(int animationIndex)
		{
			float animationParameterAtChannel = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
			MatrixFrame boneEntitialFrameWithIndex = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
			if (animationParameterAtChannel <= 0.01f)
			{
				return 0f;
			}
			this._ladderSkeleton.SetAnimationParameterAtChannel(0, animationParameterAtChannel - 0.01f);
			this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, this._ladderObject.GameEntity.GetGlobalFrame(), false);
			MatrixFrame boneEntitialFrameWithIndex2 = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
			Vec2 vec = new Vec2(boneEntitialFrameWithIndex.rotation.f.y, boneEntitialFrameWithIndex.rotation.f.z);
			Vec2 vec2 = new Vec2(boneEntitialFrameWithIndex2.rotation.f.y, boneEntitialFrameWithIndex2.rotation.f.z);
			return (vec.RotationInRadians - vec2.RotationInRadians) / (MBAnimation.GetAnimationDuration(animationIndex) * 0.01f);
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000C2380 File Offset: 0x000C0580
		private void OnLadderStateChange()
		{
			WeakGameEntity gameEntity = this._ladderObject.GameEntity;
			if (this.State != SiegeLadder.LadderState.OnWall)
			{
				this.SetVisibilityOfAIBarriers(true);
			}
			switch (this.State)
			{
			case SiegeLadder.LadderState.OnLand:
				this._animationState = SiegeLadder.LadderAnimationState.Static;
				return;
			case SiegeLadder.LadderState.FallToLand:
				if (this._ladderSkeleton.GetAnimationIndexAtChannel(0) != this._trembleGroundAnimationIndex)
				{
					gameEntity.SetFrame(ref this._ladderDownFrame, true);
					this._ladderSkeleton.SetAnimationAtChannel(this._trembleGroundAnimationIndex, 0, 1f, -1f, 0f);
					this._animationState = SiegeLadder.LadderAnimationState.Static;
				}
				if (!GameNetwork.IsClientOrReplay)
				{
					this.State = SiegeLadder.LadderState.OnLand;
					return;
				}
				break;
			case SiegeLadder.LadderState.BeingRaised:
			case SiegeLadder.LadderState.BeingPushedBack:
				break;
			case SiegeLadder.LadderState.BeingRaisedStartFromGround:
			{
				this._animationState = SiegeLadder.LadderAnimationState.Animated;
				MatrixFrame frame = gameEntity.GetFrame();
				frame.rotation.RotateAboutSide(-1.5707964f);
				gameEntity.SetFrame(ref frame, true);
				this._ladderSkeleton.SetAnimationAtChannel(this._raiseAnimationIndex, 0, 1f, -1f, 0f);
				this._ladderSkeleton.ForceUpdateBoneFrames();
				this._lastDotProductOfAnimationAndTargetRotation = -1000f;
				if (!GameNetwork.IsClientOrReplay)
				{
					this._currentActionAgentCount = 1;
					this.State = SiegeLadder.LadderState.BeingRaised;
					return;
				}
				break;
			}
			case SiegeLadder.LadderState.BeingRaisedStopped:
			{
				this._animationState = SiegeLadder.LadderAnimationState.PhysicallyDynamic;
				MatrixFrame matrixFrame = gameEntity.GetGlobalFrame();
				MatrixFrame matrixFrame2 = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
				MatrixFrame matrixFrame3 = matrixFrame.TransformToParent(matrixFrame2);
				matrixFrame3.rotation.RotateAboutForward(1.5707964f);
				this._fallAngularSpeed = this.GetCurrentLadderAngularSpeed(this._raiseAnimationIndex);
				float animationParameterAtChannel = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
				gameEntity.SetGlobalFrame(matrixFrame3, true);
				this._ladderSkeleton.SetAnimationAtChannel(this._raiseAnimationWithoutRootBoneIndex, 0, 1f, -1f, 0f);
				this._ladderSkeleton.SetAnimationParameterAtChannel(0, animationParameterAtChannel);
				this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, gameEntity.GetGlobalFrame(), false);
				this._ladderSkeleton.SetAnimationAtChannel(this._idleAnimationIndex, 0, 1f, -1f, 0f);
				this._ladderObject.SetLocalPositionSmoothStep(ref this._ladderDownFrame.origin);
				if (!GameNetwork.IsClientOrReplay)
				{
					this.State = SiegeLadder.LadderState.BeingPushedBack;
					return;
				}
				break;
			}
			case SiegeLadder.LadderState.OnWall:
				this._animationState = SiegeLadder.LadderAnimationState.Static;
				this.SetVisibilityOfAIBarriers(false);
				return;
			case SiegeLadder.LadderState.FallToWall:
				if (GameNetwork.IsClientOrReplay)
				{
					int animationIndexAtChannel = this._ladderSkeleton.GetAnimationIndexAtChannel(0);
					if (animationIndexAtChannel != this._trembleWallHeavyAnimationIndex && animationIndexAtChannel != this._trembleWallLightAnimationIndex)
					{
						gameEntity.SetFrame(ref this._ladderUpFrame, true);
						this._ladderSkeleton.SetAnimationAtChannel((this._fallAngularSpeed < -0.5f) ? this._trembleWallHeavyAnimationIndex : this._trembleWallLightAnimationIndex, 0, 1f, -1f, 0f);
						this._animationState = SiegeLadder.LadderAnimationState.Static;
						return;
					}
				}
				else
				{
					this.State = SiegeLadder.LadderState.OnWall;
					SynchedMissionObject ladderParticleObject = this._ladderParticleObject;
					if (ladderParticleObject == null)
					{
						return;
					}
					ladderParticleObject.BurstParticlesSynched(false);
					return;
				}
				break;
			case SiegeLadder.LadderState.BeingPushedBackStartFromWall:
				this._animationState = SiegeLadder.LadderAnimationState.Animated;
				this._ladderSkeleton.SetAnimationAtChannel(this._pushBackAnimationIndex, 0, 1f, -1f, 0f);
				this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, gameEntity.GetGlobalFrame(), false);
				this._lastDotProductOfAnimationAndTargetRotation = -1000f;
				if (!GameNetwork.IsClientOrReplay)
				{
					this._currentActionAgentCount = 1;
					this.State = SiegeLadder.LadderState.BeingPushedBack;
					return;
				}
				break;
			case SiegeLadder.LadderState.BeingPushedBackStopped:
			{
				this._animationState = SiegeLadder.LadderAnimationState.PhysicallyDynamic;
				MatrixFrame matrixFrame2 = gameEntity.GetGlobalFrame();
				MatrixFrame matrixFrame = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
				MatrixFrame matrixFrame4 = matrixFrame2.TransformToParent(matrixFrame);
				matrixFrame4.rotation.RotateAboutForward(1.5707964f);
				this._fallAngularSpeed = this.GetCurrentLadderAngularSpeed(this._pushBackAnimationIndex);
				float animationParameterAtChannel2 = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
				gameEntity.SetGlobalFrame(matrixFrame4, true);
				this._ladderSkeleton.SetAnimationAtChannel(this._pushBackAnimationWithoutRootBoneIndex, 0, 1f, -1f, 0f);
				this._ladderSkeleton.SetAnimationParameterAtChannel(0, animationParameterAtChannel2);
				this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, gameEntity.GetGlobalFrame(), false);
				this._ladderSkeleton.SetAnimationAtChannel(this._idleAnimationIndex, 0, 1f, -1f, 0f);
				this._ladderObject.SetLocalPositionSmoothStep(ref this._ladderUpFrame.origin);
				if (!GameNetwork.IsClientOrReplay)
				{
					this.State = SiegeLadder.LadderState.BeingRaised;
				}
				this._ladderSkeleton.ForceUpdateBoneFrames();
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000C27B0 File Offset: 0x000C09B0
		private void SetVisibilityOfAIBarriers(bool visibility)
		{
			foreach (GameEntity gameEntity in this._aiBarriers)
			{
				gameEntity.SetVisibilityExcludeParents(visibility);
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x000C2804 File Offset: 0x000C0A04
		public int OverTheWallNavMeshID
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x000C2808 File Offset: 0x000C0A08
		public override OrderType GetOrder(BattleSideEnum side)
		{
			if (side != BattleSideEnum.Attacker)
			{
				return OrderType.Move;
			}
			return base.GetOrder(side);
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x000C2817 File Offset: 0x000C0A17
		// (set) Token: 0x060030A7 RID: 12455 RVA: 0x000C2820 File Offset: 0x000C0A20
		public SiegeLadder.LadderState State
		{
			get
			{
				return this._state;
			}
			set
			{
				if (this._state != value)
				{
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SetSiegeLadderState(base.Id, value));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
					}
					this._state = value;
					this.OnLadderStateChange();
					this.CalculateNavigationAndPhysics();
				}
			}
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x000C2870 File Offset: 0x000C0A70
		private void CalculateNavigationAndPhysics()
		{
			if (!GameNetwork.IsClientOrReplay)
			{
				bool flag = this._isNavigationMeshDisabled ? (this.State != SiegeLadder.LadderState.FallToWall && this.State != SiegeLadder.LadderState.OnWall) : (this.State == SiegeLadder.LadderState.OnLand || this.State == SiegeLadder.LadderState.FallToLand);
				if (this._isNavigationMeshDisabled != flag)
				{
					this._isNavigationMeshDisabled = flag;
					this.SetAbilityOfFaces(!this._isNavigationMeshDisabled);
				}
			}
			bool flag2 = (this.State == SiegeLadder.LadderState.BeingRaisedStartFromGround || this.State == SiegeLadder.LadderState.BeingRaised) && this._animationState != SiegeLadder.LadderAnimationState.PhysicallyDynamic;
			bool flag3 = true;
			if (this._isLadderPhysicsDisabled != flag2)
			{
				this._isLadderPhysicsDisabled = flag2;
				this._ladderBodyObject.GameEntity.SetVisibilityExcludeParents(!this._isLadderPhysicsDisabled);
			}
			if (!flag2)
			{
				MatrixFrame globalFrame = this._ladderObject.GameEntity.GetGlobalFrame();
				MatrixFrame boneEntitialFrameWithIndex = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
				MatrixFrame matrixFrame = globalFrame.TransformToParent(boneEntitialFrameWithIndex);
				matrixFrame.rotation.RotateAboutForward(1.5707964f);
				this._ladderBodyObject.GameEntity.SetGlobalFrame(matrixFrame, true);
				flag3 = (this.State != SiegeLadder.LadderState.BeingPushedBack || matrixFrame.rotation.f.z < 0f);
				if (!flag3)
				{
					float y = MathF.Min(2.01f - matrixFrame.rotation.u.z * 2f, 1f);
					Vec3 vec = new Vec3(1f, y, 1f, -1f);
					matrixFrame.rotation.ApplyScaleLocal(vec);
					this._ladderCollisionBodyObject.GameEntity.SetGlobalFrame(matrixFrame, true);
				}
			}
			if (this._isLadderCollisionPhysicsDisabled != flag3)
			{
				this._isLadderCollisionPhysicsDisabled = flag3;
				this._ladderCollisionBodyObject.GameEntity.SetVisibilityExcludeParents(!this._isLadderCollisionPhysicsDisabled);
			}
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000C2A3E File Offset: 0x000C0C3E
		public bool HasCompletedAction()
		{
			return this.State == SiegeLadder.LadderState.OnWall;
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x000C2A4C File Offset: 0x000C0C4C
		private ActionIndexCache GetActionCodeToUseForStandingPoint(StandingPoint standingPoint)
		{
			WeakGameEntity gameEntity = standingPoint.GameEntity;
			if (!gameEntity.HasTag(this.RightStandingPointTag))
			{
				if (!gameEntity.HasTag(this.FrontStandingPointTag))
				{
					return ActionIndexCache.act_usage_ladder_lift_from_left_2_start;
				}
				return ActionIndexCache.act_usage_ladder_lift_from_left_1_start;
			}
			else
			{
				if (!gameEntity.HasTag(this.FrontStandingPointTag))
				{
					return ActionIndexCache.act_usage_ladder_lift_from_right_2_start;
				}
				return ActionIndexCache.act_usage_ladder_lift_from_right_1_start;
			}
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x000C2AA4 File Offset: 0x000C0CA4
		public override bool IsDisabledForBattleSide(BattleSideEnum sideEnum)
		{
			if (sideEnum == BattleSideEnum.Attacker)
			{
				return this.State == SiegeLadder.LadderState.FallToLand || this.State == SiegeLadder.LadderState.FallToWall || this.State == SiegeLadder.LadderState.OnWall || (this.State == SiegeLadder.LadderState.BeingPushedBack && this._animationState != SiegeLadder.LadderAnimationState.PhysicallyDynamic) || this.State == SiegeLadder.LadderState.BeingPushedBackStartFromWall || this.State == SiegeLadder.LadderState.BeingPushedBackStopped;
			}
			return this.State == SiegeLadder.LadderState.OnLand || this.State == SiegeLadder.LadderState.FallToLand || this.State == SiegeLadder.LadderState.BeingRaised || this.State == SiegeLadder.LadderState.BeingRaisedStartFromGround || this.State == SiegeLadder.LadderState.FallToWall;
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x000C2B28 File Offset: 0x000C0D28
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Attacker)
			{
				return base.GetDetachmentWeightAux(side);
			}
			if (this.IsDisabledForBattleSideAI(side))
			{
				return float.MinValue;
			}
			this.UsableStandingPoints.Clear();
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < base.StandingPoints.Count; i++)
			{
				StandingPoint standingPoint = base.StandingPoints[i];
				if (standingPoint.IsUsableBySide(side) && (standingPoint != this._forkPickUpStandingPoint || this._pushingWithForkStandingPoint.IsUsableBySide(side)))
				{
					if (!standingPoint.HasAIMovingTo)
					{
						if (!flag2)
						{
							this.UsableStandingPoints.Clear();
						}
						flag2 = true;
					}
					else if (flag2 || standingPoint.MovingAgent.Formation.Team.Side != side)
					{
						goto IL_A4;
					}
					flag = true;
					this.UsableStandingPoints.Add(new ValueTuple<int, StandingPoint>(i, standingPoint));
				}
				IL_A4:;
			}
			this.AreUsableStandingPointsVacant = flag2;
			if (!flag)
			{
				return float.MinValue;
			}
			if (flag2)
			{
				return 1f;
			}
			if (!base.IsDetachmentRecentlyEvaluated)
			{
				return 0.1f;
			}
			return 0.01f;
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x000C2C1A File Offset: 0x000C0E1A
		public bool HoldLadders
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x000C2C1D File Offset: 0x000C0E1D
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x000C2C29 File Offset: 0x000C0E29
		public bool SendLadders
		{
			get
			{
				return this.State > SiegeLadder.LadderState.OnLand;
			}
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x000C2C34 File Offset: 0x000C0E34
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._tickOccasionallyTimer.Check(Mission.Current.CurrentTime))
			{
				this.TickRare();
			}
			if (!GameNetwork.IsClientOrReplay && this._forkReappearingTimer != null && this._forkReappearingTimer.Check(Mission.Current.CurrentTime))
			{
				this._forkPickUpStandingPoint.SetIsDeactivatedSynched(false);
				this._forkEntity.SetVisibleSynched(true, false);
			}
			int num = 0;
			int num2 = 0;
			WeakGameEntity gameEntity = this._ladderObject.GameEntity;
			if (!GameNetwork.IsClientOrReplay)
			{
				if (this._queueManagerForAttackers != null)
				{
					if (this._queueManagerForAttackers.IsDeactivated)
					{
						if (this.State == SiegeLadder.LadderState.OnWall)
						{
							this._queueManagerForAttackers.Activate();
						}
					}
					else if (this.State == SiegeLadder.LadderState.OnLand)
					{
						this._queueManagerForAttackers.Deactivate();
					}
				}
				if (this._queueManagerForDefenders != null && this._queueManagerForDefenders.IsDeactivated != (this.State != SiegeLadder.LadderState.OnWall))
				{
					if (this.State != SiegeLadder.LadderState.OnWall)
					{
						this._queueManagerForDefenders.DeactivateImmediate();
					}
					else
					{
						this._queueManagerForDefenders.Activate();
					}
				}
				int animationIndexAtChannel = this._ladderSkeleton.GetAnimationIndexAtChannel(0);
				bool flag = false;
				if (animationIndexAtChannel >= 0)
				{
					flag = (animationIndexAtChannel == this._trembleGroundAnimationIndex || animationIndexAtChannel == this._trembleWallHeavyAnimationIndex || animationIndexAtChannel == this._trembleWallLightAnimationIndex);
					if (flag)
					{
						flag = (this._ladderSkeleton.GetAnimationParameterAtChannel(0) < 1f);
					}
				}
				num += ((this._pushingWithForkStandingPoint.HasUser && !this._pushingWithForkStandingPoint.UserAgent.IsInBeingStruckAction) ? 1 : 0);
				foreach (StandingPoint standingPoint in this._attackerStandingPoints)
				{
					if (standingPoint.HasUser && !standingPoint.UserAgent.IsInBeingStruckAction)
					{
						num2++;
					}
				}
				foreach (StandingPoint standingPoint2 in base.StandingPoints)
				{
					WeakGameEntity gameEntity2 = standingPoint2.GameEntity;
					if (!gameEntity2.HasTag(this.AmmoPickUpTag))
					{
						bool flag2 = false;
						if ((!standingPoint2.HasUser || standingPoint2.UserAgent.IsInBeingStruckAction) && this.State == SiegeLadder.LadderState.BeingRaised && gameEntity2.HasTag(this.AttackerTag))
						{
							float animationParameterAtChannel = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
							float animationDuration = MBAnimation.GetAnimationDuration(this._ladderSkeleton.GetAnimationIndexAtChannel(0));
							ActionIndexCache actionCodeToUseForStandingPoint = this.GetActionCodeToUseForStandingPoint(standingPoint2);
							int animationIndexOfAction = MBActionSet.GetAnimationIndexOfAction(MBGlobals.GetActionSetWithSuffix(Game.Current.DefaultMonster, false, "_warrior"), actionCodeToUseForStandingPoint);
							flag2 = (animationParameterAtChannel * animationDuration / MathF.Max(MBAnimation.GetAnimationDuration(animationIndexOfAction), 0.01f) > 0.98f);
						}
						if (gameEntity2.HasTag(this.DefenderTag) && !this.CanLadderBePushed())
						{
							Agent userAgent = standingPoint2.UserAgent;
							if (userAgent != null)
							{
								userAgent.SetActionChannel(0, ActionIndexCache.act_usage_ladder_push_back_stopped, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							}
						}
						standingPoint2.SetIsDeactivatedSynched(flag2 || this.State == SiegeLadder.LadderState.BeingPushedBackStopped || (gameEntity2.HasTag(this.AttackerTag) && (this.State == SiegeLadder.LadderState.OnWall || this.State == SiegeLadder.LadderState.FallToWall || (this.State == SiegeLadder.LadderState.BeingPushedBack && this._animationState != SiegeLadder.LadderAnimationState.PhysicallyDynamic) || this.State == SiegeLadder.LadderState.BeingPushedBackStartFromWall)) || (gameEntity2.HasTag(this.DefenderTag) && (this.State == SiegeLadder.LadderState.OnLand || this._animationState == SiegeLadder.LadderAnimationState.PhysicallyDynamic || this.State == SiegeLadder.LadderState.BeingRaisedStopped || flag || this.State == SiegeLadder.LadderState.FallToLand || this.State == SiegeLadder.LadderState.BeingRaised || this.State == SiegeLadder.LadderState.BeingRaisedStartFromGround || !this.CanLadderBePushed())));
						num = ((this._pushingWithForkStandingPoint.HasUser && !this._pushingWithForkStandingPoint.UserAgent.IsInBeingStruckAction) ? 1 : 0);
					}
				}
				if (this._forkPickUpStandingPoint.HasUser)
				{
					Agent userAgent2 = this._forkPickUpStandingPoint.UserAgent;
					ActionIndexCache currentAction = userAgent2.GetCurrentAction(1);
					if (!(currentAction == ActionIndexCache.act_usage_ladder_pick_up_fork_begin))
					{
						if (currentAction == ActionIndexCache.act_usage_ladder_pick_up_fork_end)
						{
							MissionWeapon missionWeapon = new MissionWeapon(this._forkItem, null, null);
							userAgent2.EquipWeaponToExtraSlotAndWield(ref missionWeapon);
							this._forkPickUpStandingPoint.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							this._forkPickUpStandingPoint.SetIsDeactivatedSynched(true);
							this._forkEntity.SetVisibleSynched(false, false);
							this._forkReappearingTimer = new Timer(Mission.Current.CurrentTime, this._forkReappearingDelay, true);
							if (userAgent2.IsAIControlled)
							{
								StandingPoint suitableStandingPointFor = this.GetSuitableStandingPointFor(userAgent2.Team.Side, userAgent2, null, null);
								if (suitableStandingPointFor != null)
								{
									((IDetachment)this).AddAgent(userAgent2, -1, Agent.AIScriptedFrameFlags.None);
									if (userAgent2.Formation != null)
									{
										userAgent2.Formation.DetachUnit(userAgent2, ((IDetachment)this).IsLoose);
										userAgent2.Detachment = this;
										userAgent2.SetDetachmentWeight(this.GetWeightOfStandingPoint(suitableStandingPointFor));
									}
								}
							}
						}
						else if (!this._forkPickUpStandingPoint.UserAgent.SetActionChannel(1, ActionIndexCache.act_usage_ladder_pick_up_fork_begin, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
						{
							this._forkPickUpStandingPoint.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
				}
				else if (this._forkPickUpStandingPoint.HasAIMovingTo)
				{
					Agent movingAgent = this._forkPickUpStandingPoint.MovingAgent;
					if (movingAgent.Team != null && !this._pushingWithForkStandingPoint.IsUsableBySide(movingAgent.Team.Side))
					{
						movingAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
			}
			switch (this.State)
			{
			case SiegeLadder.LadderState.OnLand:
			case SiegeLadder.LadderState.FallToLand:
				if (!GameNetwork.IsClientOrReplay && num2 > 0)
				{
					this.State = SiegeLadder.LadderState.BeingRaisedStartFromGround;
				}
				break;
			case SiegeLadder.LadderState.BeingRaised:
			case SiegeLadder.LadderState.BeingRaisedStartFromGround:
			case SiegeLadder.LadderState.BeingPushedBackStopped:
				if (this._animationState == SiegeLadder.LadderAnimationState.Animated)
				{
					float animationParameterAtChannel2 = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
					float animationDuration2 = MBAnimation.GetAnimationDuration(this._ladderSkeleton.GetAnimationIndexAtChannel(0));
					foreach (StandingPoint standingPoint3 in this._attackerStandingPoints)
					{
						if (standingPoint3.HasUser)
						{
							MBActionSet actionSet = standingPoint3.UserAgent.ActionSet;
							ActionIndexCache actionCodeToUseForStandingPoint2 = this.GetActionCodeToUseForStandingPoint(standingPoint3);
							ActionIndexCache currentAction2 = standingPoint3.UserAgent.GetCurrentAction(1);
							if (currentAction2 == actionCodeToUseForStandingPoint2)
							{
								int animationIndexOfAction2 = MBActionSet.GetAnimationIndexOfAction(actionSet, actionCodeToUseForStandingPoint2);
								float progress = MBMath.ClampFloat(animationParameterAtChannel2 * animationDuration2 / MathF.Max(MBAnimation.GetAnimationDuration(animationIndexOfAction2), 0.01f), 0f, 1f);
								standingPoint3.UserAgent.SetCurrentActionProgress(1, progress);
							}
							else if (MBAnimation.GetActionType(currentAction2) == Agent.ActionCodeType.LadderRaiseEnd)
							{
								float animationDuration3 = MBAnimation.GetAnimationDuration(MBActionSet.GetAnimationIndexOfAction(actionSet, currentAction2));
								float num3 = animationDuration2 - animationDuration3;
								float progress2 = MBMath.ClampFloat((animationParameterAtChannel2 * animationDuration2 - num3) / MathF.Max(animationDuration3, 0.01f), 0f, 1f);
								standingPoint3.UserAgent.SetCurrentActionProgress(1, progress2);
							}
						}
					}
					bool flag3 = false;
					if (!GameNetwork.IsClientOrReplay)
					{
						if (num2 > 0)
						{
							if (num2 != this._currentActionAgentCount)
							{
								this._currentActionAgentCount = num2;
								float animationSpeed = MathF.Sqrt((float)this._currentActionAgentCount);
								float animationParameterAtChannel3 = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
								this._ladderObject.SetAnimationAtChannelSynched(this._raiseAnimationIndex, 0, animationSpeed);
								if (animationParameterAtChannel3 > 0f)
								{
									this._ladderObject.SetAnimationChannelParameterSynched(0, animationParameterAtChannel3);
								}
							}
							using (List<StandingPoint>.Enumerator enumerator = this._attackerStandingPoints.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									StandingPoint standingPoint4 = enumerator.Current;
									if (standingPoint4.HasUser)
									{
										ActionIndexCache actionCodeToUseForStandingPoint3 = this.GetActionCodeToUseForStandingPoint(standingPoint4);
										Agent userAgent3 = standingPoint4.UserAgent;
										ActionIndexCache currentAction3 = userAgent3.GetCurrentAction(1);
										if (currentAction3 != actionCodeToUseForStandingPoint3 && MBAnimation.GetActionType(currentAction3) != Agent.ActionCodeType.LadderRaiseEnd)
										{
											if (!userAgent3.SetActionChannel(1, actionCodeToUseForStandingPoint3, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && !userAgent3.IsAIControlled)
											{
												userAgent3.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
											}
										}
										else if (MBAnimation.GetActionType(currentAction3) == Agent.ActionCodeType.LadderRaiseEnd)
										{
											standingPoint4.UserAgent.ClearTargetFrame();
										}
									}
								}
								goto IL_87C;
							}
						}
						this.State = SiegeLadder.LadderState.BeingRaisedStopped;
						flag3 = true;
					}
					IL_87C:
					if (!flag3)
					{
						MatrixFrame matrixFrame = gameEntity.GetGlobalFrame();
						MatrixFrame matrixFrame2 = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
						MatrixFrame matrixFrame3 = matrixFrame.TransformToParent(matrixFrame2);
						matrixFrame3.rotation.RotateAboutForward(1.5707964f);
						if ((animationParameterAtChannel2 > 0.9f && animationParameterAtChannel2 != 1f) || matrixFrame3.rotation.f.z <= 0.2f)
						{
							this._animationState = SiegeLadder.LadderAnimationState.PhysicallyDynamic;
							this._fallAngularSpeed = this.GetCurrentLadderAngularSpeed(this._raiseAnimationIndex);
							gameEntity.SetGlobalFrame(matrixFrame3, true);
							this._ladderSkeleton.SetAnimationAtChannel(this._raiseAnimationWithoutRootBoneIndex, 0, 1f, -1f, 0f);
							this._ladderSkeleton.SetAnimationParameterAtChannel(0, animationParameterAtChannel2);
							this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, gameEntity.GetGlobalFrame(), false);
							this._ladderSkeleton.SetAnimationAtChannel(this._idleAnimationIndex, 0, 1f, -1f, 0f);
							this._ladderObject.SetLocalPositionSmoothStep(ref this._ladderUpFrame.origin);
						}
					}
				}
				else if (this._animationState == SiegeLadder.LadderAnimationState.PhysicallyDynamic)
				{
					MatrixFrame frame = gameEntity.GetFrame();
					frame.rotation.RotateAboutSide(this._fallAngularSpeed * dt);
					gameEntity.SetFrame(ref frame, true);
					MatrixFrame matrixFrame2 = gameEntity.GetFrame();
					MatrixFrame matrixFrame = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
					MatrixFrame matrixFrame4 = matrixFrame2.TransformToParent(matrixFrame);
					float num4 = Vec3.DotProduct(matrixFrame4.rotation.f, this._ladderUpFrame.rotation.f);
					if (this._fallAngularSpeed < 0f && num4 > 0.95f && num4 < this._lastDotProductOfAnimationAndTargetRotation)
					{
						gameEntity.SetFrame(ref this._ladderUpFrame, true);
						this._ladderSkeleton.SetAnimationParameterAtChannel(0, 0f);
						this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, gameEntity.GetGlobalFrame(), false);
						this._animationState = SiegeLadder.LadderAnimationState.Static;
						this._ladderSkeleton.SetAnimationAtChannel((this._fallAngularSpeed < -0.5f) ? this._trembleWallHeavyAnimationIndex : this._trembleWallLightAnimationIndex, 0, 1f, -1f, 0f);
						if (!GameNetwork.IsClientOrReplay)
						{
							this.State = SiegeLadder.LadderState.FallToWall;
						}
					}
					this._fallAngularSpeed -= dt * 2f * MathF.Max(0.3f, 1f - matrixFrame4.rotation.u.z);
					this._lastDotProductOfAnimationAndTargetRotation = num4;
				}
				break;
			case SiegeLadder.LadderState.BeingRaisedStopped:
			case SiegeLadder.LadderState.BeingPushedBack:
			case SiegeLadder.LadderState.BeingPushedBackStartFromWall:
				if (this._animationState == SiegeLadder.LadderAnimationState.Animated)
				{
					float animationParameterAtChannel4 = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
					if (this._pushingWithForkStandingPoint.HasUser && this._pushingWithForkStandingPoint.UserAgent.GetCurrentAction(1) == ActionIndexCache.act_usage_ladder_push_back)
					{
						this._pushingWithForkStandingPoint.UserAgent.SetCurrentActionProgress(1, animationParameterAtChannel4);
					}
					bool flag4 = false;
					if (!GameNetwork.IsClientOrReplay)
					{
						if (num > 0)
						{
							if (num != this._currentActionAgentCount)
							{
								this._currentActionAgentCount = num;
								float animationSpeed2 = MathF.Sqrt((float)this._currentActionAgentCount);
								float animationParameterAtChannel5 = this._ladderSkeleton.GetAnimationParameterAtChannel(0);
								this._ladderObject.SetAnimationAtChannelSynched(this.PushBackAnimation, 0, animationSpeed2);
								if (animationParameterAtChannel5 > 0f)
								{
									this._ladderObject.SetAnimationChannelParameterSynched(0, animationParameterAtChannel5);
								}
							}
							if (this._pushingWithForkStandingPoint.HasUser)
							{
								Agent userAgent4 = this._pushingWithForkStandingPoint.UserAgent;
								if (userAgent4.GetCurrentAction(1) != ActionIndexCache.act_usage_ladder_push_back && animationParameterAtChannel4 < 1f && !userAgent4.SetActionChannel(1, ActionIndexCache.act_usage_ladder_push_back, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && !userAgent4.IsAIControlled)
								{
									userAgent4.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
						}
						else
						{
							this.State = SiegeLadder.LadderState.BeingPushedBackStopped;
							flag4 = true;
						}
					}
					if (!flag4)
					{
						MatrixFrame matrixFrame = gameEntity.GetGlobalFrame();
						MatrixFrame matrixFrame2 = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
						MatrixFrame matrixFrame5 = matrixFrame.TransformToParent(matrixFrame2);
						matrixFrame5.rotation.RotateAboutForward(1.5707964f);
						if (animationParameterAtChannel4 > 0.9999f || matrixFrame5.rotation.f.z >= 0f)
						{
							this._animationState = SiegeLadder.LadderAnimationState.PhysicallyDynamic;
							this._fallAngularSpeed = this.GetCurrentLadderAngularSpeed(this._pushBackAnimationIndex);
							gameEntity.SetGlobalFrame(matrixFrame5, true);
							this._ladderSkeleton.SetAnimationAtChannel(this._pushBackAnimationWithoutRootBoneIndex, 0, 1f, -1f, 0f);
							this._ladderSkeleton.SetAnimationParameterAtChannel(0, animationParameterAtChannel4);
							this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, gameEntity.GetGlobalFrame(), false);
							this._ladderSkeleton.SetAnimationAtChannel(this._idleAnimationIndex, 0, 1f, -1f, 0f);
							this._ladderObject.SetLocalPositionSmoothStep(ref this._ladderDownFrame.origin);
						}
					}
				}
				else if (this._animationState == SiegeLadder.LadderAnimationState.PhysicallyDynamic)
				{
					MatrixFrame frame2 = gameEntity.GetFrame();
					frame2.rotation.RotateAboutSide(this._fallAngularSpeed * dt);
					gameEntity.SetFrame(ref frame2, true);
					MatrixFrame matrixFrame2 = gameEntity.GetFrame();
					MatrixFrame matrixFrame = this._ladderSkeleton.GetBoneEntitialFrameWithIndex(0);
					MatrixFrame matrixFrame6 = matrixFrame2.TransformToParent(matrixFrame);
					matrixFrame6.rotation.RotateAboutForward(1.5707964f);
					float num5 = Vec3.DotProduct(matrixFrame6.rotation.f, this._ladderDownFrame.rotation.f);
					if (this._fallAngularSpeed > 0f && num5 > 0.95f && num5 < this._lastDotProductOfAnimationAndTargetRotation)
					{
						this._animationState = SiegeLadder.LadderAnimationState.Static;
						gameEntity.SetFrame(ref this._ladderDownFrame, true);
						this._ladderSkeleton.SetAnimationParameterAtChannel(0, 0f);
						this._ladderSkeleton.TickAnimationsAndForceUpdate(0.0001f, gameEntity.GetGlobalFrame(), false);
						this._ladderSkeleton.SetAnimationAtChannel(this._trembleGroundAnimationIndex, 0, 1f, -1f, 0f);
						this._animationState = SiegeLadder.LadderAnimationState.Static;
						if (!GameNetwork.IsClientOrReplay)
						{
							this.State = SiegeLadder.LadderState.FallToLand;
						}
					}
					this._fallAngularSpeed += dt * 2f * MathF.Max(0.3f, 1f - matrixFrame6.rotation.u.z);
					this._lastDotProductOfAnimationAndTargetRotation = num5;
				}
				break;
			case SiegeLadder.LadderState.OnWall:
			case SiegeLadder.LadderState.FallToWall:
				if (num > 0 && !GameNetwork.IsClientOrReplay)
				{
					this.State = SiegeLadder.LadderState.BeingPushedBackStartFromWall;
				}
				break;
			default:
				Debug.FailedAssert("Invalid ladder action state.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\SiegeLadder.cs", "OnTick", 1258);
				break;
			}
			this.CalculateNavigationAndPhysics();
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x000C3B64 File Offset: 0x000C1D64
		protected internal override void OnTickParallel(float dt)
		{
			base.OnTickParallel(dt);
			for (int i = 0; i < this._attackerStandingPoints.Count; i++)
			{
				if (this._attackerStandingPoints[i].HasUser)
				{
					if (!this._attackerStandingPoints[i].UserAgent.IsInBeingStruckAction)
					{
						if (this._attackerStandingPoints[i].UserAgent.GetCurrentAction(1) != this.GetActionCodeToUseForStandingPoint(this._attackerStandingPoints[i]))
						{
							MatrixFrame matrixFrame = this._attackerStandingPointLocalIKFrames[i];
							MatrixFrame frame = this._attackerStandingPoints[i].UserAgent.Frame;
							matrixFrame.rotation = Mat3.Lerp(matrixFrame.rotation, this._ladderInitialGlobalFrame.TransformToLocal(frame).rotation, MathF.Clamp(MathF.Lerp(0f, 1f - this._turningAngle * 1.2f, MathF.Pow(this._attackerStandingPoints[i].UserAgent.GetCurrentActionProgress(1), 6f), 1E-05f), 0f, 1f));
							this._attackerStandingPoints[i].UserAgent.SetHandInverseKinematicsFrameForMissionObjectUsage(matrixFrame, this._ladderInitialGlobalFrame, 0f);
						}
						else
						{
							this._attackerStandingPoints[i].UserAgent.SetHandInverseKinematicsFrameForMissionObjectUsage(this._attackerStandingPointLocalIKFrames[i], this._ladderInitialGlobalFrame, 0f);
						}
					}
					else
					{
						this._attackerStandingPoints[i].UserAgent.ClearHandInverseKinematics();
					}
				}
			}
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x000C3D00 File Offset: 0x000C1F00
		private void TickRare()
		{
			if (!GameNetwork.IsReplay)
			{
				float num = 20f + (base.ForcedUse ? 3f : 0f);
				num *= num;
				Mission.TeamCollection teams = Mission.Current.Teams;
				int count = teams.Count;
				Vec3 globalPosition = base.GameEntity.GlobalPosition;
				for (int i = 0; i < count; i++)
				{
					Team team = teams[i];
					if (team.Side == BattleSideEnum.Attacker)
					{
						base.SetForcedUse(false);
						foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
						{
							if (formation.CountOfUnits > 0 && formation.CachedMedianPosition.AsVec2.DistanceSquared(globalPosition.AsVec2) < num && formation.CachedMedianPosition.GetNavMeshZ() - globalPosition.z < 4f)
							{
								base.SetForcedUse(true);
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x000C3E24 File Offset: 0x000C2024
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new SiegeLadderAI(this);
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x000C3E2C File Offset: 0x000C202C
		public void SetUpStateVisibility(bool isVisible)
		{
			base.GameEntity.CollectChildrenEntitiesWithTag(this.upStateEntityTag)[0].SetVisibilityExcludeParents(isVisible);
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x000C3E5C File Offset: 0x000C205C
		private void FlushQueueManager()
		{
			LadderQueueManager queueManagerForAttackers = this._queueManagerForAttackers;
			if (queueManagerForAttackers == null)
			{
				return;
			}
			queueManagerForAttackers.FlushQueueManager();
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x000C3E70 File Offset: 0x000C2070
		private void FlushNeighborQueueManagers()
		{
			foreach (SiegeLadder siegeLadder in (from sl in Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeLadder>()
			where sl.WeaponSide == this.WeaponSide
			select sl).ToList<SiegeLadder>())
			{
				if (siegeLadder != this)
				{
					siegeLadder.FlushQueueManager();
				}
			}
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x000C3EE8 File Offset: 0x000C20E8
		private bool CanLadderBePushed()
		{
			float num = 0f;
			WeakGameEntity gameEntity = this._ladderObject.GameEntity;
			Vec3 vec;
			Vec3 vec2;
			gameEntity.GetPhysicsMinMax(true, out vec, out vec2, false);
			float searchRadius = (vec2 - vec).AsVec2.Length * 0.5f;
			AgentProximityMap.ProximityMapSearchStruct proximityMapSearchStruct = AgentProximityMap.BeginSearch(Mission.Current, gameEntity.GlobalPosition.AsVec2, searchRadius, false);
			while (proximityMapSearchStruct.LastFoundAgent != null)
			{
				Agent lastFoundAgent = proximityMapSearchStruct.LastFoundAgent;
				if (lastFoundAgent.GetSteppedMachine() == this)
				{
					float num2 = (lastFoundAgent.Position.z - vec.z) / (vec2.z - vec.z) * 100f;
					if (num2 > this.LadderPushTresholdForOneAgent)
					{
						return false;
					}
					num += num2;
				}
				AgentProximityMap.FindNext(Mission.Current, ref proximityMapSearchStruct);
			}
			return num <= this.LadderPushTreshold;
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x000C3FC4 File Offset: 0x000C21C4
		private void InformNeighborQueueManagers(LadderQueueManager ladderQueueManager)
		{
			foreach (SiegeLadder siegeLadder in (from sl in Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeLadder>()
			where sl.WeaponSide == this.WeaponSide && sl._queueManagerForAttackers != null
			select sl).ToList<SiegeLadder>())
			{
				if (siegeLadder != this && siegeLadder._queueManagerForAttackers != null)
				{
					siegeLadder._queueManagerForAttackers.AssignNeighborQueueManager(ladderQueueManager);
					LadderQueueManager queueManagerForAttackers = this._queueManagerForAttackers;
					if (queueManagerForAttackers != null)
					{
						queueManagerForAttackers.AssignNeighborQueueManager(siegeLadder._queueManagerForAttackers);
					}
				}
			}
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x000C4060 File Offset: 0x000C2260
		public override void SetAbilityOfFaces(bool enabled)
		{
			base.SetAbilityOfFaces(enabled);
			base.GameEntity.Scene.SetAbilityOfFacesWithId(this.OnWallNavMeshId, enabled);
			if (Mission.Current != null)
			{
				if (enabled)
				{
					this.FlushNeighborQueueManagers();
					this.InformNeighborQueueManagers(this._queueManagerForAttackers);
					return;
				}
				this.InformNeighborQueueManagers(null);
				LadderQueueManager queueManagerForAttackers = this._queueManagerForAttackers;
				if (queueManagerForAttackers == null)
				{
					return;
				}
				queueManagerForAttackers.AssignNeighborQueueManager(null);
			}
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x000C40C4 File Offset: 0x000C22C4
		protected internal override void OnMissionReset()
		{
			this._ladderSkeleton.SetAnimationAtChannel(-1, 0, 1f, -1f, 0f);
			if (this.initialState == SiegeLadder.LadderState.OnLand)
			{
				if (!GameNetwork.IsClientOrReplay)
				{
					this.State = SiegeLadder.LadderState.OnLand;
				}
				this._ladderObject.GameEntity.SetFrame(ref this._ladderDownFrame, true);
				return;
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				this.State = SiegeLadder.LadderState.OnWall;
			}
			this._ladderObject.GameEntity.SetFrame(ref this._ladderUpFrame, true);
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x000C4146 File Offset: 0x000C2346
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (!gameEntity.HasTag(this.AmmoPickUpTag))
			{
				return new TextObject("{=G0AWk1rX}Ladder", null);
			}
			return new TextObject("{=F9AQxCax}Fork", null);
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x000C4170 File Offset: 0x000C2370
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject;
			if (usableGameObject.GameEntity.HasTag(this.AmmoPickUpTag))
			{
				textObject = new TextObject("{=bNYm3K6b}{KEY} Pick Up", null);
			}
			else
			{
				textObject = (usableGameObject.GameEntity.HasTag(this.AttackerTag) ? new TextObject("{=kbNcm68J}{KEY} Lift", null) : new TextObject("{=MdQJxiGz}{KEY} Push", null));
			}
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x000C41F4 File Offset: 0x000C23F4
		public override void WriteToNetwork()
		{
			base.WriteToNetwork();
			GameNetworkMessage.WriteBoolToPacket(this.initialState == SiegeLadder.LadderState.OnLand);
			GameNetworkMessage.WriteIntToPacket((int)this.State, CompressionMission.SiegeLadderStateCompressionInfo);
			GameNetworkMessage.WriteIntToPacket((int)this._animationState, CompressionMission.SiegeLadderAnimationStateCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this._fallAngularSpeed, CompressionMission.SiegeMachineComponentAngularSpeedCompressionInfo);
			GameNetworkMessage.WriteMatrixFrameToPacket(this._ladderObject.GameEntity.GetGlobalFrame());
			int animationIndexAtChannel = this._ladderSkeleton.GetAnimationIndexAtChannel(0);
			GameNetworkMessage.WriteBoolToPacket(animationIndexAtChannel >= 0);
			if (animationIndexAtChannel >= 0)
			{
				GameNetworkMessage.WriteIntToPacket(animationIndexAtChannel, CompressionBasic.AnimationIndexCompressionInfo);
				GameNetworkMessage.WriteFloatToPacket(this._ladderSkeleton.GetAnimationParameterAtChannel(0), CompressionBasic.AnimationProgressCompressionInfo);
			}
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x000C429C File Offset: 0x000C249C
		bool IOrderableWithInteractionArea.IsPointInsideInteractionArea(Vec3 point)
		{
			WeakGameEntity weakGameEntity = base.GameEntity.CollectChildrenEntitiesWithTag("ui_interaction").FirstOrDefault<WeakGameEntity>();
			return weakGameEntity.IsValid && weakGameEntity.GlobalPosition.AsVec2.DistanceSquared(point.AsVec2) < 25f;
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x000C42F4 File Offset: 0x000C24F4
		public override TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.None;
			targetFlags |= TargetFlags.IsFlammable;
			targetFlags |= TargetFlags.IsSiegeEngine;
			targetFlags |= TargetFlags.IsAttacker;
			if (this.HasCompletedAction() || this.IsDeactivated)
			{
				targetFlags |= TargetFlags.NotAThreat;
			}
			return targetFlags;
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000C4326 File Offset: 0x000C2526
		public override float GetTargetValue(List<Vec3> weaponPos)
		{
			return 10f * base.GetUserMultiplierOfWeapon() * this.GetDistanceMultiplierOfWeapon(weaponPos[0]);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x000C4342 File Offset: 0x000C2542
		protected override float GetDistanceMultiplierOfWeapon(Vec3 weaponPos)
		{
			if (this.GetMinimumDistanceBetweenPositions(weaponPos) >= 10f)
			{
				return 0.9f;
			}
			return 1f;
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x000C4360 File Offset: 0x000C2560
		protected override StandingPoint GetSuitableStandingPointFor(BattleSideEnum side, Agent agent = null, List<Agent> agents = null, List<ValueTuple<Agent, float>> agentValuePairs = null)
		{
			if (side == BattleSideEnum.Attacker)
			{
				return this._attackerStandingPoints.FirstOrDefault((StandingPoint sp) => !sp.IsDeactivated && (sp.IsInstantUse || (!sp.HasUser && !sp.HasAIMovingTo)));
			}
			if (this._pushingWithForkStandingPoint.IsDeactivated || (!this._pushingWithForkStandingPoint.IsInstantUse && (this._pushingWithForkStandingPoint.HasUser || this._pushingWithForkStandingPoint.HasAIMovingTo)))
			{
				return null;
			}
			return this._pushingWithForkStandingPoint;
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x000C43D8 File Offset: 0x000C25D8
		public void SetSpawnedFromSpawner()
		{
			this._spawnedFromSpawner = true;
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x000C43E4 File Offset: 0x000C25E4
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, allowVisibilityUpdate);
			SiegeLadder.SiegeLadderRecord siegeLadderRecord = (SiegeLadder.SiegeLadderRecord)synchedMissionObjectReadableRecord.Item2;
			this.initialState = (siegeLadderRecord.IsStateLand ? SiegeLadder.LadderState.OnLand : SiegeLadder.LadderState.OnWall);
			this._state = (SiegeLadder.LadderState)siegeLadderRecord.State;
			this._animationState = (SiegeLadder.LadderAnimationState)siegeLadderRecord.AnimationState;
			this._fallAngularSpeed = siegeLadderRecord.FallAngularSpeed;
			this._lastDotProductOfAnimationAndTargetRotation = -1000f;
			MatrixFrame ladderFrame = siegeLadderRecord.LadderFrame;
			ladderFrame.rotation.Orthonormalize();
			WeakGameEntity gameEntity = this._ladderObject.GameEntity;
			ladderFrame = siegeLadderRecord.LadderFrame;
			gameEntity.SetGlobalFrame(ladderFrame, true);
			if (siegeLadderRecord.LadderAnimationIndex >= 0)
			{
				this._ladderSkeleton.SetAnimationAtChannel(siegeLadderRecord.LadderAnimationIndex, 0, 1f, -1f, 0f);
				this._ladderSkeleton.SetAnimationParameterAtChannel(0, MBMath.ClampFloat(siegeLadderRecord.LadderAnimationProgress, 0f, 1f));
				this._ladderSkeleton.ForceUpdateBoneFrames();
			}
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x000C44D5 File Offset: 0x000C26D5
		public void AssignParametersFromSpawner(string sideTag, string targetWallSegment, int onWallNavMeshId, float downStateRotationRadian, float upperStateRotationRadian, string barrierTagToRemove, string indestructibleMerlonsTag)
		{
			this._sideTag = sideTag;
			this._targetWallSegmentTag = targetWallSegment;
			this.OnWallNavMeshId = onWallNavMeshId;
			this._downStateRotationRadian = downStateRotationRadian;
			this._upStateRotationRadian = upperStateRotationRadian;
			this.BarrierTagToRemove = barrierTagToRemove;
			this.IndestructibleMerlonsTag = indestructibleMerlonsTag;
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x000C450C File Offset: 0x000C270C
		public bool GetNavmeshFaceIds(out List<int> navmeshFaceIds)
		{
			navmeshFaceIds = new List<int>
			{
				this.OnWallNavMeshId
			};
			return true;
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x000C4522 File Offset: 0x000C2722
		public void OnFormationFrameChanged(Agent agent, bool hasFrame, WorldPosition position)
		{
			this._queueManagerForAttackers.OnFormationFrameChanged(agent, hasFrame, position);
		}

		// Token: 0x0400140A RID: 5130
		public const float ClimbingLimitRadian = -0.20135832f;

		// Token: 0x0400140B RID: 5131
		public const float ClimbingLimitDegree = -11.536982f;

		// Token: 0x0400140C RID: 5132
		public const float AutomaticUseActivationRange = 20f;

		// Token: 0x0400140D RID: 5133
		public string AttackerTag = "attacker";

		// Token: 0x0400140E RID: 5134
		public string DefenderTag = "defender";

		// Token: 0x0400140F RID: 5135
		public string downStateEntityTag = "ladderDown";

		// Token: 0x04001410 RID: 5136
		public string IdleAnimation = "siege_ladder_idle";

		// Token: 0x04001411 RID: 5137
		public int _idleAnimationIndex = -1;

		// Token: 0x04001412 RID: 5138
		public string RaiseAnimation = "siege_ladder_rise";

		// Token: 0x04001413 RID: 5139
		public string RaiseAnimationWithoutRootBone = "siege_ladder_rise_wo_rootbone";

		// Token: 0x04001414 RID: 5140
		public int _raiseAnimationWithoutRootBoneIndex = -1;

		// Token: 0x04001415 RID: 5141
		public string PushBackAnimation = "siege_ladder_push_back";

		// Token: 0x04001416 RID: 5142
		public int _pushBackAnimationIndex = -1;

		// Token: 0x04001417 RID: 5143
		public string PushBackAnimationWithoutRootBone = "siege_ladder_push_back_wo_rootbone";

		// Token: 0x04001418 RID: 5144
		public int _pushBackAnimationWithoutRootBoneIndex = -1;

		// Token: 0x04001419 RID: 5145
		public string TrembleWallHeavyAnimation = "siege_ladder_stop_wall_heavy";

		// Token: 0x0400141A RID: 5146
		public string TrembleWallLightAnimation = "siege_ladder_stop_wall_light";

		// Token: 0x0400141B RID: 5147
		public string TrembleGroundAnimation = "siege_ladder_stop_ground_heavy";

		// Token: 0x0400141C RID: 5148
		public string RightStandingPointTag = "right";

		// Token: 0x0400141D RID: 5149
		public string LeftStandingPointTag = "left";

		// Token: 0x0400141E RID: 5150
		public string FrontStandingPointTag = "front";

		// Token: 0x0400141F RID: 5151
		public string PushForkItemID = "push_fork";

		// Token: 0x04001420 RID: 5152
		public string upStateEntityTag = "ladderUp";

		// Token: 0x04001421 RID: 5153
		public string BodyTag = "ladder_body";

		// Token: 0x04001422 RID: 5154
		public string CollisionBodyTag = "ladder_collision_body";

		// Token: 0x04001423 RID: 5155
		public string InitialWaitPositionTag = "initialwaitposition";

		// Token: 0x04001424 RID: 5156
		private string _targetWallSegmentTag = "";

		// Token: 0x04001425 RID: 5157
		public float LadderPushTreshold = 170f;

		// Token: 0x04001426 RID: 5158
		public float LadderPushTresholdForOneAgent = 55f;

		// Token: 0x04001427 RID: 5159
		private WallSegment _targetWallSegment;

		// Token: 0x04001428 RID: 5160
		private string _sideTag;

		// Token: 0x04001429 RID: 5161
		private int _trembleWallLightAnimationIndex = -1;

		// Token: 0x0400142A RID: 5162
		public string BarrierTagToRemove = "barrier";

		// Token: 0x0400142B RID: 5163
		private int _trembleGroundAnimationIndex = -1;

		// Token: 0x0400142C RID: 5164
		public SiegeLadder.LadderState initialState;

		// Token: 0x0400142D RID: 5165
		private int _trembleWallHeavyAnimationIndex = -1;

		// Token: 0x0400142E RID: 5166
		public string IndestructibleMerlonsTag = string.Empty;

		// Token: 0x0400142F RID: 5167
		private int _raiseAnimationIndex = -1;

		// Token: 0x04001430 RID: 5168
		private bool _isNavigationMeshDisabled;

		// Token: 0x04001431 RID: 5169
		private bool _isLadderPhysicsDisabled;

		// Token: 0x04001432 RID: 5170
		private bool _isLadderCollisionPhysicsDisabled;

		// Token: 0x04001433 RID: 5171
		private Timer _tickOccasionallyTimer;

		// Token: 0x04001434 RID: 5172
		private float _upStateRotationRadian;

		// Token: 0x04001435 RID: 5173
		private float _downStateRotationRadian;

		// Token: 0x04001436 RID: 5174
		private float _fallAngularSpeed;

		// Token: 0x04001437 RID: 5175
		private MatrixFrame _ladderDownFrame;

		// Token: 0x04001438 RID: 5176
		private MatrixFrame _ladderUpFrame;

		// Token: 0x04001439 RID: 5177
		private SiegeLadder.LadderAnimationState _animationState;

		// Token: 0x0400143A RID: 5178
		private int _currentActionAgentCount;

		// Token: 0x0400143B RID: 5179
		private SiegeLadder.LadderState _state;

		// Token: 0x0400143C RID: 5180
		private List<GameEntity> _aiBarriers;

		// Token: 0x0400143D RID: 5181
		private List<StandingPoint> _attackerStandingPoints;

		// Token: 0x0400143E RID: 5182
		private StandingPointWithWeaponRequirement _pushingWithForkStandingPoint;

		// Token: 0x0400143F RID: 5183
		private StandingPointWithWeaponRequirement _forkPickUpStandingPoint;

		// Token: 0x04001440 RID: 5184
		private ItemObject _forkItem;

		// Token: 0x04001441 RID: 5185
		private MatrixFrame[] _attackerStandingPointLocalIKFrames;

		// Token: 0x04001442 RID: 5186
		private MatrixFrame _ladderInitialGlobalFrame;

		// Token: 0x04001443 RID: 5187
		private SynchedMissionObject _ladderParticleObject;

		// Token: 0x04001444 RID: 5188
		private SynchedMissionObject _ladderBodyObject;

		// Token: 0x04001445 RID: 5189
		private SynchedMissionObject _ladderCollisionBodyObject;

		// Token: 0x04001446 RID: 5190
		private SynchedMissionObject _ladderObject;

		// Token: 0x04001447 RID: 5191
		private Skeleton _ladderSkeleton;

		// Token: 0x04001448 RID: 5192
		private float _lastDotProductOfAnimationAndTargetRotation;

		// Token: 0x04001449 RID: 5193
		private float _turningAngle;

		// Token: 0x0400144A RID: 5194
		private LadderQueueManager _queueManagerForAttackers;

		// Token: 0x0400144B RID: 5195
		private LadderQueueManager _queueManagerForDefenders;

		// Token: 0x0400144D RID: 5197
		private Timer _forkReappearingTimer;

		// Token: 0x0400144E RID: 5198
		private float _forkReappearingDelay = 10f;

		// Token: 0x04001450 RID: 5200
		private SynchedMissionObject _forkEntity;

		// Token: 0x02000631 RID: 1585
		[DefineSynchedMissionObjectType(typeof(SiegeLadder))]
		public struct SiegeLadderRecord : ISynchedMissionObjectReadableRecord
		{
			// Token: 0x17000ACA RID: 2762
			// (get) Token: 0x06004076 RID: 16502 RVA: 0x000FAAAB File Offset: 0x000F8CAB
			// (set) Token: 0x06004077 RID: 16503 RVA: 0x000FAAB3 File Offset: 0x000F8CB3
			public bool IsStateLand { get; private set; }

			// Token: 0x17000ACB RID: 2763
			// (get) Token: 0x06004078 RID: 16504 RVA: 0x000FAABC File Offset: 0x000F8CBC
			// (set) Token: 0x06004079 RID: 16505 RVA: 0x000FAAC4 File Offset: 0x000F8CC4
			public int State { get; private set; }

			// Token: 0x17000ACC RID: 2764
			// (get) Token: 0x0600407A RID: 16506 RVA: 0x000FAACD File Offset: 0x000F8CCD
			// (set) Token: 0x0600407B RID: 16507 RVA: 0x000FAAD5 File Offset: 0x000F8CD5
			public int AnimationState { get; private set; }

			// Token: 0x17000ACD RID: 2765
			// (get) Token: 0x0600407C RID: 16508 RVA: 0x000FAADE File Offset: 0x000F8CDE
			// (set) Token: 0x0600407D RID: 16509 RVA: 0x000FAAE6 File Offset: 0x000F8CE6
			public float FallAngularSpeed { get; private set; }

			// Token: 0x17000ACE RID: 2766
			// (get) Token: 0x0600407E RID: 16510 RVA: 0x000FAAEF File Offset: 0x000F8CEF
			// (set) Token: 0x0600407F RID: 16511 RVA: 0x000FAAF7 File Offset: 0x000F8CF7
			public MatrixFrame LadderFrame { get; private set; }

			// Token: 0x17000ACF RID: 2767
			// (get) Token: 0x06004080 RID: 16512 RVA: 0x000FAB00 File Offset: 0x000F8D00
			// (set) Token: 0x06004081 RID: 16513 RVA: 0x000FAB08 File Offset: 0x000F8D08
			public bool HasAnimation { get; private set; }

			// Token: 0x17000AD0 RID: 2768
			// (get) Token: 0x06004082 RID: 16514 RVA: 0x000FAB11 File Offset: 0x000F8D11
			// (set) Token: 0x06004083 RID: 16515 RVA: 0x000FAB19 File Offset: 0x000F8D19
			public int LadderAnimationIndex { get; private set; }

			// Token: 0x17000AD1 RID: 2769
			// (get) Token: 0x06004084 RID: 16516 RVA: 0x000FAB22 File Offset: 0x000F8D22
			// (set) Token: 0x06004085 RID: 16517 RVA: 0x000FAB2A File Offset: 0x000F8D2A
			public float LadderAnimationProgress { get; private set; }

			// Token: 0x06004086 RID: 16518 RVA: 0x000FAB34 File Offset: 0x000F8D34
			public bool ReadFromNetwork(ref bool bufferReadValid)
			{
				this.IsStateLand = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				this.State = GameNetworkMessage.ReadIntFromPacket(CompressionMission.SiegeLadderStateCompressionInfo, ref bufferReadValid);
				this.AnimationState = GameNetworkMessage.ReadIntFromPacket(CompressionMission.SiegeLadderAnimationStateCompressionInfo, ref bufferReadValid);
				this.FallAngularSpeed = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.SiegeMachineComponentAngularSpeedCompressionInfo, ref bufferReadValid);
				this.LadderFrame = GameNetworkMessage.ReadMatrixFrameFromPacket(ref bufferReadValid);
				this.HasAnimation = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				this.LadderAnimationIndex = -1;
				this.LadderAnimationProgress = 0f;
				if (this.HasAnimation)
				{
					this.LadderAnimationIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.AnimationIndexCompressionInfo, ref bufferReadValid);
					this.LadderAnimationProgress = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.AnimationProgressCompressionInfo, ref bufferReadValid);
				}
				return bufferReadValid;
			}
		}

		// Token: 0x02000632 RID: 1586
		public enum LadderState
		{
			// Token: 0x040020F9 RID: 8441
			OnLand,
			// Token: 0x040020FA RID: 8442
			FallToLand,
			// Token: 0x040020FB RID: 8443
			BeingRaised,
			// Token: 0x040020FC RID: 8444
			BeingRaisedStartFromGround,
			// Token: 0x040020FD RID: 8445
			BeingRaisedStopped,
			// Token: 0x040020FE RID: 8446
			OnWall,
			// Token: 0x040020FF RID: 8447
			FallToWall,
			// Token: 0x04002100 RID: 8448
			BeingPushedBack,
			// Token: 0x04002101 RID: 8449
			BeingPushedBackStartFromWall,
			// Token: 0x04002102 RID: 8450
			BeingPushedBackStopped,
			// Token: 0x04002103 RID: 8451
			NumberOfStates
		}

		// Token: 0x02000633 RID: 1587
		public enum LadderAnimationState
		{
			// Token: 0x04002105 RID: 8453
			Static,
			// Token: 0x04002106 RID: 8454
			Animated,
			// Token: 0x04002107 RID: 8455
			PhysicallyDynamic,
			// Token: 0x04002108 RID: 8456
			NumberOfStates
		}
	}
}
