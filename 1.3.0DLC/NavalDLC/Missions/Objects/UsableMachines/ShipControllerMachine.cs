using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B8 RID: 184
	public class ShipControllerMachine : UsableMachine
	{
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0006F36E File Offset: 0x0006D56E
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x0006F376 File Offset: 0x0006D576
		public GameEntity ControllerEntity { get; private set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0006F37F File Offset: 0x0006D57F
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x0006F387 File Offset: 0x0006D587
		public MissionShip AttachedShip { get; private set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0006F390 File Offset: 0x0006D590
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x0006F398 File Offset: 0x0006D598
		public GameEntity HandTargetEntity { get; private set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0006F3A1 File Offset: 0x0006D5A1
		public Vec3 BackCameraOffset
		{
			get
			{
				return this._cameraOffset;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0006F3A9 File Offset: 0x0006D5A9
		public float CaptureTimer
		{
			get
			{
				return this._captureTimer;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x0006F3B1 File Offset: 0x0006D5B1
		public Vec3 ShoulderCameraOffset
		{
			get
			{
				return this._shoulderCameraOffset;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0006F3B9 File Offset: 0x0006D5B9
		public Vec3 FrontCameraOffset
		{
			get
			{
				return this._frontCameraOffset;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0006F3C1 File Offset: 0x0006D5C1
		public float ShoulderCameraDistance
		{
			get
			{
				return this._shoulderCameraDistance;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0006F3C9 File Offset: 0x0006D5C9
		public float FrontCameraDistance
		{
			get
			{
				return this._frontCameraDistance;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x0006F3D1 File Offset: 0x0006D5D1
		public float BackCameraFovMultiplier
		{
			get
			{
				return this._cameraFovMultiplier;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0006F3D9 File Offset: 0x0006D5D9
		public float ShoulderCameraFovMultiplier
		{
			get
			{
				return this._shoulderCameraFovMultiplier;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0006F3E1 File Offset: 0x0006D5E1
		public float FrontCameraFovMultiplier
		{
			get
			{
				return this._frontCameraFovMultiplier;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0006F3E9 File Offset: 0x0006D5E9
		public Vec3 BackCameraTargetLocalPosition
		{
			get
			{
				GameEntity cameraTargetEntity = this._cameraTargetEntity;
				if (cameraTargetEntity == null)
				{
					return Vec3.Zero;
				}
				return cameraTargetEntity.GetFrame().origin;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x0006F405 File Offset: 0x0006D605
		public Vec3 ShoulderCameraTargetLocalPosition
		{
			get
			{
				GameEntity shoulderCameraTargetEntity = this._shoulderCameraTargetEntity;
				if (shoulderCameraTargetEntity == null)
				{
					return Vec3.Zero;
				}
				return shoulderCameraTargetEntity.GetFrame().origin;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0006F421 File Offset: 0x0006D621
		public Vec3 FrontCameraTargetLocalPosition
		{
			get
			{
				GameEntity frontCameraTargetEntity = this._frontCameraTargetEntity;
				if (frontCameraTargetEntity == null)
				{
					return Vec3.Zero;
				}
				return frontCameraTargetEntity.GetFrame().origin;
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0006F43D File Offset: 0x0006D63D
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0006F440 File Offset: 0x0006D640
		protected override void OnEditorTick(float dt)
		{
			if (!base.GameEntity.IsGhostObject())
			{
				this.UpdateVisualizer();
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0006F464 File Offset: 0x0006D664
		protected override void OnInit()
		{
			base.OnInit();
			this.AttachedShip = base.GameEntity.GetFirstScriptOfTypeInFamily<MissionShip>();
			foreach (WeakGameEntity weakEntity in base.GameEntity.GetChildren())
			{
				if (weakEntity.Name == "controller")
				{
					this.ControllerEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
					this._rudderRotationEntity = this.ControllerEntity;
					this._rudderRotationEntityInitialLocalFrame = this._rudderRotationEntity.GetFrame();
					using (IEnumerator<WeakGameEntity> enumerator2 = weakEntity.GetChildren().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							WeakGameEntity weakEntity2 = enumerator2.Current;
							if (weakEntity2.Name == "hand_position")
							{
								this.HandTargetEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity2);
							}
						}
						continue;
					}
				}
				if (weakEntity.Name == "hand_position")
				{
					this.HandTargetEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
				}
				else if (weakEntity.Name == "camera_target")
				{
					this._cameraTargetEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
				}
				else if (weakEntity.Name == "shoulder_camera_target")
				{
					this._shoulderCameraTargetEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
				}
				else if (weakEntity.Name == "front_camera_target")
				{
					this._frontCameraTargetEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
				}
			}
			if (this._rudderRotationEntity == null)
			{
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.GameEntity.Root.GetChildrenWithTagRecursive(list, "rudder_rotation_entity");
				foreach (WeakGameEntity weakEntity3 in list)
				{
					this._rudderRotationEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity3);
					this._rudderRotationEntityInitialLocalFrame = this._rudderRotationEntity.GetFrame();
				}
			}
			this._shipControlActionPushLeftIndex = ActionIndexCache.Create(this._shipControlActionTurnLeft);
			this._shipControlActionPullRightIndex = ActionIndexCache.Create(this._shipControlActionTurnRight);
			this._shipControlActionRelaxedIndex = ActionIndexCache.Create(this._shipControlActionRelaxed);
			this._shipCaptureActionIndex = ActionIndexCache.Create(this._shipCaptureAction);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.EnemyRangeToStopUsing = 5f;
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0006F6F4 File Offset: 0x0006D8F4
		public bool CheckControllerMachineFlags(bool editMode)
		{
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			bool flag = false;
			list.Add(base.GameEntity);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				if (!weakGameEntity.EntityFlags.HasAnyFlag(EntityFlags.DontSaveToScene) && !weakGameEntity.EntityFlags.HasAnyFlag(EntityFlags.DoesNotAffectParentsLocalBb))
				{
					flag = true;
				}
			}
			if (flag)
			{
				string msg = string.Format("In Root Entity {0}, {1}'s every descendant including itself must have Does not Affect Parent's Local Bounding Box flag.", base.GameEntity.Root.Name, base.GameEntity.Name);
				if (editMode)
				{
					MBEditor.AddEntityWarning(base.GameEntity, msg);
				}
			}
			return flag;
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0006F7CC File Offset: 0x0006D9CC
		public override void OnDeploymentFinished()
		{
			this.EnsureStandingPointComponents();
			if (this.AttachedShip.BattleSide != Mission.Current.PlayerTeam.Side)
			{
				base.PilotStandingPoint.SetUsableByAIOnly();
			}
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0006F828 File Offset: 0x0006DA28
		private void EnsureStandingPointComponents()
		{
			if (base.PilotStandingPoint.GetComponent<ResetAnimationOnStopUsageComponent>() == null)
			{
				base.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
				base.PilotStandingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
				base.PilotStandingPoint.AddComponent((NavalDLCManager.Instance.NavalPerks != null) ? new UserDamageCalculateComponent(NavalPerks.Shipmaster.TheHelmsmansShield, true, -0.6f) : new UserDamageCalculateComponent(null, false, -0.6f));
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0006F8A0 File Offset: 0x0006DAA0
		public override void OnPilotAssignedDuringSpawn()
		{
			this.EnsureStandingPointComponents();
			bool flag = MBAnimation.GetAnimationBlendsWithActionIndex(MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, this._shipControlActionRelaxedIndex)).Index >= 0;
			base.PilotAgent.SetActionChannel(1, this._shipControlActionRelaxedIndex, false, (AnimFlags)71UL, flag ? 0.5f : 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			MatrixFrame globalFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
			base.PilotAgent.TeleportToPosition(globalFrame.origin);
			base.PilotAgent.DisableScriptedMovement();
			Agent pilotAgent = base.PilotAgent;
			Vec2 vec = globalFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			pilotAgent.SetMovementDirection(vec);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0006F978 File Offset: 0x0006DB78
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._rudderRotationEntity != null)
			{
				MatrixFrame rudderRotationEntityInitialLocalFrame = this._rudderRotationEntityInitialLocalFrame;
				rudderRotationEntityInitialLocalFrame.rotation.RotateAboutUp(this.AttachedShip.VisualRudderRotation);
				this._rudderRotationEntity.SetLocalFrame(ref rudderRotationEntityInitialLocalFrame, false);
			}
			if (this._navalShipsLogic != null)
			{
				Agent main = Agent.Main;
				bool flag;
				if (main == null)
				{
					flag = (null != null);
				}
				else
				{
					Formation formation = main.Formation;
					flag = (((formation != null) ? formation.Team : null) != null);
				}
				if (flag && this.AttachedShip.BattleSide != Agent.Main.Formation.Team.Side)
				{
					base.PilotStandingPoint.IsDisabledForPlayers = (!this.AttachedShip.CanBeTakenOver || !this.IsAttachedShipVacant() || !MissionShip.AreShipsConnected(this._navalShipsLogic.GetShipAssignment(Agent.Main.Formation.Team.TeamSide, Agent.Main.Formation.FormationIndex).MissionShip, this.AttachedShip));
				}
			}
			if (base.PilotAgent == null)
			{
				this._captureTimer = -1f;
			}
			if (base.PilotAgent != null)
			{
				if (base.PilotAgent.IsMainAgent && this.IsAttachedShipVacant() && base.PilotAgent.Formation != null)
				{
					MissionShip missionShip = this._navalShipsLogic.GetShipAssignment(base.PilotAgent.Formation.Team.TeamSide, base.PilotAgent.Formation.FormationIndex).MissionShip;
					if (!MissionShip.AreShipsConnected(missionShip, this.AttachedShip))
					{
						this._captureTimer = -1f;
						base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						return;
					}
					if (base.PilotAgent.SetActionChannel(0, this._shipCaptureActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						if (this._captureTimer <= 0f)
						{
							this._captureTimer = 3f;
							return;
						}
						this._captureTimer -= dt;
						if (this._captureTimer <= 0f)
						{
							Agent pilotAgent = base.PilotAgent;
							base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							this.OnShipCapturedByAgent(pilotAgent);
							missionShip.InvalidateActiveFormationTroopOnShipCache();
							this.AttachedShip.InvalidateActiveFormationTroopOnShipCache();
							return;
						}
					}
				}
				else
				{
					float num = this.AttachedShip.VisualRudderRotationPercentage * (float)MathF.Sign(base.GameEntity.GetGlobalScale().x);
					num = MBMath.Map(num, -1f, 1f, 0.95f, 0.05f);
					ActionIndexCache actionIndexCache;
					if (this.AttachedShip.VisualRudderPullDirection == 0f)
					{
						actionIndexCache = this._shipControlActionRelaxedIndex;
					}
					else if (this.AttachedShip.VisualRudderPullDirection > 0f)
					{
						actionIndexCache = this._shipControlActionPullRightIndex;
					}
					else
					{
						actionIndexCache = this._shipControlActionPushLeftIndex;
					}
					int animationIndexOfAction = MBActionSet.GetAnimationIndexOfAction(base.PilotAgent.ActionSet, actionIndexCache);
					bool flag2 = MBAnimation.GetAnimationBlendsWithActionIndex(animationIndexOfAction) != ActionIndexCache.act_none;
					AnimFlags additionalFlags = (AnimFlags)17592202822215UL;
					if (base.PilotAgent.SetActionChannel(1, actionIndexCache, false, additionalFlags, flag2 ? num : 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						if (this.HandTargetEntity != null)
						{
							Vec3 origin = this.HandTargetEntity.GetGlobalFrame().origin;
							float currentActionProgress = base.PilotAgent.GetCurrentActionProgress(1);
							MatrixFrame frame = base.PilotAgent.Frame;
							MBAgentVisuals agentVisuals = base.PilotAgent.AgentVisuals;
							MatrixFrame boneEntitialFrame = agentVisuals.GetBoneEntitialFrame(base.PilotAgent.Monster.MainHandBoneIndex, false);
							MatrixFrame boneEntitialFrame2 = agentVisuals.GetBoneEntitialFrame(base.PilotAgent.Monster.OffHandBoneIndex, false);
							MatrixFrame boneEntitialFrameAtAnimationProgress = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.MainHandBoneIndex, animationIndexOfAction, currentActionProgress);
							MatrixFrame boneEntitialFrameAtAnimationProgress2 = base.PilotAgent.GetBoneEntitialFrameAtAnimationProgress(base.PilotAgent.Monster.OffHandBoneIndex, animationIndexOfAction, currentActionProgress);
							Vec3 v = frame.TransformToParent(boneEntitialFrameAtAnimationProgress.origin);
							Vec3 v2 = frame.TransformToParent(boneEntitialFrameAtAnimationProgress2.origin);
							float alpha = MathF.Clamp(dt * 15f, 0f, 1f);
							MatrixFrame matrixFrame;
							matrixFrame.origin = boneEntitialFrameAtAnimationProgress.origin;
							matrixFrame.rotation = Mat3.SlerpFPSIndependent(boneEntitialFrame.rotation, boneEntitialFrameAtAnimationProgress.rotation, alpha);
							MatrixFrame matrixFrame2;
							matrixFrame2.origin = boneEntitialFrameAtAnimationProgress2.origin;
							matrixFrame2.rotation = Mat3.SlerpFPSIndependent(boneEntitialFrame2.rotation, boneEntitialFrameAtAnimationProgress2.rotation, alpha);
							MatrixFrame matrixFrame3 = frame.TransformToParent(matrixFrame);
							MatrixFrame matrixFrame4 = frame.TransformToParent(matrixFrame2);
							if (this._isLeftHandOnly)
							{
								matrixFrame4.origin = origin;
								Agent pilotAgent2 = base.PilotAgent;
								MatrixFrame matrixFrame5 = MatrixFrame.Identity;
								pilotAgent2.SetHandInverseKinematicsFrame(matrixFrame4, matrixFrame5);
								return;
							}
							if (this._isRightHandOnly)
							{
								matrixFrame3.origin = origin;
								Agent pilotAgent3 = base.PilotAgent;
								MatrixFrame matrixFrame5 = MatrixFrame.Identity;
								pilotAgent3.SetHandInverseKinematicsFrame(matrixFrame5, matrixFrame3);
								return;
							}
							Vec3 vec;
							if (!(this.ControllerEntity != null))
							{
								MatrixFrame matrixFrame5 = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
								vec = matrixFrame5.rotation.s.NormalizedCopy();
							}
							else
							{
								MatrixFrame matrixFrame5 = this.ControllerEntity.GetGlobalFrame();
								vec = matrixFrame5.rotation.s.NormalizedCopy();
							}
							Vec3 vec2 = vec;
							float num2 = Vec3.DotProduct(vec2, v - v2);
							matrixFrame3.origin = origin + 0.5f * num2 * vec2;
							matrixFrame4.origin = origin - 0.5f * num2 * vec2;
							base.PilotAgent.SetHandInverseKinematicsFrame(matrixFrame4, matrixFrame3);
							return;
						}
					}
					else
					{
						if (base.PilotAgent.IsInBeingStruckAction)
						{
							base.PilotAgent.ClearHandInverseKinematics();
							return;
						}
						base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
			}
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0006FF3C File Offset: 0x0006E13C
		private void OnShipCapturedByAgent(Agent captorAgent)
		{
			NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
			if (navalShipsLogic == null)
			{
				return;
			}
			navalShipsLogic.OnShipCaptured(this.AttachedShip, captorAgent.Formation);
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0006FF5A File Offset: 0x0006E15A
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=!}{KEY}", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0006FF89 File Offset: 0x0006E189
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0006FF90 File Offset: 0x0006E190
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (this.AttachedShip.BattleSide == Mission.Current.PlayerTeam.Side)
			{
				return new TextObject("{=OGY9BKOM}Control the Ship", null);
			}
			if (!this.AttachedShip.CanBeTakenOver)
			{
				return null;
			}
			if (!this.IsAttachedShipVacant())
			{
				return new TextObject("{=UrBktTYi}Clear the crew to capture the ship", null);
			}
			MissionShip missionShip = null;
			if (this._navalShipsLogic != null)
			{
				Formation formation = Agent.Main.Formation;
				if (((formation != null) ? formation.Team : null) != null)
				{
					ShipAssignment shipAssignment = this._navalShipsLogic.GetShipAssignment(Agent.Main.Formation.Team.TeamSide, Agent.Main.Formation.FormationIndex);
					missionShip = ((shipAssignment != null) ? shipAssignment.MissionShip : null);
				}
			}
			if (missionShip != null && MissionShip.AreShipsConnected(missionShip, this.AttachedShip))
			{
				return new TextObject("{=fOX1aVDv}Capture the ship", null);
			}
			if (!(this._overridenDescriptionForActiveEnemyShipControllerMachine != null))
			{
				return new TextObject("{=lS53LgyN}You need to be boarded to capture the ship", null);
			}
			return this._overridenDescriptionForActiveEnemyShipControllerMachine;
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00070088 File Offset: 0x0006E288
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipControllerMachineAI(this);
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x00070090 File Offset: 0x0006E290
		private void UpdateVisualizer()
		{
			WeakGameEntity gameEntity = base.GameEntity.GetFirstChildEntityWithTag("visualizer");
			StandingPoint firstScriptOfTypeRecursive = base.GameEntity.GetFirstScriptOfTypeRecursive<StandingPoint>();
			bool flag = false;
			if (this._shipControlActionRelaxedIndex == ActionIndexCache.act_none || this._shipControlActionRelaxedIndex.GetName() != this._shipControlActionRelaxed)
			{
				this._shipControlActionRelaxedIndex = ActionIndexCache.Create(this._shipControlActionRelaxed);
				if (this._shipControlActionRelaxedIndex != ActionIndexCache.act_none)
				{
					flag = (MBAnimation.GetAnimationBlendsWithActionIndex(MBActionSet.GetAnimationIndexOfAction(MBActionSet.GetActionSetWithIndex(0), this._shipControlActionRelaxedIndex)) != ActionIndexCache.act_none);
				}
			}
			if (this._shipControlActionRelaxedIndex != ActionIndexCache.act_none && firstScriptOfTypeRecursive != null)
			{
				WeakGameEntity gameEntity2 = firstScriptOfTypeRecursive.GameEntity;
				if (!gameEntity.IsValid)
				{
					GameEntity gameEntity3 = TaleWorlds.Engine.GameEntity.CreateEmpty(base.GameEntity.Scene, false, true, true);
					gameEntity = gameEntity3.WeakEntity;
					gameEntity.SetEntityFlags(gameEntity.EntityFlags | EntityFlags.DontSaveToScene);
					gameEntity.SetName("visualizer");
					gameEntity.AddTag("visualizer");
					MBActionSet actionSetWithIndex = MBActionSet.GetActionSetWithIndex(0);
					gameEntity.CreateAgentSkeleton("human_skeleton", true, actionSetWithIndex, "human", MBObjectManager.Instance.GetObject<Monster>("human"));
					gameEntity.Skeleton.SetAgentActionChannel(0, this._shipControlActionRelaxedIndex, 0f, 0f, true, flag ? 0.5f : 0f);
					gameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("roman_cloth_tunic_a", true, false));
					gameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("casual_02_boots", true, false));
					gameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("hands_male_a", true, false));
					gameEntity.AddMultiMeshToSkeleton(MetaMesh.GetCopy("head_male_a", true, false));
					base.GameEntity.AddChild(gameEntity3.WeakEntity, false);
				}
			}
			if (gameEntity.IsValid)
			{
				MatrixFrame globalFrame = firstScriptOfTypeRecursive.GameEntity.GetGlobalFrame();
				gameEntity.SetGlobalFrame(globalFrame, true);
				if (gameEntity.Skeleton.GetActionAtChannel(0) != this._shipControlActionRelaxedIndex)
				{
					gameEntity.Skeleton.SetAgentActionChannel(0, this._shipControlActionRelaxedIndex, 0f, 0f, true, flag ? 0.5f : 0f);
				}
			}
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000702CD File Offset: 0x0006E4CD
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000702D0 File Offset: 0x0006E4D0
		public bool IsAttachedShipVacant()
		{
			if (this.AttachedShip.Formation == null)
			{
				return true;
			}
			if (!this.AttachedShip.AnyActiveFormationTroopOnShip)
			{
				NavalAgentsLogic navalAgentsLogic = this._navalAgentsLogic;
				return navalAgentsLogic != null && navalAgentsLogic.GetReservedTroopsCountOfShip(this.AttachedShip) <= 0;
			}
			return false;
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0007030D File Offset: 0x0006E50D
		public override void OnMissionEnded()
		{
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0007030F File Offset: 0x0006E50F
		public void SetOverridenDescriptionForActiveEnemyShipControllerMachine(TextObject description)
		{
			this._overridenDescriptionForActiveEnemyShipControllerMachine = description;
		}

		// Token: 0x040008EC RID: 2284
		public const float CaptureTime = 3f;

		// Token: 0x040008ED RID: 2285
		private const string ControllerEntityName = "controller";

		// Token: 0x040008EE RID: 2286
		private const string HandTargetEntityName = "hand_position";

		// Token: 0x040008EF RID: 2287
		private const string CameraTargetEntityName = "camera_target";

		// Token: 0x040008F0 RID: 2288
		private const string ShoulderCameraTargetEntityName = "shoulder_camera_target";

		// Token: 0x040008F1 RID: 2289
		private const string FrontCameraTargetEntityName = "front_camera_target";

		// Token: 0x040008F2 RID: 2290
		private const string RudderRotationEntityTag = "rudder_rotation_entity";

		// Token: 0x040008F5 RID: 2293
		private GameEntity _cameraTargetEntity;

		// Token: 0x040008F7 RID: 2295
		public GameEntity _rudderRotationEntity;

		// Token: 0x040008F8 RID: 2296
		private MatrixFrame _rudderRotationEntityInitialLocalFrame;

		// Token: 0x040008F9 RID: 2297
		private GameEntity _shoulderCameraTargetEntity;

		// Token: 0x040008FA RID: 2298
		private GameEntity _frontCameraTargetEntity;

		// Token: 0x040008FB RID: 2299
		private ActionIndexCache _shipControlActionPushLeftIndex = ActionIndexCache.act_none;

		// Token: 0x040008FC RID: 2300
		private ActionIndexCache _shipControlActionPullRightIndex = ActionIndexCache.act_none;

		// Token: 0x040008FD RID: 2301
		private ActionIndexCache _shipControlActionRelaxedIndex = ActionIndexCache.act_none;

		// Token: 0x040008FE RID: 2302
		private ActionIndexCache _shipCaptureActionIndex = ActionIndexCache.act_none;

		// Token: 0x040008FF RID: 2303
		private TextObject _overridenDescriptionForActiveEnemyShipControllerMachine;

		// Token: 0x04000900 RID: 2304
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000901 RID: 2305
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x04000902 RID: 2306
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _cameraOffset = new Vec3(0f, -20f, 5f, -1f);

		// Token: 0x04000903 RID: 2307
		[EditableScriptComponentVariable(true, "")]
		private string _shipCaptureAction = "act_ship_capture";

		// Token: 0x04000904 RID: 2308
		[EditableScriptComponentVariable(true, "")]
		private string _shipControlActionTurnLeft = "act_rudder_backward_push_idle";

		// Token: 0x04000905 RID: 2309
		[EditableScriptComponentVariable(true, "")]
		private string _shipControlActionTurnRight = "act_rudder_backward_pull_idle";

		// Token: 0x04000906 RID: 2310
		[EditableScriptComponentVariable(true, "")]
		private string _shipControlActionRelaxed = "act_rudder_backward_stand_idle";

		// Token: 0x04000907 RID: 2311
		[EditableScriptComponentVariable(true, "")]
		private bool _isRightHandOnly;

		// Token: 0x04000908 RID: 2312
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _shoulderCameraOffset = new Vec3(0f, 0f, 0f, -1f);

		// Token: 0x04000909 RID: 2313
		[EditableScriptComponentVariable(true, "")]
		private bool _isLeftHandOnly;

		// Token: 0x0400090A RID: 2314
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _frontCameraOffset = new Vec3(0f, -10f, 2f, -1f);

		// Token: 0x0400090B RID: 2315
		[EditableScriptComponentVariable(true, "")]
		private float _shoulderCameraDistance = 2f;

		// Token: 0x0400090C RID: 2316
		[EditableScriptComponentVariable(true, "")]
		private float _frontCameraDistance = 10f;

		// Token: 0x0400090D RID: 2317
		[EditableScriptComponentVariable(true, "")]
		private float _cameraFovMultiplier = 1f;

		// Token: 0x0400090E RID: 2318
		[EditableScriptComponentVariable(true, "")]
		private float _shoulderCameraFovMultiplier = 1f;

		// Token: 0x0400090F RID: 2319
		[EditableScriptComponentVariable(true, "")]
		private float _frontCameraFovMultiplier = 1f;

		// Token: 0x04000910 RID: 2320
		private float _captureTimer = -1f;
	}
}
