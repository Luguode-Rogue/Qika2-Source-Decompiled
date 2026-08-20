using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects.Usables;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B4 RID: 180
	public class ShipAttachmentMachine : UsableMachine
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x0006B54A File Offset: 0x0006974A
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0006B552 File Offset: 0x00069752
		public float BridgeConnectionLengthSquared { get; private set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0006B55B File Offset: 0x0006975B
		// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x0006B563 File Offset: 0x00069763
		public MissionShip OwnerShip { get; private set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x0006B56C File Offset: 0x0006976C
		// (set) Token: 0x06000DAA RID: 3498 RVA: 0x0006B574 File Offset: 0x00069774
		public ShipAttachmentMachine.ShipAttachment CurrentAttachment { get; private set; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0006B57D File Offset: 0x0006977D
		// (set) Token: 0x06000DAC RID: 3500 RVA: 0x0006B585 File Offset: 0x00069785
		public RopePileBaked RopeVisual { get; private set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0006B58E File Offset: 0x0006978E
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x0006B596 File Offset: 0x00069796
		public GameEntity RopeVisualEntity { get; private set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x0006B59F File Offset: 0x0006979F
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x0006B5A7 File Offset: 0x000697A7
		public ShipAttachmentPointMachine LinkedAttachmentPointMachine { get; private set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0006B5B0 File Offset: 0x000697B0
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x0006B5B8 File Offset: 0x000697B8
		public GameEntity ConnectionClipPlaneEntity { get; private set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x0006B5C1 File Offset: 0x000697C1
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x0006B5C9 File Offset: 0x000697C9
		public GameEntity RampBarrier { get; private set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0006B5D2 File Offset: 0x000697D2
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x0006B5DA File Offset: 0x000697DA
		public float RopeMinLength { get; private set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0006B5E3 File Offset: 0x000697E3
		internal MBReadOnlyList<GameEntity> RampPhysicsList
		{
			get
			{
				return this._rampPhysicsList;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x0006B5EB File Offset: 0x000697EB
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x0006B5F3 File Offset: 0x000697F3
		internal GameEntity RampVisualEntity { get; private set; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x0006B5FC File Offset: 0x000697FC
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x0006B604 File Offset: 0x00069804
		public GameEntity BarrierSource { get; private set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0006B60D File Offset: 0x0006980D
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x0006B615 File Offset: 0x00069815
		public GameEntity BarrierTarget { get; private set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0006B61E File Offset: 0x0006981E
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x0006B626 File Offset: 0x00069826
		public GameEntity VFoldSource { get; private set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0006B62F File Offset: 0x0006982F
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x0006B637 File Offset: 0x00069837
		public GameEntity Hook { get; private set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x0006B640 File Offset: 0x00069840
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x0006B648 File Offset: 0x00069848
		public GameEntity VFoldTarget { get; private set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0006B651 File Offset: 0x00069851
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x0006B659 File Offset: 0x00069859
		public GameEntity PlankBridgePhysicsEntity { get; private set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0006B662 File Offset: 0x00069862
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x0006B66A File Offset: 0x0006986A
		public PlankBridgeSteppedAgentManager SteppedAgentManager { get; private set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0006B673 File Offset: 0x00069873
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x0006B67B File Offset: 0x0006987B
		public bool IsShipAttachmentJointPhysicsEnabled { get; private set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0006B684 File Offset: 0x00069884
		public NavalShipsLogic NavalShipsLogicCached
		{
			get
			{
				if (this._navalShipsLogicCached == null)
				{
					this._navalShipsLogicCached = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
				}
				return this._navalShipsLogicCached;
			}
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0006B6A4 File Offset: 0x000698A4
		public void ActivateCutRopeSegment(int slot, GameEntity anchorTracker, Vec3 anchorLocalOffset, Vec3 anchorGlobalPosition, Vec3 freeEndGlobalPosition, Vec3 freeEndImpulse, RopePileBaked seedFromRope, float seedStartFraction, float seedEndFraction, GameEntity hullClipPlaneEntity, float tensionRatio = 0f)
		{
			if (slot >= 0 && slot < this._cutRopeSegmentsCached.Length)
			{
				RopePileBaked ropePileBaked = this._cutRopeSegmentsCached[slot];
				GameEntity gameEntity = this._cutRopeSegmentEntities[slot];
				if (ropePileBaked != null && gameEntity != null)
				{
					float f = 5f * ((tensionRatio > 1f) ? (tensionRatio * tensionRatio) : 0f);
					Vec3 v = -((freeEndGlobalPosition - anchorGlobalPosition).NormalizedCopy() * f + freeEndImpulse).NormalizedCopy() * f;
					GameEntity gameEntity2 = gameEntity;
					Mat3 identity = Mat3.Identity;
					MatrixFrame matrixFrame = new MatrixFrame(ref identity, ref anchorGlobalPosition);
					gameEntity2.SetGlobalFrame(matrixFrame, true);
					gameEntity.SetVisibilityExcludeParents(true);
					gameEntity.SetFactorColor(uint.MaxValue);
					ropePileBaked.SetEndPinning(true, false);
					ropePileBaked.SetMeshUnfurlOverride(1f);
					ropePileBaked.ClearAnchorTrackers();
					ropePileBaked.SetSourceAnchorTracker(anchorTracker, anchorLocalOffset);
					ropePileBaked.SetDampingRamp(1.5f, 2f);
					ropePileBaked.ClearDriftAcceleration();
					ropePileBaked.SetClipPlaneEntities(hullClipPlaneEntity, null);
					ropePileBaked.SnapRopeState(RopePileBaked.RopeSlackPolicy.Natural, MathF.Max(anchorGlobalPosition.Distance(freeEndGlobalPosition) * 1.3f, 0.5f), 0f);
					if (seedFromRope != null)
					{
						ropePileBaked.SeedChainFromSlice(seedFromRope, seedStartFraction, seedEndFraction);
					}
					else
					{
						ropePileBaked.SeedChain(anchorGlobalPosition, freeEndGlobalPosition);
					}
					if (freeEndImpulse.LengthSquared > 1E-06f)
					{
						for (int i = 0; i < 3; i++)
						{
							float hitT = 1f - (float)i * 0.15f;
							float num = MathF.Pow(0.55f, (float)i);
							ropePileBaked.ApplyWobble(v * num, v.Length * num, 1f, hitT);
						}
					}
					ropePileBaked.StartLifetime(5f, 2f);
				}
			}
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0006B854 File Offset: 0x00069A54
		private void InitializeCutRopeSegments()
		{
			if (this.RopeVisualEntity == null)
			{
				return;
			}
			Mission mission = Mission.Current;
			Scene scene = (mission != null) ? mission.Scene : null;
			if (scene == null)
			{
				return;
			}
			for (int i = 0; i < this._cutRopeSegmentsCached.Length; i++)
			{
				GameEntity gameEntity = TaleWorlds.Engine.GameEntity.CopyFrom(scene, this.RopeVisualEntity, true, true);
				if (!(gameEntity == null))
				{
					GameEntity gameEntity2 = gameEntity;
					Mat3 identity = Mat3.Identity;
					MatrixFrame matrixFrame = new MatrixFrame(ref identity, ref Vec3.Zero);
					gameEntity2.SetGlobalFrame(matrixFrame, true);
					gameEntity.SetVisibilityExcludeParents(false);
					this._cutRopeSegmentsCached[i] = gameEntity.GetFirstScriptOfType<RopePileBaked>();
					this._cutRopeSegmentEntities[i] = gameEntity;
				}
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0006B8F2 File Offset: 0x00069AF2
		public void SetShipAttachmentJointPhysicsEnabled(bool enabled)
		{
			this.IsShipAttachmentJointPhysicsEnabled = enabled;
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0006B8FB File Offset: 0x00069AFB
		public bool IsShipAttachmentMachineBridged()
		{
			return this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0006B928 File Offset: 0x00069B28
		public bool IsShipAttachmentMachineBridgeWithEnemy()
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

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0006B9B4 File Offset: 0x00069BB4
		public bool IsShipAttachmentMachineConnectedToEnemy()
		{
			return this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected) && this.CurrentAttachment.AttachmentSource.OwnerShip.Team != null && this.CurrentAttachment.AttachmentTarget.OwnerShip.Team != null && this.CurrentAttachment.AttachmentSource.OwnerShip.Team.IsEnemyOf(this.CurrentAttachment.AttachmentTarget.OwnerShip.Team);
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0006BA58 File Offset: 0x00069C58
		public static bool DoesShipAttachmentMachineSatisfyOarsmenGetUpCondition(ShipAttachmentMachine.ShipAttachment currentAttachment)
		{
			if (currentAttachment != null && (currentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || currentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown) && currentAttachment.AttachmentSource.OwnerShip.Team != null && currentAttachment.AttachmentTarget.OwnerShip.Team != null && currentAttachment.AttachmentSource.OwnerShip.Team.IsEnemyOf(currentAttachment.AttachmentTarget.OwnerShip.Team))
			{
				MissionShip ownerShip = currentAttachment.AttachmentSource.OwnerShip;
				MissionShip ownerShip2 = currentAttachment.AttachmentTarget.OwnerShip;
				Vec3 angularVelocity = ownerShip.Physics.AngularVelocity;
				Vec3 angularVelocity2 = ownerShip2.Physics.AngularVelocity;
				Vec3 origin = ownerShip.GameEntity.GetBodyWorldTransform().origin;
				Vec3 origin2 = ownerShip2.GameEntity.GetBodyWorldTransform().origin;
				Vec3 origin3 = currentAttachment.AttachmentSource.GameEntity.GetGlobalFrame().origin;
				Vec3 origin4 = currentAttachment.AttachmentTarget.GameEntity.GetGlobalFrame().origin;
				Vec3 va = (origin3 - origin).NormalizedCopy();
				Vec3 va2 = (origin4 - origin2).NormalizedCopy();
				Vec3 v = ownerShip.Physics.LinearVelocity + Vec3.CrossProduct(va, angularVelocity);
				Vec3 vec = ownerShip2.Physics.LinearVelocity + Vec3.CrossProduct(va2, angularVelocity2) - v;
				float lengthSquared = (origin4 - origin3).LengthSquared;
				if (vec.LengthSquared <= 16f && lengthSquared <= 64f)
				{
					foreach (ShipOarMachine shipOarMachine in ownerShip.LeftSideShipOarMachines)
					{
						if (MBRandom.RandomFloat > 0.6f)
						{
							Agent pilotAgent = shipOarMachine.PilotAgent;
							if (pilotAgent != null)
							{
								pilotAgent.YellAfterDelay(0.25f + MBRandom.RandomFloat);
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine2 in ownerShip.RightSideShipOarMachines)
					{
						if (MBRandom.RandomFloat > 0.6f)
						{
							Agent pilotAgent2 = shipOarMachine2.PilotAgent;
							if (pilotAgent2 != null)
							{
								pilotAgent2.YellAfterDelay(0.25f + MBRandom.RandomFloat);
							}
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0006BCCC File Offset: 0x00069ECC
		public override bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0006BCCF File Offset: 0x00069ECF
		public override void Disable()
		{
			if (this.CurrentAttachment != null)
			{
				this.CurrentAttachment.Destroy();
				this.CurrentAttachment = null;
			}
			this.RemoveConnectionPhysicsEntities();
			base.Disable();
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0006BCF8 File Offset: 0x00069EF8
		public void SetConnectionPhysicsEntitiesVisibility(bool visible)
		{
			if (this._physicsEntitiesVisibility != visible)
			{
				this.BarrierSource.SetVisibilityExcludeParents(visible);
				this.BarrierTarget.SetVisibilityExcludeParents(visible);
				this.VFoldSource.SetVisibilityExcludeParents(visible);
				this.VFoldTarget.SetVisibilityExcludeParents(visible);
				this.PlankBridgePhysicsEntity.SetVisibilityExcludeParents(visible);
				this.BarrierSource.SetPhysicsStateOnlyVariable(visible, false);
				this.BarrierTarget.SetPhysicsStateOnlyVariable(visible, false);
				this.VFoldSource.SetPhysicsStateOnlyVariable(visible, false);
				this.VFoldTarget.SetPhysicsStateOnlyVariable(visible, false);
				this.PlankBridgePhysicsEntity.SetPhysicsStateOnlyVariable(visible, false);
				this._physicsEntitiesVisibility = visible;
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0006BD98 File Offset: 0x00069F98
		private void RemoveConnectionPhysicsEntities()
		{
			this.BarrierSource.Remove(78);
			this.BarrierTarget.Remove(78);
			this.VFoldSource.Remove(78);
			this.VFoldTarget.Remove(78);
			this.PlankBridgePhysicsEntity.Remove(35);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0006BDE8 File Offset: 0x00069FE8
		private void InitializeConnectionPhysicsEntities()
		{
			PhysicsMaterial.GetFromName("wood_nonstick");
			this._defaultPhysicsQuad = new Vec3[4];
			this._defaultPhysicsQuad[0] = new Vec3(-0.5f, -0.5f, 0f, -1f);
			this._defaultPhysicsQuad[1] = new Vec3(0.5f, -0.5f, 0f, -1f);
			this._defaultPhysicsQuad[2] = new Vec3(0.5f, 0.5f, 0f, -1f);
			this._defaultPhysicsQuad[3] = new Vec3(-0.5f, 0.5f, 0f, -1f);
			this._defaultIndicesCached = new int[6];
			this._defaultIndicesCached[0] = 0;
			this._defaultIndicesCached[1] = 1;
			this._defaultIndicesCached[2] = 2;
			this._defaultIndicesCached[3] = 0;
			this._defaultIndicesCached[4] = 2;
			this._defaultIndicesCached[5] = 3;
			this.BarrierSource = TaleWorlds.Engine.GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.BarrierSource.Name = "Bridge_barrier_source";
			this.BarrierTarget = TaleWorlds.Engine.GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.BarrierTarget.Name = "Bridge_barrier_target";
			this.VFoldSource = TaleWorlds.Engine.GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.VFoldSource.Name = "Bridge_vFold_source";
			this.VFoldTarget = TaleWorlds.Engine.GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			this.VFoldTarget.Name = "Bridge_vFold_target";
			this.PlankBridgePhysicsEntity = TaleWorlds.Engine.GameEntity.CreateEmpty(Mission.Current.Scene, false, true, true);
			GameEntity plankBridgePhysicsEntity = this.PlankBridgePhysicsEntity;
			MatrixFrame identity = MatrixFrame.Identity;
			plankBridgePhysicsEntity.SetGlobalFrame(identity, true);
			this.PlankBridgePhysicsEntity.Name = "Plank Bridge Physics";
			this.PlankBridgePhysicsEntity.CreateAndAddScriptComponent("PlankBridgeSteppedAgentManager", true);
			this.SteppedAgentManager = this.PlankBridgePhysicsEntity.GetFirstScriptOfType<PlankBridgeSteppedAgentManager>();
			this.SetConnectionPhysicsEntitiesVisibility(false);
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0006BFE8 File Offset: 0x0006A1E8
		public bool CheckAttachmentMachineFlags(bool editMode)
		{
			IEnumerable<WeakGameEntity> children = base.GameEntity.GetChildren();
			string[] source = new string[]
			{
				"hook",
				"pilot",
				"pile"
			};
			foreach (WeakGameEntity entityId in children)
			{
				if (!entityId.EntityFlags.HasAnyFlag(EntityFlags.DontSaveToScene) && source.Contains(entityId.Name) && !entityId.EntityFlags.HasAnyFlag(EntityFlags.DoesNotAffectParentsLocalBb))
				{
					string msg = string.Format("Root Entity: {0} {1}'s child {2} must have Does not Affect Parent's Local Bounding Box flag.", base.GameEntity.Root.Name, base.GameEntity.Name, entityId.Name);
					if (editMode)
					{
						MBEditor.AddEntityWarning(entityId, msg);
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0006C0E0 File Offset: 0x0006A2E0
		protected override void OnRemoved(int removeReason)
		{
			this._navalShipsLogicCached = null;
			for (int i = 0; i < this._cutRopeSegmentsCached.Length; i++)
			{
				GameEntity gameEntity = this._cutRopeSegmentEntities[i];
				if (gameEntity != null)
				{
					gameEntity.Remove(0);
				}
				this._cutRopeSegmentEntities[i] = null;
				this._cutRopeSegmentsCached[i] = null;
			}
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0006C130 File Offset: 0x0006A330
		protected override void OnInit()
		{
			base.OnInit();
			this.IsShipAttachmentJointPhysicsEnabled = true;
			this.BridgeConnectionLengthSquared = 20.25f;
			this.InitializeConnectionPhysicsEntities();
			WeakGameEntity parent = base.GameEntity.Parent;
			while (this.OwnerShip == null && parent.IsValid)
			{
				this.OwnerShip = parent.GetFirstScriptOfType<MissionShip>();
				parent = parent.Parent;
			}
			if (base.GameEntity.Parent.GetScriptCountOfTypeRecursive<ShipAttachmentPointMachine>() == 1)
			{
				this.LinkedAttachmentPointMachine = base.GameEntity.Parent.GetFirstScriptOfTypeRecursive<ShipAttachmentPointMachine>();
			}
			int childCount = base.GameEntity.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				WeakGameEntity child = base.GameEntity.GetChild(i);
				if (child.Name == "hook")
				{
					this.Hook = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(child);
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					MatrixFrame globalFrame2 = child.GetGlobalFrame();
					this._initialHookLocalFrame = globalFrame.TransformToLocalNonOrthogonal(globalFrame2);
				}
				else if (child.Name == "focus_object")
				{
					this._focusObject = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(child);
				}
			}
			this._hookItem = Game.Current.ObjectManager.GetObject<ItemObject>("hook");
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.RopeVisual = base.GameEntity.GetFirstScriptInFamilyDescending<RopePileBaked>();
			this.RopeVisualEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(this.RopeVisual.GameEntity);
			this.InitializeCutRopeSegments();
			this._staticRopeVisual = base.GameEntity.GetFirstChildEntityWithTagRecursive("pile_hanged_static");
			if (this._staticRopeVisual == null)
			{
				this._staticRopeVisual = base.GameEntity.GetFirstChildEntityWithTagRecursive("pile_floor_static");
			}
			this.EnemyRangeToStopUsing = 5f;
			this.RampBarrier = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(this.LinkedAttachmentPointMachine.GameEntity.GetFirstChildEntityWithTag("connection_barrier"));
			this.ConnectionClipPlaneEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(this.LinkedAttachmentPointMachine.GameEntity.GetFirstChildEntityWithTagRecursive("connection_point"));
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			this.LinkedAttachmentPointMachine.GameEntity.GetChildrenWithTagRecursive(list, "step_capsule");
			this._rampPhysicsList = new MBList<GameEntity>();
			foreach (WeakGameEntity weakEntity in list)
			{
				if (weakEntity.GetVisibilityExcludeParents())
				{
					this._rampPhysicsList.Add(TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity));
				}
			}
			this.RampVisualEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(this.LinkedAttachmentPointMachine.GameEntity.GetFirstChildEntityWithTagRecursive("bridge_source"));
			this.RampVisualEntity.SetVisibilityExcludeParents(false);
			this.IsDisabledForAttackerAIDueToEnemyInRange = new QueryData<bool>(delegate()
			{
				MissionShip ownerShip = this.OwnerShip;
				return ((ownerShip != null) ? ownerShip.ShipOrder : null) != null && this.OwnerShip.ShipOrder.IsEnemyOnShip;
			}, 1f);
			this.IsDisabledForDefenderAIDueToEnemyInRange = new QueryData<bool>(delegate()
			{
				MissionShip ownerShip = this.OwnerShip;
				return ((ownerShip != null) ? ownerShip.ShipOrder : null) != null && this.OwnerShip.ShipOrder.IsEnemyOnShip;
			}, 1f);
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0006C434 File Offset: 0x0006A634
		public void CheckCurrentAttachmentAndInitializeRopeBoundingBox()
		{
			if (this.CurrentAttachment == null)
			{
				this.RopeVisual.SetRopeBoundingBoxToInitialState();
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0006C449 File Offset: 0x0006A649
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0006C450 File Offset: 0x0006A650
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel | ScriptComponentBehavior.TickRequirement.FixedTick | base.GetTickRequirement();
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0006C45B File Offset: 0x0006A65B
		public void SetPreferredTargetShip(MissionShip newTarget)
		{
			this._preferredTargetShip = newTarget;
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0006C464 File Offset: 0x0006A664
		public MissionShip GetPreferredTargetShip()
		{
			return this._preferredTargetShip;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0006C46C File Offset: 0x0006A66C
		public bool CalculateCanConnectToTargetShip(MissionShip targetShip)
		{
			if ((targetShip != null && targetShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Sinking) || (targetShip != null && targetShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Sunk))
			{
				return false;
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in targetShip.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment == null && ShipAttachmentMachine.ComputePotentialAttachmentValue(this, shipAttachmentPointMachine, false, false, true) > 0f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0006C4FC File Offset: 0x0006A6FC
		public bool IsOnCorrectSide(MissionShip targetShip)
		{
			MatrixFrame frame = this.OwnerShip.GameEntity.GetFrame();
			Vec3 globalPosition = targetShip.GameEntity.GlobalPosition;
			Vec3 vec = frame.TransformToLocal(globalPosition);
			Vec2 asVec = vec.AsVec2;
			frame = this.OwnerShip.GameEntity.GetFrame();
			vec = base.GameEntity.GlobalPosition;
			return asVec.DotProduct(frame.TransformToLocal(vec).AsVec2) >= 0f;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0006C585 File Offset: 0x0006A785
		public void SetCanConnectToFriends(bool canConnectToFriends)
		{
			this._checkedInitialConnections = false;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0006C58E File Offset: 0x0006A78E
		public bool HasCheckedInitialConnections()
		{
			return this._checkedInitialConnections;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0006C598 File Offset: 0x0006A798
		public void ConnectWithAttachmentPointMachine(ShipAttachmentPointMachine attachmentPointMachine, bool forceBridge = false, bool unbreakableBridge = false, bool connectionInitializedByPlayer = false)
		{
			Vec3 vec;
			if (base.PilotAgent != null)
			{
				MatrixFrame frame = base.PilotAgent.Frame;
				MatrixFrame matrixFrame = base.PilotAgent.GetBoneEntitialFrame(base.PilotAgent.Monster.MainHandItemBoneIndex, false);
				vec = frame.TransformToParent(matrixFrame.origin);
			}
			else
			{
				vec = base.GameEntity.GlobalPosition;
			}
			Vec3 v = vec;
			Vec3 vec2 = vec - this.RopeVisual.GameEntity.GlobalPosition;
			vec2 = v + vec2.NormalizedCopy() * 0.5f;
			Agent pilotAgent = base.PilotAgent;
			Vec3 vec3 = (pilotAgent != null) ? pilotAgent.LookDirection : Vec3.Zero;
			ShipAttachmentMachine.ShipAttachment shipAttachment = new ShipAttachmentMachine.ShipAttachment(this, attachmentPointMachine, ref vec2, ref vec3, false, connectionInitializedByPlayer);
			this.CurrentAttachment = shipAttachment;
			if (attachmentPointMachine != null)
			{
				attachmentPointMachine.AssignConnection(shipAttachment);
			}
			if (forceBridge)
			{
				Vec3 globalPosition = this.RopeVisual.GameEntity.GlobalPosition;
				MatrixFrame matrixFrame = attachmentPointMachine.GameEntity.GetGlobalFrame();
				vec2 = attachmentPointMachine.HookAttachLocalPosition;
				Vec3 attachmentTargetGlobalPosition = matrixFrame.TransformToParent(vec2);
				shipAttachment.InitializeShipAttachmentJoint(globalPosition, attachmentTargetGlobalPosition, unbreakableBridge);
				shipAttachment.CheckAndConnectBridge(true);
			}
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0006C6B4 File Offset: 0x0006A8B4
		public ShipAttachmentPointMachine GetBestEnemyAttachment(bool checkAttachmentAlreadyExists = false, bool checkInteractionDistance = true)
		{
			ShipAttachmentPointMachine shipAttachmentPointMachine = null;
			float num = 0f;
			Vec3 origin = this.OwnerShip.GlobalFrame.origin;
			if (this._preferredTargetShip != null)
			{
				MatrixFrame globalFrame = this._preferredTargetShip.GlobalFrame;
				if (globalFrame.origin.DistanceSquared(origin) > 14400f)
				{
					return shipAttachmentPointMachine;
				}
				if (!this._preferredTargetShip.IsConnectionBlocked())
				{
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in this._preferredTargetShip.AttachmentPointMachines)
					{
						if (shipAttachmentPointMachine2.CurrentAttachment == null)
						{
							ShipAttachmentMachine linkedAttachmentMachine = shipAttachmentPointMachine2.LinkedAttachmentMachine;
							if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null)
							{
								float num2 = ShipAttachmentMachine.ComputePotentialAttachmentValue(this, shipAttachmentPointMachine2, checkInteractionDistance, false, true);
								if (num2 > num && (!checkAttachmentAlreadyExists || shipAttachmentPointMachine2.CurrentAttachment == null))
								{
									num = num2;
									shipAttachmentPointMachine = shipAttachmentPointMachine2;
								}
							}
						}
					}
				}
				if (shipAttachmentPointMachine != null)
				{
					return shipAttachmentPointMachine;
				}
				using (List<MissionShip>.Enumerator enumerator2 = this.OwnerShip.ShipsLogic.AllShips.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						MissionShip missionShip = enumerator2.Current;
						if (missionShip != this.OwnerShip && missionShip != this._preferredTargetShip && MissionShip.AreShipsConnected(missionShip, this._preferredTargetShip))
						{
							globalFrame = missionShip.GlobalFrame;
							if (globalFrame.origin.DistanceSquared(origin) <= 14400f && !missionShip.IsConnectionBlocked() && !this.OwnerShip.SearchShipConnection(missionShip, false, false, false, false))
							{
								foreach (ShipAttachmentPointMachine shipAttachmentPointMachine3 in missionShip.AttachmentPointMachines)
								{
									if (shipAttachmentPointMachine3.CurrentAttachment == null)
									{
										ShipAttachmentMachine linkedAttachmentMachine2 = shipAttachmentPointMachine3.LinkedAttachmentMachine;
										if (((linkedAttachmentMachine2 != null) ? linkedAttachmentMachine2.CurrentAttachment : null) == null)
										{
											float num3 = ShipAttachmentMachine.ComputePotentialAttachmentValue(this, shipAttachmentPointMachine3, true, false, true);
											if (num3 > num && (!checkAttachmentAlreadyExists || shipAttachmentPointMachine3.CurrentAttachment == null))
											{
												num = num3;
												shipAttachmentPointMachine = shipAttachmentPointMachine3;
											}
										}
									}
								}
							}
						}
					}
					return shipAttachmentPointMachine;
				}
			}
			foreach (MissionShip missionShip2 in this.OwnerShip.ShipsLogic.AllShips)
			{
				if (missionShip2 != this.OwnerShip)
				{
					MatrixFrame globalFrame = missionShip2.GlobalFrame;
					if (globalFrame.origin.DistanceSquared(origin) <= 14400f && !missionShip2.IsConnectionBlocked() && !this.OwnerShip.SearchShipConnection(missionShip2, false, false, false, false))
					{
						foreach (ShipAttachmentPointMachine shipAttachmentPointMachine4 in missionShip2.AttachmentPointMachines)
						{
							if (shipAttachmentPointMachine4.CurrentAttachment == null)
							{
								ShipAttachmentMachine linkedAttachmentMachine3 = shipAttachmentPointMachine4.LinkedAttachmentMachine;
								if (((linkedAttachmentMachine3 != null) ? linkedAttachmentMachine3.CurrentAttachment : null) == null && ((base.PilotAgent != null && !base.PilotAgent.IsAIControlled) || missionShip2 == this._preferredTargetShip || (this._preferredTargetShip == null && missionShip2.BattleSide != this.OwnerShip.BattleSide) || (this._preferredTargetShip != null && this._preferredTargetShip.ShipIslandCombinedID == missionShip2.ShipIslandCombinedID)))
								{
									float num4 = ShipAttachmentMachine.ComputePotentialAttachmentValue(this, shipAttachmentPointMachine4, true, false, true);
									if (num4 > num && (!checkAttachmentAlreadyExists || shipAttachmentPointMachine4.CurrentAttachment == null))
									{
										num = num4;
										shipAttachmentPointMachine = shipAttachmentPointMachine4;
									}
								}
							}
						}
					}
				}
			}
			return shipAttachmentPointMachine;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0006CAA0 File Offset: 0x0006ACA0
		public override void OnDeploymentFinished()
		{
			base.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
			base.PilotStandingPoint.AddComponent(new RemoveExtraWeaponOnStopUsageComponent());
			base.PilotStandingPoint.LockUserFrames = false;
			base.PilotStandingPoint.LockUserPositions = true;
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0006CAE0 File Offset: 0x0006ACE0
		protected override void OnTickParallel(float dt)
		{
			if (Mission.Current == null)
			{
				return;
			}
			if (this.CurrentAttachment != null && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				this.CurrentAttachment.OnParallelTick(dt);
			}
			if (this.CurrentAttachment == null && base.PilotAgent == null)
			{
				RopePileBaked ropeVisual = this.RopeVisual;
				Vec3 globalPosition = this.RopeVisual.GameEntity.GlobalPosition;
				Vec3 globalPosition2 = this.RopeVisual.GameEntity.GlobalPosition;
				ropeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinearWithoutBoundingBoxUpdate(globalPosition, globalPosition2);
			}
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0006CB60 File Offset: 0x0006AD60
		protected override void OnTick(float dt)
		{
			if (Mission.Current == null)
			{
				return;
			}
			if (this.OwnerShip == null)
			{
				return;
			}
			if (!Mission.Current.MissionEnded)
			{
				ShipAttachmentPointMachine linkedAttachmentPointMachine = this.LinkedAttachmentPointMachine;
				bool flag = ((linkedAttachmentPointMachine != null) ? linkedAttachmentPointMachine.CurrentAttachment : null) != null || (base.PilotAgent == null && this.CurrentAttachment != null && (this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.OwnerShip.IsDisconnectionBlocked()));
				base.PilotStandingPoint.SetIsDeactivatedSynched(flag);
				base.PilotStandingPoint.AutoSheathWeapons = (this.CurrentAttachment != null && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected);
				if (this._focusObject.GetVisibilityExcludeParents() == flag)
				{
					this._focusObject.SetVisibilityExcludeParents(!flag);
				}
			}
			if (base.PilotAgent != null)
			{
				if (this.CurrentAttachment == null)
				{
					if (base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_usage_hook_ready, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						this.RopeVisual.GameEntity.SetVisibilityExcludeParents(true);
						this.Hook.SetVisibilityExcludeParents(false);
						this._staticRopeVisual.SetVisibilityExcludeParents(false);
						MatrixFrame frame = base.PilotAgent.Frame;
						MatrixFrame matrixFrame = base.PilotAgent.GetBoneEntitialFrame(base.PilotAgent.Monster.MainHandItemBoneIndex, false);
						Vec3 v = frame.TransformToParent(matrixFrame.origin);
						Vec3 vec = this._staticRopeVisual.IsValid ? this._staticRopeVisual.GetGlobalFrame().origin : base.GameEntity.GetGlobalFrame().origin;
						this.RopeVisual.SetRopeState(RopePileBaked.RopeSlackPolicy.Natural, MathF.Max(vec.Distance(v) * 1.5f, 2f), 0f);
						this.RopeVisual.ClearMeshUnfurlOverride();
						this.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinearNoHookOffset(vec, v);
						this.RopeVisual.SetApplyClipPlanes(false);
						if (base.PilotAgent.WieldedWeapon.Item != this._hookItem)
						{
							string eventFullName = "event:/mission/movement/vessel/hook_grab";
							Vec3 position = base.PilotAgent.Position;
							SoundManager.StartOneShotEvent(eventFullName, position);
							MissionWeapon missionWeapon = new MissionWeapon(this._hookItem, null, null);
							base.PilotAgent.EquipWeaponToExtraSlotAndWield(ref missionWeapon);
						}
						if (base.PilotAgent.IsAIControlled)
						{
							if (this.GetBestEnemyAttachment(false, true) != null && !base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_usage_hook_release, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
							{
								base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							}
						}
						else if (base.PilotAgent.Mission.InputManager.IsGameKeyReleased(9) && Vec3.DotProduct(base.GameEntity.GetGlobalFrame().rotation.f, base.PilotAgent.LookRotation.f) >= 0f && !base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_usage_hook_release, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
						{
							base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						this._checkedInitialConnections = true;
					}
					else if (base.PilotAgent.GetCurrentAction(1) == ActionIndexCache.act_usage_hook_release)
					{
						if (base.PilotAgent.IsAIControlled)
						{
							ShipAttachmentPointMachine bestEnemyAttachment = this.GetBestEnemyAttachment(false, true);
							if (bestEnemyAttachment == null)
							{
								if (!base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_none, false, AnimFlags.amf_priority_cancel, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) || !base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_usage_hook_ready, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
								{
									base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
							else if (base.PilotAgent.GetCurrentActionProgress(1) > MBAnimation.GetAnimationParameter1("usage_hook_release"))
							{
								this.ConnectWithAttachmentPointMachine(bestEnemyAttachment, false, false, false);
								base.PilotAgent.RemoveEquippedWeapon(EquipmentIndex.ExtraWeaponSlot);
								this.Hook.SetVisibilityExcludeParents(true);
							}
						}
						else if (base.PilotAgent.GetCurrentActionProgress(1) > MBAnimation.GetAnimationParameter1("usage_hook_release"))
						{
							this.ConnectWithAttachmentPointMachine(null, false, false, true);
							base.PilotAgent.RemoveEquippedWeapon(EquipmentIndex.ExtraWeaponSlot);
							this.Hook.SetVisibilityExcludeParents(true);
						}
					}
					else if (!base.PilotAgent.IsInBeingStruckAction)
					{
						base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
				else if (base.PilotAgent.GetCurrentAction(1) == ActionIndexCache.act_usage_hook_release)
				{
					if (base.PilotAgent.GetCurrentActionProgress(1) > 0.99f)
					{
						base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
				else if (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					if (base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_ship_connection_break, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						if (base.PilotAgent == Agent.Main && base.PilotAgent.GetCurrentActionProgress(1) < 0.1f)
						{
							MissionShip ownerShip = this.OwnerShip;
							bool flag2;
							if (ownerShip == null)
							{
								flag2 = false;
							}
							else
							{
								Team team = ownerShip.Team;
								bool? flag3 = (team != null) ? new bool?(team.IsPlayerTeam) : null;
								bool flag4 = true;
								flag2 = (flag3.GetValueOrDefault() == flag4 & flag3 != null);
							}
							if (flag2)
							{
								MissionShip ownerShip2 = this.OwnerShip;
								if (ownerShip2 != null)
								{
									ShipOrder shipOrder = ownerShip2.ShipOrder;
									if (shipOrder != null)
									{
										shipOrder.SetCutLoose(true);
									}
								}
							}
						}
						if (base.PilotAgent.GetCurrentActionProgress(1) > 0.99f)
						{
							this.DisconnectAttachment();
							base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
					else
					{
						base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
			}
			else if (this.CurrentAttachment == null)
			{
				this.RopeVisual.GameEntity.SetVisibilityExcludeParents(false);
				this.Hook.SetVisibilityExcludeParents(true);
				this._staticRopeVisual.SetVisibilityExcludeParents(true);
			}
			if (this.CurrentAttachment != null)
			{
				bool flag5 = this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected;
				this.CurrentAttachment.OnTick(dt);
				if (!flag5 && this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					this.CurrentAttachment.AttachmentSource.OwnerShip.OnShipConnected(this.CurrentAttachment);
					this.CurrentAttachment.AttachmentTarget.OwnerShip.OnShipConnected(this.CurrentAttachment);
				}
				if (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval)
				{
					this.CurrentAttachment.Destroy();
					this.CheckCurrentAttachmentAndInitializeRopeBoundingBox();
				}
			}
			if (this.Hook.GetVisibilityExcludeParents())
			{
				if (this.CurrentAttachment != null && (this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this.CurrentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading))
				{
					this.RopeVisual.SetApplyClipPlanes(true);
					GameEntity hook = this.Hook;
					MatrixFrame matrixFrame = this.CurrentAttachment.HookGlobalFrame;
					hook.SetGlobalFrame(matrixFrame, true);
				}
				else
				{
					GameEntity hook2 = this.Hook;
					MatrixFrame matrixFrame = base.GameEntity.GetGlobalFrame();
					matrixFrame = matrixFrame.TransformToParent(this._initialHookLocalFrame);
					hook2.SetGlobalFrame(matrixFrame, true);
				}
			}
			if (base.GameEntity.BodyFlag.HasAllFlags(BodyFlags.Sinking))
			{
				float num = base.GameEntity.GetGlobalFrame().origin.z + this.SinkingReferenceOffset;
				Scene scene = base.Scene;
				MatrixFrame matrixFrame = base.GameEntity.GetFrame();
				if (num < scene.GetWaterLevelAtPosition(matrixFrame.origin.AsVec2, true, false))
				{
					this.Disable();
				}
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0006D328 File Offset: 0x0006B528
		public void DisconnectAttachment()
		{
			this.CurrentAttachment.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
			this.CurrentAttachment.AttachmentSource.OwnerShip.OnShipDisconnected(this.CurrentAttachment);
			this.CurrentAttachment.AttachmentTarget.OwnerShip.OnShipDisconnected(this.CurrentAttachment);
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0006D378 File Offset: 0x0006B578
		private static bool CheckIntersectionsBetweenConnectionsAux(Vec2 attachmentMachineSourcePosition, Vec2 attachmentMachineTargetPosition, ShipAttachmentMachine.ShipAttachment testAttachment)
		{
			return MBMath.CheckLineSegmentToLineSegmentIntersection(attachmentMachineSourcePosition, attachmentMachineTargetPosition, testAttachment.AttachmentSource.GameEntity.GlobalPosition.AsVec2, testAttachment.AttachmentTarget.GameEntity.GlobalPosition.AsVec2);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0006D3C4 File Offset: 0x0006B5C4
		private static bool CheckIntersectionsBetweenConnectionsWithState(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine, ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state)
		{
			Vec2 asVec = attachmentMachine.GameEntity.GlobalPosition.AsVec2;
			Vec2 asVec2 = attachmentPointMachine.GameEntity.GlobalPosition.AsVec2;
			MissionShip ownerShip = attachmentMachine.OwnerShip;
			MissionShip ownerShip2 = attachmentPointMachine.OwnerShip;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ownerShip.AttachmentMachines)
			{
				if (shipAttachmentMachine != attachmentMachine && shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.State == state && shipAttachmentMachine.CurrentAttachment.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in ownerShip.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null && shipAttachmentPointMachine.CurrentAttachment.State == state && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in ownerShip2.AttachmentMachines)
			{
				if (shipAttachmentMachine2.CurrentAttachment != null && shipAttachmentMachine2.CurrentAttachment.State == state && shipAttachmentMachine2.CurrentAttachment.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in ownerShip2.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine2 != attachmentPointMachine && shipAttachmentPointMachine2.CurrentAttachment != null && shipAttachmentPointMachine2.CurrentAttachment.State == state && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0006D5F0 File Offset: 0x0006B7F0
		private static bool CheckAttachmentsFacingEachOther(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
		{
			MatrixFrame globalFrame = attachmentMachine.GameEntity.GetGlobalFrame();
			MatrixFrame globalFrame2 = attachmentPointMachine.GameEntity.GetGlobalFrame();
			Vec2 asVec = globalFrame.rotation.f.AsVec2;
			Vec2 asVec2 = globalFrame2.rotation.f.AsVec2;
			Vec2 va = globalFrame2.origin.AsVec2 - globalFrame.origin.AsVec2;
			return Vec2.DotProduct(asVec, asVec2) < 0f && Vec2.DotProduct(va, asVec2) < 0f;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0006D67C File Offset: 0x0006B87C
		private static bool CheckIntersectionsBetweenConnections(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
		{
			Vec2 asVec = attachmentMachine.GameEntity.GlobalPosition.AsVec2;
			Vec2 asVec2 = attachmentPointMachine.GameEntity.GlobalPosition.AsVec2;
			MissionShip ownerShip = attachmentMachine.OwnerShip;
			MissionShip ownerShip2 = attachmentPointMachine.OwnerShip;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ownerShip.AttachmentMachines)
			{
				if (shipAttachmentMachine != attachmentMachine && shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.AttachmentTarget != null && shipAttachmentMachine.CurrentAttachment.AttachmentTarget != attachmentPointMachine && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in ownerShip.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine.CurrentAttachment != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in ownerShip2.AttachmentMachines)
			{
				if (shipAttachmentMachine2.CurrentAttachment != null && shipAttachmentMachine2.CurrentAttachment.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in ownerShip2.AttachmentPointMachines)
			{
				if (shipAttachmentPointMachine2 != attachmentPointMachine && shipAttachmentPointMachine2.CurrentAttachment != null && shipAttachmentPointMachine2.CurrentAttachment.AttachmentSource != attachmentMachine && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsAux(asVec, asVec2, shipAttachmentPointMachine2.CurrentAttachment))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0006D888 File Offset: 0x0006BA88
		public static bool IsShipNearAttachmentMachines(MissionShip ship, MatrixFrame shipFrame, Vec2 sourceGlobalPos, Vec2 targetGlobalPos)
		{
			float radius = ship.Physics.PhysicsBoundingBoxWithoutChildren.radius;
			Vec3 center = ship.Physics.PhysicsBoundingBoxWithoutChildren.center;
			Vec2 asVec = shipFrame.TransformToParent(center).AsVec2;
			Vec2 v = (sourceGlobalPos + targetGlobalPos) * 0.5f;
			float num = v.Distance(sourceGlobalPos) + radius;
			return asVec.DistanceSquared(v) <= num * num;
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0006D8FC File Offset: 0x0006BAFC
		public static bool IsShipBetweenAttachments(ShipAttachmentMachine attachmentMachineSource, ShipAttachmentPointMachine attachmentMachineTarget)
		{
			MissionShip missionShip;
			return ShipAttachmentMachine.TryFindShipBetweenAttachments(attachmentMachineSource, attachmentMachineTarget, out missionShip);
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0006D914 File Offset: 0x0006BB14
		public static bool TryFindShipBetweenAttachments(ShipAttachmentMachine attachmentMachineSource, ShipAttachmentPointMachine attachmentMachineTarget, out MissionShip offendingShip)
		{
			offendingShip = null;
			Vec2 asVec = attachmentMachineSource.GameEntity.GlobalPosition.AsVec2;
			Vec2 asVec2 = attachmentMachineTarget.GameEntity.GlobalPosition.AsVec2;
			foreach (MissionShip missionShip in attachmentMachineSource.NavalShipsLogicCached.AllShips)
			{
				if (missionShip != attachmentMachineSource.OwnerShip && missionShip != attachmentMachineTarget.OwnerShip)
				{
					MatrixFrame globalFrame = missionShip.GameEntity.GetGlobalFrame();
					Vec2[] physicsBoundingBoxPointsOfShip = missionShip.CalculateBoundingXYGlobalPlaneFromLocal(globalFrame, 1f);
					if (ShipAttachmentMachine.EarlyCrossCheckForShipIntersectingAttachmentMachine(physicsBoundingBoxPointsOfShip, asVec, asVec2) && ShipAttachmentMachine.IsShipNearAttachmentMachines(missionShip, globalFrame, asVec, asVec2) && ShipAttachmentMachine.IsLineSegmentIntersectingShipBoundingXYPlane(physicsBoundingBoxPointsOfShip, asVec, asVec2))
					{
						offendingShip = missionShip;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0006DA00 File Offset: 0x0006BC00
		private static bool EarlyCrossCheckForShipIntersectingAttachmentMachine(Vec2[] physicsBoundingBoxPointsOfShip, Vec2 attachmentSourceGlobalPosition, Vec2 attachmentTargetGlobalPosition)
		{
			Vec2 vb = attachmentSourceGlobalPosition - attachmentTargetGlobalPosition;
			float num = Vec2.CCW(physicsBoundingBoxPointsOfShip[0] - attachmentTargetGlobalPosition, vb);
			for (int i = 1; i < physicsBoundingBoxPointsOfShip.Length; i++)
			{
				float num2 = Vec2.CCW(physicsBoundingBoxPointsOfShip[i] - attachmentTargetGlobalPosition, vb);
				if (num * num2 <= 0f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0006DA58 File Offset: 0x0006BC58
		public static bool IsLineSegmentIntersectingShipBoundingXYPlane(Vec2[] physicsBoundingBoxPointsOfShip, Vec2 attachment0Position, Vec2 attachment1Position)
		{
			return MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[0], physicsBoundingBoxPointsOfShip[1], attachment0Position, attachment1Position) || MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[1], physicsBoundingBoxPointsOfShip[2], attachment0Position, attachment1Position) || MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[2], physicsBoundingBoxPointsOfShip[3], attachment0Position, attachment1Position) || MBMath.CheckLineSegmentToLineSegmentIntersection(physicsBoundingBoxPointsOfShip[3], physicsBoundingBoxPointsOfShip[0], attachment0Position, attachment1Position) || (MBMath.CheckPointInsidePolygon(physicsBoundingBoxPointsOfShip[0], physicsBoundingBoxPointsOfShip[1], physicsBoundingBoxPointsOfShip[2], physicsBoundingBoxPointsOfShip[3], attachment0Position) || MBMath.CheckPointInsidePolygon(physicsBoundingBoxPointsOfShip[0], physicsBoundingBoxPointsOfShip[1], physicsBoundingBoxPointsOfShip[2], physicsBoundingBoxPointsOfShip[3], attachment1Position));
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0006DB18 File Offset: 0x0006BD18
		public static float ComputePotentialAttachmentValue(ShipAttachmentMachine attachmentSource, ShipAttachmentPointMachine attachmentTarget, bool checkInteractionDistance, bool checkConnectionBlock, bool allowWiderAngleBetweenConnections)
		{
			if (!checkConnectionBlock || !attachmentSource.OwnerShip.IsConnectionBlocked())
			{
				MatrixFrame globalFrame = attachmentSource.GameEntity.GetGlobalFrame();
				Vec3 v = globalFrame.rotation.f.NormalizedCopy();
				MatrixFrame globalFrame2 = attachmentTarget.GameEntity.GetGlobalFrame();
				Vec3 vec = globalFrame2.origin - globalFrame.origin;
				float num = vec.Normalize();
				if (!checkInteractionDistance || num <= 40f)
				{
					float num2 = Vec3.DotProduct(vec, v);
					if (num2 > (allowWiderAngleBetweenConnections ? 0.1736f : 0.4226f))
					{
						if (ShipAttachmentMachine.IsShipBetweenAttachments(attachmentSource, attachmentTarget))
						{
							return -1f;
						}
						if (ShipAttachmentMachine.CheckIntersectionsBetweenConnections(attachmentSource, attachmentTarget))
						{
							return -1f;
						}
						if (!ShipAttachmentMachine.CheckAttachmentsFacingEachOther(attachmentSource, attachmentTarget))
						{
							return -1f;
						}
						Vec3 v2 = globalFrame2.rotation.f.NormalizedCopy();
						float num3 = Vec3.DotProduct(-vec, v2);
						if (num3 > 0.1736f)
						{
							return 10000f * num2 * num3 / num;
						}
					}
				}
			}
			return -1f;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0006DC1D File Offset: 0x0006BE1D
		protected override void OnFixedTick(float fixedDt)
		{
			if (this.CurrentAttachment != null)
			{
				this.CurrentAttachment.OnFixedTick(fixedDt);
			}
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0006DC34 File Offset: 0x0006BE34
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject;
			if (this.CurrentAttachment == null || this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				ShipAttachmentPointMachine linkedAttachmentPointMachine = this.LinkedAttachmentPointMachine;
				if (((linkedAttachmentPointMachine != null) ? linkedAttachmentPointMachine.CurrentAttachment : null) == null || this.LinkedAttachmentPointMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
					goto IL_57;
				}
			}
			textObject = new TextObject("{=PUbT3s7W}{KEY} Cut Loose", null);
			IL_57:
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0006DCBC File Offset: 0x0006BEBC
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (this.CurrentAttachment == null || this.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
			{
				ShipAttachmentPointMachine linkedAttachmentPointMachine = this.LinkedAttachmentPointMachine;
				if (((linkedAttachmentPointMachine != null) ? linkedAttachmentPointMachine.CurrentAttachment : null) == null || this.LinkedAttachmentPointMachine.CurrentAttachment.State != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					return new TextObject("{=7zCPG8TR}Hook", null);
				}
			}
			return new TextObject("{=kCMGJl1W}Bridge", null);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0006DD1D File Offset: 0x0006BF1D
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipAttachmentMachineAI(this);
		}

		// Token: 0x04000881 RID: 2177
		public const float AgentOarLeaveAttachmentLengthSquared = 64f;

		// Token: 0x04000882 RID: 2178
		public const float AgentOarLeaveRelativeSpeedThreshold = 4f;

		// Token: 0x04000883 RID: 2179
		public const float MaximumRopeLength = 40f;

		// Token: 0x04000884 RID: 2180
		public const float MinimumBridgeDistanceToKeep = 2.2f;

		// Token: 0x04000885 RID: 2181
		public const float MaximumRopesPullingDuration = 30f;

		// Token: 0x04000886 RID: 2182
		public const float BridgeConnectionRelativeSpeedThreshold = 4f;

		// Token: 0x04000887 RID: 2183
		public const float RopesPullingFrequency = 1f;

		// Token: 0x04000888 RID: 2184
		public const float RopesPullingRelaxSpeed = 0.05f;

		// Token: 0x04000889 RID: 2185
		public const float RopesPullingRelaxThresholdRatio = 0.75f;

		// Token: 0x0400088A RID: 2186
		public const float RopesPullingPullSpeed = 0.65f;

		// Token: 0x0400088B RID: 2187
		public const float RopesPullingPullAcceleration = 0.25f;

		// Token: 0x0400088C RID: 2188
		public const float RopesPullingWaveAmp = 0.6f;

		// Token: 0x0400088D RID: 2189
		public const float StiffnessRampTime = 5f;

		// Token: 0x0400088E RID: 2190
		public const float MaxDistanceError = 10f;

		// Token: 0x0400088F RID: 2191
		public const float MaxDistanceErrorBridge = 5f;

		// Token: 0x04000890 RID: 2192
		public const float MaxXYError = 2.75f;

		// Token: 0x04000891 RID: 2193
		public const float MaxAlignmentError = 0.95f;

		// Token: 0x04000892 RID: 2194
		public const float MaxAccumulatedAlignmentError = 20f;

		// Token: 0x04000893 RID: 2195
		public const float InteractionDistance = 40f;

		// Token: 0x04000894 RID: 2196
		public const float FatigueRate = 4f;

		// Token: 0x04000895 RID: 2197
		public const float RopeBeta = 0.1f;

		// Token: 0x04000896 RID: 2198
		public const float StretchLimit = 2f;

		// Token: 0x04000897 RID: 2199
		public const float Damping = 0.1f;

		// Token: 0x04000898 RID: 2200
		public const float RopeMaxAccelerationLowTension = 1.2f;

		// Token: 0x04000899 RID: 2201
		public const float RopeMaxAccelerationHighTension = 5f;

		// Token: 0x0400089A RID: 2202
		public const float BridgeDirectionDampingRatio = 0.3f;

		// Token: 0x0400089B RID: 2203
		public const float BridgeDirectionTargetPeriod = 2f;

		// Token: 0x0400089C RID: 2204
		public const float BridgeDirectionMaxAcceleration = 5f;

		// Token: 0x0400089D RID: 2205
		public const float AlignmentDampingRatio = 0.8f;

		// Token: 0x0400089E RID: 2206
		private const bool CanConnectToFriends = false;

		// Token: 0x0400089F RID: 2207
		public const float AlignmentTargetPeriod = 1.75f;

		// Token: 0x040008A0 RID: 2208
		public const float AlignmentMaxAcceleration = 5f;

		// Token: 0x040008A1 RID: 2209
		public const float XYDampingRatio = 0.5f;

		// Token: 0x040008A2 RID: 2210
		public const float XYTargetPeriod = 0.75f;

		// Token: 0x040008A3 RID: 2211
		public const float XYMaxAcceleration = 15f;

		// Token: 0x040008A4 RID: 2212
		public const float MaxInclineAngle = 1.134464f;

		// Token: 0x040008A5 RID: 2213
		private const string HookItemID = "hook";

		// Token: 0x040008A6 RID: 2214
		private const string HookGrabSoundEvent = "event:/mission/movement/vessel/hook_grab";

		// Token: 0x040008A7 RID: 2215
		public const string ConnectionClipPointTag = "connection_point";

		// Token: 0x040008A8 RID: 2216
		public const string RampBarrierTag = "connection_barrier";

		// Token: 0x040008A9 RID: 2217
		public const string RampCapsulePhysicsTag = "step_capsule";

		// Token: 0x040008AA RID: 2218
		public const string RampSourceVisualTag = "bridge_source";

		// Token: 0x040008AB RID: 2219
		public const string RampTargetVisualTag = "bridge_target";

		// Token: 0x040008AC RID: 2220
		public const string PileHangedStaticVisualTag = "pile_hanged_static";

		// Token: 0x040008AD RID: 2221
		public const string PileFloorStaticVisualTag = "pile_floor_static";

		// Token: 0x040008AE RID: 2222
		[EditableScriptComponentVariable(true, "")]
		public int RelatedShipNavmeshOffset;

		// Token: 0x040008B1 RID: 2225
		private MissionShip _preferredTargetShip;

		// Token: 0x040008B2 RID: 2226
		private bool _checkedInitialConnections;

		// Token: 0x040008B6 RID: 2230
		private readonly RopePileBaked[] _cutRopeSegmentsCached = new RopePileBaked[2];

		// Token: 0x040008B7 RID: 2231
		private readonly GameEntity[] _cutRopeSegmentEntities = new GameEntity[2];

		// Token: 0x040008B8 RID: 2232
		private WeakGameEntity _staticRopeVisual;

		// Token: 0x040008B9 RID: 2233
		private ItemObject _hookItem;

		// Token: 0x040008BA RID: 2234
		private GameEntity _focusObject;

		// Token: 0x040008BE RID: 2238
		private MatrixFrame _initialHookLocalFrame;

		// Token: 0x040008BF RID: 2239
		private MBList<GameEntity> _rampPhysicsList;

		// Token: 0x040008C2 RID: 2242
		private bool _physicsEntitiesVisibility;

		// Token: 0x040008CA RID: 2250
		private Vec3[] _defaultPhysicsQuad;

		// Token: 0x040008CB RID: 2251
		private int[] _defaultIndicesCached;

		// Token: 0x040008CC RID: 2252
		private NavalShipsLogic _navalShipsLogicCached;

		// Token: 0x0200024D RID: 589
		public class ShipBridgeNavmeshHolder : MissionObject
		{
			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x06001BDA RID: 7130 RVA: 0x000BA65F File Offset: 0x000B885F
			// (set) Token: 0x06001BDB RID: 7131 RVA: 0x000BA667 File Offset: 0x000B8867
			public int BridgeNavmeshId { get; private set; }

			// Token: 0x1700040B RID: 1035
			// (get) Token: 0x06001BDC RID: 7132 RVA: 0x000BA670 File Offset: 0x000B8870
			// (set) Token: 0x06001BDD RID: 7133 RVA: 0x000BA678 File Offset: 0x000B8878
			public ShipAttachmentMachine.ShipAttachment CurrentAttachment { get; private set; }

			// Token: 0x06001BDE RID: 7134 RVA: 0x000BA681 File Offset: 0x000B8881
			public int GetFace1GroupIndex()
			{
				return this._face1PathFaceRecord.FaceGroupIndex;
			}

			// Token: 0x06001BDF RID: 7135 RVA: 0x000BA68E File Offset: 0x000B888E
			public int GetFace2GroupIndex()
			{
				return this._face2PathFaceRecord.FaceGroupIndex;
			}

			// Token: 0x06001BE0 RID: 7136 RVA: 0x000BA69C File Offset: 0x000B889C
			public void Initialize(int bridgeNavmeshId, ShipAttachmentMachine attachmentSource)
			{
				this._face1PathFaceRecord = PathFaceRecord.NullFaceRecord;
				this._face2PathFaceRecord = PathFaceRecord.NullFaceRecord;
				this.BridgeNavmeshId = bridgeNavmeshId;
				this.CurrentAttachment = attachmentSource.CurrentAttachment;
				base.GameEntity.Scene.ImportNavigationMeshPrefab("ship_connection_plank_navmesh_1", this.BridgeNavmeshId);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 1, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 2, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 3, false, false, false, false, false);
				base.GameEntity.AttachNavigationMeshFaces(this.BridgeNavmeshId + 4, false, false, false, false, true);
				base.GameEntity.SetUpdateValidtyOnFrameChangedOfFacesWithId(this.BridgeNavmeshId + 1, true);
				base.GameEntity.SetUpdateValidtyOnFrameChangedOfFacesWithId(this.BridgeNavmeshId + 2, true);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this.BridgeNavmeshId + 3, false);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this.BridgeNavmeshId + 4, false);
				this._customVertexIndices = new int[6];
				this._bridgeCustomVertexPositionsArray = new Vec3[6];
				this._attachedFaceCount = base.GameEntity.GetAttachedNavmeshFaceCount();
				PathFaceRecord[] array = new PathFaceRecord[this._attachedFaceCount];
				base.GameEntity.GetAttachedNavmeshFaceRecords(array);
				foreach (PathFaceRecord pathFaceRecord in array)
				{
					if (pathFaceRecord.FaceGroupIndex == this.BridgeNavmeshId + 1)
					{
						this._face1PathFaceRecord = pathFaceRecord;
					}
					else if (pathFaceRecord.FaceGroupIndex == this.BridgeNavmeshId + 2)
					{
						this._face2PathFaceRecord = pathFaceRecord;
					}
				}
				int[] array3 = new int[4];
				int[] array4 = new int[4];
				base.GameEntity.GetAttachedNavmeshFaceVertexIndices(this._face1PathFaceRecord, array3);
				base.GameEntity.GetAttachedNavmeshFaceVertexIndices(this._face2PathFaceRecord, array4);
				int num = -1;
				int num2 = -1;
				int num3 = -1;
				int num4 = -1;
				for (int j = 0; j < 4; j++)
				{
					int k = 0;
					while (k < 4)
					{
						if (array3[j] == array4[k])
						{
							if (num == -1 && num3 == -1)
							{
								num = j;
								num3 = k;
								break;
							}
							num2 = j;
							num4 = k;
							break;
						}
						else
						{
							k++;
						}
					}
				}
				int num5 = (num + 1) % 4;
				int num6 = (num + 2) % 4;
				int num7 = (num4 + 1) % 4;
				int num8 = (num4 + 2) % 4;
				this.SetCustomNavmeshVertexIndices(array4[num7], array3[num2], array3[num6], array4[num8], array3[num], array3[num5]);
				this.CurrentAttachment.AttachmentSource.SteppedAgentManager.SetNavmeshHolder(this);
			}

			// Token: 0x06001BE1 RID: 7137 RVA: 0x000BA958 File Offset: 0x000B8B58
			public void SetCustomNavmeshVertexIndices(int v1, int v2, int v3, int v4, int v5, int v6)
			{
				this._customVertexIndices[0] = v1;
				this._customVertexIndices[1] = v2;
				this._customVertexIndices[2] = v3;
				this._customVertexIndices[3] = v4;
				this._customVertexIndices[4] = v5;
				this._customVertexIndices[5] = v6;
				base.GameEntity.SetCustomVertexPositionEnabled(true);
			}

			// Token: 0x06001BE2 RID: 7138 RVA: 0x000BA9B0 File Offset: 0x000B8BB0
			public void SetShipBridgeStartEndPositions(Vec3 startLeftPosition, Vec3 startRightPosition, Vec3 endLeftPosition, Vec3 endRightPosition)
			{
				this._startLeftPosition = startLeftPosition;
				this._startRightPosition = startRightPosition;
				this._endLeftPosition = endLeftPosition;
				this._endRightPosition = endRightPosition;
				this._rightVector = this._endRightPosition - this._startRightPosition;
				this._leftVector = this._endLeftPosition - this._startLeftPosition;
			}

			// Token: 0x06001BE3 RID: 7139 RVA: 0x000BAA08 File Offset: 0x000B8C08
			protected override void OnDynamicNavmeshVertexUpdate()
			{
				float num = 0.25f;
				for (int i = 1; i < 4; i++)
				{
					Vec3 vec = this._startRightPosition + this._rightVector * num;
					Vec3 vec2 = this._startLeftPosition + this._leftVector * num;
					Vec3 v = (vec + vec2) * 0.5f;
					Vec3 v2 = (vec2 - vec) * 0.5f;
					this._bridgeCustomVertexPositionsArray[i - 1] = v - v2 * 0.8f;
					this._bridgeCustomVertexPositionsArray[i + 2] = v + v2 * 0.8f;
					num += 0.25f;
				}
				base.GameEntity.SetPositionsForAttachedNavmeshVertices(this._customVertexIndices, 6, this._bridgeCustomVertexPositionsArray);
			}

			// Token: 0x04001022 RID: 4130
			private const float StepWidth = 0.8f;

			// Token: 0x04001025 RID: 4133
			private Vec3 _startLeftPosition;

			// Token: 0x04001026 RID: 4134
			private Vec3 _startRightPosition;

			// Token: 0x04001027 RID: 4135
			private Vec3 _endLeftPosition;

			// Token: 0x04001028 RID: 4136
			private Vec3 _endRightPosition;

			// Token: 0x04001029 RID: 4137
			private int[] _customVertexIndices;

			// Token: 0x0400102A RID: 4138
			private Vec3[] _bridgeCustomVertexPositionsArray;

			// Token: 0x0400102B RID: 4139
			private PathFaceRecord _face1PathFaceRecord;

			// Token: 0x0400102C RID: 4140
			private PathFaceRecord _face2PathFaceRecord;

			// Token: 0x0400102D RID: 4141
			private Vec3 _rightVector;

			// Token: 0x0400102E RID: 4142
			private Vec3 _leftVector;

			// Token: 0x0400102F RID: 4143
			private int _attachedFaceCount;
		}

		// Token: 0x0200024E RID: 590
		public class ShipBridge : MissionObject
		{
		}

		// Token: 0x0200024F RID: 591
		public class ShipAttachmentJoint
		{
			// Token: 0x1700040C RID: 1036
			// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x000BAAF9 File Offset: 0x000B8CF9
			// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x000BAB01 File Offset: 0x000B8D01
			public float AccumulatedDistanceError { get; private set; }

			// Token: 0x1700040D RID: 1037
			// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x000BAB0A File Offset: 0x000B8D0A
			// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x000BAB12 File Offset: 0x000B8D12
			public float AccumulatedXYError { get; private set; }

			// Token: 0x1700040E RID: 1038
			// (get) Token: 0x06001BEA RID: 7146 RVA: 0x000BAB1B File Offset: 0x000B8D1B
			// (set) Token: 0x06001BEB RID: 7147 RVA: 0x000BAB23 File Offset: 0x000B8D23
			public float AccumulatedAlignmentError { get; private set; }

			// Token: 0x1700040F RID: 1039
			// (get) Token: 0x06001BEC RID: 7148 RVA: 0x000BAB2C File Offset: 0x000B8D2C
			// (set) Token: 0x06001BED RID: 7149 RVA: 0x000BAB34 File Offset: 0x000B8D34
			public float CurrentXYError { get; private set; }

			// Token: 0x17000410 RID: 1040
			// (get) Token: 0x06001BEE RID: 7150 RVA: 0x000BAB3D File Offset: 0x000B8D3D
			// (set) Token: 0x06001BEF RID: 7151 RVA: 0x000BAB45 File Offset: 0x000B8D45
			public float CurrentAlignmentError { get; private set; }

			// Token: 0x17000411 RID: 1041
			// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x000BAB4E File Offset: 0x000B8D4E
			// (set) Token: 0x06001BF1 RID: 7153 RVA: 0x000BAB56 File Offset: 0x000B8D56
			public float TensionRatio { get; private set; }

			// Token: 0x17000412 RID: 1042
			// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x000BAB5F File Offset: 0x000B8D5F
			// (set) Token: 0x06001BF3 RID: 7155 RVA: 0x000BAB67 File Offset: 0x000B8D67
			public bool IsBroken { get; private set; }

			// Token: 0x17000413 RID: 1043
			// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x000BAB70 File Offset: 0x000B8D70
			// (set) Token: 0x06001BF5 RID: 7157 RVA: 0x000BAB78 File Offset: 0x000B8D78
			public float CurrentDistanceError { get; private set; }

			// Token: 0x06001BF6 RID: 7158 RVA: 0x000BAB84 File Offset: 0x000B8D84
			public ShipAttachmentJoint(ShipAttachmentMachine attachmentSource, ShipAttachmentPointMachine attachmentTarget, bool unbreakableJoint = false)
			{
				this.TensionRatio = 0f;
				this._shipSource = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(attachmentSource.GameEntity.Root);
				this._shipTarget = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(attachmentTarget.GameEntity.Root);
				this._attachmentEntitySource = attachmentSource;
				this._attachmentEntityTarget = attachmentTarget;
				this._shipSourceScript = this._shipSource.GetFirstScriptOfType<MissionShip>();
				this._shipTargetScript = this._shipTarget.GetFirstScriptOfType<MissionShip>();
				this._unbreakableJoint = unbreakableJoint;
				this.InitializeJointParameters();
				this.UpdateRopeMinLength();
				this._currentPullSpeed = 0f;
				this._prevDistanceLambda = 0f;
				this._ropesPullDt = 0f;
				this._ropeStressSoundEvent = SoundEvent.CreateEvent(this.RopeStressSoundEventId, Mission.Current.Scene);
				this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			}

			// Token: 0x06001BF7 RID: 7159 RVA: 0x000BAC74 File Offset: 0x000B8E74
			public void OnBreak()
			{
				if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
				{
					if (Agent.Main != null && Agent.Main.IsActive())
					{
						if (this._attachmentEntitySource.OwnerShip.GetIsAgentOnShip(Agent.Main, false))
						{
							string eventFullName = "event:/mission/movement/vessel/rope_snap";
							MatrixFrame globalFrameImpreciseForFixedTick = this._attachmentEntitySource.GameEntity.GetGlobalFrameImpreciseForFixedTick();
							SoundManager.StartOneShotEvent(eventFullName, globalFrameImpreciseForFixedTick.origin, "isPlayer", 1f);
						}
						else if (this._attachmentEntitySource.OwnerShip.GetIsAgentOnShip(Agent.Main, false))
						{
							string eventFullName2 = "event:/mission/movement/vessel/rope_snap";
							MatrixFrame globalFrameImpreciseForFixedTick = this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick();
							SoundManager.StartOneShotEvent(eventFullName2, globalFrameImpreciseForFixedTick.origin, "isPlayer", 1f);
						}
					}
					else
					{
						Vec3 vec = (this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin + this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin) * 0.5f;
						SoundManager.StartOneShotEvent("event:/mission/movement/vessel/rope_snap", vec, "isPlayer", 0f);
					}
					if (this._ropeStressSoundEvent != null)
					{
						this._ropeStressSoundEvent.Stop();
						this._ropeStressSoundEvent = null;
					}
				}
				this._navalShipsLogic.OnShipAttachmentLost(this._attachmentEntitySource.OwnerShip, this._attachmentEntityTarget.OwnerShip);
			}

			// Token: 0x06001BF8 RID: 7160 RVA: 0x000BADD4 File Offset: 0x000B8FD4
			public void OnFixedTick(float fixedDt, ShipAttachmentMachine.ShipAttachment currentAttachment, ref float currentRopeLength)
			{
				if (this._attachmentEntitySource.IsShipAttachmentJointPhysicsEnabled)
				{
					this.StabilizeShipUps(15f);
					this.AlignShips();
					this.Update(fixedDt, ref currentRopeLength, currentAttachment);
					this.ReduceRelativeDrift(1f, 15f);
				}
				this.UpdateRopeLength(fixedDt, ref currentRopeLength, currentAttachment);
			}

			// Token: 0x06001BF9 RID: 7161 RVA: 0x000BAE24 File Offset: 0x000B9024
			private void StabilizeShipUps(float correctionTorqueCoefficient)
			{
				int num = this._shipSourceScript.ComputeActiveShipAttachmentCount();
				int num2 = this._shipTargetScript.ComputeActiveShipAttachmentCount();
				Mat3 rotation = this._shipSource.GetBodyWorldTransform().rotation;
				Mat3 rotation2 = this._shipTarget.GetBodyWorldTransform().rotation;
				float mass = this._shipSourceScript.Physics.Mass;
				float mass2 = this._shipTargetScript.Physics.Mass;
				Vec3 u = rotation.u;
				Vec3 u2 = rotation2.u;
				Vec3 f = rotation.f;
				Vec3 f2 = rotation2.f;
				Vec3 vec = u.CrossProductWithUp() * (correctionTorqueCoefficient * mass * this._stiffness);
				Vec3 vec2 = u2.CrossProductWithUp() * (correctionTorqueCoefficient * mass2 * this._stiffness);
				vec = Vec3.DotProduct(vec, f) * f;
				vec2 = Vec3.DotProduct(vec2, f2) * f2;
				NavalPhysics physics = this._shipSourceScript.Physics;
				Vec3 vec3 = vec / (float)num;
				physics.ApplyTorque(vec3, GameEntityPhysicsExtensions.ForceMode.Force);
				NavalPhysics physics2 = this._shipTargetScript.Physics;
				vec3 = vec2 / (float)num2;
				physics2.ApplyTorque(vec3, GameEntityPhysicsExtensions.ForceMode.Force);
			}

			// Token: 0x06001BFA RID: 7162 RVA: 0x000BAF40 File Offset: 0x000B9140
			public void UpdateRopeMinLength()
			{
				this._attachmentEntitySource.RopeMinLength = ShipAttachmentMachine.ShipAttachmentJoint.CalculatePossibleRopeMinLength(this._attachmentEntitySource, this._attachmentEntityTarget);
				if (this._attachmentEntitySource.BridgeConnectionLengthSquared < this._attachmentEntitySource.RopeMinLength * this._attachmentEntitySource.RopeMinLength)
				{
					float num = this._attachmentEntitySource.RopeMinLength + 1f;
					this._attachmentEntitySource.BridgeConnectionLengthSquared = num * num;
				}
			}

			// Token: 0x06001BFB RID: 7163 RVA: 0x000BAFAD File Offset: 0x000B91AD
			public static float CalculatePossibleBridgeConnectionLengthSquared(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
			{
				float num = ShipAttachmentMachine.ShipAttachmentJoint.CalculatePossibleRopeMinLength(attachmentMachine, attachmentPointMachine) + 2.5f;
				return num * num;
			}

			// Token: 0x06001BFC RID: 7164 RVA: 0x000BAFC0 File Offset: 0x000B91C0
			public static float CalculatePossibleRopeMinLength(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
			{
				MissionShip ownerShip = attachmentMachine.OwnerShip;
				MissionShip ownerShip2 = attachmentPointMachine.OwnerShip;
				MatrixFrame globalFrame = ownerShip.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = ownerShip2.GameEntity.GetGlobalFrame();
				Vec3 origin = attachmentMachine.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
				Vec3 origin2 = attachmentPointMachine.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
				MatrixFrame globalFrame3 = attachmentMachine.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame4 = attachmentPointMachine.GameEntity.GetGlobalFrame();
				float num = Vec3.DotProduct(globalFrame.rotation.f, globalFrame2.rotation.f);
				Vec3 vec = globalFrame.TransformToLocal(origin);
				Vec3 vec2 = globalFrame2.TransformToLocal(origin2);
				float num2 = vec.z - ownerShip.Physics.StabilitySubmergedHeightOfShip;
				float num3 = vec2.z - ownerShip2.Physics.StabilitySubmergedHeightOfShip;
				float num4 = MathF.Abs(num2 - num3);
				MatrixFrame matrixFrame = globalFrame.TransformToLocal(globalFrame3);
				MatrixFrame matrixFrame2 = globalFrame2.TransformToLocal(globalFrame4);
				Vec2[] localPhysicsBoundingBoxXYPlaneVertices = ownerShip.GetLocalPhysicsBoundingBoxXYPlaneVertices(0.9f);
				Vec2[] localPhysicsBoundingBoxXYPlaneVertices2 = ownerShip2.GetLocalPhysicsBoundingBoxXYPlaneVertices(0.9f);
				float num5 = Vec2.DotProduct(globalFrame3.rotation.f.AsVec2, globalFrame.rotation.s.AsVec2);
				float num6 = Vec2.DotProduct(globalFrame4.rotation.f.AsVec2, globalFrame2.rotation.s.AsVec2);
				Vec2 vec3 = (num5 > 0f) ? localPhysicsBoundingBoxXYPlaneVertices[3] : localPhysicsBoundingBoxXYPlaneVertices[0];
				Vec2 vec4 = (num5 > 0f) ? localPhysicsBoundingBoxXYPlaneVertices[2] : localPhysicsBoundingBoxXYPlaneVertices[1];
				Vec2 lineDirection = (num5 > 0f) ? Vec2.Side : (-Vec2.Side);
				Vec2 vec5 = (num6 > 0f) ? localPhysicsBoundingBoxXYPlaneVertices2[3] : localPhysicsBoundingBoxXYPlaneVertices2[0];
				Vec2 vec6 = (num6 > 0f) ? localPhysicsBoundingBoxXYPlaneVertices2[2] : localPhysicsBoundingBoxXYPlaneVertices2[1];
				Vec2 lineDirection2 = (num6 > 0f) ? Vec2.Side : (-Vec2.Side);
				float num7;
				Vec2 vec7;
				MBMath.CheckLineToLineSegmentIntersection(matrixFrame.origin.AsVec2, lineDirection, vec3, vec4, out num7, out vec7);
				float num8;
				Vec2 vec8;
				MBMath.CheckLineToLineSegmentIntersection(matrixFrame2.origin.AsVec2, lineDirection2, vec5, vec6, out num8, out vec8);
				float num9 = num7;
				float num10 = num8;
				float num11 = MathF.Abs(vec3.y - vec4.y);
				float num12 = (vec.y - vec3.y) / num11;
				float num13 = MathF.Abs(vec5.y - vec6.y);
				float num14 = (vec2.y - vec5.y) / num13;
				if (num < 0f)
				{
					num14 = 1f - num14;
				}
				float num15 = MathF.Abs(num12 - num14);
				float num16 = 1.5f + (num9 + num10) * (1f - num15);
				return MathF.Sqrt(num16 * num16 + num4 * num4);
			}

			// Token: 0x06001BFD RID: 7165 RVA: 0x000BB2A0 File Offset: 0x000B94A0
			public void InitializeJointParameters()
			{
				this._age = 0f;
				this._stiffness = 0f;
				this.AccumulatedDistanceError = 0f;
				this.AccumulatedXYError = 0f;
				this.AccumulatedAlignmentError = 0f;
				this.CurrentDistanceError = 0f;
				this.CurrentXYError = 0f;
				this.CurrentAlignmentError = 0f;
				this.IsBroken = false;
				this._ropeLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
				this._bridgeDirectionLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
				this._bridgeAlignmentLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
				this._bridgeXYLeftoverImpulse = new Vec3(0f, 0f, 0f, -1f);
			}

			// Token: 0x06001BFE RID: 7166 RVA: 0x000BB388 File Offset: 0x000B9588
			private void SmoothApproachRopeLength(float dt, ref float currentLength, float target)
			{
				this._ropesPullDt += dt;
				float num = MathF.Sin(this._ropesPullDt * 2f * 3.1415927f * 1f) * 0.5f + 0.5f;
				float num2 = 0.25f * (1f + 0.6f * num);
				this._currentPullSpeed = MathF.Min(this._currentPullSpeed + num2 * dt, 0.65f);
				float num3 = this._currentPullSpeed * dt;
				float num4 = currentLength - this._lastActualDistance;
				if (num4 > 0f)
				{
					float num5 = 1f + MathF.Min(num4 / 2f, 1f) * 2f;
					num3 *= num5;
				}
				currentLength = Math.Max(target, currentLength - num3);
			}

			// Token: 0x06001BFF RID: 7167 RVA: 0x000BB448 File Offset: 0x000B9648
			private void UpdateRopeLength(float fixedDt, ref float currentRopeLength, ShipAttachmentMachine.ShipAttachment currentAttachment)
			{
				if (currentAttachment.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
				{
					float currentDistanceError = this.CurrentDistanceError;
					float num = 10f;
					if (currentDistanceError > num * 0.75f)
					{
						float num2 = currentDistanceError / num;
						currentRopeLength = Math.Max(this._attachmentEntitySource.RopeMinLength, currentRopeLength + 0.05f * num2 * fixedDt);
						this._currentPullSpeed = 0f;
						return;
					}
					float ropeMinLength = this._attachmentEntitySource.RopeMinLength;
					this.SmoothApproachRopeLength(fixedDt, ref currentRopeLength, ropeMinLength);
					return;
				}
				else
				{
					if (currentRopeLength < this._attachmentEntitySource.RopeMinLength)
					{
						currentRopeLength = MathF.Min(this._attachmentEntitySource.RopeMinLength, currentRopeLength + 0.25f * fixedDt);
						return;
					}
					currentRopeLength = Math.Max(this._attachmentEntitySource.RopeMinLength, currentRopeLength - 0.25f * fixedDt);
					return;
				}
			}

			// Token: 0x06001C00 RID: 7168 RVA: 0x000BB504 File Offset: 0x000B9704
			private void Update(float fixedDt, ref float currentRopeLength, ShipAttachmentMachine.ShipAttachment currentAttachment)
			{
				if (!this.IsBroken)
				{
					this._ropeLeftoverImpulse *= 0.9f;
					this._bridgeDirectionLeftoverImpulse *= 0.9f;
					this._bridgeAlignmentLeftoverImpulse *= 0.9f;
					this._bridgeXYLeftoverImpulse *= 0.9f;
					if (currentAttachment.State != this._currentAttachmentState)
					{
						if (this._ropeStressSoundEvent != null && this._currentAttachmentState != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
						{
							this._ropeStressSoundEvent.Stop();
							this._ropeStressSoundEvent = null;
						}
						this.InitializeJointParameters();
						this._currentAttachmentState = currentAttachment.State;
						if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
						{
							this._navalShipsLogic.OnBridgeConnected(this._shipSourceScript, this._shipTargetScript);
						}
					}
					this._age += fixedDt;
					this._stiffness = MathF.Min(this._age / 5f, 1f);
					this.CurrentDistanceError = 0f;
					this.CurrentXYError = 0f;
					this.CurrentAlignmentError = 0f;
					MatrixFrame globalMassFrame = this._shipSourceScript.Physics.GetGlobalMassFrame();
					MatrixFrame globalMassFrame2 = this._shipTargetScript.Physics.GetGlobalMassFrame();
					Vec3 origin = this._attachmentEntitySource.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin;
					Vec3 origin2 = this._attachmentEntityTarget.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin;
					this._lastActualDistance = origin.Distance(origin2);
					Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = this._shipSource.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(origin);
					Vec3 relativeVelocityVector = this._shipTarget.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(origin2) - linearVelocityAtGlobalPointForEntityWithDynamicBody;
					float mass = this._shipSourceScript.Physics.Mass;
					float mass2 = this._shipTargetScript.Physics.Mass;
					if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
					{
						this.UpdateRopeConstraint(fixedDt, currentRopeLength, globalMassFrame, globalMassFrame2, origin, origin2, mass, mass2, relativeVelocityVector);
					}
					else if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
					{
						this.UpdateBridgeConstraints(fixedDt, currentRopeLength, globalMassFrame, globalMassFrame2, origin, origin2, mass, mass2, relativeVelocityVector);
					}
					else if (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						this.UpdateBridgeConstraints(fixedDt, currentRopeLength, globalMassFrame, globalMassFrame2, origin, origin2, mass, mass2, relativeVelocityVector);
					}
					if (!this._unbreakableJoint)
					{
						this.CheckBreaking(fixedDt, currentAttachment);
					}
					this.TensionRatio = (globalMassFrame.origin - globalMassFrame2.origin).Length / currentRopeLength;
				}
			}

			// Token: 0x06001C01 RID: 7169 RVA: 0x000BB758 File Offset: 0x000B9958
			private void AlignShips()
			{
				Mat3 rotation = this._shipSource.GetBodyWorldTransform().rotation;
				Mat3 rotation2 = this._shipTarget.GetBodyWorldTransform().rotation;
				float num = MathF.Atan2(rotation.f.y, rotation.f.x);
				float num2 = MathF.Atan2(rotation2.f.y, rotation2.f.x) - num;
				num2 = MBMath.WrapAngle(num2);
				if (MathF.Abs(num2) > 1.5707964f)
				{
					if (num2 > 0f)
					{
						num2 -= 3.1415927f;
					}
					else
					{
						num2 += 3.1415927f;
					}
				}
				if (MathF.Abs(num2) >= 0.017f)
				{
					int num3 = this._shipSourceScript.ComputeActiveShipAttachmentCount();
					int num4 = this._shipTargetScript.ComputeActiveShipAttachmentCount();
					float num5 = num2 * 0.5f;
					float num6 = -num2 * 0.5f;
					float num7 = (this._shipSourceScript.Physics.Mass + this._shipTargetScript.Physics.Mass) * 0.5f;
					float num8 = num5 * num7 * 25f * this._stiffness;
					float num9 = num6 * num7 * 25f * this._stiffness;
					num8 -= this._shipSourceScript.Physics.AngularVelocity.z * num7 * 50f;
					num9 -= this._shipTargetScript.Physics.AngularVelocity.z * num7 * 50f;
					float num10 = (this._currentAttachmentState != ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling) ? 1f : 0.25f;
					NavalPhysics physics = this._shipSourceScript.Physics;
					Vec3 vec = new Vec3(0f, 0f, num8 / (float)num3 * num10, -1f);
					physics.ApplyTorque(vec, GameEntityPhysicsExtensions.ForceMode.Force);
					NavalPhysics physics2 = this._shipTargetScript.Physics;
					vec = new Vec3(0f, 0f, num9 / (float)num4 * num10, -1f);
					physics2.ApplyTorque(vec, GameEntityPhysicsExtensions.ForceMode.Force);
				}
			}

			// Token: 0x06001C02 RID: 7170 RVA: 0x000BB93C File Offset: 0x000B9B3C
			private void UpdateRopeConstraint(float fixedDt, float currentRopeLength, MatrixFrame shipSourceGlobalFrame, MatrixFrame shipTargetGlobalFrame, Vec3 sourceAttachmentPosition, Vec3 targetAttachmentPosition, float sourceShipMass, float targetShipMass, Vec3 relativeVelocityVector)
			{
				Vec3 vec = targetAttachmentPosition - sourceAttachmentPosition;
				if (vec.LengthSquared > currentRopeLength * currentRopeLength)
				{
					float num = vec.Normalize();
					float relativeVelocity = Vec3.DotProduct(relativeVelocityVector, vec);
					float num2 = num - currentRopeLength;
					this.CurrentDistanceError = num2;
					float num3 = 2f;
					float num4 = MathF.Clamp(num2 / num3, 0f, 1f);
					float num5 = MBMath.SmoothStep(0f, num3, num4);
					num5 = (float)MathF.Sign(num2) * num5;
					if (this._ropeStressSoundEvent != null)
					{
						if (num4 > 2f)
						{
							if (!this._ropeStressSoundEvent.IsPlaying())
							{
								this._ropeStressSoundEvent.Play();
							}
							else if (this._ropeStressSoundEvent.IsPaused())
							{
								this._ropeStressSoundEvent.Resume();
							}
							this._ropeStressSoundEvent.SetPosition((this._attachmentEntitySource.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin + this._attachmentEntityTarget.GameEntity.GetGlobalFrameImpreciseForFixedTick().origin) * 0.5f);
						}
						else if (this._ropeStressSoundEvent.IsPlaying())
						{
							this._ropeStressSoundEvent.Pause();
						}
					}
					float reducedMass = sourceShipMass * targetShipMass / (sourceShipMass + targetShipMass);
					float beta = 0.1f * this._stiffness;
					float damping = 0.1f;
					float num6 = MathF.Min(this.CurrentDistanceError / 10f, 1f);
					float num7 = sourceShipMass + targetShipMass;
					float num8 = MathF.Min(sourceShipMass, targetShipMass) * 2f / num7;
					float maxAcceleration = MathF.Lerp(1.2f, 5f, num6 * (1f - num8), 1E-05f);
					float num9 = this.SolveImpulseConstraint(relativeVelocity, num5, reducedMass, beta, damping, fixedDt);
					num9 = MathF.Abs(num9) * (float)MathF.Sign(num5);
					float num10 = MathF.Lerp(this._prevDistanceLambda, num9, fixedDt * 2f, 1E-05f);
					this._prevDistanceLambda = num10;
					this.ApplyConstraintImpulse(vec * num10, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, maxAcceleration, sourceShipMass, targetShipMass, fixedDt, ref this._ropeLeftoverImpulse);
				}
			}

			// Token: 0x06001C03 RID: 7171 RVA: 0x000BBB40 File Offset: 0x000B9D40
			public float SolveSpringMassSystemFromTargetPeriod(float dt, float reducedMass, float targetPeriod, float dampingRatio, float distance, float relativeSpeed)
			{
				float num = 6.2831855f / targetPeriod;
				float num2 = reducedMass * num * num;
				float num3 = 2f * reducedMass * dampingRatio * num;
				return (-num2 * distance - num3 * relativeSpeed) * dt;
			}

			// Token: 0x06001C04 RID: 7172 RVA: 0x000BBB74 File Offset: 0x000B9D74
			private void UpdateBridgeConstraints(float dt, float currentRopeLength, MatrixFrame shipSourceGlobalFrame, MatrixFrame shipTargetGlobalFrame, Vec3 sourceAttachmentPosition, Vec3 targetAttachmentPosition, float sourceShipMass, float targetShipMass, Vec3 relativeVelocityVector)
			{
				float reducedMass = sourceShipMass * targetShipMass / (sourceShipMass + targetShipMass);
				Vec3 vec = targetAttachmentPosition - sourceAttachmentPosition;
				float num = vec.Normalize() - currentRopeLength;
				this.CurrentDistanceError = num;
				float relativeSpeed = Vec3.DotProduct(relativeVelocityVector, vec);
				float num2 = this.SolveSpringMassSystemFromTargetPeriod(dt, reducedMass, 2f, 0.3f, num, relativeSpeed);
				float maxAcceleration = MathF.Lerp(0.01f, 5f, MathF.Min(1f, MathF.Abs(num)), 1E-05f);
				this.ApplyConstraintImpulse(-num2 * vec * this._stiffness, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, maxAcceleration, sourceShipMass, targetShipMass, dt, ref this._bridgeDirectionLeftoverImpulse);
				float num3 = Vec3.DotProduct(shipSourceGlobalFrame.rotation.f, shipTargetGlobalFrame.rotation.f);
				Vec3 vec2 = shipTargetGlobalFrame.rotation.f;
				if (num3 < 1E-05f)
				{
					vec2 = -1f * shipTargetGlobalFrame.rotation.f;
				}
				Vec3 vec3 = (shipSourceGlobalFrame.rotation.f.AsVec2.Normalized() + vec2.AsVec2.Normalized()).Normalized().ToVec3(0f);
				float num4 = Vec3.DotProduct(vec, vec3);
				this.CurrentAlignmentError = num4;
				float relativeSpeed2 = Vec3.DotProduct(relativeVelocityVector, vec3);
				float num5 = this.SolveSpringMassSystemFromTargetPeriod(dt, reducedMass, 1.75f, 0.8f, num4, relativeSpeed2);
				float maxAcceleration2 = MathF.Lerp(0.01f, 5f, MathF.Min(1f, MathF.Abs(num4)), 1E-05f);
				this.ApplyConstraintImpulse(-num5 * vec3 * this._stiffness, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, maxAcceleration2, sourceShipMass, targetShipMass, dt, ref this._bridgeAlignmentLeftoverImpulse);
				Vec3 vec4 = targetAttachmentPosition - sourceAttachmentPosition;
				Vec2 vb = new Vec2(vec4.x, vec4.y);
				float num6 = vb.Normalize();
				float num7 = currentRopeLength * MathF.Sin(1.134464f) - num6;
				this.CurrentXYError = num7;
				if (num7 > 0f)
				{
					float num8 = Vec2.DotProduct(relativeVelocityVector.AsVec2, vb);
					float f = this.SolveSpringMassSystemFromTargetPeriod(dt, reducedMass, 0.75f, 0.5f, num7, -num8);
					float maxAcceleration3 = MathF.Lerp(0.01f, 15f, MathF.Min(1f, MathF.Abs(num7)), 1E-05f);
					this.ApplyConstraintImpulse(f * vb.ToVec3(0f) * this._stiffness, shipSourceGlobalFrame, shipTargetGlobalFrame, sourceAttachmentPosition, targetAttachmentPosition, maxAcceleration3, sourceShipMass, targetShipMass, dt, ref this._bridgeXYLeftoverImpulse);
				}
			}

			// Token: 0x06001C05 RID: 7173 RVA: 0x000BBE0D File Offset: 0x000BA00D
			private float SolveImpulseConstraint(float relativeVelocity, float positionError, float reducedMass, float beta, float damping, float fixedDt)
			{
				return (-(beta / fixedDt) * positionError - damping * relativeVelocity) * reducedMass;
			}

			// Token: 0x06001C06 RID: 7174 RVA: 0x000BBE20 File Offset: 0x000BA020
			private void ApplyConstraintImpulse(Vec3 impulse, MatrixFrame shipSourceGlobalFrame, MatrixFrame shipTargetGlobalFrame, Vec3 attachmentSourceGlobalPosition, Vec3 attachmentTargetGlobalPosition, float maxAcceleration, float sourceShipMass, float targetShipMass, float fixedDt, ref Vec3 leftoverImpulse)
			{
				float f = impulse.Normalize();
				Vec3 v = impulse;
				float num = MathF.Abs(f);
				float a = sourceShipMass * maxAcceleration * fixedDt;
				float b = targetShipMass * maxAcceleration * fixedDt;
				float b2 = MathF.Min(a, b);
				float num2 = MathF.Min(num, b2);
				float f2 = num2 * (float)MathF.Sign(f);
				float num3 = num - num2;
				leftoverImpulse += num3 * 0.5f * v;
				Vec3 v2 = v * f2;
				Vec3 vec = -v2;
				NavalPhysics physics = this._shipSourceScript.Physics;
				Vec3 vec2 = shipSourceGlobalFrame.TransformToLocal(attachmentSourceGlobalPosition);
				physics.ApplyGlobalForceAtLocalPos(vec2, v2, GameEntityPhysicsExtensions.ForceMode.Impulse);
				NavalPhysics physics2 = this._shipTargetScript.Physics;
				vec2 = shipTargetGlobalFrame.TransformToLocal(attachmentTargetGlobalPosition);
				physics2.ApplyGlobalForceAtLocalPos(vec2, vec, GameEntityPhysicsExtensions.ForceMode.Impulse);
			}

			// Token: 0x06001C07 RID: 7175 RVA: 0x000BBEE4 File Offset: 0x000BA0E4
			private void CheckBreaking(float dt, ShipAttachmentMachine.ShipAttachment currentAttachment)
			{
				float num = (this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this._currentAttachmentState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected) ? 5f : 10f;
				if (this.CurrentDistanceError > num * 0.5f)
				{
					this.AccumulatedDistanceError += this.CurrentDistanceError * 4f * dt;
					if (this.CurrentDistanceError > num || this.AccumulatedDistanceError > num)
					{
						this.IsBroken = true;
					}
				}
				if (this.CurrentAlignmentError > 0.95f)
				{
					this.AccumulatedAlignmentError += this.CurrentAlignmentError * 4f * dt;
					if (this.AccumulatedAlignmentError > 20f)
					{
						this.IsBroken = true;
					}
				}
				if (this.CurrentXYError > 2.0625f)
				{
					this.AccumulatedXYError += this.CurrentXYError * 4f * dt;
					if (this.CurrentXYError > 2.75f || this.AccumulatedXYError > 2.75f)
					{
						this.IsBroken = true;
					}
				}
				if (this.IsBroken)
				{
					this.OnBreak();
				}
			}

			// Token: 0x06001C08 RID: 7176 RVA: 0x000BBFE8 File Offset: 0x000BA1E8
			private void ReduceRelativeDrift(float linearDamping, float angularDamping)
			{
				int num = this._shipSourceScript.ComputeActiveShipAttachmentCount();
				int num2 = this._shipTargetScript.ComputeActiveShipAttachmentCount();
				int num3 = num + num2;
				Vec3 linearVelocity = this._shipSourceScript.Physics.LinearVelocity;
				Vec3 linearVelocity2 = this._shipTargetScript.Physics.LinearVelocity;
				ref Vec3 angularVelocity = this._shipSourceScript.Physics.AngularVelocity;
				Vec3 angularVelocity2 = this._shipTargetScript.Physics.AngularVelocity;
				float mass = this._shipSourceScript.Physics.Mass;
				float mass2 = this._shipTargetScript.Physics.Mass;
				Vec2 v = (linearVelocity.AsVec2 * mass + linearVelocity2.AsVec2 * mass2) / (mass + mass2);
				Vec2 v2 = v * mass;
				Vec2 v3 = v * mass2;
				float max = 2f * mass * 9.806f;
				float max2 = 2f * mass2 * 9.806f;
				v2.ClampMagnitude(0f, max);
				v3.ClampMagnitude(0f, max2);
				NavalPhysics physics = this._shipSourceScript.Physics;
				Vec3 vec = (-v2 * linearDamping * this._stiffness / (float)num3).ToVec3(0f);
				physics.ApplyForceToDynamicBody(vec, GameEntityPhysicsExtensions.ForceMode.Force);
				NavalPhysics physics2 = this._shipTargetScript.Physics;
				vec = (-v3 * linearDamping * this._stiffness / (float)num3).ToVec3(0f);
				physics2.ApplyForceToDynamicBody(vec, GameEntityPhysicsExtensions.ForceMode.Force);
				float num4 = (angularVelocity.z * mass + angularVelocity2.z * mass2) / (mass + mass2);
				if (num4 != 0f)
				{
					float num5 = num4 * mass;
					float num6 = num4 * mass2;
					float num7 = 0.34906587f * mass;
					float num8 = 0.34906587f * mass2;
					num5 = MathF.Clamp(num5, -num7, num7);
					num6 = MathF.Clamp(num6, -num8, num8);
					NavalPhysics physics3 = this._shipSourceScript.Physics;
					vec = new Vec3(0f, 0f, -num5, -1f) * angularDamping * this._stiffness / (float)num3;
					physics3.ApplyTorque(vec, GameEntityPhysicsExtensions.ForceMode.Force);
					NavalPhysics physics4 = this._shipTargetScript.Physics;
					vec = new Vec3(0f, 0f, -num6, -1f) * angularDamping * this._stiffness / (float)num3;
					physics4.ApplyTorque(vec, GameEntityPhysicsExtensions.ForceMode.Force);
				}
			}

			// Token: 0x04001030 RID: 4144
			private const string RopeSnapSoundEvent = "event:/mission/movement/vessel/rope_snap";

			// Token: 0x04001031 RID: 4145
			private const float LeftoverImpulseDecay = 0.9f;

			// Token: 0x04001032 RID: 4146
			private readonly int RopeStressSoundEventId = SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/rope_stress");

			// Token: 0x0400103B RID: 4155
			private float _lastActualDistance;

			// Token: 0x0400103C RID: 4156
			private const float SlackPullBoostMax = 3f;

			// Token: 0x0400103D RID: 4157
			private const float SlackPullBoostFullAtMeters = 2f;

			// Token: 0x0400103E RID: 4158
			private readonly GameEntity _shipSource;

			// Token: 0x0400103F RID: 4159
			private readonly GameEntity _shipTarget;

			// Token: 0x04001040 RID: 4160
			private readonly MissionShip _shipSourceScript;

			// Token: 0x04001041 RID: 4161
			private readonly MissionShip _shipTargetScript;

			// Token: 0x04001042 RID: 4162
			private readonly ShipAttachmentMachine _attachmentEntitySource;

			// Token: 0x04001043 RID: 4163
			private readonly ShipAttachmentPointMachine _attachmentEntityTarget;

			// Token: 0x04001044 RID: 4164
			private float _age;

			// Token: 0x04001045 RID: 4165
			private float _stiffness;

			// Token: 0x04001046 RID: 4166
			private bool _unbreakableJoint;

			// Token: 0x04001047 RID: 4167
			private Vec3 _ropeLeftoverImpulse;

			// Token: 0x04001048 RID: 4168
			private Vec3 _bridgeDirectionLeftoverImpulse;

			// Token: 0x04001049 RID: 4169
			private Vec3 _bridgeAlignmentLeftoverImpulse;

			// Token: 0x0400104A RID: 4170
			private Vec3 _bridgeXYLeftoverImpulse;

			// Token: 0x0400104B RID: 4171
			private ShipAttachmentMachine.ShipAttachment.ShipAttachmentState _currentAttachmentState;

			// Token: 0x0400104C RID: 4172
			private float _currentPullSpeed;

			// Token: 0x0400104D RID: 4173
			private float _prevDistanceLambda;

			// Token: 0x0400104E RID: 4174
			private float _ropesPullDt;

			// Token: 0x0400104F RID: 4175
			private NavalShipsLogic _navalShipsLogic;

			// Token: 0x04001050 RID: 4176
			private SoundEvent _ropeStressSoundEvent;
		}

		// Token: 0x02000250 RID: 592
		public class ShipAttachment
		{
			// Token: 0x17000414 RID: 1044
			// (get) Token: 0x06001C09 RID: 7177 RVA: 0x000BC262 File Offset: 0x000BA462
			// (set) Token: 0x06001C0A RID: 7178 RVA: 0x000BC26A File Offset: 0x000BA46A
			public ShipAttachmentMachine AttachmentSource { get; private set; }

			// Token: 0x17000415 RID: 1045
			// (get) Token: 0x06001C0B RID: 7179 RVA: 0x000BC273 File Offset: 0x000BA473
			// (set) Token: 0x06001C0C RID: 7180 RVA: 0x000BC27B File Offset: 0x000BA47B
			public ShipAttachmentPointMachine AttachmentTarget { get; private set; }

			// Token: 0x17000416 RID: 1046
			// (get) Token: 0x06001C0D RID: 7181 RVA: 0x000BC284 File Offset: 0x000BA484
			// (set) Token: 0x06001C0E RID: 7182 RVA: 0x000BC28C File Offset: 0x000BA48C
			public Vec3 CommittedWeightedPosition { get; private set; }

			// Token: 0x17000417 RID: 1047
			// (get) Token: 0x06001C0F RID: 7183 RVA: 0x000BC295 File Offset: 0x000BA495
			// (set) Token: 0x06001C10 RID: 7184 RVA: 0x000BC29D File Offset: 0x000BA49D
			public float CommittedTotalMass { get; private set; }

			// Token: 0x17000418 RID: 1048
			// (get) Token: 0x06001C11 RID: 7185 RVA: 0x000BC2A6 File Offset: 0x000BA4A6
			// (set) Token: 0x06001C12 RID: 7186 RVA: 0x000BC2AE File Offset: 0x000BA4AE
			public float CommittedAgentCount { get; private set; }

			// Token: 0x17000419 RID: 1049
			// (get) Token: 0x06001C13 RID: 7187 RVA: 0x000BC2B7 File Offset: 0x000BA4B7
			// (set) Token: 0x06001C14 RID: 7188 RVA: 0x000BC2BF File Offset: 0x000BA4BF
			public bool BridgeConnectionInteractionDistanceCheck { get; private set; }

			// Token: 0x1700041A RID: 1050
			// (get) Token: 0x06001C15 RID: 7189 RVA: 0x000BC2C8 File Offset: 0x000BA4C8
			public ShipAttachmentMachine.ShipAttachment.ShipAttachmentState State
			{
				get
				{
					return this._state;
				}
			}

			// Token: 0x1700041B RID: 1051
			// (get) Token: 0x06001C16 RID: 7190 RVA: 0x000BC2D0 File Offset: 0x000BA4D0
			public MatrixFrame HookGlobalFrame
			{
				get
				{
					return this._hookGlobalFrame;
				}
			}

			// Token: 0x1700041C RID: 1052
			// (get) Token: 0x06001C17 RID: 7191 RVA: 0x000BC2D8 File Offset: 0x000BA4D8
			public bool IsNavmeshConnected
			{
				get
				{
					return this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected && this._faceSwapSideOneDone && this._faceSwapSideTwoDone;
				}
			}

			// Token: 0x1700041D RID: 1053
			// (get) Token: 0x06001C18 RID: 7192 RVA: 0x000BC2F3 File Offset: 0x000BA4F3
			// (set) Token: 0x06001C19 RID: 7193 RVA: 0x000BC2FB File Offset: 0x000BA4FB
			public bool ShipIslandsConnected { get; private set; } = true;

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x06001C1A RID: 7194 RVA: 0x000BC304 File Offset: 0x000BA504
			// (set) Token: 0x06001C1B RID: 7195 RVA: 0x000BC30C File Offset: 0x000BA50C
			public ShipAttachmentMachine.ShipAttachmentJoint ShipAttachmentJoint { get; private set; }

			// Token: 0x06001C1C RID: 7196 RVA: 0x000BC315 File Offset: 0x000BA515
			public void ClearCommittedAgentInformation()
			{
				this.CommittedTotalMass = 0f;
				this.CommittedWeightedPosition = Vec3.Zero;
				this.CommittedAgentCount = 0f;
			}

			// Token: 0x06001C1D RID: 7197 RVA: 0x000BC338 File Offset: 0x000BA538
			public void SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state)
			{
				if (this._state != state)
				{
					ShipAttachmentMachine.ShipAttachment.ShipAttachmentState state2 = this._state;
					this._state = state;
					this.UpdateAttachmentMachineEntityVisibilities(state2);
					if (state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval)
					{
						this.AttachmentSource.OwnerShip.ShipsLogic.OnAttachmentBroken(this.AttachmentSource, this.AttachmentTarget);
					}
				}
			}

			// Token: 0x06001C1E RID: 7198 RVA: 0x000BC388 File Offset: 0x000BA588
			public ShipAttachment(ShipAttachmentMachine attachmentSource, ShipAttachmentPointMachine attachmentTarget, in Vec3 globalPosition, in Vec3 globalDirection, bool bridgeConnectionInteractionDistanceCheck = true, bool attachmentInitializedByPlayer = false)
			{
				this._state = ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown;
				this.AttachmentSource = attachmentSource;
				this.AttachmentTarget = attachmentTarget;
				this._ropesPullingTimer = new MissionTimer(30f);
				this._shipBetweenAttachmentsCheckTimer = 0.1f;
				this._attachmentInitializedByPlayer = attachmentInitializedByPlayer;
				this.BridgeConnectionInteractionDistanceCheck = bridgeConnectionInteractionDistanceCheck;
				if (this.AttachmentTarget != null)
				{
					MatrixFrame globalFrame = this.AttachmentTarget.GameEntity.GetGlobalFrame();
					Vec3 hookAttachLocalPosition = this.AttachmentTarget.HookAttachLocalPosition;
					Vec3 vec = globalFrame.TransformToParent(hookAttachLocalPosition);
					this.InitializeRopeFlightDataAccordingToTargetPoint(globalPosition, vec);
				}
				else
				{
					this.InitializeRopeFlightDataAccordingToTargetDirection(globalPosition, globalDirection);
				}
				this.AttachmentSource.RopeVisual.GameEntity.SetVisibilityExcludeParents(true);
				SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_throw", globalPosition);
				this.SpawnPlankEntities();
				this._woodPhysicsMaterialCached = PhysicsMaterial.GetFromName("wood_nonstick");
				this._defaultPhysicsMaterialCached = PhysicsMaterial.GetFromName("default");
				this._currentFramePlankPhysicsVerticesPinnedGCHandler = GCHandle.Alloc(this._currentFramePlankPhysicsVertices, GCHandleType.Pinned);
				this._currentFramePlankPhysicsVerticesPinnedPointer = (UIntPtr)((ulong)((long)this._currentFramePlankPhysicsVerticesPinnedGCHandler.AddrOfPinnedObject()));
				this._currentFramePlankPhysicsIndicesPinnedGCHandler = GCHandle.Alloc(this._currentFramePlankPhysicsIndices, GCHandleType.Pinned);
				this._currentFramePlankPhysicsIndicesPinnedPointer = (UIntPtr)((ulong)((long)this._currentFramePlankPhysicsIndicesPinnedGCHandler.AddrOfPinnedObject()));
				this._sideBarriersQuadPinnedGCHandler = GCHandle.Alloc(this._sideBarrierQuadsCached, GCHandleType.Pinned);
				this._sideBarriersQuadPinnedPointer = (UIntPtr)((ulong)((long)this._sideBarriersQuadPinnedGCHandler.AddrOfPinnedObject()));
				this._sideBarriersIndicesPinnedGCHandler = GCHandle.Alloc(this._sideBarrierIndicesCached, GCHandleType.Pinned);
				this._sideBarriersIndicesPinnedPointer = (UIntPtr)((ulong)((long)this._sideBarriersIndicesPinnedGCHandler.AddrOfPinnedObject()));
				this._vFoldQuadPinnedGCHandler = GCHandle.Alloc(this._vFoldQuadsCached, GCHandleType.Pinned);
				this._vFoldQuadPinnedPointer = (UIntPtr)((ulong)((long)this._vFoldQuadPinnedGCHandler.AddrOfPinnedObject()));
				this._vFoldIndicesPinnedGCHandler = GCHandle.Alloc(this._vFoldQuadsIndicesCached, GCHandleType.Pinned);
				this._vFoldIndicesPinnedPointer = (UIntPtr)((ulong)((long)this._vFoldIndicesPinnedGCHandler.AddrOfPinnedObject()));
				this.ClearCommittedAgentInformation();
			}

			// Token: 0x06001C1F RID: 7199 RVA: 0x000BC69C File Offset: 0x000BA89C
			private void UpdateAttachmentMachineEntityVisibilities(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState oldState)
			{
				bool flag;
				bool visibilityExcludeParents;
				bool visibilityExcludeParents2;
				bool connectionPhysicsEntitiesVisibility;
				switch (this._state)
				{
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown:
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling:
					flag = false;
					visibilityExcludeParents = true;
					visibilityExcludeParents2 = true;
					connectionPhysicsEntitiesVisibility = false;
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown:
					flag = true;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = false;
					connectionPhysicsEntitiesVisibility = true;
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected:
					flag = true;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = false;
					connectionPhysicsEntitiesVisibility = true;
					this.SetOarsAvailability(false);
					this.SetShieldsVisibility(false);
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval:
					flag = false;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = true;
					connectionPhysicsEntitiesVisibility = false;
					break;
				case ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading:
					flag = false;
					visibilityExcludeParents = true;
					visibilityExcludeParents2 = true;
					connectionPhysicsEntitiesVisibility = false;
					break;
				default:
					flag = false;
					visibilityExcludeParents = false;
					visibilityExcludeParents2 = false;
					connectionPhysicsEntitiesVisibility = false;
					break;
				}
				if (oldState == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					this.SetShieldsVisibility(true);
					this.SetOarsAvailability(true);
				}
				foreach (GameEntity gameEntity in this.AttachmentSource.RampPhysicsList)
				{
					gameEntity.SetVisibilityExcludeParents(flag);
				}
				this.AttachmentSource.RampVisualEntity.SetVisibilityExcludeParents(flag);
				this.AttachmentSource.RampBarrier.SetVisibilityExcludeParents(!flag);
				this.AttachmentSource.RopeVisual.GameEntity.SetVisibilityExcludeParents(visibilityExcludeParents);
				this.AttachmentSource.Hook.SetVisibilityExcludeParents(visibilityExcludeParents2);
				this.AttachmentSource.SetConnectionPhysicsEntitiesVisibility(connectionPhysicsEntitiesVisibility);
				if (this.AttachmentTarget != null)
				{
					this.AttachmentTarget.RampVisualEntity.SetVisibilityExcludeParents(flag);
					foreach (GameEntity gameEntity2 in this.AttachmentTarget.RampPhysicsList)
					{
						gameEntity2.SetVisibilityExcludeParents(flag);
					}
					this.AttachmentTarget.RampBarrier.SetVisibilityExcludeParents(!flag);
				}
			}

			// Token: 0x06001C20 RID: 7200 RVA: 0x000BC848 File Offset: 0x000BAA48
			public bool ShouldLookForBetterConnections()
			{
				return this.AttachmentTarget != null;
			}

			// Token: 0x06001C21 RID: 7201 RVA: 0x000BC853 File Offset: 0x000BAA53
			public void OnParallelTick(float dt)
			{
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					this.ArrangePlanksMT();
				}
			}

			// Token: 0x06001C22 RID: 7202 RVA: 0x000BC864 File Offset: 0x000BAA64
			public void OnTick(float dt)
			{
				this.ClearCommittedAgentInformation();
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval)
				{
					Vec3 origin = this.AttachmentSource.RopeVisual.GameEntity.GetGlobalFrame().origin;
					this.AttachmentSource.RopeVisual.SetRopeState(RopePileBaked.RopeSlackPolicy.Collapsed, 0f, 0f);
					this.AttachmentSource.RopeVisual.ClearClipPlanes();
					this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(origin, origin);
					return;
				}
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeThrown || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading)
				{
					this.UpdateRopeThrowingBehavior(dt);
				}
				else
				{
					MatrixFrame globalFrame = this.AttachmentTarget.GameEntity.GetGlobalFrame();
					Vec3 vec = this.AttachmentTarget.HookAttachLocalPosition;
					Vec3 v = globalFrame.TransformToParent(vec);
					Vec3 origin2 = this.AttachmentSource.RopeVisual.GameEntity.GetGlobalFrame().origin;
					float tension = (this.ShipAttachmentJoint != null) ? MathF.Clamp(this.ShipAttachmentJoint.CurrentDistanceError / 10f, 0f, 1f) : 0f;
					this.AttachmentSource.RopeVisual.SetRopeState(RopePileBaked.RopeSlackPolicy.Taut, this._currentRopeLength, tension);
					this.AttachmentSource.RopeVisual.ClearMeshUnfurlOverride();
					this.AttachmentSource.RopeVisual.SetClipPlaneEntities(this.AttachmentSource.ConnectionClipPlaneEntity, this.AttachmentTarget.ConnectionClipPlaneEntity);
					this._hookGlobalFrame.origin = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(origin2, v);
					vec = v - origin2;
					this._hookGlobalFrame.rotation.f = vec.NormalizedCopy();
					vec = this._hookGlobalFrame.rotation.f.CrossProductWithUp();
					this._hookGlobalFrame.rotation.s = vec.NormalizedCopy();
					this._hookGlobalFrame.rotation.u = Vec3.CrossProduct(this._hookGlobalFrame.rotation.s, this._hookGlobalFrame.rotation.f);
					this._hookGlobalFrame.rotation.RotateAboutSide(-1.5707964f);
					if (this._currentRopeLengthFirstReachedFinalValue && MBMath.ApproximatelyEquals(this._currentRopeLength, this.AttachmentSource.RopeMinLength, 0.05f))
					{
						this._ropesPullingTimer.Reset();
						this._currentRopeLengthFirstReachedFinalValue = false;
					}
					if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
					{
						this.CheckAndConnectBridge(false);
					}
					else if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						this.TickThrownBridge(dt);
						this.ArrangeNavmeshBridgeSideBarriersAndVFoldQuads();
					}
					else if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
					{
						this.ArrangePlanks();
						this.ArrangeNavmeshBridgeSideBarriersAndVFoldQuads();
					}
				}
				if (this.AttachmentTarget != null)
				{
					this.CheckAndBreakAttachment(dt);
				}
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
				{
					if ((!this._faceSwapSideOneDone || !this._faceSwapSideTwoDone) && this._bridgeSwapTimer.Check(Mission.Current.CurrentTime))
					{
						if (!this._faceSwapSideOneDone && Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 1, this._bridgeNavmeshId + 3, this.AttachmentTarget.RelatedShipNavmeshOffset + this.AttachmentTarget.OwnerShip.GetDynamicNavmeshIdStart(), true))
						{
							this._faceSwapSideOneDone = true;
						}
						if (!this._faceSwapSideTwoDone && Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 2, this._bridgeNavmeshId + 4, this.AttachmentSource.RelatedShipNavmeshOffset + this.AttachmentSource.OwnerShip.GetDynamicNavmeshIdStart(), true))
						{
							this._faceSwapSideTwoDone = true;
						}
						this._bridgeCreated = true;
					}
					if (this._faceSwapSideOneDone && this._faceSwapSideTwoDone && !this.ShipIslandsConnected)
					{
						this.ShipIslandsConnected = true;
						MissionShip.MergeShipIslands(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip);
					}
				}
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)
				{
					this.CommittedWeightedPosition = this.AttachmentSource.SteppedAgentManager.WeightedPosition;
					this.CommittedAgentCount = (float)this.AttachmentSource.SteppedAgentManager.AgentCount;
					this.CommittedTotalMass = this.AttachmentSource.SteppedAgentManager.TotalMass;
					this.AttachmentSource.SteppedAgentManager.ClearAgentWeightAndPositionInformation();
				}
			}

			// Token: 0x06001C23 RID: 7203 RVA: 0x000BCC84 File Offset: 0x000BAE84
			private void CheckAndBreakAttachment(float dt)
			{
				this._shipBetweenAttachmentsCheckTimer -= dt;
				ref MatrixFrame globalFrame = this.AttachmentSource.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = this.AttachmentTarget.GameEntity.GetGlobalFrame();
				if (globalFrame.rotation.u.z < 0.17364818f || globalFrame2.rotation.u.z < 0.17364818f)
				{
					this.BreakWithCutRope(0.5f, Vec3.Zero, 0f);
					return;
				}
				if (this._shipBetweenAttachmentsCheckTimer <= 0f)
				{
					this._shipBetweenAttachmentsCheckTimer = MBRandom.RandomFloatRanged(0.1f, 0.15f);
					MissionShip missionShip;
					if (ShipAttachmentMachine.TryFindShipBetweenAttachments(this.AttachmentSource, this.AttachmentTarget, out missionShip))
					{
						if (this.State == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
						{
							Vec3 linearVelocity = missionShip.Physics.LinearVelocity;
							float f = MathF.Min(linearVelocity.Normalize() * 1.5f, 8f);
							Vec3 impulseAtBreakPoint = (linearVelocity.LengthSquared > 0.0001f) ? (linearVelocity * f) : Vec3.Zero;
							float breakFractionAlongRope = ShipAttachmentMachine.ShipAttachment.ClosestPointFractionOnSegment(missionShip.GameEntity.GlobalPosition, this.AttachmentSource.GameEntity.GlobalPosition, this.AttachmentTarget.GameEntity.GlobalPosition);
							this.BreakWithCutRope(breakFractionAlongRope, impulseAtBreakPoint, this.ShipAttachmentJoint.TensionRatio);
							return;
						}
						this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
					}
				}
				if (!ShipAttachmentMachine.CheckAttachmentsFacingEachOther(this.AttachmentSource, this.AttachmentTarget))
				{
					this.BreakWithCutRope(0.5f, Vec3.Zero, 0f);
					return;
				}
				ShipAttachmentMachine attachmentSource = this.AttachmentSource;
				bool flag;
				if (attachmentSource == null)
				{
					flag = true;
				}
				else
				{
					MissionShip ownerShip = attachmentSource.OwnerShip;
					NavalPhysics.SinkingState? sinkingState = (ownerShip != null) ? new NavalPhysics.SinkingState?(ownerShip.Physics.NavalSinkingState) : null;
					NavalPhysics.SinkingState sinkingState2 = NavalPhysics.SinkingState.Floating;
					flag = !(sinkingState.GetValueOrDefault() == sinkingState2 & sinkingState != null);
				}
				if (!flag)
				{
					ShipAttachmentPointMachine attachmentTarget = this.AttachmentTarget;
					bool flag2;
					if (attachmentTarget == null)
					{
						flag2 = true;
					}
					else
					{
						MissionShip ownerShip2 = attachmentTarget.OwnerShip;
						NavalPhysics.SinkingState? sinkingState = (ownerShip2 != null) ? new NavalPhysics.SinkingState?(ownerShip2.Physics.NavalSinkingState) : null;
						NavalPhysics.SinkingState sinkingState2 = NavalPhysics.SinkingState.Floating;
						flag2 = !(sinkingState.GetValueOrDefault() == sinkingState2 & sinkingState != null);
					}
					if (!flag2)
					{
						if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling && ((this._ropesPullingTimer.Check(false) && (MBMath.ApproximatelyEquals(this._currentRopeLength, this.AttachmentSource.RopeMinLength, 0.05f) || (this.AttachmentSource.OwnerShip.Team != null && (this.AttachmentSource.OwnerShip.Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.IsAnyShipInCriticalZoneBetween(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip)))) || ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsWithState(this.AttachmentSource, this.AttachmentTarget, ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected)))
						{
							this.BreakWithCutRope(0.5f, Vec3.Zero, this.ShipAttachmentJoint.TensionRatio);
							return;
						}
						if (this.ShipAttachmentJoint != null && this.ShipAttachmentJoint.IsBroken)
						{
							if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling)
							{
								float breakFractionAlongRope2 = MBRandom.RandomFloatRanged(0.25f, 0.75f);
								this.BreakWithCutRope(breakFractionAlongRope2, Vec3.Zero, this.ShipAttachmentJoint.TensionRatio);
								return;
							}
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
						}
						return;
					}
				}
				this.BreakWithCutRope(0.5f, Vec3.Zero, 0f);
			}

			// Token: 0x06001C24 RID: 7204 RVA: 0x000BCFD0 File Offset: 0x000BB1D0
			public void BreakWithCutRope(float breakFractionAlongRope, Vec3 impulseAtBreakPoint, float tensionRatio = 0f)
			{
				GameEntity ropeVisualEntity = this.AttachmentSource.RopeVisualEntity;
				GameEntity gameEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(this.AttachmentTarget.GameEntity);
				Vec3 globalPosition = ropeVisualEntity.GlobalPosition;
				Vec3 hookAttachLocalPosition = this.AttachmentTarget.HookAttachLocalPosition;
				Vec3 vec = gameEntity.GetGlobalFrame().TransformToParent(hookAttachLocalPosition);
				float num = MBMath.ClampFloat(breakFractionAlongRope, 0.05f, 0.95f);
				Vec3 freeEndGlobalPosition = Vec3.Lerp(globalPosition, vec, num);
				RopePileBaked ropeVisual = this.AttachmentSource.RopeVisual;
				GameEntity connectionClipPlaneEntity = this.AttachmentSource.ConnectionClipPlaneEntity;
				GameEntity connectionClipPlaneEntity2 = this.AttachmentTarget.ConnectionClipPlaneEntity;
				this.AttachmentSource.ActivateCutRopeSegment(0, ropeVisualEntity, Vec3.Zero, globalPosition, freeEndGlobalPosition, impulseAtBreakPoint, ropeVisual, 0f, num, connectionClipPlaneEntity, tensionRatio);
				this.AttachmentSource.ActivateCutRopeSegment(1, gameEntity, hookAttachLocalPosition, vec, freeEndGlobalPosition, impulseAtBreakPoint, ropeVisual, 1f, num, connectionClipPlaneEntity2, tensionRatio);
				ShipAttachmentMachine attachmentSource = this.AttachmentSource;
				bool flag;
				if (attachmentSource == null)
				{
					flag = false;
				}
				else
				{
					RopePileBaked ropeVisual2 = attachmentSource.RopeVisual;
					WeakGameEntity? weakGameEntity = (ropeVisual2 != null) ? new WeakGameEntity?(ropeVisual2.GameEntity) : null;
					flag = (weakGameEntity != null);
				}
				if (flag)
				{
					this.AttachmentSource.RopeVisual.GameEntity.SetVisibilityExcludeParents(false);
				}
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
			}

			// Token: 0x06001C25 RID: 7205 RVA: 0x000BD100 File Offset: 0x000BB300
			private static float ClosestPointFractionOnSegment(Vec3 point, Vec3 a, Vec3 b)
			{
				Vec3 v = b - a;
				float lengthSquared = v.LengthSquared;
				if (lengthSquared < 1E-06f)
				{
					return 0.5f;
				}
				return MBMath.ClampFloat(Vec3.DotProduct(point - a, v) / lengthSquared, 0f, 1f);
			}

			// Token: 0x06001C26 RID: 7206 RVA: 0x000BD14C File Offset: 0x000BB34C
			public void InitializeRopeFlightDataAccordingToTargetPoint(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition)
			{
				float num = ShipAttachmentMachine.ShipAttachment.CalculateLaunchAngleDegree(sourceGlobalPosition, targetGlobalPosition, 20f);
				if (num == -3.4028235E+38f)
				{
					num = MathF.Clamp(num, Math.Min(44.9999f, ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(sourceGlobalPosition, targetGlobalPosition) + 0.1f), 45f);
				}
				ValueTuple<Vec3, float> valueTuple = ShipAttachmentMachine.ShipAttachment.CalculateInitialVelocityAndTime(sourceGlobalPosition, targetGlobalPosition, num);
				this._launchFlightData = new ShipAttachmentMachine.ShipAttachment.FlightData(ref sourceGlobalPosition, ref targetGlobalPosition, ref valueTuple.Item1, num, valueTuple.Item2);
				RopePileBaked ropeVisual = this.AttachmentSource.RopeVisual;
				if (ropeVisual != null)
				{
					ropeVisual.ClearMeshUnfurlOverride();
				}
				this.PrimeChainForThrow(sourceGlobalPosition, targetGlobalPosition, valueTuple.Item1);
			}

			// Token: 0x06001C27 RID: 7207 RVA: 0x000BD1F0 File Offset: 0x000BB3F0
			public void InitializeRopeFlightDataAccordingToTargetDirection(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalDirection)
			{
				Vec3 vec = targetGlobalDirection * 25f;
				this._launchFlightData = new ShipAttachmentMachine.ShipAttachment.FlightData(ref sourceGlobalPosition, ref Vec3.Zero, ref vec, MathF.Asin(targetGlobalDirection.z) * 180f / 3.1415927f, 0f);
				RopePileBaked ropeVisual = this.AttachmentSource.RopeVisual;
				if (ropeVisual != null)
				{
					ropeVisual.ClearMeshUnfurlOverride();
				}
				Vec3 vec2 = sourceGlobalPosition + targetGlobalDirection * 5f;
				this.PrimeChainForThrow(sourceGlobalPosition, vec2, vec);
			}

			// Token: 0x06001C28 RID: 7208 RVA: 0x000BD27C File Offset: 0x000BB47C
			private void PrimeChainForThrow(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition, in Vec3 launchVelocity)
			{
				ShipAttachmentMachine attachmentSource = this.AttachmentSource;
				if (((attachmentSource != null) ? attachmentSource.RopeVisual : null) != null)
				{
					this.AttachmentSource.RopeVisual.SnapRopeState(RopePileBaked.RopeSlackPolicy.Natural, 0.5f, 0f);
					this.AttachmentSource.RopeVisual.ResetChain();
					this.ApplyThrowHandWobble(launchVelocity);
				}
			}

			// Token: 0x06001C29 RID: 7209 RVA: 0x000BD2D4 File Offset: 0x000BB4D4
			private void ApplyThrowHandWobble(Vec3 launchVelocity)
			{
				ShipAttachmentMachine attachmentSource = this.AttachmentSource;
				if (((attachmentSource != null) ? attachmentSource.RopeVisual : null) != null && launchVelocity.LengthSquared >= 0.0001f)
				{
					Vec3 globalHitVector = launchVelocity.NormalizedCopy().CrossProductWithUp();
					if (globalHitVector.LengthSquared < 0.0001f)
					{
						globalHitVector = new Vec3(1f, 0f, 0f, -1f);
					}
					globalHitVector = globalHitVector.NormalizedCopy();
					globalHitVector.z = 0.35f;
					globalHitVector = globalHitVector.NormalizedCopy();
					this.AttachmentSource.RopeVisual.ApplyWobble(globalHitVector, 2.5f, 1f, 0.85f);
				}
			}

			// Token: 0x06001C2A RID: 7210 RVA: 0x000BD37C File Offset: 0x000BB57C
			private Vec3 CalculateRelativeVelocityBetweenAttachments()
			{
				MissionShip ownerShip = this.AttachmentSource.OwnerShip;
				MissionShip ownerShip2 = this.AttachmentTarget.OwnerShip;
				MatrixFrame globalFrame = ownerShip.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = ownerShip2.GameEntity.GetGlobalFrame();
				Vec3 localCenterOfMass = ownerShip.Physics.LocalCenterOfMass;
				Vec3 v = globalFrame.TransformToParent(localCenterOfMass);
				localCenterOfMass = ownerShip2.Physics.LocalCenterOfMass;
				Vec3 v2 = globalFrame2.TransformToParent(localCenterOfMass);
				MatrixFrame globalFrame3 = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				MatrixFrame globalFrame4 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 v3 = ownerShip.Physics.LinearVelocity + Vec3.CrossProduct(ownerShip.Physics.AngularVelocity, globalFrame3.origin - v);
				return ownerShip2.Physics.LinearVelocity + Vec3.CrossProduct(ownerShip2.Physics.AngularVelocity, globalFrame4.origin - v2) - v3;
			}

			// Token: 0x06001C2B RID: 7211 RVA: 0x000BD47C File Offset: 0x000BB67C
			private void UpdateRopeMeshVisualAccordingToTargetPoint(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition, float throwingAngleDegree)
			{
				Vec3 vec = sourceGlobalPosition;
				float num = vec.Distance(targetGlobalPosition);
				this.AttachmentSource.RopeVisual.SnapRopeState(RopePileBaked.RopeSlackPolicy.Natural, MathF.Max(num * 1.1f, 0.5f), 0f);
				this._hookGlobalFrame.origin = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(sourceGlobalPosition, targetGlobalPosition);
				Vec3 vec2 = targetGlobalPosition - sourceGlobalPosition;
				if (vec2.LengthSquared > 0.0001f)
				{
					this._hookGlobalFrame.rotation.f = vec2.NormalizedCopy();
					this._hookGlobalFrame.rotation.s = this._hookGlobalFrame.rotation.f.CrossProductWithUp().NormalizedCopy();
					this._hookGlobalFrame.rotation.u = Vec3.CrossProduct(this._hookGlobalFrame.rotation.s, this._hookGlobalFrame.rotation.f);
					this._hookGlobalFrame.rotation.RotateAboutSide(-1.5707964f);
				}
			}

			// Token: 0x06001C2C RID: 7212 RVA: 0x000BD594 File Offset: 0x000BB794
			public void CheckAndConnectBridge(bool forceBridge = false)
			{
				MatrixFrame globalFrame = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				float num = globalFrame.origin.DistanceSquared(globalFrame2.origin);
				Vec3 vec = this.CalculateRelativeVelocityBetweenAttachments();
				float lengthSquared = vec.LengthSquared;
				Vec3 vec2 = globalFrame2.origin - globalFrame.origin;
				vec2.Normalize();
				float num2 = Vec2.DotProduct(globalFrame.rotation.f.AsVec2.Normalized(), vec2.AsVec2);
				float num3 = Vec2.DotProduct(globalFrame2.rotation.f.AsVec2.Normalized(), -vec2.AsVec2);
				float num4 = (num2 + num3) * 0.5f;
				ShipAttachmentPointMachine shipAttachmentPointMachine = null;
				if (!forceBridge)
				{
					MissionShip ownerShip = this.AttachmentTarget.OwnerShip;
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in ((ownerShip != null) ? ownerShip.AttachmentPointMachines : null))
					{
						MatrixFrame globalFrame3 = shipAttachmentPointMachine2.GameEntity.GetGlobalFrame();
						Vec3 vec3 = globalFrame3.origin - globalFrame.origin;
						float lengthSquared2 = vec3.LengthSquared;
						vec3.Normalize();
						float num5 = Vec2.DotProduct(globalFrame.rotation.f.AsVec2.Normalized(), vec3.AsVec2);
						float num6 = Vec2.DotProduct(globalFrame3.rotation.f.AsVec2.Normalized(), -vec3.AsVec2);
						float num7 = (num5 + num6) * 0.5f;
						if (shipAttachmentPointMachine2.CurrentAttachment == null)
						{
							ShipAttachmentMachine linkedAttachmentMachine = shipAttachmentPointMachine2.LinkedAttachmentMachine;
							if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null && lengthSquared2 < ShipAttachmentMachine.ShipAttachmentJoint.CalculatePossibleBridgeConnectionLengthSquared(this.AttachmentSource, shipAttachmentPointMachine2) && lengthSquared <= 4f && num5 > 0.18f && num6 > 0.18f && num7 > num4 && !ShipAttachmentMachine.CheckIntersectionsBetweenConnections(this.AttachmentSource, shipAttachmentPointMachine2))
							{
								shipAttachmentPointMachine = shipAttachmentPointMachine2;
							}
						}
					}
				}
				if (shipAttachmentPointMachine != null)
				{
					this.Destroy();
					this.AttachmentSource.ConnectWithAttachmentPointMachine(shipAttachmentPointMachine, true, false, false);
					return;
				}
				if (forceBridge || (num < this.AttachmentSource.BridgeConnectionLengthSquared && lengthSquared <= 4f && num2 > 0.18f && num3 > 0.18f))
				{
					this.StartBridgeThrowAnimation();
					string eventFullName = "event:/mission/movement/vessel/bridge_connect";
					vec = (globalFrame.origin + globalFrame2.origin) / 2f;
					SoundManager.StartOneShotEvent(eventFullName, vec);
				}
			}

			// Token: 0x06001C2D RID: 7213 RVA: 0x000BD844 File Offset: 0x000BBA44
			public void InitializeShipAttachmentJoint(Vec3 attachmentSourceGlobalPosition, Vec3 attachmentTargetGlobalPosition, bool unbreakableJoint = false)
			{
				this._currentRopeLength = attachmentSourceGlobalPosition.AsVec2.Distance(attachmentTargetGlobalPosition.AsVec2) + 0.1f;
				this.ShipAttachmentJoint = new ShipAttachmentMachine.ShipAttachmentJoint(this.AttachmentSource, this.AttachmentTarget, unbreakableJoint);
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling);
				GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[0], false, true, "");
				Vec3 vec = gameEntity.GetBoundingBoxMax() - gameEntity.GetBoundingBoxMin();
				this._plankVerticalSize = gameEntity.GetLocalScale().y * vec.y;
				this._plankHorizontalSize = gameEntity.GetLocalScale().x * vec.x;
				gameEntity.Remove(78);
				this._bridgeSwapTimer = new Timer(Mission.Current.CurrentTime, 0f, true);
				if (!unbreakableJoint && !this._hookAttachSoundAlreadyTriggered)
				{
					bool flag = Agent.Main != null && Agent.Main.IsActive() && (this.AttachmentSource.OwnerShip.GetIsAgentOnShip(Agent.Main, false) || this.AttachmentTarget.OwnerShip.GetIsAgentOnShip(Agent.Main, false));
					SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_attach", attachmentTargetGlobalPosition, "isPlayer", flag ? 1f : 0f);
				}
				this._hookAttachSoundAlreadyTriggered = false;
				this.AttachmentSource.OwnerShip.ShipsLogic.OnSuccessfulHookThrow(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip);
				this._sideBarrierIndicesCached[0] = 0;
				this._sideBarrierIndicesCached[1] = 1;
				this._sideBarrierIndicesCached[2] = 2;
				this._sideBarrierIndicesCached[3] = 0;
				this._sideBarrierIndicesCached[4] = 2;
				this._sideBarrierIndicesCached[5] = 3;
				this._vFoldQuadsIndicesCached[0] = 2;
				this._vFoldQuadsIndicesCached[1] = 1;
				this._vFoldQuadsIndicesCached[2] = 0;
				this._vFoldQuadsIndicesCached[3] = 3;
				this._vFoldQuadsIndicesCached[4] = 2;
				this._vFoldQuadsIndicesCached[5] = 0;
			}

			// Token: 0x06001C2E RID: 7214 RVA: 0x000BDA2C File Offset: 0x000BBC2C
			private void UpdateRopeThrowingBehavior(float dt)
			{
				this._ropeThrownTimer += dt;
				if (this._launchFlightData.GlobalPositionError.LengthSquared > 1.0000001E-06f)
				{
					this._launchFlightData.GlobalPositionError = this._launchFlightData.GlobalPositionError * (1f - dt * 8f);
				}
				else
				{
					this._launchFlightData.GlobalPositionError = Vec3.Zero;
				}
				Vec3 globalPosition = this.AttachmentSource.RopeVisual.GameEntity.GlobalPosition;
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading)
				{
					this._launchFlightData.GlobalVelocity = this._launchFlightData.GlobalVelocity * (1f - dt * (this._launchFlightData.IsUnderWater ? 8f : 1f)) + MBGlobals.GravitationalAcceleration * dt;
					Vec3 sourceGlobalPosition = this._launchFlightData.SourceGlobalPosition;
					this._launchFlightData.SourceGlobalPosition = this._launchFlightData.SourceGlobalPosition + this._launchFlightData.GlobalVelocity * dt;
					if (this._launchFlightData.SourceGlobalPosition.DistanceSquared(globalPosition) > 1600f)
					{
						Vec3 v = globalPosition;
						Vec3 vec = this._launchFlightData.SourceGlobalPosition - globalPosition;
						this._launchFlightData.SourceGlobalPosition = v + vec.NormalizedCopy() * 40f;
						this._launchFlightData.GlobalVelocity = (this._launchFlightData.SourceGlobalPosition - sourceGlobalPosition) / dt;
					}
					float waterLevelAtPosition = this.AttachmentSource.Scene.GetWaterLevelAtPosition(this._launchFlightData.SourceGlobalPosition.AsVec2, true, false);
					if (this._launchFlightData.IsUnderWater)
					{
						float valueTo = waterLevelAtPosition - 0.15f;
						this._launchFlightData.SourceGlobalPosition.z = MathF.Lerp(this._launchFlightData.SourceGlobalPosition.z, valueTo, MathF.Min(1f, dt * 6f), 1E-05f);
						this._launchFlightData.GlobalVelocity.x = this._launchFlightData.GlobalVelocity.x * (1f - dt * 3f);
						this._launchFlightData.GlobalVelocity.y = this._launchFlightData.GlobalVelocity.y * (1f - dt * 3f);
						this._launchFlightData.GlobalVelocity.z = 0f;
					}
					else if (waterLevelAtPosition > this._launchFlightData.SourceGlobalPosition.z)
					{
						this._launchFlightData.IsUnderWater = true;
					}
					if (this._currentRopeLength <= 0f)
					{
						if (!this._launchFlightData.IsUnderWater)
						{
							this._ropeThrownTimer -= dt * 0.8f;
						}
						float num = MathF.Clamp(MathF.Pow(this._ropeThrownTimer / this._launchFlightData.Time, 1.3f), 0f, 1f);
						if (num >= 1f)
						{
							this._currentRopeLength = globalPosition.Distance(this._launchFlightData.SourceGlobalPosition);
							this.AttachmentSource.RopeVisual.SetRopeState(RopePileBaked.RopeSlackPolicy.Natural, this._currentRopeLength * 1.5f, 0f);
							this.AttachmentSource.RopeVisual.ClearMeshUnfurlOverride();
							this._hookGlobalFrame.origin = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(globalPosition, this._launchFlightData.SourceGlobalPosition);
							Vec3 vec = this._launchFlightData.SourceGlobalPosition - globalPosition;
							this._hookGlobalFrame.rotation.f = vec.NormalizedCopy();
							vec = this._hookGlobalFrame.rotation.f.CrossProductWithUp();
							this._hookGlobalFrame.rotation.s = vec.NormalizedCopy();
							this._hookGlobalFrame.rotation.u = Vec3.CrossProduct(this._hookGlobalFrame.rotation.s, this._hookGlobalFrame.rotation.f);
							this._hookGlobalFrame.rotation.RotateAboutSide(-1.5707964f);
							return;
						}
						this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, this._launchFlightData.SourceGlobalPosition, this._launchFlightData.AngleDegree - num * (this._launchFlightData.AngleDegree - ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(globalPosition, this._launchFlightData.SourceGlobalPosition) - 0.1f));
						return;
					}
					else
					{
						this._currentRopeLength -= dt * 4f;
						Vec3 v2 = globalPosition;
						Vec3 vec = this._launchFlightData.SourceGlobalPosition - globalPosition;
						this._launchFlightData.SourceGlobalPosition = v2 + vec.NormalizedCopy() * this._currentRopeLength;
						this.AttachmentSource.RopeVisual.SetRopeState(RopePileBaked.RopeSlackPolicy.Taut, this._currentRopeLength, 0f);
						this.AttachmentSource.RopeVisual.ClearMeshUnfurlOverride();
						this._hookGlobalFrame.origin = this.AttachmentSource.RopeVisual.UpdateRopeMeshVisualAccordingToTargetPointLinear(globalPosition, this._launchFlightData.SourceGlobalPosition);
						vec = this._launchFlightData.SourceGlobalPosition - globalPosition;
						this._hookGlobalFrame.rotation.f = vec.NormalizedCopy();
						vec = this._hookGlobalFrame.rotation.f.CrossProductWithUp();
						this._hookGlobalFrame.rotation.s = vec.NormalizedCopy();
						this._hookGlobalFrame.rotation.u = Vec3.CrossProduct(this._hookGlobalFrame.rotation.s, this._hookGlobalFrame.rotation.f);
						this._hookGlobalFrame.rotation.RotateAboutSide(-1.5707964f);
						if (this._currentRopeLength <= 0f)
						{
							this._currentRopeLength = 0f;
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BrokenAndWaitingForRemoval);
							return;
						}
					}
				}
				else
				{
					float num2 = this._launchFlightData.AngleDegree - this._ropeThrownTimer * 5f;
					if (this._launchFlightData.Time > 0f)
					{
						MatrixFrame globalFrame = this.AttachmentTarget.GameEntity.GetGlobalFrame();
						Vec3 vec = this.AttachmentTarget.HookAttachLocalPosition;
						Vec3 vec2 = globalFrame.TransformToParent(vec);
						Vec3 v3 = vec2 + this._launchFlightData.GlobalPositionError;
						if (this._ropeThrownTimer < this._launchFlightData.Time)
						{
							Vec3 v4 = this.GetLaunchProjectileCurrentGlobalPosition(this._ropeThrownTimer);
							v4 += v3 - this._launchFlightData.TargetGlobalPosition;
							this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, v4, num2);
							return;
						}
						float num3 = MathF.Clamp(MathF.Pow((this._ropeThrownTimer - this._launchFlightData.Time) / this._launchFlightData.Time, 1.3f), 0f, 1f);
						this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, v3, num2 - num3 * (num2 - ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(globalPosition, v3) - 0.1f));
						if (num3 >= 1f)
						{
							this.InitializeShipAttachmentJoint(globalPosition, vec2, false);
							return;
						}
					}
					else
					{
						Vec3 launchProjectileCurrentGlobalPosition = this.GetLaunchProjectileCurrentGlobalPosition(this._ropeThrownTimer);
						this.UpdateRopeMeshVisualAccordingToTargetPoint(globalPosition, launchProjectileCurrentGlobalPosition, num2);
						if (this.AttachmentSource.Scene.GetWaterLevelAtPosition(launchProjectileCurrentGlobalPosition.AsVec2, true, false) > launchProjectileCurrentGlobalPosition.z)
						{
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading);
							this._launchFlightData.SourceGlobalPosition = launchProjectileCurrentGlobalPosition;
							this._launchFlightData.GlobalVelocity = this._launchFlightData.GlobalVelocity + MBGlobals.GravitationalAcceleration * this._ropeThrownTimer;
							this._launchFlightData.AngleDegree = num2;
							this._launchFlightData.Time = Math.Min(2.5f, this._ropeThrownTimer);
							this._launchFlightData.IsUnderWater = true;
							this._ropeThrownTimer = 0f;
							this._currentRopeLength = 0f;
							SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_fail_water_splash", launchProjectileCurrentGlobalPosition);
							return;
						}
						if (launchProjectileCurrentGlobalPosition.DistanceSquared(globalPosition) > 1600f)
						{
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading);
							this._launchFlightData.SourceGlobalPosition = launchProjectileCurrentGlobalPosition;
							this._launchFlightData.GlobalVelocity = new Vec3(0f, 0f, this._launchFlightData.GlobalVelocity.z - 9.806f * this._ropeThrownTimer, -1f);
							this._launchFlightData.AngleDegree = num2;
							this._launchFlightData.Time = Math.Min(2.5f, this._ropeThrownTimer);
							this._ropeThrownTimer = 0f;
							this._currentRopeLength = 0f;
							SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_fail_to_attach", launchProjectileCurrentGlobalPosition);
							return;
						}
						WeakGameEntity attachmentSourceHolderEntity = this.AttachmentSource.GameEntity.Parent;
						IEnumerable<WeakGameEntity> enumerable = from x in Mission.Current.GetActiveEntitiesWithScriptComponentOfType<ShipAttachmentPointMachine>()
						where x.Parent != attachmentSourceHolderEntity
						select x;
						ShipAttachmentPointMachine shipAttachmentPointMachine = null;
						foreach (WeakGameEntity weakGameEntity in enumerable)
						{
							ShipAttachmentPointMachine firstScriptOfType = weakGameEntity.GetFirstScriptOfType<ShipAttachmentPointMachine>();
							if (firstScriptOfType.CurrentAttachment == null)
							{
								ShipAttachmentMachine linkedAttachmentMachine = firstScriptOfType.LinkedAttachmentMachine;
								if (((linkedAttachmentMachine != null) ? linkedAttachmentMachine.CurrentAttachment : null) == null)
								{
									MatrixFrame globalFrame = weakGameEntity.GetGlobalFrame();
									Vec3 vec = firstScriptOfType.HookAttachLocalPosition;
									if (launchProjectileCurrentGlobalPosition.DistanceSquared(globalFrame.TransformToParent(vec)) < 9f)
									{
										Vec3 f = firstScriptOfType.GameEntity.GetGlobalFrame().rotation.f;
										Vec3 v5 = launchProjectileCurrentGlobalPosition;
										globalFrame = weakGameEntity.GetGlobalFrame();
										Vec3 hookAttachLocalPosition = firstScriptOfType.HookAttachLocalPosition;
										if (Vec3.DotProduct(f, v5 - globalFrame.TransformToParent(hookAttachLocalPosition)) < 0f && ShipAttachmentMachine.ComputePotentialAttachmentValue(this.AttachmentSource, firstScriptOfType, false, true, true) > 0f)
										{
											shipAttachmentPointMachine = firstScriptOfType;
											globalFrame = weakGameEntity.GetGlobalFrame();
											vec = firstScriptOfType.HookAttachLocalPosition;
											launchProjectileCurrentGlobalPosition.DistanceSquared(globalFrame.TransformToParent(vec));
											break;
										}
									}
								}
							}
						}
						if (shipAttachmentPointMachine != null)
						{
							if (this._attachmentInitializedByPlayer && this.AttachmentSource.OwnerShip != null && this.AttachmentSource.OwnerShip.Team != null && this.AttachmentSource.OwnerShip.Team.IsPlayerTeam)
							{
								MissionShip ownerShip = this.AttachmentSource.OwnerShip;
								if (ownerShip != null)
								{
									ShipOrder shipOrder = ownerShip.ShipOrder;
									if (shipOrder != null)
									{
										shipOrder.SetBoardingTargetShip(shipAttachmentPointMachine.OwnerShip);
									}
								}
							}
							shipAttachmentPointMachine.AssignConnection(this);
							this.AttachmentTarget = shipAttachmentPointMachine;
							this.UpdateAttachmentMachineEntityVisibilities(this._state);
							this._launchFlightData.Time = this._ropeThrownTimer;
							MatrixFrame globalFrame = shipAttachmentPointMachine.GameEntity.GetGlobalFrame();
							Vec3 vec = shipAttachmentPointMachine.HookAttachLocalPosition;
							Vec3 v6 = globalFrame.TransformToParent(vec);
							this._launchFlightData.GlobalPositionError = launchProjectileCurrentGlobalPosition - v6;
							if ((this.AttachmentSource.PilotStandingPoint.UserAgent != null && this.AttachmentSource.PilotStandingPoint.UserAgent.IsMainAgent) || (this.AttachmentSource.PilotStandingPoint.UserAgent == null && this.AttachmentSource.PilotStandingPoint.PreviousUserAgent != null && this.AttachmentSource.PilotStandingPoint.PreviousUserAgent.IsMainAgent))
							{
								this._hookAttachSoundAlreadyTriggered = SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_attach", v6, "isPlayer", 1f);
							}
						}
						if (this.AttachmentTarget != null && ShipAttachmentMachine.CheckIntersectionsBetweenConnectionsWithState(this.AttachmentSource, this.AttachmentTarget, ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected))
						{
							this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopeFailedAndReloading);
							this._launchFlightData.SourceGlobalPosition = launchProjectileCurrentGlobalPosition;
							this._launchFlightData.GlobalVelocity = new Vec3(0f, 0f, this._launchFlightData.GlobalVelocity.z - 9.806f * this._ropeThrownTimer, -1f);
							this._launchFlightData.AngleDegree = num2;
							this._launchFlightData.Time = Math.Min(2.5f, this._ropeThrownTimer);
							this._ropeThrownTimer = 0f;
							this._currentRopeLength = 0f;
							SoundManager.StartOneShotEvent("event:/mission/movement/vessel/hook_impact_fail_to_attach", launchProjectileCurrentGlobalPosition);
						}
					}
				}
			}

			// Token: 0x06001C2F RID: 7215 RVA: 0x000BE5E8 File Offset: 0x000BC7E8
			public void OnFixedTick(float fixedDt)
			{
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.RopesPulling || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
				{
					this.ShipAttachmentJoint.OnFixedTick(fixedDt, this, ref this._currentRopeLength);
				}
				if ((this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown) && this.CommittedAgentCount > 0f && this.CommittedTotalMass > 0f && this.CommittedWeightedPosition != Vec3.Zero)
				{
					Vec3 v = this.CommittedWeightedPosition / this.CommittedTotalMass;
					if (v.DistanceSquared(this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin) < 25f)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick();
						Vec3 v2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrameImpreciseForFixedTick().origin - globalFrameImpreciseForFixedTick.origin;
						float num = v2.Normalize();
						Vec3 v3 = v - globalFrameImpreciseForFixedTick.origin;
						float num2 = Vec3.DotProduct(v2, v3) / num;
						MissionShip ownerShip = this.AttachmentSource.OwnerShip;
						MissionShip ownerShip2 = this.AttachmentSource.OwnerShip;
						Vec3 vec = ownerShip.GameEntity.GetBodyWorldTransform().TransformToLocal(v);
						Vec3 vec2 = ownerShip2.GameEntity.GetBodyWorldTransform().TransformToLocal(v);
						float stepAgentWeightMultiplier = ownerShip.Physics.PhysicsParameters.StepAgentWeightMultiplier;
						float stepAgentWeightMultiplier2 = ownerShip2.Physics.PhysicsParameters.StepAgentWeightMultiplier;
						Vec3 v4 = this.CommittedTotalMass * MBGlobals.GravitationalAcceleration;
						NavalPhysics physics = ownerShip.Physics;
						Vec3 vec3 = v4 * ((1f - num2) * stepAgentWeightMultiplier);
						physics.ApplyGlobalForceAtLocalPos(vec, vec3, GameEntityPhysicsExtensions.ForceMode.Force);
						NavalPhysics physics2 = ownerShip2.Physics;
						vec3 = v4 * (num2 * stepAgentWeightMultiplier2);
						physics2.ApplyGlobalForceAtLocalPos(vec2, vec3, GameEntityPhysicsExtensions.ForceMode.Force);
					}
				}
				this.ClearCommittedAgentInformation();
			}

			// Token: 0x06001C30 RID: 7216 RVA: 0x000BE7CC File Offset: 0x000BC9CC
			private void ArrangeBarrier(GameEntity barrier, Vec3 startPosition, Vec3 endPosition, float height)
			{
				MatrixFrame matrixFrame;
				matrixFrame.origin = Vec3.Zero;
				matrixFrame.rotation = Mat3.Identity;
				Vec3[] sideBarrierQuadsCached = this._sideBarrierQuadsCached;
				int num = 0;
				Vec3 vec = startPosition + new Vec3(0f, 0f, height, -1f);
				sideBarrierQuadsCached[num] = matrixFrame.TransformToLocal(vec);
				Vec3[] sideBarrierQuadsCached2 = this._sideBarrierQuadsCached;
				int num2 = 1;
				vec = endPosition + new Vec3(0f, 0f, height, -1f);
				sideBarrierQuadsCached2[num2] = matrixFrame.TransformToLocal(vec);
				this._sideBarrierQuadsCached[2] = matrixFrame.TransformToLocal(endPosition);
				this._sideBarrierQuadsCached[3] = matrixFrame.TransformToLocal(startPosition);
				barrier.ReplacePhysicsBodyWithQuadPhysicsBody(this._sideBarriersQuadPinnedPointer, 4, this._woodPhysicsMaterialCached, BodyFlags.Moveable | BodyFlags.AILimiter, this._sideBarriersIndicesPinnedPointer, 6, false);
				barrier.SetGlobalFrame(matrixFrame, true);
			}

			// Token: 0x06001C31 RID: 7217 RVA: 0x000BE8A8 File Offset: 0x000BCAA8
			private void ConnectBridge()
			{
				for (int i = 0; i < 4; i++)
				{
					string prefabName = ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations.Count - 1)];
					GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, prefabName, MatrixFrame.Identity, true);
					this._bridge.AddChild(gameEntity, false);
					this._targetSafetyPlanks.Add(gameEntity);
				}
				for (int j = 0; j < 4; j++)
				{
					string prefabName2 = ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations.Count - 1)];
					GameEntity gameEntity2 = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, prefabName2, MatrixFrame.Identity, true);
					this._bridge.AddChild(gameEntity2, false);
					this._sourceSafetyPlanks.Add(gameEntity2);
				}
				this._bridgeNavmeshId = Mission.Current.GetNextDynamicNavMeshIdStart();
				this._navMeshBridge = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, "ship_connection_nav_mesh_plank", MatrixFrame.Identity, true);
				this._navMeshBridgeNavMeshHolder = this._navMeshBridge.GetFirstChildEntityWithTag("navmesh_holder");
				this._navMeshBridgeNavMeshHolder.CreateAndAddScriptComponent("ShipBridgeNavmeshHolder", true);
				this._shipBridgeNavmeshHolder = this._navMeshBridgeNavMeshHolder.GetFirstScriptOfType<ShipAttachmentMachine.ShipBridgeNavmeshHolder>();
				this._shipBridgeNavmeshHolder.Initialize(this._bridgeNavmeshId, this.AttachmentSource);
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected);
				this.ArrangePlanksMT();
				this.ArrangePlanks();
				this.ArrangeNavmeshBridgeSideBarriersAndVFoldQuads();
				this.AddRopesToBridge();
				this._bridge.CreateAndAddScriptComponent("ShipBridge", true);
				this._shipBridgeNavmeshHolder.GameEntity.UpdateAttachedNavigationMeshFaces();
				this._bridgeSwapTimer.Reset(Mission.Current.CurrentTime, 0.05f);
				this._faceSwapSideOneDone = false;
				this._faceSwapSideTwoDone = false;
				this.ShipIslandsConnected = false;
				this.AttachmentSource.OwnerShip.ShipsLogic.OnShipsConnected(this.AttachmentSource.OwnerShip, this.AttachmentTarget.OwnerShip);
			}

			// Token: 0x06001C32 RID: 7218 RVA: 0x000BEA8C File Offset: 0x000BCC8C
			private void SetShieldsVisibility(bool visible)
			{
				MBReadOnlyList<ShipShieldComponent> shields = this.AttachmentSource.OwnerShip.Shields;
				if (shields.Count > 0)
				{
					Vec3 origin = this.AttachmentSource.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
					foreach (ShipShieldComponent shipShieldComponent in shields)
					{
						if (shipShieldComponent.GameEntity.IsValid)
						{
							if (visible)
							{
								shipShieldComponent.DeregisterRampEntityDisablingShield(this.AttachmentSource.ConnectionClipPlaneEntity);
							}
							else
							{
								Vec3 origin2 = shipShieldComponent.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
								if (origin2.DistanceSquared(origin) < 3f)
								{
									shipShieldComponent.RegisterRampEntityDisablingShield(this.AttachmentSource.ConnectionClipPlaneEntity);
								}
							}
						}
					}
				}
				if (this.AttachmentTarget != null)
				{
					MBReadOnlyList<ShipShieldComponent> shields2 = this.AttachmentTarget.OwnerShip.Shields;
					if (shields2.Count > 0)
					{
						Vec3 origin3 = this.AttachmentTarget.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
						foreach (ShipShieldComponent shipShieldComponent2 in shields2)
						{
							if (shipShieldComponent2.GameEntity.IsValid)
							{
								if (visible)
								{
									shipShieldComponent2.DeregisterRampEntityDisablingShield(this.AttachmentTarget.ConnectionClipPlaneEntity);
								}
								else
								{
									Vec3 origin4 = shipShieldComponent2.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
									if (origin4.DistanceSquared(origin3) < 3f)
									{
										shipShieldComponent2.RegisterRampEntityDisablingShield(this.AttachmentTarget.ConnectionClipPlaneEntity);
									}
								}
							}
						}
					}
				}
			}

			// Token: 0x06001C33 RID: 7219 RVA: 0x000BEC40 File Offset: 0x000BCE40
			private void ArrangeNavmeshBridgeSideBarriersAndVFoldQuads()
			{
				MatrixFrame globalFrame = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 s = globalFrame.rotation.s;
				s.Normalize();
				Vec3 s2 = globalFrame2.rotation.s;
				s2.Normalize();
				Vec3 vec = globalFrame2.origin - s2 * this._plankHorizontalSize * 0.5f;
				Vec3 vec2 = globalFrame2.origin + s2 * this._plankHorizontalSize * 0.5f;
				Vec3 vec3 = globalFrame.origin + s * this._plankHorizontalSize * 0.5f;
				Vec3 vec4 = globalFrame.origin - s * this._plankHorizontalSize * 0.5f;
				Vec3 v = vec - vec3;
				v.Normalize();
				Vec3 v2 = vec2 - vec4;
				v2.Normalize();
				vec += v * 0.05f;
				vec2 += v2 * 0.05f;
				vec3 -= v * 0.05f;
				vec4 -= v2 * 0.05f;
				this.ArrangeBarrier(this.AttachmentSource.BarrierSource, vec2, vec4, 6f);
				this.ArrangeBarrier(this.AttachmentSource.BarrierTarget, vec3, vec, 6f);
				this.ArrangeVFoldQuads(vec3, vec4, vec2, vec);
				this.ArrangeNavMeshBridge(vec3, vec4, vec, vec2);
			}

			// Token: 0x06001C34 RID: 7220 RVA: 0x000BEDE4 File Offset: 0x000BCFE4
			private void ArrangeVFoldQuads(Vec3 leftSource, Vec3 rightSource, Vec3 rightTarget, Vec3 leftTarget)
			{
				Vec3 vec = (leftSource + rightSource) * 0.5f - Vec3.Up * 0.5f;
				Vec3 vec2 = (leftTarget + rightTarget) * 0.5f - Vec3.Up * 0.5f;
				MatrixFrame matrixFrame;
				matrixFrame.origin = (leftSource + leftTarget + rightSource + rightTarget) * 0.25f;
				matrixFrame.rotation = Mat3.Identity;
				this._vFoldQuadsCached[0] = matrixFrame.TransformToLocal(leftSource);
				this._vFoldQuadsCached[1] = matrixFrame.TransformToLocal(leftTarget);
				this._vFoldQuadsCached[2] = matrixFrame.TransformToLocal(vec2);
				this._vFoldQuadsCached[3] = matrixFrame.TransformToLocal(vec);
				this.AttachmentSource.VFoldSource.ReplacePhysicsBodyWithQuadPhysicsBody(this._vFoldQuadPinnedPointer, 4, this._defaultPhysicsMaterialCached, BodyFlags.Moveable | BodyFlags.AgentOnly, this._vFoldIndicesPinnedPointer, 6, false);
				this.AttachmentSource.VFoldSource.SetGlobalFrame(matrixFrame, true);
				this._vFoldQuadsCached[0] = matrixFrame.TransformToLocal(rightSource);
				this._vFoldQuadsCached[1] = matrixFrame.TransformToLocal(vec);
				this._vFoldQuadsCached[2] = matrixFrame.TransformToLocal(vec2);
				this._vFoldQuadsCached[3] = matrixFrame.TransformToLocal(rightTarget);
				this.AttachmentSource.VFoldTarget.ReplacePhysicsBodyWithQuadPhysicsBody(this._vFoldQuadPinnedPointer, 4, this._defaultPhysicsMaterialCached, BodyFlags.Moveable | BodyFlags.AgentOnly, this._vFoldIndicesPinnedPointer, 6, false);
				this.AttachmentSource.VFoldTarget.SetGlobalFrame(matrixFrame, true);
			}

			// Token: 0x06001C35 RID: 7221 RVA: 0x000BEF94 File Offset: 0x000BD194
			private void StartBridgeThrowAnimation()
			{
				this._targetSafetyPlanks.Clear();
				this._sourceSafetyPlanks.Clear();
				this._bridgeFlightData.DtSinceFlightStart = 0f;
				this._bridgeFlightData.CurveLerpVelocity = 0f;
				this._bridgeFlightData.CurveLerpValue = 0f;
				this._bridgeFlightData.ThrowFinishValue = 7f;
				this._currentRopeLength = this.AttachmentSource.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin.Distance(this.AttachmentTarget.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin);
				this.SetAttachmentState(ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown);
			}

			// Token: 0x06001C36 RID: 7222 RVA: 0x000BF038 File Offset: 0x000BD238
			private void TickThrownBridge(float dt)
			{
				MatrixFrame globalFrame = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 origin = globalFrame.origin;
				Vec3 vec = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame().origin;
				if (MBMath.ApproximatelyEquals(vec.DistanceSquared(origin), 0f, 1E-05f))
				{
					vec += globalFrame.rotation.f * 0.1f + globalFrame.rotation.u * 0.1f;
				}
				float launchSpeed = 10.327f;
				float num = ShipAttachmentMachine.ShipAttachment.CalculateLaunchAngleDegree(origin, vec, launchSpeed);
				if (num == -3.4028235E+38f)
				{
					num = MathF.Clamp(num, MathF.Min(44.9999f, ShipAttachmentMachine.ShipAttachment.CalculateDifferenceVectorAngle(origin, vec) + 0.1f), 45f);
				}
				ValueTuple<Vec3, float> valueTuple = ShipAttachmentMachine.ShipAttachment.CalculateInitialVelocityAndTime(origin, vec, num);
				this._bridgeFlightData.CurrentFrameInitialVelocity = valueTuple.Item1;
				this._bridgeFlightData.CurrentFrameTotalLightTime = valueTuple.Item2;
				this._bridgeFlightData.DtSinceFlightStart = this._bridgeFlightData.DtSinceFlightStart + dt;
				this._bridgeFlightData.CurveLerpVelocity = this._bridgeFlightData.CurveLerpVelocity + dt * 3f;
				if (this._bridgeFlightData.CurrentFrameTotalLightTime <= this._bridgeFlightData.DtSinceFlightStart)
				{
					this._bridgeFlightData.CurveLerpValue = this._bridgeFlightData.CurveLerpValue + this._bridgeFlightData.CurveLerpVelocity * dt;
					if (this._bridgeFlightData.CurveLerpValue > this._bridgeFlightData.ThrowFinishValue)
					{
						this.ConnectBridge();
						return;
					}
				}
				this.ArrangePlanksMT();
				this.ArrangePlanks();
			}

			// Token: 0x06001C37 RID: 7223 RVA: 0x000BF1B8 File Offset: 0x000BD3B8
			private void SetOarsAvailability(bool value)
			{
				Vec3 origin = this.AttachmentSource.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
				foreach (ShipOarMachine shipOarMachine in this.AttachmentSource.OwnerShip.LeftSideShipOarMachines)
				{
					if (value)
					{
						shipOarMachine.DeregisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
					}
					else
					{
						Vec3 origin2 = shipOarMachine.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
						if (origin2.DistanceSquared(origin) < 9f)
						{
							shipOarMachine.RegisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
						}
					}
				}
				foreach (ShipOarMachine shipOarMachine2 in this.AttachmentSource.OwnerShip.RightSideShipOarMachines)
				{
					if (value)
					{
						shipOarMachine2.DeregisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
					}
					else
					{
						Vec3 origin3 = shipOarMachine2.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
						if (origin3.DistanceSquared(origin) < 9f)
						{
							shipOarMachine2.RegisterRampEntityDisablingOar(this.AttachmentSource.ConnectionClipPlaneEntity);
						}
					}
				}
				if (this.AttachmentTarget != null)
				{
					Vec3 origin4 = this.AttachmentTarget.ConnectionClipPlaneEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
					foreach (ShipOarMachine shipOarMachine3 in this.AttachmentTarget.OwnerShip.LeftSideShipOarMachines)
					{
						if (value)
						{
							shipOarMachine3.DeregisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
						}
						else
						{
							Vec3 origin5 = shipOarMachine3.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
							if (origin5.DistanceSquared(origin4) < 9f)
							{
								shipOarMachine3.RegisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine4 in this.AttachmentTarget.OwnerShip.RightSideShipOarMachines)
					{
						if (value)
						{
							shipOarMachine4.DeregisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
						}
						else
						{
							Vec3 origin6 = shipOarMachine4.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow().origin;
							if (origin6.DistanceSquared(origin4) < 9f)
							{
								shipOarMachine4.RegisterRampEntityDisablingOar(this.AttachmentTarget.ConnectionClipPlaneEntity);
							}
						}
					}
				}
			}

			// Token: 0x06001C38 RID: 7224 RVA: 0x000BF454 File Offset: 0x000BD654
			private void AddRopesToBridge()
			{
				int numberOfPlanksNeeded = this._numberOfPlanksNeeded;
				int num = (int)((float)this._numberOfPlanksNeeded * 0.16f + MBRandom.RandomFloat * (float)this._numberOfPlanksNeeded * 0.16f);
				for (int i = 0; i < num; i++)
				{
					ShipAttachmentMachine.ShipAttachment.RopeSegment ropeSegment = default(ShipAttachmentMachine.ShipAttachment.RopeSegment);
					int num2 = 1 + MBRandom.RandomInt(3);
					int num3 = this._numberOfPlanksNeeded - 5;
					ropeSegment.StartSegmentIndex = (int)(3f + MBRandom.RandomFloat * (float)(num3 - 3));
					ropeSegment.EndSegmentIndex = ropeSegment.StartSegmentIndex + num2;
					ropeSegment.SideStartShift = MBRandom.RandomFloat - 0.5f;
					ropeSegment.SideEndShift = MBRandom.RandomFloat - 0.5f;
					if (ropeSegment.StartSegmentIndex < ropeSegment.EndSegmentIndex && ropeSegment.StartSegmentIndex > 0 && ropeSegment.EndSegmentIndex > 0 && ropeSegment.StartSegmentIndex < this._numberOfPlanksNeeded && ropeSegment.EndSegmentIndex < this._numberOfPlanksNeeded)
					{
						GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, "simple_rope_nested", MatrixFrame.Identity, true);
						this._bridge.AddChild(gameEntity, false);
						ropeSegment.ParentEntity = gameEntity;
						ropeSegment.ParentEntity.SetDoNotCheckVisibility(true);
						ropeSegment.RopeStart = gameEntity.GetFirstChildEntityWithTag("simple_rope_start");
						ropeSegment.RopeEnd = gameEntity.GetFirstChildEntityWithTag("simple_rope_end");
						if (ropeSegment.RopeStart != null && ropeSegment.RopeEnd != null)
						{
							NavalDLC.Missions.Objects.RopeSegment firstScriptOfType = ropeSegment.RopeStart.GetFirstScriptOfType<NavalDLC.Missions.Objects.RopeSegment>();
							if (firstScriptOfType != null)
							{
								firstScriptOfType.SetAsFixedEntity();
								firstScriptOfType.SetRuntimeLooseMultiplier(2f);
							}
							this._ropes.Add(ropeSegment);
							if (MBRandom.RandomFloat > 0.6f)
							{
								int num4 = MBRandom.RandomInt(1, 2);
								for (int j = 0; j < num4; j++)
								{
									string prefabName = ShipAttachmentMachine.ShipAttachment._ropeClothFragmentPrefabList[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._ropeClothFragmentPrefabList.Count - 1)];
									GameEntity gameEntity2 = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, prefabName, MatrixFrame.Identity, true);
									ropeSegment.RopeStart.AddChild(gameEntity2, false);
								}
							}
						}
					}
				}
			}

			// Token: 0x06001C39 RID: 7225 RVA: 0x000BF674 File Offset: 0x000BD874
			private void ArrangeNavMeshBridge(Vec3 leftSource, Vec3 rightSource, Vec3 leftTarget, Vec3 rightTarget)
			{
				if (this._navMeshBridge == null || this.AttachmentSource == null || this.AttachmentTarget == null)
				{
					return;
				}
				Vec3 globalPosition = this.AttachmentSource.GameEntity.GlobalPosition;
				Vec3 globalPosition2 = this.AttachmentTarget.GameEntity.GlobalPosition;
				globalPosition.Distance(globalPosition2);
				MatrixFrame matrixFrame = MatrixFrame.CenterFrameOfTwoPoints(globalPosition, globalPosition2, Vec3.Up);
				matrixFrame.origin.z = matrixFrame.origin.z + 1.1f;
				matrixFrame.rotation.Orthonormalize();
				this._navMeshBridge.SetFrame(ref matrixFrame, true);
				this._shipBridgeNavmeshHolder.SetShipBridgeStartEndPositions(leftSource, rightSource, leftTarget, rightTarget);
				bool flag = this.IsNavmeshBridgeEntityUpsideDown();
				if (flag != this._isNavmeshBridgeDisabled)
				{
					this.SetAbilityOfNavmeshBridgeFaces(!flag);
					this._isNavmeshBridgeDisabled = flag;
				}
			}

			// Token: 0x06001C3A RID: 7226 RVA: 0x000BF744 File Offset: 0x000BD944
			public void Destroy()
			{
				if (this._bridgeCreated)
				{
					bool flag = this._faceSwapSideOneDone || this._faceSwapSideTwoDone;
					if (this._faceSwapSideOneDone)
					{
						Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 1, this.AttachmentTarget.RelatedShipNavmeshOffset + this.AttachmentTarget.OwnerShip.GetDynamicNavmeshIdStart(), this._bridgeNavmeshId + 3, true);
						this._faceSwapSideOneDone = false;
					}
					if (this._faceSwapSideTwoDone)
					{
						Mission.Current.Scene.SwapFaceConnectionsWithID(this._bridgeNavmeshId + 2, this.AttachmentSource.RelatedShipNavmeshOffset + this.AttachmentSource.OwnerShip.GetDynamicNavmeshIdStart(), this._bridgeNavmeshId + 4, true);
						this._faceSwapSideTwoDone = false;
					}
					if (flag)
					{
						this.AttachmentSource.OwnerShip.SeparateFromShip(this.AttachmentTarget.OwnerShip);
					}
					SoundManager.StartOneShotEvent("event:/mission/movement/vessel/bridge_fall", this.AttachmentSource.PlankBridgePhysicsEntity.GetGlobalFrame().origin);
				}
				this.AttachmentSource.CurrentAttachment = null;
				ShipAttachmentPointMachine attachmentTarget = this.AttachmentTarget;
				if (attachmentTarget != null)
				{
					attachmentTarget.AssignConnection(null);
				}
				if (this._planks != null)
				{
					foreach (GameEntity gameEntity in this._planks)
					{
						gameEntity.Remove(78);
					}
					this._planks = null;
				}
				if (this._targetSafetyPlanks != null)
				{
					foreach (GameEntity gameEntity2 in this._targetSafetyPlanks)
					{
						gameEntity2.Remove(35);
					}
					this._targetSafetyPlanks = null;
				}
				if (this._sourceSafetyPlanks != null)
				{
					foreach (GameEntity gameEntity3 in this._sourceSafetyPlanks)
					{
						gameEntity3.Remove(35);
					}
					this._sourceSafetyPlanks = null;
				}
				if (this._navMeshBridge != null)
				{
					this._navMeshBridge.Remove(78);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 1, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 2, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 3, false);
					Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 4, false);
					this._navMeshBridge = null;
				}
				this.AttachmentSource.SetConnectionPhysicsEntitiesVisibility(false);
				ShipAttachmentPointMachine attachmentTarget2 = this.AttachmentTarget;
				if (attachmentTarget2 != null)
				{
					attachmentTarget2.SetPhysicsEntitiesVisibility(false);
				}
				if (this._ropes != null)
				{
					foreach (ShipAttachmentMachine.ShipAttachment.RopeSegment ropeSegment in this._ropes)
					{
						ropeSegment.ParentEntity.Remove(45);
					}
					this._ropes = null;
				}
				if (this._bridge != null)
				{
					this._bridge.Remove(78);
					this._bridge = null;
				}
				this._bridgeCurveLinearAccessCache = null;
				if (this._currentFramePlankPhysicsVerticesPinnedPointer != UIntPtr.Zero)
				{
					this._currentFramePlankPhysicsVerticesPinnedGCHandler.Free();
					this._currentFramePlankPhysicsVerticesPinnedPointer = UIntPtr.Zero;
				}
				if (this._currentFramePlankPhysicsIndicesPinnedPointer != UIntPtr.Zero)
				{
					this._currentFramePlankPhysicsIndicesPinnedGCHandler.Free();
					this._currentFramePlankPhysicsIndicesPinnedPointer = UIntPtr.Zero;
				}
				if (this._sideBarriersQuadPinnedPointer != UIntPtr.Zero)
				{
					this._sideBarriersQuadPinnedGCHandler.Free();
					this._sideBarriersQuadPinnedPointer = UIntPtr.Zero;
				}
				if (this._sideBarriersIndicesPinnedPointer != UIntPtr.Zero)
				{
					this._sideBarriersIndicesPinnedGCHandler.Free();
					this._sideBarriersIndicesPinnedPointer = UIntPtr.Zero;
				}
				if (this._vFoldQuadPinnedPointer != UIntPtr.Zero)
				{
					this._vFoldQuadPinnedGCHandler.Free();
					this._vFoldQuadPinnedPointer = UIntPtr.Zero;
				}
				if (this._vFoldIndicesPinnedPointer != UIntPtr.Zero)
				{
					this._vFoldIndicesPinnedGCHandler.Free();
					this._vFoldIndicesPinnedPointer = UIntPtr.Zero;
				}
			}

			// Token: 0x06001C3B RID: 7227 RVA: 0x000BFB84 File Offset: 0x000BDD84
			private Vec3 GetCurvePositionFromLength(float currentLength)
			{
				int num = Array.BinarySearch<KeyValuePair<float, Vec3>>(this._bridgeCurveLinearAccessCache, new KeyValuePair<float, Vec3>(currentLength, Vec3.Zero), ShipAttachmentMachine.ShipAttachment._cacheCompareDelegate);
				if (num >= 0)
				{
					return this._bridgeCurveLinearAccessCache[num].Value;
				}
				int num2 = ~num;
				int num3 = num2 - 1;
				KeyValuePair<float, Vec3> keyValuePair = this._bridgeCurveLinearAccessCache[num3];
				KeyValuePair<float, Vec3> keyValuePair2 = this._bridgeCurveLinearAccessCache[num2];
				float alpha = (currentLength - keyValuePair.Key) / (keyValuePair2.Key - keyValuePair.Key);
				return Vec3.Lerp(keyValuePair.Value, keyValuePair2.Value, alpha);
			}

			// Token: 0x06001C3C RID: 7228 RVA: 0x000BFC18 File Offset: 0x000BDE18
			private void SetRopeMeshParams(Mesh ropeMesh, Vec3 start, Vec3 end, float length)
			{
				if (ropeMesh != null)
				{
					MatrixFrame identity = MatrixFrame.Identity;
					identity.rotation.s = start;
					identity.origin = end;
					ropeMesh.SetAdditionalBoneFrame(0, identity);
					MatrixFrame identity2 = MatrixFrame.Identity;
					ropeMesh.SetAdditionalBoneFrame(1, identity2);
					Vec3 vectorArgument = ropeMesh.GetVectorArgument();
					vectorArgument.x = length;
					vectorArgument.y = 25.9f;
					vectorArgument.z = 1f;
					ropeMesh.SetVectorArgument(vectorArgument.x, vectorArgument.y, vectorArgument.z, vectorArgument.w);
				}
			}

			// Token: 0x06001C3D RID: 7229 RVA: 0x000BFCA7 File Offset: 0x000BDEA7
			private static Vec3 GetPositionAtProjectileCurveProgress(in Vec3 globalVelocity, in Vec3 sourceGlobalPosition, float time, float progressInterval)
			{
				time *= progressInterval;
				return sourceGlobalPosition + globalVelocity * time + 0.5f * MBGlobals.GravitationalAcceleration * time * time;
			}

			// Token: 0x06001C3E RID: 7230 RVA: 0x000BFCE8 File Offset: 0x000BDEE8
			private void SetAbilityOfNavmeshBridgeFaces(bool enable)
			{
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 1, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 2, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 3, enable);
				Mission.Current.Scene.SetAbilityOfFacesWithId(this._bridgeNavmeshId + 4, enable);
			}

			// Token: 0x06001C3F RID: 7231 RVA: 0x000BFD70 File Offset: 0x000BDF70
			private bool IsNavmeshBridgeEntityUpsideDown()
			{
				return this._navMeshBridge.GetGlobalFrame().rotation.u.z <= 0.35f;
			}

			// Token: 0x06001C40 RID: 7232 RVA: 0x000BFD96 File Offset: 0x000BDF96
			private void AddNewClipPlaneIntersectionPoint(ref int numberOfValidVertices, in Vec3 currentCorner)
			{
				if (numberOfValidVertices < 5)
				{
					this._registeredVerticesAfterPhysicsClipPlaneIntersection[numberOfValidVertices] = currentCorner;
					numberOfValidVertices++;
				}
			}

			// Token: 0x06001C41 RID: 7233 RVA: 0x000BFDB8 File Offset: 0x000BDFB8
			private void ArrangePlankPhysicsWithClipPlanes(Vec3[] quadVerticesCCW, MatrixFrame firstClipFrame, MatrixFrame secondClipFrame)
			{
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[0] = 0;
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[1] = 0;
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[2] = 0;
				this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[3] = 0;
				int num = 0;
				bool flag = false;
				for (int i = 0; i < 4; i++)
				{
					Vec3 vec = quadVerticesCCW[i];
					int num2 = (i + 1) % 4;
					Vec3 vec2 = quadVerticesCCW[num2];
					if (MBMath.PointLiesAheadOfPlane(firstClipFrame.rotation.f, firstClipFrame.origin, vec))
					{
						Vec3 v = vec2 - vec;
						float num3 = v.Normalize();
						Vec3 vec3 = -firstClipFrame.rotation.f;
						float num4;
						if (MBMath.GetRayPlaneIntersectionPoint(vec3, firstClipFrame.origin, vec, v, out num4) && num4 < num3)
						{
							Vec3 vec4 = vec + v * num4;
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] = 1;
							}
							this.AddNewClipPlaneIntersectionPoint(ref num, vec4);
							flag = true;
						}
						else
						{
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[i] = 1;
							}
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec2);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] = 1;
							}
						}
					}
					else
					{
						flag = true;
						Vec3 v2 = vec - vec2;
						float num5 = v2.Normalize();
						Vec3 vec3 = -firstClipFrame.rotation.f;
						float num6;
						if (MBMath.GetRayPlaneIntersectionPoint(vec3, firstClipFrame.origin, vec2, v2, out num6) && num6 < num5)
						{
							Vec3 vec5 = vec2 + v2 * num6;
							this.AddNewClipPlaneIntersectionPoint(ref num, vec5);
							if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] == 0)
							{
								this.AddNewClipPlaneIntersectionPoint(ref num, vec2);
								this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num2] = 1;
							}
						}
					}
				}
				if (!flag)
				{
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[0] = 0;
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[1] = 0;
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[2] = 0;
					this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[3] = 0;
					num = 0;
					for (int j = 0; j < 4; j++)
					{
						Vec3 vec6 = quadVerticesCCW[j];
						int num7 = (j + 1) % 4;
						Vec3 vec7 = quadVerticesCCW[num7];
						if (MBMath.PointLiesAheadOfPlane(secondClipFrame.rotation.f, secondClipFrame.origin, vec6))
						{
							Vec3 v3 = vec7 - vec6;
							float num8 = v3.Normalize();
							Vec3 vec3 = -secondClipFrame.rotation.f;
							float num9;
							if (MBMath.GetRayPlaneIntersectionPoint(vec3, secondClipFrame.origin, vec6, v3, out num9) && num9 < num8)
							{
								Vec3 vec8 = vec6 + v3 * num9;
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec6);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] = 1;
								}
								this.AddNewClipPlaneIntersectionPoint(ref num, vec8);
							}
							else
							{
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec6);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[j] = 1;
								}
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec7);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] = 1;
								}
							}
						}
						else
						{
							Vec3 v4 = vec6 - vec7;
							float num10 = v4.Normalize();
							Vec3 vec3 = -secondClipFrame.rotation.f;
							float num11;
							if (MBMath.GetRayPlaneIntersectionPoint(vec3, secondClipFrame.origin, vec7, v4, out num11) && num11 < num10)
							{
								Vec3 vec9 = vec7 + v4 * num11;
								this.AddNewClipPlaneIntersectionPoint(ref num, vec9);
								if (this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] == 0)
								{
									this.AddNewClipPlaneIntersectionPoint(ref num, vec7);
									this._alreadyAddedVertexDataForPhysicsClipPlaneIntersection[num7] = 1;
								}
							}
						}
					}
				}
				if (num >= 3)
				{
					bool flag2 = true;
					for (int k = 0; k < num; k++)
					{
						Vec3 vec10 = this._registeredVerticesAfterPhysicsClipPlaneIntersection[k];
						Vec3 v5 = this._registeredVerticesAfterPhysicsClipPlaneIntersection[(k + 1) % num];
						if (vec10.DistanceSquared(v5) < 1E-06f)
						{
							flag2 = false;
							break;
						}
					}
					if (flag2)
					{
						int num12 = 0;
						for (int l = 0; l < num; l++)
						{
							int num13 = this.AddNewVertexToPlankPhysics(this._registeredVerticesAfterPhysicsClipPlaneIntersection[l]);
							if (num13 == -1)
							{
								return;
							}
							if (l == 0)
							{
								num12 = num13;
							}
						}
						int num14 = num - 2;
						for (int m = 0; m < num14; m++)
						{
							this.AddNewIndexToPlankPhysics(num12);
							this.AddNewIndexToPlankPhysics(num12 + m + 1);
							this.AddNewIndexToPlankPhysics(num12 + m + 2);
						}
					}
				}
			}

			// Token: 0x06001C42 RID: 7234 RVA: 0x000C01F8 File Offset: 0x000BE3F8
			private int AddNewVertexToPlankPhysics(Vec3 vertex)
			{
				if (this._currentFramePlankPhysicsVertices.Length > this._currentFramePlankPhysicsVertexCount)
				{
					this._currentFramePlankPhysicsVertices[this._currentFramePlankPhysicsVertexCount] = vertex;
					int currentFramePlankPhysicsVertexCount = this._currentFramePlankPhysicsVertexCount;
					this._currentFramePlankPhysicsVertexCount++;
					return currentFramePlankPhysicsVertexCount;
				}
				return -1;
			}

			// Token: 0x06001C43 RID: 7235 RVA: 0x000C0232 File Offset: 0x000BE432
			private void AddNewIndexToPlankPhysics(int index)
			{
				if (this._currentFramePlankPhysicsIndices.Length > this._currentFramePlankPhysicsIndexCount)
				{
					this._currentFramePlankPhysicsIndices[this._currentFramePlankPhysicsIndexCount] = index;
					this._currentFramePlankPhysicsIndexCount++;
				}
			}

			// Token: 0x06001C44 RID: 7236 RVA: 0x000C0260 File Offset: 0x000BE460
			private void TransformCurrentFramePlankPhysicsVerticesToPhysicsEntityLocal(Vec3 physicsEntityGlobalPosition)
			{
				for (int i = 0; i < this._currentFramePlankPhysicsVertices.Length; i++)
				{
					this._currentFramePlankPhysicsVertices[i] -= physicsEntityGlobalPosition;
				}
			}

			// Token: 0x06001C45 RID: 7237 RVA: 0x000C02A0 File Offset: 0x000BE4A0
			private void SpawnPlankEntities()
			{
				this._bridge = TaleWorlds.Engine.GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
				for (int i = this._planks.Count; i < 80; i++)
				{
					string prefabName = ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations[MBRandom.RandomInt(0, ShipAttachmentMachine.ShipAttachment._shipConnectionPlankVariations.Count - 1)];
					GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, prefabName, MatrixFrame.Identity, true);
					this._bridge.AddChild(gameEntity, false);
					this._planks.Add(gameEntity);
					gameEntity.SetupAdditionalBoneBufferForMeshes(1);
				}
			}

			// Token: 0x06001C46 RID: 7238 RVA: 0x000C0330 File Offset: 0x000BE530
			private void FillBridgeCurveAccessData(in Vec3 plankTargetOrigin, in Vec3 plankSourceOrigin, in float curvedLength)
			{
				this._bridgeCurveLinearAccessCache[0] = new KeyValuePair<float, Vec3>(0f, plankTargetOrigin);
				Vec3 v = plankTargetOrigin;
				float num = 0.06666667f;
				float num2 = 0f;
				for (int i = 1; i < 15; i++)
				{
					Vec3 vec = NavalDLC.Missions.Objects.RopeSegment.CalculateAutoCurvePosition(plankTargetOrigin, plankSourceOrigin, curvedLength, (float)i * num);
					float num3 = vec.Distance(v);
					num2 += num3;
					this._bridgeCurveLinearAccessCache[i] = new KeyValuePair<float, Vec3>(num2, vec);
					v = vec;
				}
				this._bridgeCurveLinearAccessCache[15] = new KeyValuePair<float, Vec3>(curvedLength, plankSourceOrigin);
			}

			// Token: 0x06001C47 RID: 7239 RVA: 0x000C03D4 File Offset: 0x000BE5D4
			private void ArrangePlanksMT()
			{
				Vec3 localPosition = (this.AttachmentSource.GameEntity.GetGlobalFrame().origin + this.AttachmentTarget.GameEntity.GetGlobalFrame().origin) * 0.5f;
				this.AttachmentSource.PlankBridgePhysicsEntity.SetLocalPosition(localPosition);
				this._currentFramePlankPhysicsIndexCount = 0;
				this._currentFramePlankPhysicsVertexCount = 0;
				MatrixFrame globalFrame = this.AttachmentSource.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 origin = globalFrame.origin;
				MatrixFrame globalFrame2 = this.AttachmentTarget.ConnectionClipPlaneEntity.GetGlobalFrame();
				Vec3 origin2 = globalFrame2.origin;
				Vec3 f = origin - origin2;
				f.Normalize();
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.f = f;
				identity.rotation.s = f.CrossProductWithUp();
				identity.rotation.s.Normalize();
				identity.rotation.u = Vec3.CrossProduct(identity.rotation.s, identity.rotation.f);
				identity.rotation.u.Normalize();
				float num = origin.Distance(origin2);
				float num2 = 1.035f;
				if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
				{
					float num3 = MathF.Sin(this._bridgeFlightData.CurveLerpVelocity * 3.1415927f);
					float num4 = (this._bridgeFlightData.ThrowFinishValue - this._bridgeFlightData.CurveLerpValue) / this._bridgeFlightData.ThrowFinishValue;
					float num5 = Math.Min((this._bridgeFlightData.CurveLerpValue - 0.5f) * 2f, 1f);
					num2 += num3 * num4 * num5 * 0.028f;
				}
				this._previousNumberOfPlanksNeeded = this._numberOfPlanksNeeded;
				float num6 = num * num2;
				this._numberOfPlanksNeeded = MathF.Max(MathF.Ceiling(num6 / this._plankVerticalSize), 2);
				this._numberOfPlanksNeeded = Math.Min(this._numberOfPlanksNeeded, 80);
				this.FillBridgeCurveAccessData(origin2, origin, num6);
				Vec3 vec = -globalFrame.rotation.s;
				MatrixFrame identity2 = MatrixFrame.Identity;
				identity2.origin = this.GetCurvePositionFromLength(0f);
				Vec3 curvePositionFromLength = this.GetCurvePositionFromLength(MathF.Min(this._plankVerticalSize, num6));
				identity2.rotation.f = curvePositionFromLength - identity2.origin;
				identity2.rotation.f.Normalize();
				identity2.rotation.f.CrossProductWithUp().Normalize();
				Vec3 s = globalFrame2.rotation.s;
				s.Normalize();
				Vec3 va = Vec3.CrossProduct(globalFrame.rotation.f, vec);
				va.Normalize();
				vec = Vec3.CrossProduct(va, globalFrame.rotation.f);
				vec.Normalize();
				float num7 = (float)Math.Acos((double)Vec3.DotProduct(vec, s));
				if (Vec3.DotProduct(Vec3.CrossProduct(s, vec), globalFrame.rotation.f) < 0f)
				{
					num7 *= -1f;
				}
				float a = num7 / (float)this._numberOfPlanksNeeded;
				Vec3 s2 = s;
				for (int i = 0; i < this._numberOfPlanksNeeded; i++)
				{
					bool visibilityExcludeParents = true;
					GameEntity gameEntity = this._planks[i];
					MatrixFrame matrixFrame = MatrixFrame.Identity;
					matrixFrame.origin = this.GetCurvePositionFromLength(MathF.Min((float)i * this._plankVerticalSize, num6));
					Vec3 curvePositionFromLength2 = this.GetCurvePositionFromLength(MathF.Min((float)(i + 1) * this._plankVerticalSize, num6));
					matrixFrame.rotation.f = curvePositionFromLength2 - matrixFrame.origin;
					if (matrixFrame.rotation.f.LengthSquared > 0f)
					{
						matrixFrame.rotation.f.Normalize();
					}
					else
					{
						matrixFrame.rotation.f = f;
					}
					matrixFrame.rotation.f = matrixFrame.rotation.f * 1.06f;
					matrixFrame.rotation.s = s2;
					matrixFrame.rotation.s.Normalize();
					matrixFrame.rotation.u = Vec3.CrossProduct(matrixFrame.rotation.s, matrixFrame.rotation.f);
					matrixFrame.rotation.u.Normalize();
					MatrixFrame identity3 = MatrixFrame.Identity;
					identity3.rotation.RotateAboutForward(a);
					gameEntity.SetBoneFrameToAllMeshes(0, identity3);
					gameEntity.SetVectorArgument(1f / this._plankVerticalSize, 0f, 0f, 0f);
					s2 = Vec3.Lerp(s, vec, (float)i / (float)this._numberOfPlanksNeeded);
					if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						MatrixFrame identity4 = MatrixFrame.Identity;
						float time = MathF.Min(this._bridgeFlightData.DtSinceFlightStart, this._bridgeFlightData.CurrentFrameTotalLightTime);
						int num8 = this._numberOfPlanksNeeded - i - 1;
						float progressInterval = (float)num8 / (float)(this._numberOfPlanksNeeded - 1);
						identity4.origin = ShipAttachmentMachine.ShipAttachment.GetPositionAtProjectileCurveProgress(this._bridgeFlightData.CurrentFrameInitialVelocity, origin, time, progressInterval);
						float progressInterval2 = (float)(num8 - 1) / (float)(this._numberOfPlanksNeeded - 1);
						Vec3 positionAtProjectileCurveProgress = ShipAttachmentMachine.ShipAttachment.GetPositionAtProjectileCurveProgress(this._bridgeFlightData.CurrentFrameInitialVelocity, origin, time, progressInterval2);
						identity4.rotation.f = positionAtProjectileCurveProgress - identity4.origin;
						if ((double)identity4.rotation.f.LengthSquared < 0.1)
						{
							visibilityExcludeParents = false;
						}
						else
						{
							identity4.rotation.f.Normalize();
							identity4.rotation.s = identity4.rotation.f.CrossProductWithUp();
							identity4.rotation.s.Normalize();
							identity4.rotation.u = Vec3.CrossProduct(identity4.rotation.s, identity4.rotation.f);
							identity4.rotation.u.Normalize();
						}
						float alpha = Math.Min(this._bridgeFlightData.CurveLerpValue, 1f);
						matrixFrame = MatrixFrame.Lerp(identity4, matrixFrame, alpha);
					}
					gameEntity.SetGlobalFrame(matrixFrame, true);
					gameEntity.SetVisibilityExcludeParents(visibilityExcludeParents);
					gameEntity.SetCustomClipPlane(Vec3.Zero, Vec3.Zero, true);
					if (this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown)
					{
						Vec3 vec2 = new Vec3(-this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec2 = matrixFrame.TransformToParent(vec2);
						Vec3 vec3 = new Vec3(this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec3 = matrixFrame.TransformToParent(vec3);
						Vec3 vec4 = new Vec3(-this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec4 = matrixFrame.TransformToParent(vec4);
						Vec3 vec5 = new Vec3(this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec5 = matrixFrame.TransformToParent(vec5);
						this._quadVerticesCCWCached[0] = vec2;
						this._quadVerticesCCWCached[1] = vec3;
						this._quadVerticesCCWCached[2] = vec5;
						this._quadVerticesCCWCached[3] = vec4;
						this.ArrangePlankPhysicsWithClipPlanes(this._quadVerticesCCWCached, globalFrame, globalFrame2);
					}
				}
				for (int j = this._numberOfPlanksNeeded; j < this._previousNumberOfPlanksNeeded; j++)
				{
					this._planks[j].SetVisibilityExcludeParents(false);
				}
				if ((this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeConnected || this._state == ShipAttachmentMachine.ShipAttachment.ShipAttachmentState.BridgeThrown) && this._numberOfPlanksNeeded > 0)
				{
					MatrixFrame globalFrame3 = this._planks[this._numberOfPlanksNeeded - 1].GetGlobalFrame();
					Vec3 v = globalFrame3.origin + globalFrame3.rotation.f * this._plankVerticalSize;
					MatrixFrame identity5 = MatrixFrame.Identity;
					identity5.rotation.u = globalFrame3.rotation.u;
					identity5.rotation.u.Normalize();
					identity5.rotation.s = Vec3.CrossProduct(globalFrame3.rotation.f, identity5.rotation.u);
					identity5.rotation.s.Normalize();
					identity5.rotation.f = Vec3.CrossProduct(identity5.rotation.u, identity5.rotation.s);
					identity5.rotation.f.Normalize();
					for (int k = 0; k < this._sourceSafetyPlanks.Count; k++)
					{
						GameEntity gameEntity2 = this._sourceSafetyPlanks[k];
						gameEntity2.SetVisibilityExcludeParents(false);
						MatrixFrame identity6 = MatrixFrame.Identity;
						identity6.origin = v + identity5.rotation.f * this._plankVerticalSize * (float)k;
						identity6.rotation = identity5.rotation;
						gameEntity2.SetGlobalFrame(identity6, true);
						gameEntity2.SetCustomClipPlane(origin, globalFrame.rotation.f, true);
						Vec3 vec6 = new Vec3(-this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec6 = identity6.TransformToParent(vec6);
						Vec3 vec7 = new Vec3(this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec7 = identity6.TransformToParent(vec7);
						Vec3 vec8 = new Vec3(-this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec8 = identity6.TransformToParent(vec8);
						Vec3 vec9 = new Vec3(this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec9 = identity6.TransformToParent(vec9);
						this._quadVerticesCCWCached[0] = vec6;
						this._quadVerticesCCWCached[1] = vec7;
						this._quadVerticesCCWCached[2] = vec9;
						this._quadVerticesCCWCached[3] = vec8;
						this.ArrangePlankPhysicsWithClipPlanes(this._quadVerticesCCWCached, globalFrame, globalFrame2);
					}
					MatrixFrame globalFrame4 = this._planks[0].GetGlobalFrame();
					for (int l = 0; l < this._targetSafetyPlanks.Count; l++)
					{
						GameEntity gameEntity3 = this._targetSafetyPlanks[l];
						gameEntity3.SetVisibilityExcludeParents(false);
						MatrixFrame identity7 = MatrixFrame.Identity;
						identity7.origin = globalFrame4.origin - globalFrame4.rotation.f * this._plankVerticalSize * (float)(l + 1);
						identity7.rotation = globalFrame4.rotation;
						gameEntity3.SetGlobalFrame(identity7, true);
						gameEntity3.SetCustomClipPlane(origin2, globalFrame2.rotation.f, true);
						Vec3 vec10 = new Vec3(-this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec10 = identity7.TransformToParent(vec10);
						Vec3 vec11 = new Vec3(this._plankHorizontalSize * 0.5f, -0.2f, 0f, -1f);
						vec11 = identity7.TransformToParent(vec11);
						Vec3 vec12 = new Vec3(-this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec12 = identity7.TransformToParent(vec12);
						Vec3 vec13 = new Vec3(this._plankHorizontalSize * 0.5f, 0.2f + this._plankVerticalSize, 0f, -1f);
						vec13 = identity7.TransformToParent(vec13);
						this.ArrangePlankPhysicsWithClipPlanes(new Vec3[]
						{
							vec10,
							vec11,
							vec13,
							vec12
						}, globalFrame, globalFrame2);
					}
				}
				int num9 = 0;
				while (num9 < 3 && num9 < this._planks.Count)
				{
					this._planks[num9].SetCustomClipPlane(origin2, globalFrame2.rotation.f, true);
					num9++;
				}
				for (int m = 0; m < 3; m++)
				{
					int num10 = this._numberOfPlanksNeeded - 1 - m;
					if (num10 >= 0)
					{
						this._planks[num10].SetCustomClipPlane(origin, globalFrame.rotation.f, true);
					}
				}
				foreach (ShipAttachmentMachine.ShipAttachment.RopeSegment ropeSegment in this._ropes)
				{
					Vec3 v2 = ropeSegment.SideStartShift * identity.rotation.s * this._plankHorizontalSize;
					Vec3 v3 = ropeSegment.SideEndShift * identity.rotation.s * this._plankHorizontalSize;
					int startSegmentIndex = ropeSegment.StartSegmentIndex;
					int num11 = Math.Min(ropeSegment.EndSegmentIndex, this._numberOfPlanksNeeded - 1);
					if (startSegmentIndex >= num11)
					{
						ropeSegment.ParentEntity.SetVisibilityExcludeParents(false);
					}
					else
					{
						MatrixFrame globalFrame5 = ropeSegment.RopeStart.GetGlobalFrame();
						globalFrame5.origin = this._planks[startSegmentIndex].GetGlobalFrame().origin + v2;
						ropeSegment.RopeStart.SetGlobalFrame(globalFrame5, true);
						MatrixFrame globalFrame6 = ropeSegment.RopeEnd.GetGlobalFrame();
						globalFrame6.origin = this._planks[num11].GetGlobalFrame().origin + v3;
						ropeSegment.RopeEnd.SetGlobalFrame(globalFrame6, true);
						ropeSegment.ParentEntity.SetVisibilityExcludeParents(true);
					}
				}
				if (this._currentFramePlankPhysicsIndexCount > 0)
				{
					this.TransformCurrentFramePlankPhysicsVerticesToPhysicsEntityLocal(this.AttachmentSource.PlankBridgePhysicsEntity.GlobalPosition);
				}
			}

			// Token: 0x06001C48 RID: 7240 RVA: 0x000C11A8 File Offset: 0x000BF3A8
			private void ArrangePlanks()
			{
				if (this._currentFramePlankPhysicsIndexCount > 0)
				{
					this.AttachmentSource.PlankBridgePhysicsEntity.ReplacePhysicsBodyWithQuadPhysicsBody(this._currentFramePlankPhysicsVerticesPinnedPointer, this._currentFramePlankPhysicsVertexCount, this._woodPhysicsMaterialCached, BodyFlags.TwoSided | BodyFlags.Moveable | BodyFlags.HasSteps | BodyFlags.AgentOnly, this._currentFramePlankPhysicsIndicesPinnedPointer, this._currentFramePlankPhysicsIndexCount, false);
					BodyFlags physicsDescBodyFlag = this.AttachmentSource.PlankBridgePhysicsEntity.PhysicsDescBodyFlag;
					if (physicsDescBodyFlag.HasAnyFlag(BodyFlags.Disabled))
					{
						this.AttachmentSource.PlankBridgePhysicsEntity.SetBodyFlags(physicsDescBodyFlag & ~BodyFlags.Disabled);
						return;
					}
				}
				else
				{
					BodyFlags physicsDescBodyFlag2 = this.AttachmentSource.PlankBridgePhysicsEntity.PhysicsDescBodyFlag;
					if (!physicsDescBodyFlag2.HasAnyFlag(BodyFlags.Disabled))
					{
						this.AttachmentSource.PlankBridgePhysicsEntity.SetBodyFlags(physicsDescBodyFlag2 | BodyFlags.Disabled);
					}
				}
			}

			// Token: 0x06001C49 RID: 7241 RVA: 0x000C1250 File Offset: 0x000BF450
			public Vec3 GetLaunchProjectileCurrentGlobalPosition(float time)
			{
				return this._launchFlightData.SourceGlobalPosition + this._launchFlightData.GlobalVelocity * time + 0.5f * MBGlobals.GravitationalAcceleration * time * time;
			}

			// Token: 0x06001C4A RID: 7242 RVA: 0x000C12A0 File Offset: 0x000BF4A0
			private static ValueTuple<Vec3, float> CalculateInitialVelocityAndTime(Vec3 initialPosition, Vec3 destination, float verticalLaunchAngleDegree)
			{
				float num = destination.x - initialPosition.x;
				float num2 = destination.y - initialPosition.y;
				float deltaZ = destination.z - initialPosition.z;
				float num3 = verticalLaunchAngleDegree * 3.1415927f / 180f;
				float num4 = (float)Math.Sqrt((double)(num * num + num2 * num2));
				float num5 = ShipAttachmentMachine.ShipAttachment.CalculateInitialVelocityMagnitude(num4, deltaZ, num3);
				float num6 = (float)Math.Atan2((double)num2, (double)num);
				float x = num5 * (float)Math.Cos((double)num3) * (float)Math.Cos((double)num6);
				float y = num5 * (float)Math.Cos((double)num3) * (float)Math.Sin((double)num6);
				float z = num5 * (float)Math.Sin((double)num3);
				Vec3 item = new Vec3(x, y, z, -1f);
				float item2 = num4 / (num5 * (float)Math.Cos((double)num3));
				return new ValueTuple<Vec3, float>(item, item2);
			}

			// Token: 0x06001C4B RID: 7243 RVA: 0x000C1370 File Offset: 0x000BF570
			private static float CalculateLaunchAngleDegree(Vec3 initialPosition, Vec3 targetPosition, float launchSpeed)
			{
				Vec3 vec = targetPosition - initialPosition;
				float num = launchSpeed * launchSpeed;
				float length = vec.AsVec2.Length;
				float z = vec.z;
				float num2 = num * num;
				float num3 = 9.806f * (9.806f * length * length + 2f * z * num);
				if (num2 >= num3)
				{
					float num4 = MathF.Sqrt(num2 - num3);
					return MathF.Atan((num - num4) / (9.806f * length)) * 180f / 3.1415927f;
				}
				return float.MinValue;
			}

			// Token: 0x06001C4C RID: 7244 RVA: 0x000C13F8 File Offset: 0x000BF5F8
			private static float CalculateInitialVelocityMagnitude(float distanceXY, float deltaZ, float thetaZ)
			{
				float num = (float)Math.Tan((double)thetaZ);
				float num2 = (float)Math.Cos((double)thetaZ);
				double num3 = (double)(9.806f * distanceXY * distanceXY);
				float num4 = 2f * num2 * num2 * (distanceXY * num - deltaZ);
				return (float)Math.Sqrt(num3 / (double)num4);
			}

			// Token: 0x06001C4D RID: 7245 RVA: 0x000C143C File Offset: 0x000BF63C
			private static float CalculateDifferenceVectorAngle(in Vec3 initialPosition, in Vec3 destination)
			{
				Vec3 vec = destination - initialPosition;
				float length = vec.AsVec2.Length;
				return (float)Math.Atan2((double)vec.z, (double)length) * 57.295776f;
			}

			// Token: 0x04001051 RID: 4177
			private const string NavMeshHolderTag = "navmesh_holder";

			// Token: 0x04001052 RID: 4178
			private const string HookImpactWater = "event:/mission/movement/vessel/hook_impact_fail_water_splash";

			// Token: 0x04001053 RID: 4179
			private const string HookImpactAttachSuccess = "event:/mission/movement/vessel/hook_impact_attach";

			// Token: 0x04001054 RID: 4180
			private const string HookImpactAttachFail = "event:/mission/movement/vessel/hook_impact_fail_to_attach";

			// Token: 0x04001055 RID: 4181
			private const string HookThrowingSoundEvent = "event:/mission/movement/vessel/hook_throw";

			// Token: 0x04001056 RID: 4182
			private const string BridgeThrownSoundEvent = "event:/mission/movement/vessel/bridge_connect";

			// Token: 0x04001057 RID: 4183
			private const string BridgeBrokenSoundEvent = "event:/mission/movement/vessel/bridge_fall";

			// Token: 0x04001058 RID: 4184
			private const string HookBeforeAttachmentSoundEvent = "event:/mission/movement/vessel/hook_attach_point_snap";

			// Token: 0x04001059 RID: 4185
			private const float ForwardRotationLimitAngleCos = 0.17364818f;

			// Token: 0x0400105A RID: 4186
			private const float RopesPullingInteractionDistanceSquared = 2500f;

			// Token: 0x0400105B RID: 4187
			private const float BridgeConnectedInteractionDistanceSquared = 100f;

			// Token: 0x0400105C RID: 4188
			private const float BridgeConnectedAngleCosLimit = 0.18f;

			// Token: 0x0400105D RID: 4189
			private const int BridgeCurveLinearSampleCount = 16;

			// Token: 0x0400105E RID: 4190
			private const int MaximumPlankCount = 80;

			// Token: 0x0400105F RID: 4191
			private static readonly Comparer<KeyValuePair<float, Vec3>> _cacheCompareDelegate = Comparer<KeyValuePair<float, Vec3>>.Create((KeyValuePair<float, Vec3> x, KeyValuePair<float, Vec3> y) => x.Key.CompareTo(y.Key));

			// Token: 0x04001066 RID: 4198
			private bool _attachmentInitializedByPlayer;

			// Token: 0x04001067 RID: 4199
			private static List<string> _shipConnectionPlankVariations = new List<string>
			{
				"ship_connection_plank_no_physics_a",
				"ship_connection_plank_no_physics_b",
				"ship_connection_plank_no_physics_c",
				"ship_connection_plank_no_physics_d"
			};

			// Token: 0x04001068 RID: 4200
			private static List<string> _ropeClothFragmentPrefabList = new List<string>
			{
				"cloth_fragment_a",
				"cloth_fragment_b",
				"cloth_fragment_c",
				"cloth_fragment_g",
				"cloth_fragment_i",
				"cloth_fragment_d"
			};

			// Token: 0x04001069 RID: 4201
			private float _shipBetweenAttachmentsCheckTimer;

			// Token: 0x0400106A RID: 4202
			private MissionTimer _ropesPullingTimer;

			// Token: 0x0400106B RID: 4203
			private GameEntity _bridge;

			// Token: 0x0400106C RID: 4204
			private GameEntity _navMeshBridge;

			// Token: 0x0400106D RID: 4205
			private GameEntity _navMeshBridgeNavMeshHolder;

			// Token: 0x0400106E RID: 4206
			private ShipAttachmentMachine.ShipBridgeNavmeshHolder _shipBridgeNavmeshHolder;

			// Token: 0x0400106F RID: 4207
			private int _bridgeNavmeshId;

			// Token: 0x04001070 RID: 4208
			private List<GameEntity> _planks = new List<GameEntity>();

			// Token: 0x04001071 RID: 4209
			private List<GameEntity> _targetSafetyPlanks = new List<GameEntity>();

			// Token: 0x04001072 RID: 4210
			private List<GameEntity> _sourceSafetyPlanks = new List<GameEntity>();

			// Token: 0x04001073 RID: 4211
			private KeyValuePair<float, Vec3>[] _bridgeCurveLinearAccessCache = new KeyValuePair<float, Vec3>[16];

			// Token: 0x04001074 RID: 4212
			private int _previousNumberOfPlanksNeeded = 80;

			// Token: 0x04001075 RID: 4213
			private int _numberOfPlanksNeeded = 80;

			// Token: 0x04001076 RID: 4214
			private List<ShipAttachmentMachine.ShipAttachment.RopeSegment> _ropes = new List<ShipAttachmentMachine.ShipAttachment.RopeSegment>();

			// Token: 0x04001077 RID: 4215
			private ShipAttachmentMachine.ShipAttachment.BridgeFlightData _bridgeFlightData;

			// Token: 0x04001078 RID: 4216
			private bool _isNavmeshBridgeDisabled;

			// Token: 0x04001079 RID: 4217
			private float _plankVerticalSize;

			// Token: 0x0400107A RID: 4218
			private float _plankHorizontalSize;

			// Token: 0x0400107B RID: 4219
			private ShipAttachmentMachine.ShipAttachment.ShipAttachmentState _state;

			// Token: 0x0400107C RID: 4220
			private PhysicsMaterial _woodPhysicsMaterialCached;

			// Token: 0x0400107D RID: 4221
			private PhysicsMaterial _defaultPhysicsMaterialCached;

			// Token: 0x0400107E RID: 4222
			private Vec3[] _sideBarrierQuadsCached = new Vec3[4];

			// Token: 0x0400107F RID: 4223
			private UIntPtr _sideBarriersQuadPinnedPointer = UIntPtr.Zero;

			// Token: 0x04001080 RID: 4224
			private GCHandle _sideBarriersQuadPinnedGCHandler;

			// Token: 0x04001081 RID: 4225
			private UIntPtr _sideBarriersIndicesPinnedPointer = UIntPtr.Zero;

			// Token: 0x04001082 RID: 4226
			private GCHandle _sideBarriersIndicesPinnedGCHandler;

			// Token: 0x04001083 RID: 4227
			private int[] _sideBarrierIndicesCached = new int[6];

			// Token: 0x04001084 RID: 4228
			private Vec3[] _vFoldQuadsCached = new Vec3[4];

			// Token: 0x04001085 RID: 4229
			private UIntPtr _vFoldQuadPinnedPointer = UIntPtr.Zero;

			// Token: 0x04001086 RID: 4230
			private GCHandle _vFoldQuadPinnedGCHandler;

			// Token: 0x04001087 RID: 4231
			private UIntPtr _vFoldIndicesPinnedPointer = UIntPtr.Zero;

			// Token: 0x04001088 RID: 4232
			private GCHandle _vFoldIndicesPinnedGCHandler;

			// Token: 0x04001089 RID: 4233
			private int[] _vFoldQuadsIndicesCached = new int[6];

			// Token: 0x0400108A RID: 4234
			private int[] _alreadyAddedVertexDataForPhysicsClipPlaneIntersection = new int[4];

			// Token: 0x0400108B RID: 4235
			private Vec3[] _registeredVerticesAfterPhysicsClipPlaneIntersection = new Vec3[5];

			// Token: 0x0400108C RID: 4236
			private Vec3[] _quadVerticesCCWCached = new Vec3[4];

			// Token: 0x0400108D RID: 4237
			private Vec3[] _currentFramePlankPhysicsVertices = new Vec3[200];

			// Token: 0x0400108E RID: 4238
			private UIntPtr _currentFramePlankPhysicsVerticesPinnedPointer = UIntPtr.Zero;

			// Token: 0x0400108F RID: 4239
			private GCHandle _currentFramePlankPhysicsVerticesPinnedGCHandler;

			// Token: 0x04001090 RID: 4240
			private int _currentFramePlankPhysicsVertexCount;

			// Token: 0x04001091 RID: 4241
			private int[] _currentFramePlankPhysicsIndices = new int[300];

			// Token: 0x04001092 RID: 4242
			private int _currentFramePlankPhysicsIndexCount;

			// Token: 0x04001093 RID: 4243
			private UIntPtr _currentFramePlankPhysicsIndicesPinnedPointer = UIntPtr.Zero;

			// Token: 0x04001094 RID: 4244
			private GCHandle _currentFramePlankPhysicsIndicesPinnedGCHandler;

			// Token: 0x04001095 RID: 4245
			private bool _faceSwapSideOneDone = true;

			// Token: 0x04001096 RID: 4246
			private bool _faceSwapSideTwoDone = true;

			// Token: 0x04001097 RID: 4247
			private bool _bridgeCreated;

			// Token: 0x04001098 RID: 4248
			private bool _hookAttachSoundAlreadyTriggered;

			// Token: 0x04001099 RID: 4249
			private Timer _bridgeSwapTimer;

			// Token: 0x0400109A RID: 4250
			private float _ropeThrownTimer;

			// Token: 0x0400109B RID: 4251
			private MatrixFrame _hookGlobalFrame;

			// Token: 0x0400109C RID: 4252
			private ShipAttachmentMachine.ShipAttachment.FlightData _launchFlightData;

			// Token: 0x0400109D RID: 4253
			private bool _currentRopeLengthFirstReachedFinalValue = true;

			// Token: 0x0400109E RID: 4254
			private float _currentRopeLength;

			// Token: 0x020002C8 RID: 712
			public struct FlightData
			{
				// Token: 0x06001E8A RID: 7818 RVA: 0x000C446C File Offset: 0x000C266C
				public FlightData(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition, in Vec3 globalVelocity, float angleDegree, float time)
				{
					this.SourceGlobalPosition = sourceGlobalPosition;
					this.TargetGlobalPosition = targetGlobalPosition;
					this.GlobalVelocity = globalVelocity;
					this.AngleDegree = angleDegree;
					this.Time = time;
					this.GlobalPositionError = Vec3.Zero;
					this.IsUnderWater = false;
				}

				// Token: 0x040012B2 RID: 4786
				public Vec3 SourceGlobalPosition;

				// Token: 0x040012B3 RID: 4787
				public Vec3 TargetGlobalPosition;

				// Token: 0x040012B4 RID: 4788
				public Vec3 GlobalPositionError;

				// Token: 0x040012B5 RID: 4789
				public Vec3 GlobalVelocity;

				// Token: 0x040012B6 RID: 4790
				public float AngleDegree;

				// Token: 0x040012B7 RID: 4791
				public float Time;

				// Token: 0x040012B8 RID: 4792
				public bool IsUnderWater;
			}

			// Token: 0x020002C9 RID: 713
			internal struct BridgeFlightData
			{
				// Token: 0x040012B9 RID: 4793
				internal float DtSinceFlightStart;

				// Token: 0x040012BA RID: 4794
				internal float CurveLerpVelocity;

				// Token: 0x040012BB RID: 4795
				internal float CurveLerpValue;

				// Token: 0x040012BC RID: 4796
				internal float ThrowFinishValue;

				// Token: 0x040012BD RID: 4797
				internal float CurrentFrameTotalLightTime;

				// Token: 0x040012BE RID: 4798
				internal Vec3 CurrentFrameInitialVelocity;
			}

			// Token: 0x020002CA RID: 714
			internal struct RopeSegment
			{
				// Token: 0x040012BF RID: 4799
				internal GameEntity ParentEntity;

				// Token: 0x040012C0 RID: 4800
				internal GameEntity RopeStart;

				// Token: 0x040012C1 RID: 4801
				internal GameEntity RopeEnd;

				// Token: 0x040012C2 RID: 4802
				internal int StartSegmentIndex;

				// Token: 0x040012C3 RID: 4803
				internal int EndSegmentIndex;

				// Token: 0x040012C4 RID: 4804
				internal float SideStartShift;

				// Token: 0x040012C5 RID: 4805
				internal float SideEndShift;
			}

			// Token: 0x020002CB RID: 715
			public enum ShipAttachmentState
			{
				// Token: 0x040012C7 RID: 4807
				RopeThrown,
				// Token: 0x040012C8 RID: 4808
				RopesPulling,
				// Token: 0x040012C9 RID: 4809
				BridgeThrown,
				// Token: 0x040012CA RID: 4810
				BridgeConnected,
				// Token: 0x040012CB RID: 4811
				BrokenAndWaitingForRemoval,
				// Token: 0x040012CC RID: 4812
				RopeFailedAndReloading
			}
		}
	}
}
