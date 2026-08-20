using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000357 RID: 855
	public class SiegeWeaponMovementComponent : UsableMissionObjectComponent
	{
		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06003131 RID: 12593 RVA: 0x000C76A3 File Offset: 0x000C58A3
		public bool HasApproachedTarget
		{
			get
			{
				return !this._pathTracker.PathExists() || this._pathTracker.PathTraveledPercentage > 0.7f;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06003132 RID: 12594 RVA: 0x000C76C6 File Offset: 0x000C58C6
		// (set) Token: 0x06003133 RID: 12595 RVA: 0x000C76CE File Offset: 0x000C58CE
		public Vec3 Velocity { get; private set; }

		// Token: 0x06003134 RID: 12596 RVA: 0x000C76D8 File Offset: 0x000C58D8
		protected internal override void OnAdded(Scene scene)
		{
			base.OnAdded(scene);
			this._path = scene.GetPathWithName(this.PathEntityName);
			MatrixFrame matrixFrame = this.MainObject.GameEntity.GetFrame();
			Vec3 scaleVector = matrixFrame.rotation.GetScaleVector();
			this._wheels = GameEntity.CreateFromWeakEntity(this.MainObject.GameEntity).CollectChildrenEntitiesWithTag("wheel");
			this._standingPoints = this.MainObject.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("move");
			this._pathTracker = new PathTracker(this._path, scaleVector);
			this._pathTracker.Reset();
			this.SetTargetFrame();
			MatrixFrame globalFrame = this.MainObject.GameEntity.GetGlobalFrame();
			this._standingPointLocalIKFrames = new MatrixFrame[this._standingPoints.Count];
			for (int i = 0; i < this._standingPoints.Count; i++)
			{
				MatrixFrame[] standingPointLocalIKFrames = this._standingPointLocalIKFrames;
				int num = i;
				matrixFrame = this._standingPoints[i].GameEntity.GetGlobalFrame();
				standingPointLocalIKFrames[num] = matrixFrame.TransformToLocal(globalFrame);
				this._standingPoints[i].AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
			}
			this.Velocity = Vec3.Zero;
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x000C7814 File Offset: 0x000C5A14
		public void HighlightPath()
		{
			MatrixFrame[] array = new MatrixFrame[this._path.NumberOfPoints];
			this._path.GetPoints(array);
			for (int i = 1; i < this._path.NumberOfPoints; i++)
			{
				MatrixFrame matrixFrame = array[i];
			}
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x000C7864 File Offset: 0x000C5A64
		public void SetupGhostEntity()
		{
			Path pathWithName = this.MainObject.Scene.GetPathWithName(this.PathEntityName);
			Vec3 scaleVector = this.MainObject.GameEntity.GetFrame().rotation.GetScaleVector();
			this._pathTracker = new PathTracker(pathWithName, scaleVector);
			this._ghostEntityPathTracker = new PathTracker(pathWithName, scaleVector);
			this._ghostObjectPos = ((pathWithName != null) ? pathWithName.GetTotalLength() : 0f);
			this._wheels = GameEntity.CreateFromWeakEntity(this.MainObject.GameEntity).CollectChildrenEntitiesWithTag("wheel");
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06003137 RID: 12599 RVA: 0x000C78FF File Offset: 0x000C5AFF
		public bool HasArrivedAtTarget
		{
			get
			{
				return !this._pathTracker.PathExists() || this._pathTracker.HasReachedEnd;
			}
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x000C791C File Offset: 0x000C5B1C
		private void SetPath()
		{
			Path pathWithName = this.MainObject.Scene.GetPathWithName(this.PathEntityName);
			Vec3 scaleVector = this.MainObject.GameEntity.GetFrame().rotation.GetScaleVector();
			this._pathTracker = new PathTracker(pathWithName, scaleVector);
			this._ghostEntityPathTracker = new PathTracker(pathWithName, scaleVector);
			this._ghostObjectPos = ((pathWithName != null) ? pathWithName.GetTotalLength() : 0f);
			this.UpdateGhostObject(0f);
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06003139 RID: 12601 RVA: 0x000C79A2 File Offset: 0x000C5BA2
		// (set) Token: 0x0600313A RID: 12602 RVA: 0x000C79AA File Offset: 0x000C5BAA
		public float CurrentSpeed { get; private set; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x000C79B3 File Offset: 0x000C5BB3
		// (set) Token: 0x0600313C RID: 12604 RVA: 0x000C79BB File Offset: 0x000C5BBB
		public int MovementSoundCodeID { get; set; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x0600313D RID: 12605 RVA: 0x000C79C4 File Offset: 0x000C5BC4
		// (set) Token: 0x0600313E RID: 12606 RVA: 0x000C79CC File Offset: 0x000C5BCC
		public float MinSpeed { get; set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x0600313F RID: 12607 RVA: 0x000C79D5 File Offset: 0x000C5BD5
		// (set) Token: 0x06003140 RID: 12608 RVA: 0x000C79DD File Offset: 0x000C5BDD
		public float MaxSpeed { get; set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x000C79E6 File Offset: 0x000C5BE6
		// (set) Token: 0x06003142 RID: 12610 RVA: 0x000C79EE File Offset: 0x000C5BEE
		public string PathEntityName { get; set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x000C79F7 File Offset: 0x000C5BF7
		// (set) Token: 0x06003144 RID: 12612 RVA: 0x000C79FF File Offset: 0x000C5BFF
		public float GhostEntitySpeedMultiplier { get; set; }

		// Token: 0x17000939 RID: 2361
		// (set) Token: 0x06003145 RID: 12613 RVA: 0x000C7A08 File Offset: 0x000C5C08
		public float WheelDiameter
		{
			set
			{
				this._wheelDiameter = value;
				this._wheelCircumference = this._wheelDiameter * 3.1415927f;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06003146 RID: 12614 RVA: 0x000C7A23 File Offset: 0x000C5C23
		// (set) Token: 0x06003147 RID: 12615 RVA: 0x000C7A2B File Offset: 0x000C5C2B
		public SynchedMissionObject MainObject { get; set; }

		// Token: 0x06003148 RID: 12616 RVA: 0x000C7A34 File Offset: 0x000C5C34
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.UpdateGhostObject(dt);
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x000C7A44 File Offset: 0x000C5C44
		public void SetGhostVisibility(bool isVisible)
		{
			this.MainObject.GameEntity.CollectChildrenEntitiesWithTag("ghost_object").FirstOrDefault<WeakGameEntity>().SetVisibilityExcludeParents(isVisible);
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x000C7A77 File Offset: 0x000C5C77
		public void OnEditorInit()
		{
			this.SetPath();
			this._wheels = GameEntity.CreateFromWeakEntity(this.MainObject.GameEntity).CollectChildrenEntitiesWithTag("wheel");
		}

		// Token: 0x0600314B RID: 12619 RVA: 0x000C7AA0 File Offset: 0x000C5CA0
		private void UpdateGhostObject(float dt)
		{
			if (this._pathTracker.HasChanged)
			{
				this.SetPath();
				this._pathTracker.Advance(this._pathTracker.GetPathLength());
				this._ghostEntityPathTracker.Advance(this._ghostEntityPathTracker.GetPathLength());
			}
			List<WeakGameEntity> list = this.MainObject.GameEntity.CollectChildrenEntitiesWithTag("ghost_object");
			if (this.MainObject.GameEntity.IsSelectedOnEditor())
			{
				if (this._pathTracker.IsValid)
				{
					float num = 10f;
					if (Input.DebugInput.IsShiftDown())
					{
						num = 1f;
					}
					if (Input.DebugInput.IsKeyDown(InputKey.MouseScrollUp))
					{
						this._ghostObjectPos += dt * num;
					}
					else if (Input.DebugInput.IsKeyDown(InputKey.MouseScrollDown))
					{
						this._ghostObjectPos -= dt * num;
					}
					this._ghostObjectPos = MBMath.ClampFloat(this._ghostObjectPos, 0f, this._pathTracker.GetPathLength());
				}
				else
				{
					this._ghostObjectPos = 0f;
				}
			}
			if (list.Count > 0)
			{
				WeakGameEntity weakGameEntity = list[0];
				IPathHolder pathHolder;
				if ((pathHolder = (this.MainObject as IPathHolder)) != null && pathHolder.EditorGhostEntityMove)
				{
					if (this._ghostEntityPathTracker.IsValid)
					{
						this._ghostEntityPathTracker.Advance(0.05f * this.GhostEntitySpeedMultiplier);
						MatrixFrame matrixFrame = this.LinearInterpolatedIK(ref this._ghostEntityPathTracker);
						weakGameEntity.SetGlobalFrame(matrixFrame, true);
						if (this._ghostEntityPathTracker.HasReachedEnd)
						{
							this._ghostEntityPathTracker.Reset();
							return;
						}
					}
				}
				else if (this._pathTracker.IsValid)
				{
					this._pathTracker.Advance(this._ghostObjectPos);
					MatrixFrame matrixFrame2 = this.LinearInterpolatedIK(ref this._pathTracker);
					MatrixFrame matrixFrame3 = this.FindGroundFrameForWheels(ref matrixFrame2);
					weakGameEntity.SetGlobalFrame(matrixFrame3, true);
					this._pathTracker.Reset();
				}
			}
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x000C7C84 File Offset: 0x000C5E84
		private void RotateWheels(float angleInRadian)
		{
			foreach (GameEntity gameEntity in this._wheels)
			{
				MatrixFrame frame = gameEntity.GetFrame();
				frame.rotation.RotateAboutSide(angleInRadian);
				gameEntity.SetFrame(ref frame, true);
			}
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x000C7CEC File Offset: 0x000C5EEC
		private MatrixFrame LinearInterpolatedIK(ref PathTracker pathTracker)
		{
			MatrixFrame matrixFrame;
			Vec3 vec;
			pathTracker.CurrentFrameAndColor(out matrixFrame, out vec);
			MatrixFrame matrixFrame2 = this.FindGroundFrameForWheels(ref matrixFrame);
			return MatrixFrame.Lerp(matrixFrame, matrixFrame2, vec.x);
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x000C7D1C File Offset: 0x000C5F1C
		public void SetDistanceTraveledAsClient(float distance)
		{
			this._advancementError = distance - this._pathTracker.TotalDistanceTraveled;
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x000C7D31 File Offset: 0x000C5F31
		public override bool IsOnTickRequired()
		{
			return true;
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x000C7D34 File Offset: 0x000C5F34
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._ghostEntityPathTracker != null)
			{
				this.UpdateGhostObject(dt);
			}
			if (!this._pathTracker.PathExists() || this._pathTracker.HasReachedEnd)
			{
				this.CurrentSpeed = 0f;
				if (!GameNetwork.IsClientOrReplay)
				{
					foreach (StandingPoint standingPoint in this._standingPoints)
					{
						standingPoint.SetIsDeactivatedSynched(true);
					}
				}
			}
			this.TickSound();
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x000C7DD0 File Offset: 0x000C5FD0
		public void TickParallelManually(float dt)
		{
			if (this._pathTracker.PathExists() && !this._pathTracker.HasReachedEnd)
			{
				int num = 0;
				foreach (StandingPoint standingPoint in this._standingPoints)
				{
					if (standingPoint.HasUser && !standingPoint.UserAgent.IsInBeingStruckAction)
					{
						num++;
					}
				}
				if (num > 0)
				{
					int count = this._standingPoints.Count;
					this.CurrentSpeed = MBMath.Lerp(this.MinSpeed, this.MaxSpeed, (float)(num - 1) / (float)(count - 1), 1E-05f);
					MatrixFrame globalFrame = this.MainObject.GameEntity.GetGlobalFrame();
					for (int i = 0; i < this._standingPoints.Count; i++)
					{
						StandingPoint standingPoint2 = this._standingPoints[i];
						if (standingPoint2.HasUser)
						{
							Agent userAgent = standingPoint2.UserAgent;
							ActionIndexCache action = userAgent.GetCurrentAction(0);
							ActionIndexCache action2 = userAgent.GetCurrentAction(1);
							if (action != ActionIndexCache.act_usage_siege_machine_push)
							{
								if (userAgent.SetActionChannel(0, ActionIndexCache.act_usage_siege_machine_push, false, (AnimFlags)0UL, 0f, this.CurrentSpeed, MBAnimation.GetAnimationBlendInPeriod(MBActionSet.GetAnimationIndexOfAction(userAgent.ActionSet, ActionIndexCache.act_usage_siege_machine_push)) * this.CurrentSpeed, 0.4f, 0f, false, -0.2f, 0, true))
								{
									action = ActionIndexCache.act_usage_siege_machine_push;
								}
								else if (MBMath.IsBetween((int)userAgent.GetCurrentActionType(0), 48, 52) && action != ActionIndexCache.act_strike_bent_over && userAgent.SetActionChannel(0, ActionIndexCache.act_strike_bent_over, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
								{
									action = ActionIndexCache.act_strike_bent_over;
								}
							}
							if (action2 != ActionIndexCache.act_usage_siege_machine_push)
							{
								if (userAgent.SetActionChannel(1, ActionIndexCache.act_usage_siege_machine_push, false, (AnimFlags)0UL, 0f, this.CurrentSpeed, MBAnimation.GetAnimationBlendInPeriod(MBActionSet.GetAnimationIndexOfAction(userAgent.ActionSet, ActionIndexCache.act_usage_siege_machine_push)) * this.CurrentSpeed, 0.4f, 0f, false, -0.2f, 0, true))
								{
									action2 = ActionIndexCache.act_usage_siege_machine_push;
								}
								else if (MBMath.IsBetween((int)userAgent.GetCurrentActionType(1), 48, 52) && action2 != ActionIndexCache.act_strike_bent_over && userAgent.SetActionChannel(1, ActionIndexCache.act_strike_bent_over, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
								{
									action2 = ActionIndexCache.act_strike_bent_over;
								}
							}
							if (action == ActionIndexCache.act_usage_siege_machine_push)
							{
								userAgent.SetCurrentActionSpeed(0, this.CurrentSpeed);
							}
							if (action2 == ActionIndexCache.act_usage_siege_machine_push)
							{
								userAgent.SetCurrentActionSpeed(1, this.CurrentSpeed);
							}
							if ((action == ActionIndexCache.act_usage_siege_machine_push || action == ActionIndexCache.act_strike_bent_over) && (action2 == ActionIndexCache.act_usage_siege_machine_push || action2 == ActionIndexCache.act_strike_bent_over))
							{
								standingPoint2.UserAgent.SetHandInverseKinematicsFrameForMissionObjectUsage(this._standingPointLocalIKFrames[i], globalFrame, 0f);
							}
							else
							{
								standingPoint2.UserAgent.ClearHandInverseKinematics();
								if (!GameNetwork.IsClientOrReplay && userAgent.Controller != AgentControllerType.AI)
								{
									userAgent.StopUsingGameObjectMT(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
						}
					}
				}
				else
				{
					this.CurrentSpeed = this._advancementError;
				}
				if (!this.CurrentSpeed.ApproximatelyEqualsTo(0f, 1E-05f))
				{
					float num2 = this.CurrentSpeed * dt;
					if (!this._advancementError.ApproximatelyEqualsTo(0f, 1E-05f))
					{
						float num3 = 3f * this.CurrentSpeed * dt * (float)MathF.Sign(this._advancementError);
						if (MathF.Abs(num3) >= MathF.Abs(this._advancementError))
						{
							num3 = this._advancementError;
							this._advancementError = 0f;
						}
						else
						{
							this._advancementError -= num3;
						}
						num2 += num3;
					}
					this._pathTracker.Advance(num2);
					this.SetTargetFrame();
					float angleInRadian = num2 / this._wheelCircumference * 2f * 3.1415927f;
					this.RotateWheels(angleInRadian);
					if (GameNetwork.IsServerOrRecorder && this._pathTracker.TotalDistanceTraveled - this._lastSynchronizedDistance > 1f)
					{
						this._lastSynchronizedDistance = this._pathTracker.TotalDistanceTraveled;
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SetSiegeMachineMovementDistance(this.MainObject.Id, this._lastSynchronizedDistance));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
					}
				}
			}
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x000C8268 File Offset: 0x000C6468
		public MatrixFrame GetInitialFrame()
		{
			PathTracker pathTracker = new PathTracker(this._path, Vec3.One);
			pathTracker.Reset();
			return this.LinearInterpolatedIK(ref pathTracker);
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x000C8294 File Offset: 0x000C6494
		private void SetTargetFrame()
		{
			if (!this._pathTracker.PathExists())
			{
				return;
			}
			MatrixFrame matrixFrame = this.LinearInterpolatedIK(ref this._pathTracker);
			WeakGameEntity gameEntity = this.MainObject.GameEntity;
			this.Velocity = gameEntity.GlobalPosition;
			gameEntity.SetGlobalFrame(matrixFrame, false);
			this.Velocity = (gameEntity.GlobalPosition - this.Velocity).NormalizedCopy() * this.CurrentSpeed;
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x000C830C File Offset: 0x000C650C
		public MatrixFrame GetTargetFrame()
		{
			float totalDistanceTraveled = this._pathTracker.TotalDistanceTraveled;
			this._pathTracker.Advance(1000000f);
			MatrixFrame currentFrame = this._pathTracker.CurrentFrame;
			this._pathTracker.Reset();
			this._pathTracker.Advance(totalDistanceTraveled);
			return currentFrame;
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x000C8357 File Offset: 0x000C6557
		public void SetDestinationNavMeshIdState(bool enabled)
		{
			if (this.NavMeshIdToDisableOnDestination != -1)
			{
				Mission.Current.Scene.SetAbilityOfFacesWithId(this.NavMeshIdToDisableOnDestination, enabled);
			}
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x000C837C File Offset: 0x000C657C
		public void MoveToTargetAsClient()
		{
			if (this._pathTracker.IsValid)
			{
				float totalDistanceTraveled = this._pathTracker.TotalDistanceTraveled;
				this._pathTracker.Advance(1000000f);
				this.SetTargetFrame();
				float angleInRadian = (this._pathTracker.TotalDistanceTraveled - totalDistanceTraveled) / this._wheelCircumference * 2f * 3.1415927f;
				this.RotateWheels(angleInRadian);
			}
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x000C83E0 File Offset: 0x000C65E0
		private void TickSound()
		{
			if (this.CurrentSpeed > 0f)
			{
				this.PlayMovementSound();
				return;
			}
			this.StopMovementSound();
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x000C83FC File Offset: 0x000C65FC
		private void PlayMovementSound()
		{
			if (!this._isMoveSoundPlaying)
			{
				this._movementSound = SoundEvent.CreateEvent(this.MovementSoundCodeID, this.MainObject.GameEntity.Scene);
				this._movementSound.Play();
				this._isMoveSoundPlaying = true;
			}
			this._movementSound.SetPosition(this.MainObject.GameEntity.GlobalPosition);
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x000C8466 File Offset: 0x000C6666
		private void StopMovementSound()
		{
			if (this._isMoveSoundPlaying)
			{
				this._movementSound.Stop();
				this._isMoveSoundPlaying = false;
			}
		}

		// Token: 0x0600315A RID: 12634 RVA: 0x000C8482 File Offset: 0x000C6682
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			this.CurrentSpeed = 0f;
			this._lastSynchronizedDistance = 0f;
			this._advancementError = 0f;
			this._pathTracker.Reset();
			this.SetTargetFrame();
		}

		// Token: 0x0600315B RID: 12635 RVA: 0x000C84BC File Offset: 0x000C66BC
		public float GetTotalDistanceTraveledForPathTracker()
		{
			return this._pathTracker.TotalDistanceTraveled;
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x000C84C9 File Offset: 0x000C66C9
		private MatrixFrame FindGroundFrameForWheels(ref MatrixFrame frame)
		{
			return SiegeWeaponMovementComponent.FindGroundFrameForWheelsStatic(ref frame, this.AxleLength, this._wheelDiameter, this.MainObject.GameEntity, this._wheels, this.MainObject.Scene);
		}

		// Token: 0x0600315D RID: 12637 RVA: 0x000C84F9 File Offset: 0x000C66F9
		public void SetTotalDistanceTraveledForPathTracker(float distanceTraveled)
		{
			this._pathTracker.TotalDistanceTraveled = distanceTraveled;
		}

		// Token: 0x0600315E RID: 12638 RVA: 0x000C8507 File Offset: 0x000C6707
		public void SetTargetFrameForPathTracker()
		{
			this.SetTargetFrame();
		}

		// Token: 0x0600315F RID: 12639 RVA: 0x000C8510 File Offset: 0x000C6710
		public static MatrixFrame FindGroundFrameForWheelsStatic(ref MatrixFrame frame, float axleLength, float wheelDiameter, WeakGameEntity gameEntity, List<GameEntity> wheels, Scene scene)
		{
			Vec3.StackArray8Vec3 stackArray8Vec = default(Vec3.StackArray8Vec3);
			bool visibilityExcludeParents = gameEntity.GetVisibilityExcludeParents();
			if (visibilityExcludeParents)
			{
				gameEntity.SetVisibilityExcludeParents(false);
			}
			int num = 0;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				foreach (GameEntity gameEntity2 in wheels)
				{
					Vec3 v = frame.TransformToParent(gameEntity2.GetFrame().origin);
					Vec3 vec = v + frame.rotation.s * axleLength + (wheelDiameter * 0.5f + 0.5f) * frame.rotation.u;
					Vec3 vec2 = v - frame.rotation.s * axleLength + (wheelDiameter * 0.5f + 0.5f) * frame.rotation.u;
					vec.z = scene.GetGroundHeightAtPosition(vec, BodyFlags.CommonCollisionExcludeFlags);
					vec2.z = scene.GetGroundHeightAtPosition(vec2, BodyFlags.CommonCollisionExcludeFlags);
					stackArray8Vec[num++] = vec;
					stackArray8Vec[num++] = vec2;
				}
			}
			if (visibilityExcludeParents)
			{
				gameEntity.SetVisibilityExcludeParents(true);
			}
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			Vec3 vec3 = default(Vec3);
			for (int i = 0; i < num; i++)
			{
				vec3 += stackArray8Vec[i];
			}
			vec3 /= (float)num;
			for (int j = 0; j < num; j++)
			{
				Vec3 vec4 = stackArray8Vec[j] - vec3;
				num2 += vec4.x * vec4.x;
				num3 += vec4.x * vec4.y;
				num4 += vec4.y * vec4.y;
				num5 += vec4.x * vec4.z;
				num6 += vec4.y * vec4.z;
			}
			float num7 = num2 * num4 - num3 * num3;
			float x = (num6 * num3 - num5 * num4) / num7;
			float y = (num3 * num5 - num2 * num6) / num7;
			MatrixFrame matrixFrame;
			matrixFrame.origin = vec3;
			matrixFrame.rotation.u = new Vec3(x, y, 1f, -1f);
			matrixFrame.rotation.u.Normalize();
			matrixFrame.rotation.f = frame.rotation.f;
			matrixFrame.rotation.f = matrixFrame.rotation.f - Vec3.DotProduct(matrixFrame.rotation.f, matrixFrame.rotation.u) * matrixFrame.rotation.u;
			matrixFrame.rotation.f.Normalize();
			matrixFrame.rotation.s = Vec3.CrossProduct(matrixFrame.rotation.f, matrixFrame.rotation.u);
			matrixFrame.rotation.s.Normalize();
			return matrixFrame;
		}

		// Token: 0x0400149A RID: 5274
		public const string GhostObjectTag = "ghost_object";

		// Token: 0x0400149B RID: 5275
		private const string WheelTag = "wheel";

		// Token: 0x0400149C RID: 5276
		public const string MoveStandingPointTag = "move";

		// Token: 0x0400149D RID: 5277
		public float AxleLength = 2.45f;

		// Token: 0x0400149E RID: 5278
		public int NavMeshIdToDisableOnDestination = -1;

		// Token: 0x0400149F RID: 5279
		private float _ghostObjectPos;

		// Token: 0x040014A0 RID: 5280
		private List<GameEntity> _wheels;

		// Token: 0x040014A1 RID: 5281
		private List<StandingPoint> _standingPoints;

		// Token: 0x040014A2 RID: 5282
		private MatrixFrame[] _standingPointLocalIKFrames;

		// Token: 0x040014A3 RID: 5283
		private SoundEvent _movementSound;

		// Token: 0x040014A4 RID: 5284
		private float _wheelCircumference;

		// Token: 0x040014A5 RID: 5285
		private bool _isMoveSoundPlaying;

		// Token: 0x040014A6 RID: 5286
		private float _wheelDiameter;

		// Token: 0x040014A7 RID: 5287
		private Path _path;

		// Token: 0x040014A8 RID: 5288
		private PathTracker _pathTracker;

		// Token: 0x040014A9 RID: 5289
		private PathTracker _ghostEntityPathTracker;

		// Token: 0x040014AA RID: 5290
		private float _advancementError;

		// Token: 0x040014AB RID: 5291
		private float _lastSynchronizedDistance;
	}
}
