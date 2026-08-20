using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using NavalDLC.Missions.AI.UsableMachineAIs;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B6 RID: 182
	public class ShipAttachmentPointMachine : UsableMachine
	{
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0006DF44 File Offset: 0x0006C144
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0006DF4C File Offset: 0x0006C14C
		public MissionShip OwnerShip { get; private set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0006DF55 File Offset: 0x0006C155
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0006DF5D File Offset: 0x0006C15D
		public ShipAttachmentMachine.ShipAttachment CurrentAttachment { get; private set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0006DF66 File Offset: 0x0006C166
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x0006DF6E File Offset: 0x0006C16E
		public Vec3 HookAttachLocalPosition { get; private set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0006DF77 File Offset: 0x0006C177
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x0006DF7F File Offset: 0x0006C17F
		public GameEntity ConnectionClipPlaneEntity { get; private set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0006DF88 File Offset: 0x0006C188
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x0006DF90 File Offset: 0x0006C190
		public GameEntity RampBarrier { get; private set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0006DF99 File Offset: 0x0006C199
		internal MBReadOnlyList<GameEntity> RampPhysicsList
		{
			get
			{
				return this._rampPhysicsList;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x0006DFA1 File Offset: 0x0006C1A1
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x0006DFA9 File Offset: 0x0006C1A9
		public GameEntity RampVisualEntity { get; private set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0006DFB2 File Offset: 0x0006C1B2
		// (set) Token: 0x06000E0D RID: 3597 RVA: 0x0006DFBA File Offset: 0x0006C1BA
		public ShipAttachmentMachine LinkedAttachmentMachine { get; private set; }

		// Token: 0x06000E0E RID: 3598 RVA: 0x0006DFC4 File Offset: 0x0006C1C4
		protected override void OnInit()
		{
			base.OnInit();
			WeakGameEntity parent = base.GameEntity.Parent;
			while (this.OwnerShip == null && parent.IsValid)
			{
				this.OwnerShip = parent.GetFirstScriptOfType<MissionShip>();
				parent = parent.Parent;
			}
			if (base.GameEntity.Parent.GetScriptCountOfTypeRecursive<ShipAttachmentMachine>() == 1)
			{
				this.LinkedAttachmentMachine = base.GameEntity.Parent.GetFirstScriptOfTypeRecursive<ShipAttachmentMachine>();
			}
			int childCount = base.GameEntity.ChildCount;
			WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
			for (int i = 0; i < childCount; i++)
			{
				WeakGameEntity child = base.GameEntity.GetChild(i);
				if (child.Name == "hook_attach_point")
				{
					this.HookAttachLocalPosition = child.GetFrame().origin + 0.5f * child.GetFrame().rotation.u.NormalizedCopy();
					weakGameEntity = child;
				}
				else if (child.Name == "focus_object")
				{
					this._focusObject = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(child);
				}
			}
			if (weakGameEntity != WeakGameEntity.Invalid)
			{
				weakGameEntity.Remove(78);
			}
			this.ConnectionClipPlaneEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTagRecursive("connection_point"));
			this.RampBarrier = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("connection_barrier"));
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenWithTagRecursive(list, "step_capsule");
			this._rampPhysicsList = new MBList<GameEntity>();
			foreach (WeakGameEntity weakEntity in list)
			{
				if (weakEntity.GetVisibilityExcludeParents())
				{
					GameEntity gameEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
					gameEntity.SetVisibilityExcludeParents(false);
					this._rampPhysicsList.Add(gameEntity);
				}
			}
			this.RampVisualEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTagRecursive("bridge_target"));
			this.RampVisualEntity.SetVisibilityExcludeParents(false);
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.EnemyRangeToStopUsing = 5f;
			this._destructablePartPhysicsMaterialCached = PhysicsMaterial.GetFromName("fabric");
			this._destructablePart = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, "ship_attachment_point_destructable", MatrixFrame.Identity, true);
			this._destructablePartCleanCollider = this._destructablePart.GetFirstChildEntityWithTagRecursive("cleanCollider");
			MatrixFrame identity = MatrixFrame.Identity;
			this._shipAttachmentPointMachineDestructableComponent = this._destructablePart.GetFirstScriptOfType<DestructableComponent>();
			this._shipAttachmentPointMachineDestructableComponent.OnHitTakenWithImpact += this.OnDestructableHitTakenWithImpact;
			this._destructablePart.SetVisibilityExcludeParents(false);
			this._destructablePartQuadPinnedGCHandler = GCHandle.Alloc(this._destructablePartQuadsCached, GCHandleType.Pinned);
			this._destructablePartQuadPinnedPointer = (UIntPtr)((ulong)((long)this._destructablePartQuadPinnedGCHandler.AddrOfPinnedObject()));
			this._destructablePartIndicesPinnedGCHandler = GCHandle.Alloc(this._destructablePartQuadsIndicesCached, GCHandleType.Pinned);
			this._destructablePartIndicesPinnedPointer = (UIntPtr)((ulong)((long)this._destructablePartIndicesPinnedGCHandler.AddrOfPinnedObject()));
			this._destructablePartQuadsIndicesCached[0] = 2;
			this._destructablePartQuadsIndicesCached[1] = 1;
			this._destructablePartQuadsIndicesCached[2] = 0;
			this._destructablePartQuadsIndicesCached[3] = 3;
			this._destructablePartQuadsIndicesCached[4] = 2;
			this._destructablePartQuadsIndicesCached[5] = 0;
			this.IsDisabledForAttackerAIDueToEnemyInRange = new QueryData<bool>(() => this.OwnerShip != null && this.OwnerShip.ShipOrder != null && this.OwnerShip.ShipOrder.IsEnemyOnShip, 1f);
			this.IsDisabledForDefenderAIDueToEnemyInRange = new QueryData<bool>(() => this.OwnerShip != null && this.OwnerShip.ShipOrder != null && this.OwnerShip.ShipOrder.IsEnemyOnShip, 1f);
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0006E364 File Offset: 0x0006C564
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0006E36E File Offset: 0x0006C56E
		public override void OnDeploymentFinished()
		{
			base.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0006E386 File Offset: 0x0006C586
		public void SetPhysicsEntitiesVisibility(bool isEnabled)
		{
			this._shipAttachmentPointMachineDestructableComponent.Reset();
			this._destructablePart.SetVisibilityExcludeParents(isEnabled);
			this._destructablePartReset = true;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0006E3A8 File Offset: 0x0006C5A8
		protected override void OnTick(float dt)
		{
			bool flag;
			if (!this.OwnerShip.BeingAbandoned)
			{
				ShipAttachmentMachine linkedAttachmentMachine = this.LinkedAttachmentMachine;
				flag = (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) != null || this.CurrentAttachment == null || (base.PilotAgent == null && ((this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling) || this.OwnerShip.IsDisconnectionBlocked())));
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			base.PilotStandingPoint.SetIsDeactivatedSynched(flag2);
			if (this.CurrentAttachment != null)
			{
				if ((this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown) && !this._destructablePartReset)
				{
					this._shipAttachmentPointMachineDestructableComponent.Reset();
					this._destructablePart.SetVisibilityExcludeParents(false);
					this._destructablePartReset = true;
				}
				else if (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
				{
					if (this._destructablePartReset)
					{
						this._destructablePart.SetVisibilityExcludeParents(true);
						this._destructablePartReset = false;
					}
					MatrixFrame globalFrame = this.ConnectionClipPlaneEntity.GetGlobalFrame();
					MatrixFrame globalFrame2 = this.CurrentAttachment.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
					Vec3 v = globalFrame2.origin - globalFrame2.rotation.s * 0.125f;
					Vec3 v2 = globalFrame2.origin + globalFrame2.rotation.s * 0.125f;
					Vec3 v3 = globalFrame.origin + globalFrame.rotation.s * 0.125f;
					Vec3 v4 = globalFrame.origin - globalFrame.rotation.s * 0.125f;
					MatrixFrame identity = MatrixFrame.Identity;
					identity.origin = (v + v2 + v3 + v4) * 0.25f;
					identity.rotation = Mat3.Identity;
					this._destructablePartQuadsCached[0] = identity.TransformToLocal(v);
					this._destructablePartQuadsCached[1] = identity.TransformToLocal(v4);
					this._destructablePartQuadsCached[2] = identity.TransformToLocal(v3);
					this._destructablePartQuadsCached[3] = identity.TransformToLocal(v2);
					this._destructablePartCleanCollider.ReplacePhysicsBodyWithQuadPhysicsBody(this._destructablePartQuadPinnedPointer, 4, this._destructablePartPhysicsMaterialCached, BodyFlags.TwoSided | BodyFlags.Moveable, this._destructablePartIndicesPinnedPointer, 6, true);
					this._destructablePart.SetGlobalFrame(identity, true);
					if (this._shipAttachmentPointMachineDestructableComponent.IsDestroyed)
					{
						if (base.PilotAgent != null && base.PilotAgent.IsAIControlled)
						{
							base.PilotAgent.DisableScriptedCombatMovement();
							base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						if (base.PilotStandingPoint.IsDisabledForPlayers)
						{
							base.PilotStandingPoint.SetIsDisabledForPlayersSynched(false);
						}
						this._shipAttachmentPointMachineDestructableComponent.Reset();
						this._destructablePart.SetVisibilityExcludeParents(false);
						this._destructablePartReset = true;
					}
				}
			}
			if (this._focusObject.GetVisibilityExcludeParents() == flag2)
			{
				this._focusObject.SetVisibilityExcludeParents(!flag2);
			}
			if (base.PilotAgent != null)
			{
				if (this.OwnerShip.BeingAbandoned)
				{
					WorldFrame userFrameForAgent = base.PilotStandingPoint.GetUserFrameForAgent(base.PilotAgent);
					Vec3 f = userFrameForAgent.Rotation.f;
					f.Normalize();
					if (base.PilotAgent.GetCurrentAction(0) != this._actionForJumpingOff)
					{
						MatrixFrame frame = base.PilotAgent.Frame;
						Vec2 asVec = frame.origin.AsVec2;
						if (asVec.DistanceSquared(userFrameForAgent.Origin.AsVec2) <= 0.3f)
						{
							frame = base.PilotAgent.Frame;
							if (Vec3.DotProduct(frame.rotation.f.NormalizedCopy(), f) > 0.95f)
							{
								Agent pilotAgent = base.PilotAgent;
								if (pilotAgent.Formation != null)
								{
									((IDetachment)this).RemoveAgent(pilotAgent);
									pilotAgent.Formation.AttachUnit(pilotAgent);
								}
								else
								{
									base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
								Vec3 vec = pilotAgent.Position + f * 10f;
								pilotAgent.GetComponent<AgentNavalComponent>().SetupAgentToAbandonShip();
								pilotAgent.SetActionChannel(0, this._actionForJumpingOff, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
								Agent agent = pilotAgent;
								asVec = vec.AsVec2;
								agent.SetTargetPositionAndDirection(asVec, f);
								pilotAgent.ClearTargetFrame();
								return;
							}
						}
					}
				}
				else if (this.CurrentAttachment != null && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					if (base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_ship_connection_break, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						if (base.PilotAgent.GetCurrentActionProgress(1) > 0.99f)
						{
							this.CurrentAttachment.AttachmentSource.DisconnectAttachment();
							base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							return;
						}
					}
					else
					{
						base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
			}
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0006E8A8 File Offset: 0x0006CAA8
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			if (this._shipAttachmentPointMachineDestructableComponent != null)
			{
				this._shipAttachmentPointMachineDestructableComponent.OnHitTakenWithImpact -= this.OnDestructableHitTakenWithImpact;
			}
			if (this._destructablePartQuadPinnedGCHandler.IsAllocated)
			{
				this._destructablePartQuadPinnedGCHandler.Free();
				this._destructablePartQuadPinnedPointer = UIntPtr.Zero;
			}
			if (this._destructablePartIndicesPinnedGCHandler.IsAllocated)
			{
				this._destructablePartIndicesPinnedGCHandler.Free();
				this._destructablePartIndicesPinnedPointer = UIntPtr.Zero;
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0006E924 File Offset: 0x0006CB24
		private void OnDestructableHitTakenWithImpact(DestructableComponent target, Agent attackerAgent, Vec3 impactPosition, Vec3 impactDirection, int inflictedDamage)
		{
			if (this.CurrentAttachment != null)
			{
				ShipAttachmentMachine attachmentSource = this.CurrentAttachment.AttachmentSource;
				RopePileBaked ropePileBaked = (attachmentSource != null) ? attachmentSource.RopeVisual : null;
				if (ropePileBaked != null)
				{
					Vec3 origin = this.CurrentAttachment.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
					Vec3 vec = this.ConnectionClipPlaneEntity.GetGlobalFrame().origin - origin;
					float lengthSquared = vec.LengthSquared;
					if (lengthSquared >= 0.0001f)
					{
						Vec3 vec2 = vec * (1f / MathF.Sqrt(lengthSquared));
						Vec3 globalHitVector = impactDirection - vec2 * Vec3.DotProduct(impactDirection, vec2);
						if (globalHitVector.LengthSquared >= 1E-06f)
						{
							float num = MBMath.ClampFloat(Vec3.DotProduct(impactPosition - origin, vec) / lengthSquared, 0f, 1f);
							this._lastHitImpactDirection = impactDirection;
							this._lastHitImpactPosition = impactPosition;
							this._lastHitDamage = (float)inflictedDamage;
							if (target.IsDestroyed)
							{
								float num2 = MathF.Min((float)inflictedDamage * 0.45f, 16f);
								Vec3 impulseAtBreakPoint = (impactDirection.LengthSquared > 0.0001f && num2 > 0f) ? (impactDirection.NormalizedCopy() * num2) : Vec3.Zero;
								this.CurrentAttachment.BreakWithCutRope(num, impulseAtBreakPoint, this.CurrentAttachment.ShipAttachmentJoint.TensionRatio);
								MissionCombatMechanicsHelper.NextBlowCollisionReactionOverride = new MeleeCollisionReaction?(MeleeCollisionReaction.SlicedThrough);
								return;
							}
							float intensity = MBMath.ClampFloat((float)inflictedDamage * 1.5f, 15f, 60f);
							ropePileBaked.ApplyWobble(globalHitVector, intensity, 1f, num);
						}
					}
				}
			}
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0006EAB6 File Offset: 0x0006CCB6
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0006EABD File Offset: 0x0006CCBD
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0006EAC0 File Offset: 0x0006CCC0
		public void AssignConnection(ShipAttachmentMachine.ShipAttachment shipAttachment)
		{
			this.CurrentAttachment = shipAttachment;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0006EAC9 File Offset: 0x0006CCC9
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=PUbT3s7W}{KEY} Cut Loose", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0006EAF8 File Offset: 0x0006CCF8
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (this.CurrentAttachment == null || this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				ShipAttachmentMachine linkedAttachmentMachine = this.LinkedAttachmentMachine;
				if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null || this.LinkedAttachmentMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					return new TextObject("{=7zCPG8TR}Hook", null);
				}
			}
			return new TextObject("{=kCMGJl1W}Bridge", null);
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0006EB5C File Offset: 0x0006CD5C
		public bool IsShipAttachmentMachinePointBridgeWithEnemy()
		{
			if (this.CurrentAttachment != null)
			{
				ShipAttachmentMachine.ShipAttachment currentAttachment = this.CurrentAttachment;
				Team team;
				if (currentAttachment == null)
				{
					team = null;
				}
				else
				{
					ShipAttachmentMachine attachmentSource = currentAttachment.AttachmentSource;
					if (attachmentSource == null)
					{
						team = null;
					}
					else
					{
						MissionShip ownerShip = attachmentSource.OwnerShip;
						team = ((ownerShip != null) ? ownerShip.Team : null);
					}
				}
				Team team2 = team;
				ShipAttachmentMachine.ShipAttachment currentAttachment2 = this.CurrentAttachment;
				Team team3;
				if (currentAttachment2 == null)
				{
					team3 = null;
				}
				else
				{
					ShipAttachmentPointMachine attachmentTarget = currentAttachment2.AttachmentTarget;
					if (attachmentTarget == null)
					{
						team3 = null;
					}
					else
					{
						MissionShip ownerShip2 = attachmentTarget.OwnerShip;
						team3 = ((ownerShip2 != null) ? ownerShip2.Team : null);
					}
				}
				Team team4 = team3;
				return team2 != null && team4 != null && team2.IsEnemyOf(team4) && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected;
			}
			return false;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0006EBE8 File Offset: 0x0006CDE8
		public bool IsShipAttachmentPointBridged()
		{
			return this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown);
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0006EC14 File Offset: 0x0006CE14
		public bool IsShipAttachmentPointConnectedToEnemy()
		{
			if (this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected) && this.CurrentAttachment.AttachmentSource.OwnerShip.Team != null && this.CurrentAttachment.AttachmentTarget.OwnerShip.Team != null && this.CurrentAttachment.AttachmentSource.OwnerShip.Team.IsEnemyOf(this.CurrentAttachment.AttachmentTarget.OwnerShip.Team))
			{
				Formation formation = this.CurrentAttachment.AttachmentSource.OwnerShip.Formation;
				return formation != null && formation.CountOfUnits > 0;
			}
			return false;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0006ECDD File Offset: 0x0006CEDD
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipAttachmentPointAI(this);
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0006ECE5 File Offset: 0x0006CEE5
		protected override bool OnCheckForProblems()
		{
			return true;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0006ECE8 File Offset: 0x0006CEE8
		public void SetJumpOffAction(ActionIndexCache action)
		{
			this._actionForJumpingOff = action;
		}

		// Token: 0x040008CF RID: 2255
		[EditableScriptComponentVariable(true, "")]
		public int RelatedShipNavmeshOffset;

		// Token: 0x040008D3 RID: 2259
		private GameEntity _focusObject;

		// Token: 0x040008D6 RID: 2262
		private MBList<GameEntity> _rampPhysicsList;

		// Token: 0x040008D9 RID: 2265
		private ActionIndexCache _actionForJumpingOff = ActionIndexCache.act_escape_jump;

		// Token: 0x040008DA RID: 2266
		private GameEntity _destructablePart;

		// Token: 0x040008DB RID: 2267
		private GameEntity _destructablePartCleanCollider;

		// Token: 0x040008DC RID: 2268
		private DestructableComponent _shipAttachmentPointMachineDestructableComponent;

		// Token: 0x040008DD RID: 2269
		private PhysicsMaterial _destructablePartPhysicsMaterialCached;

		// Token: 0x040008DE RID: 2270
		private Vec3[] _destructablePartQuadsCached = new Vec3[4];

		// Token: 0x040008DF RID: 2271
		private UIntPtr _destructablePartQuadPinnedPointer = UIntPtr.Zero;

		// Token: 0x040008E0 RID: 2272
		private GCHandle _destructablePartQuadPinnedGCHandler;

		// Token: 0x040008E1 RID: 2273
		private UIntPtr _destructablePartIndicesPinnedPointer = UIntPtr.Zero;

		// Token: 0x040008E2 RID: 2274
		private GCHandle _destructablePartIndicesPinnedGCHandler;

		// Token: 0x040008E3 RID: 2275
		private int[] _destructablePartQuadsIndicesCached = new int[6];

		// Token: 0x040008E4 RID: 2276
		private bool _destructablePartReset = true;

		// Token: 0x040008E5 RID: 2277
		private Vec3 _lastHitImpactDirection;

		// Token: 0x040008E6 RID: 2278
		private Vec3 _lastHitImpactPosition;

		// Token: 0x040008E7 RID: 2279
		private float _lastHitDamage;
	}
}
