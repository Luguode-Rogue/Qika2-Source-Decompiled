using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000BB RID: 187
	public class ShipOarMachine : UsableMachine, IShipOarScriptComponent
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x000705A1 File Offset: 0x0006E7A1
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x000705A9 File Offset: 0x0006E7A9
		public ResetAnimationOnStopUsageComponent ResetAnimationOnStopUsageComponent { get; private set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x000705B2 File Offset: 0x0006E7B2
		public override bool IsFocusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x000705B8 File Offset: 0x0006E7B8
		protected override void OnInit()
		{
			base.OnInit();
			WeakGameEntity weakEntity;
			WeakGameEntity weakGameEntity;
			ShipOarDeck.LoadOarScriptEntity(base.GameEntity, out weakEntity, ref this._oarExtractedEntitialFrame, ref this._oarRetractedEntitialFrame, out weakGameEntity);
			this._oarEntity = (weakEntity.IsValid ? TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity) : null);
			this._handTargetLocalFrame = (weakGameEntity.IsValid ? weakGameEntity.GetLocalFrame() : MatrixFrame.Identity);
			this._rowIdleActionIndex = ActionIndexCache.Create(this._rowIdleAction);
			this._rowLoopActionIndex = ActionIndexCache.Create(this._rowLoopAction);
			this._rowLoopBackwardActionIndex = ActionIndexCache.Create(this._rowLoopBackwardAction);
			this._rowDeathActionIndex = ActionIndexCache.Create(this._rowDeathAction);
			this._rowSitDownActionIndex = ActionIndexCache.Create(this._rowSitDownAction);
			this._rowStandUpActionIndex = ActionIndexCache.Create(this._rowStandUpAction);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			base.GameEntity.SetHasCustomBoundingBoxValidationSystem(true);
			this._oarMachineBaseBoundingBox = base.GameEntity.ComputeBoundingBoxFromLongestHalfDimension(2f);
			base.DestructionComponent.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnOarDestroyed);
			this.ResetAnimationOnStopUsageComponent = new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, true);
			this.EnemyRangeToStopUsing = 5f;
			base.PilotStandingPoint.SetIsDisabledForPlayersSynched(true);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x000706F4 File Offset: 0x0006E8F4
		public void InitializeOar(MissionOar oar)
		{
			this._oar = oar;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x000706FD File Offset: 0x0006E8FD
		public override void OnDeploymentFinished()
		{
			this.EnsureStandingPointComponents();
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00070708 File Offset: 0x0006E908
		private void EnsureStandingPointComponents()
		{
			if (base.PilotStandingPoint.GetComponent<ResetAnimationOnStopUsageComponent>() == null)
			{
				base.PilotStandingPoint.AddComponent(this.ResetAnimationOnStopUsageComponent);
				base.PilotStandingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
				base.PilotStandingPoint.AddComponent(new OverrideStrikeAndDeathActionDuringUsageComponent(ref ActionIndexCache.act_row_strike, ref this._rowDeathActionIndex));
			}
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0007075E File Offset: 0x0006E95E
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.TickParallel2;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00070768 File Offset: 0x0006E968
		public void ArrangeOarBoundingBox()
		{
			base.GameEntity.SetManualLocalBoundingBox(this._oarMachineBaseBoundingBox);
			base.GameEntity.Parent.SetBoundingboxDirty();
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000707A0 File Offset: 0x0006E9A0
		protected override void OnBoundingBoxValidate()
		{
			BoundingBox boundingBox = base.GameEntity.ComputeBoundingBoxIncludeChildren();
			boundingBox.RelaxWithBoundingBox(this._oarMachineBaseBoundingBox);
			boundingBox.RecomputeRadius();
			base.GameEntity.RelaxLocalBoundingBox(boundingBox);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x000707E0 File Offset: 0x0006E9E0
		public bool CheckOarMachineFlags(bool editMode)
		{
			foreach (WeakGameEntity entityId in base.GameEntity.GetChildren())
			{
				if (!entityId.EntityFlags.HasAnyFlag(EntityFlags.DontSaveToScene) && !entityId.EntityFlags.HasAnyFlag(EntityFlags.DoesNotAffectParentsLocalBb))
				{
					string msg = string.Concat(new string[]
					{
						"Root Entity: ",
						base.GameEntity.Root.Name,
						" ",
						base.GameEntity.Name,
						"'s child ",
						entityId.Name,
						" must have Does not Affect Parent's Local Bounding Box flag."
					});
					if (editMode)
					{
						MBEditor.AddEntityWarning(entityId, msg);
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x000708D0 File Offset: 0x0006EAD0
		public void SetSlowDownPhaseForDuration(float slowDownMultiplier, float slowDownDuration)
		{
			this._oar.SetSlowDownPhaseForDuration(slowDownMultiplier, slowDownDuration);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000708E0 File Offset: 0x0006EAE0
		public void RegisterRampEntityDisablingOar(GameEntity rampEntity)
		{
			if (this._disablingAttachmentRampEntities.Count == 0)
			{
				if (base.PilotStandingPoint.HasUser)
				{
					base.PilotStandingPoint.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				else if (base.PilotStandingPoint.HasAIMovingTo)
				{
					base.PilotStandingPoint.MovingAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				base.PilotStandingPoint.SetIsDeactivatedSynched(true);
			}
			if (!this._disablingAttachmentRampEntities.Contains(rampEntity))
			{
				this._disablingAttachmentRampEntities.Add(rampEntity);
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00070960 File Offset: 0x0006EB60
		public void DeregisterRampEntityDisablingOar(GameEntity rampEntity)
		{
			if (this._disablingAttachmentRampEntities.Remove(rampEntity) && this._disablingAttachmentRampEntities.Count == 0)
			{
				base.PilotStandingPoint.SetIsDeactivatedSynched(false);
			}
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00070989 File Offset: 0x0006EB89
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0007098C File Offset: 0x0006EB8C
		public override void OnPilotAssignedDuringSpawn()
		{
			this.EnsureStandingPointComponents();
			this._lastPilotAgent = base.PilotAgent;
			this._isPilotSitting = true;
			base.PilotAgent.SetActionChannel(0, this._rowIdleActionIndex, false, (AnimFlags)0UL, 0f, 1f, 0f, 0f, 1f, false, -0.2f, 0, true);
			Vec3 animationDisplacementAtProgress = MBAnimation.GetAnimationDisplacementAtProgress(MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, this._rowSitDownActionIndex), 1f);
			MatrixFrame globalFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
			globalFrame.rotation.Orthonormalize();
			Vec3 position = globalFrame.TransformToParent(animationDisplacementAtProgress);
			Vec2 asVec = globalFrame.rotation.f.AsVec2;
			Vec2 vec = asVec.Normalized();
			base.PilotAgent.TeleportToPosition(position);
			base.PilotAgent.DisableScriptedMovement();
			base.PilotAgent.SetMovementDirection(vec);
			Agent pilotAgent = base.PilotAgent;
			asVec = position.AsVec2;
			Vec3 vec2 = vec.ToVec3(0f);
			pilotAgent.SetTargetPositionAndDirection(asVec, vec2);
			this._oar.SetOarForceMultiplierFromUserAgent(MissionGameModels.Current.MissionShipParametersModel.CalculateOarForceMultiplier(base.PilotAgent, 1f));
			this._oar.OnPilotAssignedDuringSpawn();
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00070ACA File Offset: 0x0006ECCA
		public void StartDelayedPilotRemoval(Agent.StopUsingGameObjectFlags flags)
		{
			if (this._pilotRemovalTime.Item1 <= 0f)
			{
				this._pilotRemovalTime = new ValueTuple<float, Agent.StopUsingGameObjectFlags>(Mission.Current.CurrentTime + MBRandom.RandomFloat * 2f, flags);
			}
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00070B00 File Offset: 0x0006ED00
		protected override void OnTickParallel2(float dt)
		{
			MatrixFrame matrixFrame;
			if (this._lastPilotAgent != base.PilotAgent)
			{
				UsableMissionObject pilotStandingPoint = base.PilotStandingPoint;
				matrixFrame = MatrixFrame.Identity;
				pilotStandingPoint.SetCustomLocalFrame(matrixFrame);
				base.PilotStandingPoint.LockUserFrames = true;
				this._isPilotSitting = false;
				if (base.PilotAgent != null)
				{
					WorldFrame userFrameForAgent = base.PilotStandingPoint.GetUserFrameForAgent(base.PilotAgent);
					Agent pilotAgent = base.PilotAgent;
					Vec2 vec = userFrameForAgent.Origin.AsVec2;
					pilotAgent.SetTargetPositionAndDirection(vec, userFrameForAgent.Rotation.f);
					base.PilotAgent.SetScriptedFlags(base.PilotAgent.GetScriptedFlags() | Agent.AIScriptedFrameFlags.NoAttack);
					this._oar.SetOarForceMultiplierFromUserAgent(MissionGameModels.Current.MissionShipParametersModel.CalculateOarForceMultiplier(base.PilotAgent, 1f));
				}
			}
			this._lastPilotAgent = base.PilotAgent;
			bool flag = base.PilotAgent != null;
			bool flag2 = false;
			this._oar.SetUsed(flag, flag ? base.PilotAgent.Index : -1);
			MissionOar oar = this._oar;
			matrixFrame = base.GameEntity.GetLocalFrame();
			MatrixFrame localFrame = this._oarEntity.GetLocalFrame();
			MatrixFrame matrixFrame2 = oar.ComputeOarEntityFrame(dt, matrixFrame, localFrame, this._oarExtractedEntitialFrame, this._oarRetractedEntitialFrame, this._lastIdleTime, false);
			this._oarEntity.SetLocalFrame(ref matrixFrame2, false);
			if (flag)
			{
				if (this._pilotRemovalTime.Item1 > 0f && this._pilotRemovalTime.Item1 < Mission.Current.CurrentTime)
				{
					base.PilotAgent.StopUsingGameObjectMT(true, this._pilotRemovalTime.Item2);
					this._pilotRemovalTime = new ValueTuple<float, Agent.StopUsingGameObjectFlags>(0f, Agent.StopUsingGameObjectFlags.None);
				}
				else if (!this._isPilotSitting)
				{
					if (base.PilotAgent.GetCurrentAction(0) != this._rowStandUpActionIndex)
					{
						if (base.PilotAgent.MovementLockedState != AgentMovementLockedState.None)
						{
							MatrixFrame globalFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
							Agent pilotAgent2 = base.PilotAgent;
							Vec2 asVec = globalFrame.origin.AsVec2;
							Vec3 vec2 = this._oar.OwnerShip.Physics.LinearVelocity;
							Vec2 vec = asVec - vec2.AsVec2 * dt;
							pilotAgent2.SetTargetPositionAndDirection(vec, globalFrame.rotation.f);
							base.PilotStandingPoint.LockUserFrames = true;
							vec = globalFrame.rotation.f.AsVec2;
							if (Vec2.DotProduct(vec.Normalized(), base.PilotAgent.GetMovementDirection()) > 0.99f)
							{
								vec = base.PilotAgent.GetTargetPosition();
								vec2 = base.PilotAgent.Position;
								if (vec.DistanceSquared(vec2.AsVec2) < 0.01f)
								{
									base.PilotAgent.ClearTargetFrame();
									base.PilotAgent.SetActionChannel(0, this._rowSitDownActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
									base.PilotStandingPoint.LockUserFrames = false;
								}
							}
						}
						else if (base.PilotAgent.GetCurrentAction(0) == this._rowSitDownActionIndex)
						{
							MatrixFrame globalFrame2 = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
							Agent pilotAgent3 = base.PilotAgent;
							Vec2 vec = globalFrame2.origin.AsVec2;
							pilotAgent3.SetTargetPositionAndDirection(vec, globalFrame2.rotation.f);
							base.PilotAgent.ClearTargetFrame();
							base.PilotStandingPoint.LockUserFrames = false;
							if (base.PilotAgent.GetCurrentActionProgress(0) > 0.99f)
							{
								this._isPilotSitting = true;
								base.PilotAgent.SetActionChannel(0, ActionIndexCache.act_usage_row_idle_no_hold, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							}
							else if (base.PilotAgent.GetCurrentActionProgress(0) > 0.25f)
							{
								flag2 = true;
							}
						}
						else
						{
							base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
				}
				else
				{
					int animationIndexOfAction = MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, this._rowSitDownActionIndex);
					UsableMissionObject pilotStandingPoint2 = base.PilotStandingPoint;
					Mat3 identity = Mat3.Identity;
					Vec3 vec2 = MBAnimation.GetAnimationDisplacementAtProgress(animationIndexOfAction, 1f);
					matrixFrame = new MatrixFrame(ref identity, ref vec2);
					pilotStandingPoint2.SetCustomLocalFrame(matrixFrame);
					base.PilotStandingPoint.LockUserFrames = true;
					if (this._oar.IsExtracted)
					{
						bool flag3 = this._oar.NeededRevolutionRate < 0f;
						float num = ((this._oar.VisualPhase + 1.5707964f) / 6.2831855f + 1f) % 1f;
						if (flag3)
						{
							num = 1f - num;
						}
						bool flag4 = this._oar.IsInRowingMotion();
						ActionIndexCache actionIndexCache;
						float startProgress;
						if (flag4)
						{
							actionIndexCache = (flag3 ? this._rowLoopBackwardActionIndex : this._rowLoopActionIndex);
							startProgress = 0f;
						}
						else
						{
							actionIndexCache = this._rowIdleActionIndex;
							startProgress = MBRandom.RandomFloatWithSeed((uint)(base.PilotAgent.Index * Environment.TickCount), (uint)(this._oar.OwnerShip.Index * 100));
						}
						if (base.PilotAgent.SetActionChannel(0, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, startProgress, false, -0.2f, 0, true) && flag4)
						{
							base.PilotAgent.SetCurrentActionProgress(0, num);
						}
						bool isInBeingStruckAction = base.PilotAgent.IsInBeingStruckAction;
						if (!isInBeingStruckAction && base.PilotAgent.SetActionChannel(1, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, startProgress, false, -0.2f, 0, true) && flag4)
						{
							base.PilotAgent.SetCurrentActionProgress(1, num);
						}
						ActionIndexCache currentAction = base.PilotAgent.GetCurrentAction(0);
						ActionIndexCache currentAction2 = base.PilotAgent.GetCurrentAction(1);
						if (isInBeingStruckAction || (base.PilotAgent.ActionSet.AreActionsAlternatives(currentAction, actionIndexCache) && base.PilotAgent.ActionSet.AreActionsAlternatives(currentAction2, actionIndexCache)))
						{
							MBActionSet actionSet = base.PilotAgent.ActionSet;
							ActionIndexCache actionIndexCache2 = (currentAction2 != ActionIndexCache.act_none) ? currentAction2 : currentAction;
							int animationIndexOfAction2 = MBActionSet.GetAnimationIndexOfAction(actionSet, actionIndexCache2);
							MatrixFrame frame = base.PilotAgent.Frame;
							matrixFrame = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.MainHandBoneIndex, animationIndexOfAction2, num);
							MatrixFrame matrixFrame3 = frame.TransformToParent(matrixFrame);
							matrixFrame = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.OffHandBoneIndex, animationIndexOfAction2, num);
							MatrixFrame matrixFrame4 = frame.TransformToParent(matrixFrame);
							matrixFrame = this._oarEntity.GetGlobalFrame();
							Vec3 vec3 = matrixFrame.rotation.f.NormalizedCopy();
							float num2 = Vec3.DotProduct(vec3, matrixFrame3.origin - matrixFrame4.origin);
							matrixFrame = this._oarEntity.GetGlobalFrame();
							MatrixFrame matrixFrame5 = matrixFrame.TransformToParent(this._handTargetLocalFrame);
							matrixFrame3.origin = matrixFrame5.origin + 0.5f * num2 * vec3;
							matrixFrame4.origin = matrixFrame5.origin - 0.5f * num2 * vec3;
							base.PilotAgent.SetHandInverseKinematicsFrame(matrixFrame4, matrixFrame3);
						}
						else
						{
							base.PilotAgent.ClearHandInverseKinematics();
							base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
					else
					{
						base.PilotAgent.SetActionChannel(0, ActionIndexCache.act_usage_row_idle_no_hold, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						if (!base.PilotAgent.IsInBeingStruckAction)
						{
							base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_usage_row_idle_no_hold, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						}
						base.PilotAgent.ClearHandInverseKinematics();
					}
				}
			}
			else
			{
				UsableMissionObject pilotStandingPoint3 = base.PilotStandingPoint;
				matrixFrame = MatrixFrame.Identity;
				pilotStandingPoint3.SetCustomLocalFrame(matrixFrame);
				base.PilotStandingPoint.LockUserFrames = true;
				this._isPilotSitting = false;
				this._pilotRemovalTime = new ValueTuple<float, Agent.StopUsingGameObjectFlags>(0f, Agent.StopUsingGameObjectFlags.None);
			}
			this.ResetAnimationOnStopUsageComponent.UpdateSuccessfulResetAction((base.PilotAgent != null && (this._isPilotSitting || flag2) && base.PilotAgent.Mission.Mode != MissionMode.Deployment) ? this._rowStandUpActionIndex : ActionIndexCache.act_none);
			if (!flag || !this._oar.IsExtracted)
			{
				this._lastIdleTime = Mission.Current.CurrentTime;
			}
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00071360 File Offset: 0x0006F560
		private void OnOarDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			this._oar.SetUsed(false, -1);
			target.OnDestroyed -= new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnOarDestroyed);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00071381 File Offset: 0x0006F581
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00071388 File Offset: 0x0006F588
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x000713B7 File Offset: 0x0006F5B7
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=4b2SXZG8}Oar", null);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x000713C4 File Offset: 0x0006F5C4
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipOarMachineAI(this);
		}

		// Token: 0x04000914 RID: 2324
		private GameEntity _oarEntity;

		// Token: 0x04000915 RID: 2325
		private MatrixFrame _handTargetLocalFrame;

		// Token: 0x04000916 RID: 2326
		private MatrixFrame _oarExtractedEntitialFrame;

		// Token: 0x04000917 RID: 2327
		private MatrixFrame _oarRetractedEntitialFrame;

		// Token: 0x04000918 RID: 2328
		private MissionOar _oar;

		// Token: 0x04000919 RID: 2329
		private float _lastIdleTime;

		// Token: 0x0400091A RID: 2330
		private ActionIndexCache _rowIdleActionIndex;

		// Token: 0x0400091B RID: 2331
		private ActionIndexCache _rowLoopActionIndex;

		// Token: 0x0400091C RID: 2332
		private ActionIndexCache _rowLoopBackwardActionIndex;

		// Token: 0x0400091D RID: 2333
		private ActionIndexCache _rowDeathActionIndex;

		// Token: 0x0400091E RID: 2334
		private ActionIndexCache _rowSitDownActionIndex;

		// Token: 0x0400091F RID: 2335
		private ActionIndexCache _rowStandUpActionIndex;

		// Token: 0x04000920 RID: 2336
		private bool _isPilotSitting;

		// Token: 0x04000922 RID: 2338
		private Agent _lastPilotAgent;

		// Token: 0x04000923 RID: 2339
		private ValueTuple<float, Agent.StopUsingGameObjectFlags> _pilotRemovalTime;

		// Token: 0x04000924 RID: 2340
		private readonly List<GameEntity> _disablingAttachmentRampEntities = new List<GameEntity>();

		// Token: 0x04000925 RID: 2341
		private BoundingBox _oarMachineBaseBoundingBox;

		// Token: 0x04000926 RID: 2342
		[EditableScriptComponentVariable(true, "")]
		private string _rowIdleAction = "act_usage_row_idle_right";

		// Token: 0x04000927 RID: 2343
		[EditableScriptComponentVariable(true, "")]
		private string _rowLoopAction = "act_usage_row_loop_right";

		// Token: 0x04000928 RID: 2344
		[EditableScriptComponentVariable(true, "")]
		private string _rowLoopBackwardAction = "act_usage_row_loop_right_backward";

		// Token: 0x04000929 RID: 2345
		[EditableScriptComponentVariable(true, "")]
		private string _rowDeathAction = "act_row_death_right";

		// Token: 0x0400092A RID: 2346
		[EditableScriptComponentVariable(true, "")]
		private string _rowSitDownAction = "act_row_sit_down_right";

		// Token: 0x0400092B RID: 2347
		[EditableScriptComponentVariable(true, "")]
		private string _rowStandUpAction = "act_row_stand_up_right";
	}
}
