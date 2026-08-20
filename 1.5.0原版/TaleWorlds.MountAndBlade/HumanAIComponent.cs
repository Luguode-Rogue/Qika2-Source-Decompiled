using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000109 RID: 265
	public class HumanAIComponent : AgentComponent
	{
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00018794 File Offset: 0x00016994
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x0001879C File Offset: 0x0001699C
		public Agent FollowedAgent { get; private set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x000187A5 File Offset: 0x000169A5
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x000187AD File Offset: 0x000169AD
		public bool ShouldCatchUpWithFormation
		{
			get
			{
				return this._shouldCatchUpWithFormation;
			}
			private set
			{
				if (this._shouldCatchUpWithFormation != value)
				{
					this._shouldCatchUpWithFormation = value;
					this.Agent.SetShouldCatchUpWithFormation(value);
				}
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x000187CB File Offset: 0x000169CB
		public bool IsDefending
		{
			get
			{
				return this._objectInterestKind == HumanAIComponent.UsableObjectInterestKind.Defending;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x000187D6 File Offset: 0x000169D6
		public bool HasTimedScriptedFrame
		{
			get
			{
				return this._scriptedFrameTimer > 0f;
			}
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x000187E8 File Offset: 0x000169E8
		public HumanAIComponent(Agent agent) : base(agent)
		{
			this._behaviorValues = new HumanAIComponent.BehaviorValues[7];
			this._lastBehaviorValueSet = HumanAIComponent.BehaviorValueSet.Overriden;
			this.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.Default);
			this.Agent.SetAllBehaviorParams(this._behaviorValues);
			this._hasNewBehaviorValues = false;
			Agent agent2 = this.Agent;
			agent2.OnAgentWieldedItemChange = (Action)Delegate.Combine(agent2.OnAgentWieldedItemChange, new Action(this.DisablePickUpForAgentIfNeeded));
			Agent agent3 = this.Agent;
			agent3.OnAgentMountedStateChanged = (Action)Delegate.Combine(agent3.OnAgentMountedStateChanged, new Action(this.DisablePickUpForAgentIfNeeded));
			this._itemPickUpTickTimer = new MissionTimer(2.5f + MBRandom.RandomFloat);
			this._mountSearchTimer = new MissionTimer(2f + MBRandom.RandomFloat);
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x000188D0 File Offset: 0x00016AD0
		public void OverrideBehaviorParams(HumanAIComponent.AISimpleBehaviorKind behavior, float y1, float x2, float y2, float x3, float y3)
		{
			this._lastBehaviorValueSet = HumanAIComponent.BehaviorValueSet.Overriden;
			this._behaviorValues[(int)behavior].y1 = y1;
			this._behaviorValues[(int)behavior].x2 = x2;
			this._behaviorValues[(int)behavior].y2 = y2;
			this._behaviorValues[(int)behavior].x3 = x3;
			this._behaviorValues[(int)behavior].y3 = y3;
			this._hasNewBehaviorValues = true;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00018948 File Offset: 0x00016B48
		private void SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind behavior, float y1, float x2, float y2, float x3, float y3)
		{
			this._behaviorValues[(int)behavior].y1 = y1;
			this._behaviorValues[(int)behavior].x2 = x2;
			this._behaviorValues[(int)behavior].y2 = y2;
			this._behaviorValues[(int)behavior].x3 = x3;
			this._behaviorValues[(int)behavior].y3 = y3;
			this._hasNewBehaviorValues = true;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x000189B9 File Offset: 0x00016BB9
		public void SyncBehaviorParamsIfNecessary()
		{
			if (this._hasNewBehaviorValues)
			{
				this.Agent.SetAllBehaviorParams(this._behaviorValues);
				this._hasNewBehaviorValues = false;
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x000189DC File Offset: 0x00016BDC
		public void DisablePickUpForAgentIfNeeded()
		{
			this._disablePickUpForAgent = true;
			if (this.Agent.MountAgent == null)
			{
				if (this.Agent.HasLostShield())
				{
					this._disablePickUpForAgent = false;
				}
				else
				{
					for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.ExtraWeaponSlot; equipmentIndex++)
					{
						MissionWeapon missionWeapon = this.Agent.Equipment[equipmentIndex];
						if (!missionWeapon.IsEmpty && missionWeapon.IsAnyConsumable())
						{
							this._disablePickUpForAgent = false;
							break;
						}
					}
				}
			}
			if (this._disablePickUpForAgent && this.Agent.Formation != null && MissionGameModels.Current.BattleBannerBearersModel.IsBannerSearchingAgent(this.Agent))
			{
				this._disablePickUpForAgent = false;
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00018A7F File Offset: 0x00016C7F
		public override void OnTickParallel(float dt)
		{
			if (this.Agent.Mission.AllowAiTicking && this.Agent.IsAIControlled)
			{
				this.SyncBehaviorParamsIfNecessary();
			}
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x00018AA8 File Offset: 0x00016CA8
		private void ItemPickupTick()
		{
			if (this._itemToPickUp != null)
			{
				if (!this._itemToPickUp.IsAIMovingTo(this.Agent) || this.Agent.Mission.MissionEnded)
				{
					this._itemToPickUp = null;
				}
				else if (!this._itemToPickUp.GameEntity.IsValid)
				{
					this.Agent.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
			}
			if (this._itemPickUpTickTimer.Check(true) && !this.Agent.Mission.MissionEnded)
			{
				EquipmentIndex primaryWieldedItemIndex = this.Agent.GetPrimaryWieldedItemIndex();
				WeaponComponentData weaponComponentData = (primaryWieldedItemIndex == EquipmentIndex.None) ? null : this.Agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem;
				bool flag = weaponComponentData != null && weaponComponentData.IsRangedWeapon;
				if (!this._disablePickUpForAgent && MissionGameModels.Current.ItemPickupModel.IsAgentEquipmentSuitableForPickUpAvailability(this.Agent) && this.Agent.CanBeAssignedForScriptedMovement() && this.Agent.IsAlarmed() && (this.Agent.GetAgentFlags() & AgentFlag.CanAttack) != AgentFlag.None && !this.IsInImportantCombatAction() && !this.Agent.IsInWater())
				{
					Agent targetAgent = this.Agent.GetTargetAgent();
					if ((targetAgent == null || (targetAgent.Position.DistanceSquared(this.Agent.Position) > 400f && (!flag || this.IsAnyConsumableDepleted() || targetAgent.Position.DistanceSquared(this.Agent.Position) >= this.Agent.GetMissileRange() * 1.2f || this.Agent.GetLastTargetVisibilityState() != AITargetVisibilityState.TargetIsClear))) && this._itemToPickUp == null)
					{
						float maximumForwardUnlimitedSpeed = this.Agent.GetMaximumForwardUnlimitedSpeed();
						Vec3 bMin = this.Agent.Position - new Vec3(maximumForwardUnlimitedSpeed, maximumForwardUnlimitedSpeed, 1f, -1f);
						Vec3 bMax = this.Agent.Position + new Vec3(maximumForwardUnlimitedSpeed, maximumForwardUnlimitedSpeed, 1.8f, -1f);
						this._itemToPickUp = this.SelectPickableItem(bMin, bMax);
						if (this._itemToPickUp != null)
						{
							this.RequestMoveToItem(this._itemToPickUp);
						}
					}
				}
			}
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00018CE4 File Offset: 0x00016EE4
		public override void OnTick(float dt)
		{
			if (this.Agent.Mission.AllowAiTicking && this.Agent.IsAIControlled)
			{
				if (!this._forceDisableItemPickup)
				{
					this.ItemPickupTick();
				}
				if (!this._forceDisableItemPickup && this._itemToPickUp != null && !this.Agent.IsRunningAway && this.Agent.AIMoveToGameObjectIsEnabled())
				{
					float num = this._itemToPickUp.IsBanner() ? MissionGameModels.Current.BattleBannerBearersModel.GetBannerInteractionDistance(this.Agent) : MissionGameModels.Current.AgentStatCalculateModel.GetInteractionDistance(this.Agent);
					num *= 3f;
					ref WorldFrame ptr = ref this._itemToPickUp.GetUserFrameForAgent(this.Agent);
					Vec3 position = this.Agent.Position;
					float distanceSq = ptr.Origin.DistanceSquaredWithLimit(position, num * num + 1E-05f);
					if (this.Agent.CanReachAndUseObject(this._itemToPickUp, distanceSq))
					{
						this.Agent.UseGameObject(this._itemToPickUp, -1);
					}
				}
				if (this.Agent.CommonAIComponent != null && this.Agent.MountAgent == null && !this.Agent.CommonAIComponent.IsRetreating && this._mountSearchTimer.Check(true) && this.Agent.GetRidingOrder() == 1)
				{
					Agent agent = this.FindReservedMount();
					bool flag;
					if (agent != null && agent.State == AgentState.Active && agent.RiderAgent == null)
					{
						Vec3 position = this.Agent.Position;
						flag = (position.DistanceSquared(agent.Position) >= 256f);
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						if (agent != null)
						{
							this.UnreserveMount(agent);
						}
						Agent agent2 = this.FindClosestMountAvailable();
						if (agent2 != null)
						{
							this.ReserveMount(agent2);
						}
					}
				}
				if (this._scriptedFrameTimer > 0f)
				{
					this._scriptedFrameTimer -= dt;
					if (this._scriptedFrameTimer < 0f)
					{
						this.Agent.DisableScriptedMovement();
					}
				}
			}
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00018EE4 File Offset: 0x000170E4
		private Agent FindClosestMountAvailable()
		{
			float num = 6400f;
			Agent agent = null;
			float num2 = 6400f;
			Agent agent2 = null;
			foreach (KeyValuePair<Agent, MissionTime> keyValuePair in Mission.Current.MountsWithoutRiders)
			{
				Agent key = keyValuePair.Key;
				if (key.IsActive() && key.RiderAgent == null && !key.IsRunningAway && MissionGameModels.Current.AgentStatCalculateModel.CanAgentRideMount(this.Agent, key))
				{
					float num3 = this.Agent.Position.DistanceSquared(key.Position);
					if (num2 > num3)
					{
						agent2 = key;
						num2 = num3;
						if (agent2.CommonAIComponent.ReservedRiderAgentIndex < 0)
						{
							num = num3;
							agent = key;
						}
					}
					else if (num > num3 && agent2.CommonAIComponent.ReservedRiderAgentIndex < 0)
					{
						num = num3;
						agent = key;
					}
				}
			}
			if (agent2 != agent)
			{
				if (agent != null && num > 0.01f && num2 / num >= 0.4f)
				{
					agent2 = agent;
				}
				else
				{
					Agent agent3 = Mission.Current.FindAgentWithIndex(agent2.CommonAIComponent.ReservedRiderAgentIndex);
					float num4 = agent3.Position.DistanceSquared(agent2.Position);
					if (num4 > 0.01f && num2 / num4 < ((agent != null) ? 0.4f : 0.7f))
					{
						agent3.HumanAIComponent.UnreserveMount(agent2);
					}
					else
					{
						agent2 = agent;
					}
				}
			}
			return agent2;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00019060 File Offset: 0x00017260
		private Agent FindReservedMount()
		{
			Agent result = null;
			int selectedMountIndex = this.Agent.GetSelectedMountIndex();
			if (selectedMountIndex >= 0)
			{
				foreach (KeyValuePair<Agent, MissionTime> keyValuePair in Mission.Current.MountsWithoutRiders)
				{
					Agent key = keyValuePair.Key;
					if (key.Index == selectedMountIndex)
					{
						result = key;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x000190DC File Offset: 0x000172DC
		internal void ReserveMount(Agent mount)
		{
			this.Agent.SetSelectedMountIndex(mount.Index);
			mount.CommonAIComponent.OnMountReserved(this.Agent.Index);
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00019105 File Offset: 0x00017305
		internal void UnreserveMount(Agent mount)
		{
			this.Agent.SetSelectedMountIndex(-1);
			mount.CommonAIComponent.OnMountUnreserved();
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00019120 File Offset: 0x00017320
		public override void OnAgentRemoved()
		{
			Agent agent = this.FindReservedMount();
			if (agent != null)
			{
				this.UnreserveMount(agent);
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00019140 File Offset: 0x00017340
		public override void OnComponentRemoved()
		{
			Agent agent = this.FindReservedMount();
			if (agent != null)
			{
				this.UnreserveMount(agent);
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00019160 File Offset: 0x00017360
		public bool IsInImportantCombatAction()
		{
			Agent.ActionCodeType currentActionType = this.Agent.GetCurrentActionType(1);
			return currentActionType == Agent.ActionCodeType.ReadyMelee || currentActionType == Agent.ActionCodeType.ReadyRanged || currentActionType == Agent.ActionCodeType.ReleaseMelee || currentActionType == Agent.ActionCodeType.ReleaseRanged || currentActionType == Agent.ActionCodeType.ReleaseThrowing || currentActionType == Agent.ActionCodeType.DefendShield;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0001919C File Offset: 0x0001739C
		private bool IsAnyConsumableDepleted()
		{
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.ExtraWeaponSlot; equipmentIndex++)
			{
				MissionWeapon missionWeapon = this.Agent.Equipment[equipmentIndex];
				if (!missionWeapon.IsEmpty && missionWeapon.IsAnyConsumable() && missionWeapon.Amount == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000191E8 File Offset: 0x000173E8
		private SpawnedItemEntity SelectPickableItem(Vec3 bMin, Vec3 bMax)
		{
			Agent targetAgent = this.Agent.GetTargetAgent();
			Vec3 v = (targetAgent == null) ? Vec3.Invalid : (targetAgent.Position - this.Agent.Position);
			int num = this.Agent.Mission.Scene.SelectEntitiesInBoxWithScriptComponent<SpawnedItemEntity>(ref bMin, ref bMax, this._tempPickableEntities, this._pickableItemsId, false);
			float num2 = 0f;
			SpawnedItemEntity result = null;
			for (int i = 0; i < num; i++)
			{
				WeakGameEntity weakGameEntity = this._tempPickableEntities[i];
				SpawnedItemEntity firstScriptOfType = weakGameEntity.GetFirstScriptOfType<SpawnedItemEntity>();
				bool flag = false;
				if (firstScriptOfType != null)
				{
					MissionWeapon weaponCopy = firstScriptOfType.WeaponCopy;
					flag = (!weaponCopy.IsEmpty && (weaponCopy.IsShield() || weaponCopy.IsBanner() || firstScriptOfType.IsStuckMissile() || firstScriptOfType.IsQuiverAndNotEmpty()));
				}
				if (flag && !firstScriptOfType.HasUser && (!firstScriptOfType.HasAIMovingTo || firstScriptOfType.IsAIMovingTo(this.Agent)) && firstScriptOfType.GameEntityWithWorldPosition.GetNavMesh() != UIntPtr.Zero)
				{
					WorldFrame userFrameForAgent = firstScriptOfType.GetUserFrameForAgent(this.Agent);
					Vec3 vec = userFrameForAgent.Origin.GetGroundVec3() - this.Agent.Position;
					float z = vec.z;
					vec.Normalize();
					if (targetAgent == null || v.Length - Vec3.DotProduct(v, vec) > targetAgent.GetMaximumForwardUnlimitedSpeed() * 3f)
					{
						EquipmentIndex equipmentIndex = MissionEquipment.SelectWeaponPickUpSlot(this.Agent, firstScriptOfType.WeaponCopy, firstScriptOfType.IsStuckMissile());
						if (equipmentIndex != EquipmentIndex.None && firstScriptOfType.GameEntityWithWorldPosition.GetNavMesh() != UIntPtr.Zero)
						{
							Agent agent = this.Agent;
							UsableMissionObject gameObject = firstScriptOfType;
							userFrameForAgent = firstScriptOfType.GetUserFrameForAgent(this.Agent);
							if (agent.CanReachObjectFromPosition(gameObject, userFrameForAgent.Origin.GetGroundVec3().DistanceSquared(firstScriptOfType.GameEntityWithWorldPosition.GetNavMeshVec3()), firstScriptOfType.GameEntityWithWorldPosition.GetNavMeshVec3()) && MissionGameModels.Current.ItemPickupModel.IsItemAvailableForAgent(firstScriptOfType, this.Agent, equipmentIndex))
							{
								Agent agent2 = this.Agent;
								Vec2 asVec = firstScriptOfType.GameEntityWithWorldPosition.AsVec2;
								if (agent2.CanMoveDirectlyToPosition(asVec) && (!this.Agent.Mission.IsPositionInsideAnyBlockerNavMeshFace2D(firstScriptOfType.GameEntityWithWorldPosition.AsVec2) || MathF.Abs(z) >= 1.5f))
								{
									float itemScoreForAgent = MissionGameModels.Current.ItemPickupModel.GetItemScoreForAgent(firstScriptOfType, this.Agent);
									if (itemScoreForAgent > num2)
									{
										result = firstScriptOfType;
										num2 = itemScoreForAgent;
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00019485 File Offset: 0x00017685
		internal void ItemPickupDone(SpawnedItemEntity spawnedItemEntity)
		{
			this._itemToPickUp = null;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0001948E File Offset: 0x0001768E
		private void RequestMoveToItem(SpawnedItemEntity item)
		{
			Agent movingAgent = item.MovingAgent;
			if (movingAgent != null)
			{
				movingAgent.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			this.MoveToUsableGameObject(item, null, Agent.AIScriptedFrameFlags.NoAttack);
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x000194AC File Offset: 0x000176AC
		public UsableMissionObject GetCurrentlyMovingGameObject()
		{
			return this._objectOfInterest;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x000194B4 File Offset: 0x000176B4
		private void SetCurrentlyMovingGameObject(UsableMissionObject objectOfInterest)
		{
			this._objectOfInterest = objectOfInterest;
			this._objectInterestKind = ((this._objectOfInterest != null) ? HumanAIComponent.UsableObjectInterestKind.MovingTo : HumanAIComponent.UsableObjectInterestKind.None);
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x000194CF File Offset: 0x000176CF
		public UsableMissionObject GetCurrentlyDefendingGameObject()
		{
			return this._objectOfInterest;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000194D7 File Offset: 0x000176D7
		private void SetCurrentlyDefendingGameObject(UsableMissionObject objectOfInterest)
		{
			this._objectOfInterest = objectOfInterest;
			this._objectInterestKind = ((this._objectOfInterest != null) ? HumanAIComponent.UsableObjectInterestKind.Defending : HumanAIComponent.UsableObjectInterestKind.None);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x000194F4 File Offset: 0x000176F4
		public void MoveToUsableGameObject(UsableMissionObject usedObject, IDetachment detachment, Agent.AIScriptedFrameFlags scriptedFrameFlags = Agent.AIScriptedFrameFlags.NoAttack)
		{
			this.Agent.AIStateFlags |= Agent.AIStateFlag.UseObjectMoving;
			this.SetCurrentlyMovingGameObject(usedObject);
			usedObject.OnAIMoveToUse(this.Agent, detachment);
			WorldFrame userFrameForAgent = usedObject.GetUserFrameForAgent(this.Agent);
			this.Agent.SetScriptedPositionAndDirection(ref userFrameForAgent.Origin, userFrameForAgent.Rotation.f.AsVec2.RotationInRadians, false, scriptedFrameFlags);
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00019563 File Offset: 0x00017763
		public void MoveToClear()
		{
			UsableMissionObject currentlyMovingGameObject = this.GetCurrentlyMovingGameObject();
			if (currentlyMovingGameObject != null)
			{
				currentlyMovingGameObject.OnMoveToStopped(this.Agent);
			}
			this.SetCurrentlyMovingGameObject(null);
			this.Agent.AIStateFlags &= ~Agent.AIStateFlag.UseObjectMoving;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00019597 File Offset: 0x00017797
		public void StartDefendingGameObject(UsableMissionObject usedObject, IDetachment detachment)
		{
			this.SetCurrentlyDefendingGameObject(usedObject);
			usedObject.OnAIDefendBegin(this.Agent, detachment);
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x000195AD File Offset: 0x000177AD
		public void StopDefendingGameObject()
		{
			this.GetCurrentlyDefendingGameObject().OnAIDefendEnd(this.Agent);
			this.SetCurrentlyDefendingGameObject(null);
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x000195C7 File Offset: 0x000177C7
		public bool IsInterestedInAnyGameObject()
		{
			return this._objectInterestKind > HumanAIComponent.UsableObjectInterestKind.None;
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x000195D4 File Offset: 0x000177D4
		public bool IsInterestedInGameObject(UsableMissionObject usableMissionObject)
		{
			bool result = false;
			switch (this._objectInterestKind)
			{
			case HumanAIComponent.UsableObjectInterestKind.None:
				break;
			case HumanAIComponent.UsableObjectInterestKind.MovingTo:
				result = (usableMissionObject == this.GetCurrentlyMovingGameObject());
				break;
			case HumanAIComponent.UsableObjectInterestKind.Defending:
				result = (usableMissionObject == this.GetCurrentlyDefendingGameObject());
				break;
			default:
				Debug.FailedAssert("Unexpected object interest kind: " + this._objectInterestKind, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\AgentComponents\\HumanAIComponent.cs", "IsInterestedInGameObject", 686);
				break;
			}
			return result;
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00019640 File Offset: 0x00017840
		public void FollowAgent(Agent agent)
		{
			this.FollowedAgent = agent;
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0001964C File Offset: 0x0001784C
		public float GetDesiredSpeedInFormation(bool isCharging)
		{
			if (!(this.Agent.Formation.Arrangement is ColumnFormation) && this.ShouldCatchUpWithFormation && (!isCharging || !Mission.Current.IsMissionEnding))
			{
				Agent mountAgent = this.Agent.MountAgent;
				float num = (mountAgent != null) ? mountAgent.GetMaximumForwardUnlimitedSpeed() : this.Agent.GetMaximumForwardUnlimitedSpeed();
				bool flag = !isCharging;
				if (isCharging)
				{
					FormationQuerySystem cachedClosestEnemyFormation = this.Agent.Formation.CachedClosestEnemyFormation;
					float num2 = float.MaxValue;
					float num3 = 4f * num * num;
					if (cachedClosestEnemyFormation != null)
					{
						WorldPosition cachedMedianPosition = this.Agent.Formation.CachedMedianPosition;
						WorldPosition cachedMedianPosition2 = cachedClosestEnemyFormation.Formation.CachedMedianPosition;
						num2 = cachedMedianPosition.AsVec2.DistanceSquared(cachedMedianPosition2.AsVec2);
						if (num2 <= num3)
						{
							num2 = this.Agent.Formation.CachedMedianPosition.GetNavMeshVec3MT().DistanceSquared(cachedClosestEnemyFormation.Formation.CachedMedianPosition.GetNavMeshVec3MT());
						}
					}
					flag = (num2 > num3);
				}
				if (flag)
				{
					Vec2 v = this.Agent.Formation.GetCurrentGlobalPositionOfUnit(this.Agent, true) - this.Agent.Position.AsVec2;
					float num4 = -this.Agent.AverageVelocity.AsVec2.DotProduct(v);
					num4 = MathF.Clamp(num4, 0f, 100f);
					float num5 = (this.Agent.MountAgent != null) ? 4f : 2f;
					float num6 = (isCharging ? this.Agent.Formation.CachedFormationIntegrityData.AverageMaxUnlimitedSpeedExcludeFarAgents : this.Agent.Formation.CachedMovementSpeed) / num;
					return MathF.Clamp((0.7f + 0.4f * ((num - num4 * num5) / (num + num4 * num5))) * num6, 0.2f, 1f);
				}
			}
			return 1f;
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00019844 File Offset: 0x00017A44
		private unsafe bool GetFormationFrame(out WorldPosition formationPosition, out Vec2 formationDirection, out float speedLimit, out bool limitIsMultiplier)
		{
			Formation formation = this.Agent.Formation;
			limitIsMultiplier = false;
			bool result = false;
			if (HumanAIComponent.FormationSpeedAdjustmentEnabled && this.Agent.IsMount)
			{
				formationPosition = WorldPosition.Invalid;
				formationDirection = Vec2.Invalid;
				if (this.Agent.RiderAgent == null || (this.Agent.RiderAgent != null && (!this.Agent.RiderAgent.IsActive() || this.Agent.RiderAgent.Formation == null)))
				{
					speedLimit = -1f;
				}
				else
				{
					limitIsMultiplier = true;
					HumanAIComponent humanAIComponent = this.Agent.RiderAgent.HumanAIComponent;
					MovementOrder movementOrder = *formation.GetReadonlyMovementOrderReference();
					speedLimit = humanAIComponent.GetDesiredSpeedInFormation(movementOrder.MovementState == MovementOrder.MovementStateEnum.Charge);
				}
			}
			else
			{
				bool baseFormationFrame = this.Agent.GetBaseFormationFrame(out formationPosition, out formationDirection);
				if (formation == null)
				{
					speedLimit = -1f;
				}
				else if (this.Agent.IsDetachedFromFormation)
				{
					speedLimit = -1f;
					result = baseFormationFrame;
				}
				else
				{
					MovementOrder movementOrder = *formation.GetReadonlyMovementOrderReference();
					switch (movementOrder.MovementState)
					{
					case MovementOrder.MovementStateEnum.Charge:
						limitIsMultiplier = true;
						speedLimit = (HumanAIComponent.FormationSpeedAdjustmentEnabled ? this.GetDesiredSpeedInFormation(true) : -1f);
						result = formationPosition.IsValid;
						break;
					case MovementOrder.MovementStateEnum.Hold:
						if (HumanAIComponent.FormationSpeedAdjustmentEnabled && this.ShouldCatchUpWithFormation)
						{
							limitIsMultiplier = true;
							speedLimit = this.GetDesiredSpeedInFormation(false);
						}
						else
						{
							speedLimit = -1f;
						}
						result = true;
						break;
					case MovementOrder.MovementStateEnum.Retreat:
						speedLimit = -1f;
						break;
					case MovementOrder.MovementStateEnum.StandGround:
						speedLimit = -1f;
						result = true;
						break;
					default:
						Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\AgentComponents\\HumanAIComponent.cs", "GetFormationFrame", 836);
						speedLimit = -1f;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x000199FB File Offset: 0x00017BFB
		public void AdjustSpeedLimit(Agent agent, float desiredSpeed, bool limitIsMultiplier)
		{
			if (agent.MissionPeer != null)
			{
				desiredSpeed = -1f;
			}
			this.Agent.SetMaximumSpeedLimit(desiredSpeed, limitIsMultiplier);
			Agent mountAgent = agent.MountAgent;
			if (mountAgent == null)
			{
				return;
			}
			mountAgent.SetMaximumSpeedLimit(desiredSpeed, limitIsMultiplier);
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00019A2C File Offset: 0x00017C2C
		public void ParallelUpdateFormationMovement()
		{
			WorldPosition worldPosition;
			Vec2 vec;
			float desiredSpeed;
			bool limitIsMultiplier;
			bool formationFrame = this.GetFormationFrame(out worldPosition, out vec, out desiredSpeed, out limitIsMultiplier);
			this.AdjustSpeedLimit(this.Agent, desiredSpeed, limitIsMultiplier);
			if (this.Agent.Controller == AgentControllerType.AI && this.Agent.Formation != null && !(this.Agent.Formation.Arrangement is ColumnFormation) && this.Agent.Formation.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Stop && this.Agent.Formation.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Retreat && !this.Agent.IsRetreating())
			{
				Formation.FormationIntegrityDataGroup cachedFormationIntegrityData = this.Agent.Formation.CachedFormationIntegrityData;
				float num = cachedFormationIntegrityData.AverageMaxUnlimitedSpeedExcludeFarAgents * 3f;
				if (cachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents > num)
				{
					this.ShouldCatchUpWithFormation = false;
					this.Agent.SetFormationIntegrityData(Vec2.Zero, Vec2.Zero, Vec2.Zero, 0f, 0f, false);
				}
				else
				{
					Vec2 currentGlobalPositionOfUnit = this.Agent.Formation.GetCurrentGlobalPositionOfUnit(this.Agent, true);
					float num2 = this.Agent.Position.AsVec2.Distance(currentGlobalPositionOfUnit);
					this.ShouldCatchUpWithFormation = (num2 < num * 2f);
					bool shouldKeepWithFormationInsteadOfMovingToAgent = this.ShouldCatchUpWithFormation && this.Agent.GetOffhandWieldedItemIndex() == EquipmentIndex.ExtraWeaponSlot && this.Agent.Formation.QuerySystem.RangedUnitRatioReadOnly + this.Agent.Formation.QuerySystem.RangedCavalryUnitRatioReadOnly >= 0.5f;
					this.Agent.SetFormationIntegrityData(this.ShouldCatchUpWithFormation ? currentGlobalPositionOfUnit : Vec2.Zero, this.Agent.Formation.CurrentDirection, cachedFormationIntegrityData.AverageVelocityExcludeFarAgents, cachedFormationIntegrityData.AverageMaxUnlimitedSpeedExcludeFarAgents, cachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents, shouldKeepWithFormationInsteadOfMovingToAgent);
				}
			}
			else
			{
				this.ShouldCatchUpWithFormation = false;
			}
			if (!formationFrame)
			{
				this.Agent.SetFormationFrameDisabled();
				return;
			}
			if (this.Agent.TrySetFormationFrame(worldPosition, vec))
			{
				this.Agent.UpdateDirectionChangeTendency();
			}
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00019C46 File Offset: 0x00017E46
		public override void OnRetreating()
		{
			base.OnRetreating();
			this.AdjustSpeedLimit(this.Agent, -1f, false);
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00019C60 File Offset: 0x00017E60
		public override void OnDismount(Agent mount)
		{
			base.OnDismount(mount);
			mount.SetMaximumSpeedLimit(-1f, false);
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00019C78 File Offset: 0x00017E78
		public void SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet behaviorValueSet)
		{
			if (this._lastBehaviorValueSet != behaviorValueSet)
			{
				this._lastBehaviorValueSet = behaviorValueSet;
				switch (behaviorValueSet)
				{
				case HumanAIComponent.BehaviorValueSet.Default:
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.GoToPos, 3f, 7f, 5f, 20f, 6f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Melee, 8f, 7f, 4f, 20f, 1f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Ranged, 2f, 7f, 4f, 20f, 5f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.ChargeHorseback, 2f, 25f, 5f, 30f, 5f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.RangedHorseback, 2f, 15f, 6.5f, 30f, 5.5f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityMelee, 5f, 12f, 7.5f, 30f, 4f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityRanged, 5.5f, 12f, 8f, 30f, 4.5f);
					return;
				case HumanAIComponent.BehaviorValueSet.DefensiveArrangementMove:
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.GoToPos, 3f, 8f, 5f, 20f, 6f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Melee, 4f, 5f, 0f, 20f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Ranged, 0f, 7f, 0f, 20f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.ChargeHorseback, 0f, 7f, 0f, 30f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.RangedHorseback, 0f, 15f, 0f, 30f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityMelee, 5f, 12f, 7.5f, 30f, 9f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityRanged, 0.55f, 12f, 0.8f, 30f, 0.45f);
					return;
				case HumanAIComponent.BehaviorValueSet.Follow:
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.GoToPos, 3f, 7f, 5f, 20f, 6f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Melee, 6f, 7f, 4f, 20f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Ranged, 0f, 7f, 0f, 20f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.ChargeHorseback, 0f, 7f, 0f, 30f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.RangedHorseback, 0f, 15f, 0f, 30f, 0f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityMelee, 5f, 12f, 7.5f, 30f, 9f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityRanged, 0.55f, 12f, 0.8f, 30f, 0.45f);
					return;
				case HumanAIComponent.BehaviorValueSet.DefaultMove:
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.GoToPos, 3f, 7f, 5f, 20f, 6f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Melee, 8f, 7f, 5f, 20f, 0.01f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Ranged, 0.02f, 7f, 0.04f, 20f, 0.03f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.ChargeHorseback, 100f, 3f, 10f, 15f, 0.1f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.RangedHorseback, 0.02f, 15f, 0.065f, 30f, 0.055f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityMelee, 5f, 12f, 7.5f, 30f, 9f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityRanged, 0.55f, 12f, 0.8f, 30f, 0.45f);
					return;
				case HumanAIComponent.BehaviorValueSet.Charge:
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.GoToPos, 3f, 7f, 5f, 20f, 6f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Melee, 8f, 7f, 4f, 20f, 1f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Ranged, 2f, 7f, 4f, 20f, 5f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.ChargeHorseback, 2f, 25f, 5f, 30f, 5f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.RangedHorseback, 0f, 10f, 3f, 20f, 6f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityMelee, 5f, 12f, 7.5f, 30f, 9f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityRanged, 0.55f, 12f, 0.8f, 30f, 0.45f);
					return;
				case HumanAIComponent.BehaviorValueSet.DefaultDetached:
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.GoToPos, 3f, 7f, 5f, 20f, 6f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Melee, 8f, 7f, 4f, 20f, 1f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.Ranged, 0.02f, 7f, 0.04f, 20f, 0.03f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.ChargeHorseback, 2f, 25f, 5f, 30f, 5f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.RangedHorseback, 0.02f, 15f, 0.065f, 30f, 0.055f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityMelee, 3.5f, 7f, 5.5f, 20f, 6.5f);
					this.SetBehaviorParams(HumanAIComponent.AISimpleBehaviorKind.AttackEntityRanged, 0.25f, 7f, 0.45f, 20f, 0.55f);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0001A1FC File Offset: 0x000183FC
		public void RefreshBehaviorValues(MovementOrder.MovementOrderEnum movementOrder, ArrangementOrder.ArrangementOrderEnum arrangementOrder)
		{
			if (this.Agent.IsDetachedFromFormation)
			{
				this.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.DefaultDetached);
				return;
			}
			if (movementOrder == MovementOrder.MovementOrderEnum.Charge || movementOrder == MovementOrder.MovementOrderEnum.ChargeToTarget)
			{
				this.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.Charge);
				return;
			}
			if (movementOrder == MovementOrder.MovementOrderEnum.Follow || arrangementOrder == ArrangementOrder.ArrangementOrderEnum.Column)
			{
				this.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.Follow);
				return;
			}
			if (arrangementOrder != ArrangementOrder.ArrangementOrderEnum.ShieldWall && arrangementOrder != ArrangementOrder.ArrangementOrderEnum.Circle && arrangementOrder != ArrangementOrder.ArrangementOrderEnum.Square)
			{
				this.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.DefaultMove);
				return;
			}
			this.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.DefensiveArrangementMove);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0001A258 File Offset: 0x00018458
		public void ForceDisablePickUpForAgent()
		{
			this._forceDisableItemPickup = true;
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0001A264 File Offset: 0x00018464
		public void SetScriptedPositionAndDirectionTimed(Vec2 position, float directionAsRotationInRadians, float duration)
		{
			this._scriptedFrameTimer = duration;
			WorldPosition worldPosition = this.Agent.GetWorldPosition();
			worldPosition.SetVec2(position);
			this.Agent.SetScriptedPositionAndDirection(ref worldPosition, directionAsRotationInRadians, false, Agent.AIScriptedFrameFlags.None);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0001A29C File Offset: 0x0001849C
		public void DisableTimedScriptedMovement()
		{
			this._scriptedFrameTimer = -1f;
			this.Agent.DisableScriptedMovement();
		}

		// Token: 0x04000302 RID: 770
		private const float AvoidPickUpIfLookAgentIsCloseDistance = 20f;

		// Token: 0x04000303 RID: 771
		private const float AvoidPickUpIfLookAgentIsCloseDistanceSquared = 400f;

		// Token: 0x04000304 RID: 772
		private const float ClosestMountSearchRangeSq = 6400f;

		// Token: 0x04000305 RID: 773
		public static bool FormationSpeedAdjustmentEnabled = true;

		// Token: 0x04000306 RID: 774
		private readonly HumanAIComponent.BehaviorValues[] _behaviorValues;

		// Token: 0x04000307 RID: 775
		private bool _hasNewBehaviorValues;

		// Token: 0x04000308 RID: 776
		private readonly WeakGameEntity[] _tempPickableEntities = new WeakGameEntity[16];

		// Token: 0x04000309 RID: 777
		private readonly UIntPtr[] _pickableItemsId = new UIntPtr[16];

		// Token: 0x0400030A RID: 778
		private SpawnedItemEntity _itemToPickUp;

		// Token: 0x0400030B RID: 779
		private readonly MissionTimer _itemPickUpTickTimer;

		// Token: 0x0400030C RID: 780
		private bool _disablePickUpForAgent;

		// Token: 0x0400030D RID: 781
		private readonly MissionTimer _mountSearchTimer;

		// Token: 0x0400030E RID: 782
		private UsableMissionObject _objectOfInterest;

		// Token: 0x0400030F RID: 783
		private HumanAIComponent.UsableObjectInterestKind _objectInterestKind;

		// Token: 0x04000310 RID: 784
		private HumanAIComponent.BehaviorValueSet _lastBehaviorValueSet;

		// Token: 0x04000312 RID: 786
		private bool _shouldCatchUpWithFormation;

		// Token: 0x04000313 RID: 787
		private bool _forceDisableItemPickup;

		// Token: 0x04000314 RID: 788
		private float _scriptedFrameTimer = -1f;

		// Token: 0x0200042E RID: 1070
		[EngineStruct("behavior_values_struct", false, null)]
		public struct BehaviorValues
		{
			// Token: 0x0600388F RID: 14479 RVA: 0x000E867C File Offset: 0x000E687C
			public float GetValueAt(float x)
			{
				if (x <= this.x2)
				{
					return (this.y2 - this.y1) * x / this.x2 + this.y1;
				}
				if (x <= this.x3)
				{
					return (this.y3 - this.y2) * (x - this.x2) / (this.x3 - this.x2) + this.y2;
				}
				return this.y3;
			}

			// Token: 0x04001952 RID: 6482
			public float y1;

			// Token: 0x04001953 RID: 6483
			public float x2;

			// Token: 0x04001954 RID: 6484
			public float y2;

			// Token: 0x04001955 RID: 6485
			public float x3;

			// Token: 0x04001956 RID: 6486
			public float y3;
		}

		// Token: 0x0200042F RID: 1071
		public enum AISimpleBehaviorKind
		{
			// Token: 0x04001958 RID: 6488
			GoToPos,
			// Token: 0x04001959 RID: 6489
			Melee,
			// Token: 0x0400195A RID: 6490
			Ranged,
			// Token: 0x0400195B RID: 6491
			ChargeHorseback,
			// Token: 0x0400195C RID: 6492
			RangedHorseback,
			// Token: 0x0400195D RID: 6493
			AttackEntityMelee,
			// Token: 0x0400195E RID: 6494
			AttackEntityRanged,
			// Token: 0x0400195F RID: 6495
			Count
		}

		// Token: 0x02000430 RID: 1072
		public enum BehaviorValueSet
		{
			// Token: 0x04001961 RID: 6497
			Default,
			// Token: 0x04001962 RID: 6498
			DefensiveArrangementMove,
			// Token: 0x04001963 RID: 6499
			Follow,
			// Token: 0x04001964 RID: 6500
			DefaultMove,
			// Token: 0x04001965 RID: 6501
			Charge,
			// Token: 0x04001966 RID: 6502
			DefaultDetached,
			// Token: 0x04001967 RID: 6503
			Overriden
		}

		// Token: 0x02000431 RID: 1073
		public enum UsableObjectInterestKind
		{
			// Token: 0x04001969 RID: 6505
			None,
			// Token: 0x0400196A RID: 6506
			MovingTo,
			// Token: 0x0400196B RID: 6507
			Defending,
			// Token: 0x0400196C RID: 6508
			Count
		}
	}
}
