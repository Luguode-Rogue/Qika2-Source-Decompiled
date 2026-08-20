using System;
using System.Linq;
using System.Runtime.InteropServices;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000C3 RID: 195
	[ScriptComponentParams("ship_visual_only", "")]
	public class NavalPhysics : ScriptComponentBehavior
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x00071CDE File Offset: 0x0006FEDE
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x00071CE6 File Offset: 0x0006FEE6
		public bool IsInitialized { get; private set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x00071CEF File Offset: 0x0006FEEF
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x00071CF7 File Offset: 0x0006FEF7
		public Vec3 PhysicsBoundingBoxWithChildrenSize { get; private set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x00071D00 File Offset: 0x0006FF00
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x00071D08 File Offset: 0x0006FF08
		public Vec3 PhysicsBoundingBoxSizeWithoutChildren { get; private set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00071D11 File Offset: 0x0006FF11
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00071D19 File Offset: 0x0006FF19
		public BoundingBox PhysicsBoundingBoxWithChildren { get; private set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00071D22 File Offset: 0x0006FF22
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x00071D2A File Offset: 0x0006FF2A
		public BoundingBox PhysicsBoundingBoxWithoutChildren { get; private set; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00071D33 File Offset: 0x0006FF33
		public float Mass
		{
			get
			{
				return this._cachedMass;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x00071D3C File Offset: 0x0006FF3C
		public Vec3 LocalCenterOfMass
		{
			get
			{
				return base.GameEntity.CenterOfMass;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x00071D57 File Offset: 0x0006FF57
		public Vec3 MassSpaceInertia
		{
			get
			{
				return base.GameEntity.GetMassSpaceInertia();
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x00071D64 File Offset: 0x0006FF64
		public ref readonly NavalPhysics.NavalPhysicsParameters PhysicsParameters
		{
			get
			{
				return ref this._physicsParameters;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00071D6C File Offset: 0x0006FF6C
		// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x00071D74 File Offset: 0x0006FF74
		public NavalPhysics.SinkingState NavalSinkingState { get; private set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x00071D7D File Offset: 0x0006FF7D
		private float StabilitySubmergedVolume
		{
			get
			{
				return this.Mass / (NavalPhysics.GetWaterDensity() * this._physicsParameters.FloatingForceMultiplier);
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x00071D97 File Offset: 0x0006FF97
		public float FloatingForceMultiplierWhenDamaged
		{
			get
			{
				return this.StabilitySubmergedVolume / (this._totalFloaterVolumeCached * this._physicsParameters.MaximumSubmergedVolumeRatio);
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00071DB2 File Offset: 0x0006FFB2
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x00071DBA File Offset: 0x0006FFBA
		public float StabilitySubmergedHeightOfShip { get; private set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00071DC3 File Offset: 0x0006FFC3
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x00071DCB File Offset: 0x0006FFCB
		public float LastSubmergedHeightFactorForActuators { get; private set; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00071DD4 File Offset: 0x0006FFD4
		// (set) Token: 0x06000EBC RID: 3772 RVA: 0x00071DDC File Offset: 0x0006FFDC
		public LinearFrictionTerm LinearDragTerm { get; private set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00071DE5 File Offset: 0x0006FFE5
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x00071DED File Offset: 0x0006FFED
		public LinearFrictionTerm LinearDampingTerm { get; private set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00071DF6 File Offset: 0x0006FFF6
		public float MinFloaterEntitialBottomPos
		{
			get
			{
				return this._minFloaterEntitialBottomPos;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00071DFE File Offset: 0x0006FFFE
		public float MaxFloaterEntitialTopPos
		{
			get
			{
				return this._maxFloaterEntitialTopPos;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00071E06 File Offset: 0x00070006
		public float AngularDragYSideComponentTerm
		{
			get
			{
				return this._angularDragYSideComponentTerm;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00071E0E File Offset: 0x0007000E
		// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x00071E16 File Offset: 0x00070016
		public LinearFrictionTerm ConstantLinearDampingTerm { get; private set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00071E1F File Offset: 0x0007001F
		public float AngularDampingYSideComponentTerm
		{
			get
			{
				return this._angularDampingYSideComponentTerm;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00071E27 File Offset: 0x00070027
		public Vec3 LinearVelocity
		{
			get
			{
				return base.GameEntity.GetLinearVelocity();
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00071E34 File Offset: 0x00070034
		public Vec3 AngularVelocity
		{
			get
			{
				return base.GameEntity.GetAngularVelocity();
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00071E41 File Offset: 0x00070041
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x00071E49 File Offset: 0x00070049
		public bool IsAnchored { get; private set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x00071E52 File Offset: 0x00070052
		public MatrixFrame AnchorGlobalFrame
		{
			get
			{
				return this._anchorGlobalFrame;
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00071E84 File Offset: 0x00070084
		protected override void OnEditorInit()
		{
			this._ownScene = base.GameEntity.Scene;
			if (this._ownScene.GetEnginePhysicsEnabled())
			{
				if (!this.IsInitialized && !base.GameEntity.HasScriptOfType<MissionShip>())
				{
					this.OnInit();
					return;
				}
			}
			else
			{
				this.IsInitialized = false;
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00071ED8 File Offset: 0x000700D8
		protected override void OnInit()
		{
			if (!this.IsInitialized && base.GameEntity.GetFirstScriptOfType<MissionShip>() == null)
			{
				this.StabilitySubmergedHeightOfShip = 0f;
				this._weightedAgentsPosition = Vec3.Zero;
				this._totalMass = 0f;
				this._committedWeightedAgentsPosition = Vec3.Zero;
				this._committedTotalMass = 0f;
				CustomNavalPhysicsParameters customNavalPhysicsParameters = base.GameEntity.GetFirstScriptOfType<CustomNavalPhysicsParameters>() ?? new CustomNavalPhysicsParameters();
				ShipVisual firstScriptOfType = base.GameEntity.GetFirstScriptOfType<ShipVisual>();
				if (firstScriptOfType != null)
				{
					customNavalPhysicsParameters.FloatingForceMultiplier = firstScriptOfType.FloatingForceMultiplier;
					customNavalPhysicsParameters.BehaveLikeShip = true;
				}
				ShipPhysicsReference basePhysicsRef = customNavalPhysicsParameters.BehaveLikeShip ? ShipPhysicsReference.Default : ShipPhysicsReference.DefaultDebris;
				NavalPhysics.NavalPhysicsParameters physicsParameters = new NavalPhysics.NavalPhysicsParameters
				{
					OverrideMass = 0f,
					MassMultiplier = 1f,
					MomentOfInertiaMultiplier = Vec3.One,
					FloatingForceMultiplier = customNavalPhysicsParameters.FloatingForceMultiplier,
					LinearFrictionMultiplier = new LinearFrictionTerm(customNavalPhysicsParameters.LinearFrictionMultiplierRight, customNavalPhysicsParameters.LinearFrictionMultiplierLeft, customNavalPhysicsParameters.LinearFrictionMultiplierForward, customNavalPhysicsParameters.LinearFrictionMultiplierBackward, customNavalPhysicsParameters.LinearFrictionMultiplierUp, customNavalPhysicsParameters.LinearFrictionMultiplierDown),
					AngularFrictionMultiplier = customNavalPhysicsParameters.AngularFrictionMultiplier,
					MaximumSubmergedVolumeRatio = 0.7f,
					ForwardDragMultiplier = 1f,
					TorqueMultiplierOfLateralBuoyantForces = 1f,
					TorqueMultiplierOfVerticalBuoyantForces = Vec3.One,
					UpSideDownFrictionMultiplier = 1f,
					MaxLinearSpeedForLateralDragCenterShift = 1E+09f,
					MaxLateralDragShift = 0f,
					LateralDragShiftCriticalAngle = 1f,
					StepAgentWeightMultiplier = 1f,
					MakeAgentsStepToEntityEvenUnderWater = false
				};
				this.Initialize(physicsParameters, basePhysicsRef);
			}
			this._ownScene = base.GameEntity.Scene;
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00072098 File Offset: 0x00070298
		protected override void OnPreInit()
		{
			WeakGameEntity firstChildEntityWithTag = base.GameEntity.GetFirstChildEntityWithTag("batched_physics_entity");
			if (firstChildEntityWithTag != WeakGameEntity.Invalid)
			{
				firstChildEntityWithTag.CreateVariableRatePhysics(true);
			}
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				if (weakGameEntity != firstChildEntityWithTag)
				{
					weakGameEntity.CreateVariableRatePhysics(true);
				}
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00072120 File Offset: 0x00070320
		protected override void OnRemoved(int removeReason)
		{
			if (this._floaterVolumeDataPinnedPointer != UIntPtr.Zero)
			{
				this._floaterVolumeDataPinnedGCHandler.Free();
				this._floaterVolumeDataPinnedPointer = UIntPtr.Zero;
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0007214C File Offset: 0x0007034C
		public void Initialize(NavalPhysics.NavalPhysicsParameters physicsParameters, ShipPhysicsReference basePhysicsRef)
		{
			this._shipForceRecord = ShipForceRecord.None();
			this._continuousDriftForceData.Initialize();
			base.GameEntity.Scene.SetOnCollisionFilterCallbackActive(true);
			this.UpdateShipPhysics(physicsParameters, basePhysicsRef);
			this.LoadFloaterVolumes();
			this.PreComputeAngularDragTerms(out this.AngularDampingTerm, out this.AngularDragTerm, out this._angularDampingYSideComponentTerm, out this._angularDragYSideComponentTerm);
			if (!physicsParameters.MakeAgentsStepToEntityEvenUnderWater)
			{
				base.GameEntity.AddBodyFlags((BodyFlags)3221225472U, true);
			}
			base.GameEntity.Scene.SetFixedTickCallbackActive(true);
			this.IsInitialized = true;
			this.IsAnchored = false;
			this._anchorGlobalFrame = MatrixFrame.Zero;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000721F8 File Offset: 0x000703F8
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickParallel | ScriptComponentBehavior.TickRequirement.FixedTick | ScriptComponentBehavior.TickRequirement.FixedParallelTick;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x000721FC File Offset: 0x000703FC
		protected override void OnSaveAsPrefab()
		{
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000721FE File Offset: 0x000703FE
		public static float GetAirDensity()
		{
			return GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity();
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0007220F File Offset: 0x0007040F
		public static float GetWaterDensity()
		{
			return GameModels.Instance.ShipPhysicsParametersModel.GetWaterDensity();
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00072220 File Offset: 0x00070420
		public void CheckPrefab()
		{
			float waterDensity = NavalPhysics.GetWaterDensity();
			float num = base.GameEntity.Mass * 9.806f * 1.01f;
			float num2 = this._totalFloaterVolumeCached * waterDensity * 9.806f * this._physicsParameters.FloatingForceMultiplier;
			if (num2 <= num)
			{
				base.GameEntity.GetFirstScriptOfType<MissionShip>();
			}
			float num3 = num2 * this.FloatingForceMultiplierWhenDamaged;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00072285 File Offset: 0x00070485
		public void OnShipObjectUpdated(NavalPhysics.NavalPhysicsParameters physicsParameters, ShipPhysicsReference basePhysicsRef)
		{
			this.UpdateShipPhysics(physicsParameters, basePhysicsRef);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0007228F File Offset: 0x0007048F
		public void SetShipForceRecord(in ShipForceRecord record)
		{
			this._shipForceRecord = record;
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0007229D File Offset: 0x0007049D
		public void SetContinuousDriftSpeed(float driftSpeed)
		{
			this._continuousDriftForceData.DriftSpeed = driftSpeed;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000722AC File Offset: 0x000704AC
		public void SetAnchor(bool isAnchored, bool anchorInPlace = false, float forceMultiplier = 1f)
		{
			this.IsAnchored = isAnchored;
			if (this.IsAnchored)
			{
				if (this._anchorGlobalFrame.IsZero || anchorInPlace)
				{
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					Vec2 asVec = globalFrame.origin.AsVec2;
					Vec2 vec = globalFrame.rotation.f.AsVec2.Normalized();
					this.SetAnchorFrame(asVec, vec, forceMultiplier);
					return;
				}
			}
			else
			{
				this._anchorGlobalFrame = MatrixFrame.Zero;
				this._anchorForceMultiplier = 1f;
			}
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00072330 File Offset: 0x00070530
		public void SetAnchorFrame(in Vec2 position, in Vec2 direction, float forceMultiplier = 1f)
		{
			float waterLevelAtPosition = base.GameEntity.Scene.GetWaterLevelAtPosition(position, true, false);
			Vec2 vec = position;
			this._anchorGlobalFrame.origin = vec.ToVec3(waterLevelAtPosition);
			vec = direction;
			this._anchorGlobalFrame.rotation.f = vec.ToVec3(0f);
			this._anchorGlobalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			this._anchorForceMultiplier = forceMultiplier;
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x000723B0 File Offset: 0x000705B0
		protected override void OnParallelFixedTick(float fixedDt)
		{
			if (!base.GameEntity.HasDynamicRigidBodyAndActiveSimulation())
			{
				return;
			}
			base.GameEntity.GetBodyWorldTransform();
			Vec3 linearVelocity;
			Vec3 angularVelocity;
			Vec3 massSpaceInertia;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				linearVelocity = this.LinearVelocity;
				angularVelocity = this.AngularVelocity;
				massSpaceInertia = this.MassSpaceInertia;
			}
			if (this.IsAnchored)
			{
				float waterLevelAtPosition = base.GameEntity.Scene.GetWaterLevelAtPosition(this._anchorGlobalFrame.origin.AsVec2, true, false);
				this._anchorGlobalFrame.origin.z = waterLevelAtPosition;
			}
			this.UpdateFloaterVolumeData();
			this.TickFloaterDurabilities(fixedDt);
			this.FillWaterHeightQueryResultsIterative();
			this.ComputeBuoyancyForces(fixedDt, linearVelocity, angularVelocity);
			this.ComputeDragForces(fixedDt, linearVelocity, angularVelocity, massSpaceInertia);
			this.ComputeContinuousDriftForce(fixedDt);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00072490 File Offset: 0x00070690
		protected override void OnFixedTick(float fixedDt)
		{
			if (!base.GameEntity.HasDynamicRigidBodyAndActiveSimulation())
			{
				return;
			}
			this.LastSubmergedHeightFactorForActuators = this._buoyancyComputationResult.SubmergedHeightFactor;
			Vec3 vec = MBGlobals.GravitationalAcceleration * this.Mass;
			this.ApplyForceToDynamicBody(vec, GameEntityPhysicsExtensions.ForceMode.Force);
			this.ApplyAgentForces();
			this.ApplyBuoyancyForces();
			this.ApplyDragForces();
			this.ApplyActuatorForces();
			this.ApplyAnchorForces();
			this.ApplyContinuousDriftForce();
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x000724FC File Offset: 0x000706FC
		protected override void OnEditorTick(float dt)
		{
			if (base.GameEntity.Scene.GetEnginePhysicsEnabled())
			{
				if (!this.IsInitialized && !base.GameEntity.HasScriptOfType<MissionShip>())
				{
					this.OnInit();
					return;
				}
			}
			else
			{
				this.IsInitialized = false;
			}
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x00072544 File Offset: 0x00070744
		public void ApplyGlobalForceAtLocalPos(in Vec3 localPos, in Vec3 globalForceVec, GameEntityPhysicsExtensions.ForceMode forceMode = GameEntityPhysicsExtensions.ForceMode.Force)
		{
			base.GameEntity.ApplyGlobalForceAtLocalPosToDynamicBody(localPos, globalForceVec, forceMode);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0007255E File Offset: 0x0007075E
		public void ApplyLocalForceAtLocalPos(in Vec3 localPos, in Vec3 localForceVec, GameEntityPhysicsExtensions.ForceMode forceMode = GameEntityPhysicsExtensions.ForceMode.Force)
		{
			base.GameEntity.ApplyLocalForceAtLocalPosToDynamicBody(localPos, localForceVec, forceMode);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00072578 File Offset: 0x00070778
		public void ApplyForceToDynamicBody(in Vec3 forceVec, GameEntityPhysicsExtensions.ForceMode forceMode = GameEntityPhysicsExtensions.ForceMode.Force)
		{
			base.GameEntity.ApplyForceToDynamicBody(forceVec, forceMode);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0007258C File Offset: 0x0007078C
		public void ApplyTorque(in Vec3 torqueVec, GameEntityPhysicsExtensions.ForceMode forceMode = GameEntityPhysicsExtensions.ForceMode.Force)
		{
			base.GameEntity.ApplyTorqueToDynamicBody(torqueVec, forceMode);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000725A0 File Offset: 0x000707A0
		public MatrixFrame GetGlobalMassFrame()
		{
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			MatrixFrame result;
			result.rotation = bodyWorldTransform.rotation;
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			result.origin = bodyWorldTransform.TransformToParent(localCenterOfMass);
			return result;
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000725E4 File Offset: 0x000707E4
		public Vec3 GetClosestPointToBoundingBox(in Vec3 localPoint)
		{
			Vec3 min = this.PhysicsBoundingBoxWithoutChildren.min;
			Vec3 max = this.PhysicsBoundingBoxWithoutChildren.max;
			float x = Math.Max(min.x, Math.Min(max.x, localPoint.x));
			float y = Math.Max(min.y, Math.Min(max.y, localPoint.y));
			float z = Math.Max(min.z, Math.Min(max.z, localPoint.z));
			return new Vec3(x, y, z, -1f);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0007266B File Offset: 0x0007086B
		public void SetTargetDurabilityOfPart(int part, float targetDurability)
		{
			this._shipPartsTargetDurabilities[part] = MathF.Max(0.01f, MathF.Min(this._shipPartsTargetDurabilities[part], targetDurability));
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00072690 File Offset: 0x00070890
		private void SetTargetDurabilityToAdjacentParts(int part, float targetDurability)
		{
			if (part - 1 >= 0 && part % 2 - (part - 1) % 2 == 1)
			{
				this.SetTargetDurabilityOfPart(part - 1, targetDurability);
			}
			if (part + 1 < 6 && (part + 1) % 2 - part % 2 == 1)
			{
				this.SetTargetDurabilityOfPart(part + 1, targetDurability);
			}
			if (part - 2 >= 0)
			{
				this.SetTargetDurabilityOfPart(part - 2, targetDurability);
			}
			if (part + 2 < 6)
			{
				this.SetTargetDurabilityOfPart(part + 2, targetDurability);
			}
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x000726F8 File Offset: 0x000708F8
		private void TickFloaterDurabilities(float fixedDt)
		{
			float floatingForceMultiplierWhenDamaged = this.FloatingForceMultiplierWhenDamaged;
			for (int i = 0; i < 6; i++)
			{
				float num = (this.NavalSinkingState != NavalPhysics.SinkingState.Floating) ? this._shipPartsTargetDurabilities[i] : MathF.Max(this._shipPartsTargetDurabilities[i], floatingForceMultiplierWhenDamaged);
				if (num < this._shipPartsDurabilities[i])
				{
					this._shipPartsDurabilities[i] = MathF.Max(num, this._shipPartsDurabilities[i] - 0.2f * fixedDt * MathF.Max(0.5f, this._shipPartsDurabilities[i]));
					float targetDurability = (this._shipPartsDurabilities[i] <= 0.01f) ? 0.01f : MathF.Min(1f, 1f - (1f - this._shipPartsDurabilities[i]) / 2f);
					this.SetTargetDurabilityToAdjacentParts(i, targetDurability);
				}
			}
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000727BE File Offset: 0x000709BE
		protected override bool CanPhysicsCollideBetweenTwoEntities(WeakGameEntity myEntity, BodyFlags myEntityBodyFlags, WeakGameEntity otherEntity, BodyFlags otherEntityBodyFlags)
		{
			if (!myEntityBodyFlags.HasAnyFlag((BodyFlags)2147483648U))
			{
				return true;
			}
			if (!otherEntityBodyFlags.HasAnyFlag(BodyFlags.Moveable))
			{
				return true;
			}
			if (otherEntityBodyFlags.HasAnyFlag((BodyFlags)2147483648U))
			{
				return otherEntityBodyFlags.HasAnyFlag(BodyFlags.Dynamic);
			}
			return !otherEntityBodyFlags.HasAnyFlag(BodyFlags.Dynamic);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00072800 File Offset: 0x00070A00
		private void FillWaterHeightQueryResultsIterative()
		{
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			this._ownScene.GetBulkWaterLevelAtVolumes(this._floaterVolumeDataPinnedPointer, this._floaterVolumeData.Length, bodyWorldTransform);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00072838 File Offset: 0x00070A38
		private static ValueTuple<float, float> RungeKuttaIntegrationStepForBuoyancyAndGravity(float prevIterationUpSpeed, float prevIterationUpAcceleration, float baseShipUpSpeed, float fixedDt, float baseSubmergedHeight, float volumeHeight, float volumeWidthMultDepth, float waterDensity, float durabilityMultiplier, float curInvVolumeMass)
		{
			float num = prevIterationUpSpeed * fixedDt;
			float item = MathF.Clamp(baseSubmergedHeight - num, 0f, volumeHeight) * volumeWidthMultDepth * waterDensity * 9.806f * durabilityMultiplier * curInvVolumeMass + -9.806f;
			float item2 = baseShipUpSpeed + fixedDt * prevIterationUpAcceleration;
			return new ValueTuple<float, float>(item, item2);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00072880 File Offset: 0x00070A80
		private void ComputeBuoyancyForces(float fixedDt, in Vec3 globalLinearVelocity, in Vec3 globalAngularVelocity)
		{
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			MatrixFrame globalMassFrame = this.GetGlobalMassFrame();
			float waterDensity = NavalPhysics.GetWaterDensity();
			float z = globalLinearVelocity.z;
			float num = this.Mass / this._totalFloaterVolumeCached;
			float num2;
			if (this.NavalSinkingState == NavalPhysics.SinkingState.Floating)
			{
				num2 = this._minimumFloaterDurabilityToFloatWhileNotSinking;
			}
			else
			{
				num2 = 0f;
			}
			this._buoyancyComputationResult.Reset();
			int num3 = 0;
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			float floatingForceMultiplier = this._physicsParameters.FloatingForceMultiplier;
			float num4 = 0f;
			Vec3 vec = Vec3.Zero;
			float num5 = 0f;
			Vec3 va = globalMassFrame.rotation.TransformToLocal(globalAngularVelocity);
			Mat3 identity = Mat3.Identity;
			Vec3 v = bodyWorldTransform.rotation.TransformToLocal(Vec3.Up);
			float num6 = 0f;
			float num7 = 0f;
			float num8 = (this.LinearDampingTerm.Up / this.LinearDampingTerm.Down + this.LinearDragTerm.Up / this.LinearDragTerm.Down) * 0.5f;
			for (int i = 0; i < this._floaterVolumeData.Length; i++)
			{
				VolumeDataForSubmergeComputation volumeDataForSubmergeComputation = this._floaterVolumeData[i];
				float inOutWaterHeightWrtVolume = volumeDataForSubmergeComputation.InOutWaterHeightWrtVolume;
				if (inOutWaterHeightWrtVolume > 0f)
				{
					float height = volumeDataForSubmergeComputation.Height;
					float width = volumeDataForSubmergeComputation.Width;
					float depth = volumeDataForSubmergeComputation.Depth;
					float num9 = MathF.Clamp(inOutWaterHeightWrtVolume, 0f, height);
					num3++;
					num5 += num9;
					Vec3 vec2 = Vec3.CrossProduct(va, volumeDataForSubmergeComputation.DynamicLocalBottomPos - localCenterOfMass);
					Vec3 vec3 = globalMassFrame.rotation.TransformToParent(vec2);
					float baseShipUpSpeed = vec3.z + z;
					if (inOutWaterHeightWrtVolume >= volumeDataForSubmergeComputation.Height || vec3.z <= 0f)
					{
						num6 += 1f;
						num7 += 1f;
					}
					else
					{
						num6 += num8;
						num7 += num8;
					}
					float num10 = width * depth;
					float num11 = height * num10 * num;
					float curInvVolumeMass = 1f / num11;
					float num12 = this._shipPartsDurabilities[(int)this._floaterVolumesShipPartMap[i]] * floatingForceMultiplier;
					if (num12 < num2)
					{
						num12 = num2;
					}
					Vec3 vec4;
					if (bodyWorldTransform.rotation[(int)volumeDataForSubmergeComputation.DynamicUpAxis].z < 0f)
					{
						vec4 = volumeDataForSubmergeComputation.DynamicLocalBottomPos + identity[(int)volumeDataForSubmergeComputation.DynamicUpAxis] * (height - num9 * 0.5f);
					}
					else
					{
						vec4 = volumeDataForSubmergeComputation.DynamicLocalBottomPos + identity[(int)volumeDataForSubmergeComputation.DynamicUpAxis] * (num9 * 0.5f);
					}
					ValueTuple<float, float> valueTuple = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(0f, 0f, baseShipUpSpeed, fixedDt, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass);
					float item = valueTuple.Item1;
					ValueTuple<float, float> valueTuple2 = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(valueTuple.Item2, item, baseShipUpSpeed, fixedDt * 0.5f, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass);
					float item2 = valueTuple2.Item1;
					ValueTuple<float, float> valueTuple3 = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(valueTuple2.Item2, item2, baseShipUpSpeed, fixedDt * 0.5f, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass);
					float item3 = valueTuple3.Item1;
					float item4 = NavalPhysics.RungeKuttaIntegrationStepForBuoyancyAndGravity(valueTuple3.Item2, item3, baseShipUpSpeed, fixedDt, inOutWaterHeightWrtVolume, height, num10, waterDensity, num12, curInvVolumeMass).Item1;
					float num13 = 0.16666667f * (item + 2f * item2 + 2f * item3 + item4);
					float num14 = num9 * num10;
					float num15 = (num13 + 9.806f) * num11;
					num4 += num14;
					vec += vec4 * num14;
					Vec3 vec7;
					if (inOutWaterHeightWrtVolume < height)
					{
						Vec3 outGlobalWaterSurfaceNormal = this._floaterVolumeData[i].OutGlobalWaterSurfaceNormal;
						float a = MathF.Clamp(outGlobalWaterSurfaceNormal.x / outGlobalWaterSurfaceNormal.z * width, -height, height);
						float b = MathF.Clamp(outGlobalWaterSurfaceNormal.y / outGlobalWaterSurfaceNormal.z * depth, -height, height);
						Vec2 vec5 = new Vec2(a, b);
						Vec2 vb = Vec2.Abs(new Vec2(vec5.x * width, vec5.y * depth));
						Vec2 v2 = vec5 * 0.5f;
						Vec2 xy = Vec2.ElementWiseProduct(waterDensity * 9.806f * v2, vb) * num12;
						Vec3 vec6 = new Vec3(xy, 0f, -1f);
						vec7 = bodyWorldTransform.rotation.TransformToLocal(vec6);
					}
					else
					{
						vec7 = Vec3.Zero;
					}
					Vec3 vec8 = bodyWorldTransform.rotation.TransformToLocal(this._floaterVolumeData[i].OutGlobalWaterSurfaceNormal) * (num15 * 0.1f) + v * num15;
					Vec3 vec9 = vec8 + vec7;
					this._buoyancyComputationResult.NetGlobalBuoyancyForce = this._buoyancyComputationResult.NetGlobalBuoyancyForce + bodyWorldTransform.rotation.TransformToParent(vec9);
					Vec3 torqueMultiplierOfVerticalBuoyantForces = this._physicsParameters.TorqueMultiplierOfVerticalBuoyantForces;
					Vec3 vec10 = Vec3.CrossProduct(Vec3.ElementWiseProduct(vec8, torqueMultiplierOfVerticalBuoyantForces) + vec7 * this._physicsParameters.TorqueMultiplierOfLateralBuoyantForces, localCenterOfMass - vec4);
					Vec3 v3 = bodyWorldTransform.rotation.TransformToParent(vec10);
					this._buoyancyComputationResult.NetBuoyancyTorque = this._buoyancyComputationResult.NetBuoyancyTorque + v3;
				}
			}
			this._buoyancyComputationResult.SubmergedFloaterCountFactor = (float)num3 / (float)this._stabilitySubmergedFloaterCount;
			this._buoyancyComputationResult.PitchSubmergedAreaFactor = num6 / ((float)this._stabilitySubmergedFloaterCount * 0.5f) / (1f + num8);
			this._buoyancyComputationResult.RollSubmergedAreaFactor = num7 / ((float)this._stabilitySubmergedFloaterCount * 0.5f) / (1f + num8);
			if (num3 > 0)
			{
				float num16 = num5 / (float)this._stabilitySubmergedFloaterCount;
				this._buoyancyComputationResult.SubmergedHeightFactor = num16 / this._stabilityAvgSubmergedHeight;
				if (this._buoyancyComputationResult.SubmergedHeightFactor > 2f)
				{
					this._buoyancyComputationResult.SubmergedHeightFactor = 2f;
				}
			}
			else
			{
				this._buoyancyComputationResult.SubmergedHeightFactor = 0f;
			}
			float num17 = NavalPhysics.GetAirDensity() / NavalPhysics.GetWaterDensity();
			if (this._buoyancyComputationResult.SubmergedHeightFactor < num17)
			{
				this._buoyancyComputationResult.SubmergedHeightFactor = num17;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.SubmergedFloaterCountFactor < num17)
			{
				this._buoyancyComputationResult.SubmergedFloaterCountFactor = num17;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.PitchSubmergedAreaFactor < num17)
			{
				this._buoyancyComputationResult.PitchSubmergedAreaFactor = num17;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.RollSubmergedAreaFactor < num17)
			{
				this._buoyancyComputationResult.RollSubmergedAreaFactor = num17;
				this._buoyancyComputationResult.SimulatingAirFriction = true;
			}
			if (this._buoyancyComputationResult.RollSubmergedAreaFactor < 0.25f)
			{
				this._buoyancyComputationResult.RollSubmergedAreaFactor = 0.25f;
			}
			if (num4 > 0f)
			{
				vec /= num4;
				this._buoyancyComputationResult.AvgLocalBuoyancyApplyPosition = vec;
				return;
			}
			this._buoyancyComputationResult.AvgLocalBuoyancyApplyPosition = Vec3.Zero;
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00072F60 File Offset: 0x00071160
		private void PreComputeAngularDragTerms(out Vec3 angularDampingTerm, out Vec3 angularDragTerm, out float angularDampingYSideComponentTerm, out float angularDragYSideComponentTerm)
		{
			angularDampingTerm = Vec3.One;
			angularDragTerm = Vec3.One;
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			double num = (double)(this.PhysicsBoundingBoxWithoutChildren.max.y - this.PhysicsBoundingBoxWithoutChildren.min.y);
			double num2 = 0.001;
			double num3 = 0.001;
			double num4 = (double)localCenterOfMass.y;
			double num5 = (double)this.LinearDragTerm.Up / num;
			double num6 = (double)this.LinearDampingTerm.Up / num;
			double num7 = (double)this.LinearDragTerm.Down / num;
			double num8 = (double)this.LinearDampingTerm.Down / num;
			double num9 = num3 * num5 + num3 * num7;
			double num10 = num3 * num6 + num3 * num8;
			double num11 = 0.0;
			double num12 = 0.0;
			for (double num13 = (double)this.PhysicsBoundingBoxWithoutChildren.min.y; num13 <= (double)this.PhysicsBoundingBoxWithoutChildren.max.y; num13 += num3)
			{
				double num14 = Math.Abs(num13 - num4);
				num11 += num14 * num14 * num14;
				num12 += num14 * num14;
			}
			num11 *= num9;
			num12 *= num10;
			angularDampingTerm.x = (float)num12;
			angularDragTerm.x = (float)num11;
			double num15 = (double)localCenterOfMass.x;
			double num16 = (double)(MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.min.x) + MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.max.x) + MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.min.x) + MathF.Abs(this.PhysicsBoundingBoxWithoutChildren.max.x)) * 0.25;
			double num17 = (double)this.LinearDragTerm.Up / num16;
			double num18 = (double)this.LinearDampingTerm.Up / num16;
			double num19 = (double)this.LinearDragTerm.Down / num16;
			double num20 = (double)this.LinearDampingTerm.Down / num16;
			double num21 = num2 * num17 + num2 * num19;
			double num22 = num2 * num18 + num2 * num20;
			double num23 = 0.0;
			double num24 = 0.0;
			for (double num25 = -num16; num25 <= num16; num25 += num2)
			{
				double num26 = Math.Abs(num25 - num15);
				num23 += num26 * num26 * num26;
				num24 += num26 * num26;
			}
			num23 *= num21;
			num24 *= num22;
			angularDampingTerm.y = (float)num24;
			angularDragTerm.y = (float)num23;
			double num27 = (double)localCenterOfMass.z;
			double num28 = (double)this.StabilitySubmergedHeightOfShip;
			double num29 = num28 - (double)this._minFloaterEntitialBottomPos;
			double num30 = 0.001;
			double num31 = (double)(this.LinearDragTerm.Left + this.LinearDragTerm.Right) * 1.0 / num29;
			double num32 = (double)(this.LinearDampingTerm.Left + this.LinearDampingTerm.Right) * 1.0 / num29;
			double num33 = num30 * num31;
			double num34 = num30 * num32;
			double num35 = 0.0;
			double num36 = 0.0;
			for (double num37 = (double)this._minFloaterEntitialBottomPos; num37 <= num28; num37 += num30)
			{
				double num38 = Math.Abs(num37 - num27);
				num35 += num38 * num38 * num38;
				num36 += num38 * num38;
			}
			num35 *= num33;
			num36 *= num34;
			angularDampingYSideComponentTerm = (float)num36;
			angularDragYSideComponentTerm = (float)num35;
			double num39 = (double)localCenterOfMass.y;
			double num40 = num;
			double num41 = (double)(this.LinearDragTerm.Left + this.LinearDragTerm.Right) * 0.5 / num40;
			double num42 = (double)(this.LinearDampingTerm.Left + this.LinearDampingTerm.Right) * 0.5 / num40;
			double num43 = num3 * num41;
			double num44 = num3 * num42;
			double num45 = 0.0;
			double num46 = 0.0;
			for (double num47 = (double)this.PhysicsBoundingBoxWithoutChildren.min.y; num47 <= (double)this.PhysicsBoundingBoxWithoutChildren.max.y; num47 += num3)
			{
				double num48 = Math.Abs(num47 - num39);
				num45 += num48 * num48 * num48;
				num46 += num48 * num48;
			}
			num45 *= num43;
			num46 *= num44;
			angularDampingTerm.z = (float)num46;
			angularDragTerm.z = (float)num45;
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x000733BC File Offset: 0x000715BC
		private void ComputeDragForces(float fixedDt, in Vec3 globalLinearVelocity, in Vec3 globalAngularVelocity, in Vec3 massSpaceLocalInertia)
		{
			this._dragComputationResult.Reset();
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			MatrixFrame globalMassFrame = this.GetGlobalMassFrame();
			Vec3 localCenterOfMass = this.LocalCenterOfMass;
			int num = MathF.Ceiling(fixedDt / 0.016666668f);
			NavalPhysics.ComputeAngularDrag(fixedDt, num, globalAngularVelocity, globalMassFrame, massSpaceLocalInertia, this._physicsParameters, this._buoyancyComputationResult, this.AngularDragTerm, this.AngularDampingTerm, this._angularDragYSideComponentTerm, this._angularDampingYSideComponentTerm, ref this._dragComputationResult);
			this.ComputeDriftFromAngularFriction(fixedDt, bodyWorldTransform, globalMassFrame);
			int substepCount = num;
			float mass = this.Mass;
			LinearFrictionTerm linearDragTerm = this.LinearDragTerm;
			LinearFrictionTerm linearDampingTerm = this.LinearDampingTerm;
			LinearFrictionTerm constantLinearDampingTerm = this.ConstantLinearDampingTerm;
			float num2;
			NavalPhysics.ComputeLinearDrag(fixedDt, substepCount, globalLinearVelocity, bodyWorldTransform, mass, localCenterOfMass, this._physicsParameters, this._buoyancyComputationResult, linearDragTerm, linearDampingTerm, constantLinearDampingTerm, this._minFloaterEntitialBottomPos, this._maxFloaterEntitialTopPos, ref this._dragComputationResult, out num2);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00073494 File Offset: 0x00071694
		private void ComputeDriftFromAngularFriction(float fixedDt, in MatrixFrame entityGlobalFrame, in MatrixFrame centerOfMassGlobalFrame)
		{
			if (!this._buoyancyComputationResult.SimulatingAirFriction && this._buoyancyComputationResult.SubmergedHeightFactor < 2f && this.NavalSinkingState == NavalPhysics.SinkingState.Floating)
			{
				MatrixFrame matrixFrame = entityGlobalFrame;
				Vec3 v = matrixFrame.TransformToParent(this._buoyancyComputationResult.AvgLocalBuoyancyApplyPosition);
				Vec3 vec = this._dragComputationResult.AngularDragTorqueGlobal * fixedDt;
				vec.z = 0f;
				Vec3 vec2;
				Vec3 vb;
				base.GameEntity.ComputeVelocityDeltaFromImpulse(Vec3.Zero, vec, out vec2, out vb);
				Vec3 v2 = -Vec3.CrossProduct(centerOfMassGlobalFrame.origin - v, vb);
				float f = 1f;
				if (this._buoyancyComputationResult.SubmergedHeightFactor > 1f)
				{
					f = 2f / this._buoyancyComputationResult.SubmergedHeightFactor - 1f;
				}
				v2 *= f;
				if (v2.LengthSquared > 0.010000001f)
				{
					v2 = v2.NormalizedCopy() * 0.1f;
				}
				this._dragComputationResult.DriftForceFromAngularDragGlobal = this.Mass * (-v2 / fixedDt);
			}
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x000735B5 File Offset: 0x000717B5
		protected override void OnTickParallel(float dt)
		{
			this._committedWeightedAgentsPosition = this._weightedAgentsPosition;
			this._committedTotalMass = this._totalMass;
			this.ClearAgentWeightAndPositionInformation();
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000735D8 File Offset: 0x000717D8
		private void ApplyDragForces()
		{
			this.ApplyGlobalForceAtLocalPos(this._dragComputationResult.CenterOfLateralDragLocal, this._dragComputationResult.LateralDragForceGlobal, GameEntityPhysicsExtensions.ForceMode.Force);
			this.ApplyGlobalForceAtLocalPos(this._dragComputationResult.CenterOfLongitudinalDragLocal, this._dragComputationResult.LongitudinalDragForceGlobal, GameEntityPhysicsExtensions.ForceMode.Force);
			this.ApplyGlobalForceAtLocalPos(this._dragComputationResult.CenterOfVerticalDragLocal, this._dragComputationResult.VerticalDragForceGlobal, GameEntityPhysicsExtensions.ForceMode.Force);
			this.ApplyTorque(this._dragComputationResult.AngularDragTorqueGlobal, GameEntityPhysicsExtensions.ForceMode.Force);
			this.ApplyForceToDynamicBody(this._dragComputationResult.DriftForceFromAngularDragGlobal, GameEntityPhysicsExtensions.ForceMode.Force);
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00073660 File Offset: 0x00071860
		private void ApplyAgentForces()
		{
			if (this._committedTotalMass > 0f)
			{
				Vec3 vec = this._committedWeightedAgentsPosition / this._committedTotalMass;
				Vec3 point = base.GameEntity.GetBodyWorldTransform().TransformToLocal(vec);
				if (this.PhysicsBoundingBoxWithoutChildren.PointInsideBox(point, 0.1f))
				{
					float stepAgentWeightMultiplier = this._physicsParameters.StepAgentWeightMultiplier;
					Vec3 vec2 = this._committedTotalMass * stepAgentWeightMultiplier * MBGlobals.GravitationalAcceleration;
					this.ApplyGlobalForceAtLocalPos(point, vec2, GameEntityPhysicsExtensions.ForceMode.Force);
				}
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x000736E9 File Offset: 0x000718E9
		private void ClearAgentWeightAndPositionInformation()
		{
			this._weightedAgentsPosition = Vec3.Zero;
			this._totalMass = 0f;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00073701 File Offset: 0x00071901
		private void ApplyBuoyancyForces()
		{
			this.ApplyForceToDynamicBody(this._buoyancyComputationResult.NetGlobalBuoyancyForce, GameEntityPhysicsExtensions.ForceMode.Force);
			this.ApplyTorque(this._buoyancyComputationResult.NetBuoyancyTorque, GameEntityPhysicsExtensions.ForceMode.Force);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00073728 File Offset: 0x00071928
		public void AddAgentWeightAndPositionInformation(Agent agent)
		{
			float totalMass = agent.GetTotalMass();
			Vec3 position = agent.Position;
			Vec3 point = base.GameEntity.GetBodyWorldTransform().TransformToLocal(position);
			if (this.PhysicsBoundingBoxWithoutChildren.PointInsideBox(point, 0.1f))
			{
				this._weightedAgentsPosition += totalMass * position;
				this._totalMass += totalMass;
			}
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0007379C File Offset: 0x0007199C
		private void ApplyActuatorForces()
		{
			if (this._shipForceRecord.HasLeftOarForces)
			{
				foreach (ShipForce shipForce in this._shipForceRecord.LeftOarForces)
				{
					if (shipForce.IsApplicable)
					{
						this.ApplyGlobalForceAtLocalPos(shipForce.LocalPosition, shipForce.Force, GameEntityPhysicsExtensions.ForceMode.Force);
					}
				}
			}
			if (this._shipForceRecord.HasRightOarForces)
			{
				foreach (ShipForce shipForce2 in this._shipForceRecord.RightOarForces)
				{
					if (shipForce2.IsApplicable)
					{
						this.ApplyGlobalForceAtLocalPos(shipForce2.LocalPosition, shipForce2.Force, GameEntityPhysicsExtensions.ForceMode.Force);
					}
				}
			}
			if (this._shipForceRecord.HasSailForces)
			{
				foreach (ShipForce shipForce3 in this._shipForceRecord.SailForces)
				{
					if (shipForce3.IsApplicable)
					{
						Vec3 vec;
						Vec3 vec2;
						shipForce3.ComputeRealisticAndGamifiedForceComponents(out vec, out vec2);
						this.ApplyGlobalForceAtLocalPos(shipForce3.LocalPosition, vec, GameEntityPhysicsExtensions.ForceMode.Force);
						this.ApplyForceToDynamicBody(vec2, GameEntityPhysicsExtensions.ForceMode.Force);
					}
				}
			}
			if (this._shipForceRecord.RudderForce.IsApplicable)
			{
				Vec3 vec3;
				Vec3 vec4;
				this._shipForceRecord.RudderForce.ComputeRealisticAndGamifiedForceComponents(out vec3, out vec4);
				this.ApplyGlobalForceAtLocalPos(this._shipForceRecord.RudderForce.LocalPosition, vec3, GameEntityPhysicsExtensions.ForceMode.Force);
				Vec3 localPosition = this._shipForceRecord.RudderForce.LocalPosition;
				localPosition.z = this.LocalCenterOfMass.z;
				this.ApplyGlobalForceAtLocalPos(localPosition, vec4, GameEntityPhysicsExtensions.ForceMode.Force);
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00073974 File Offset: 0x00071B74
		private void ApplyAnchorForces()
		{
			Vec3 v = Vec3.Zero;
			Vec3 vec = Vec3.Zero;
			Vec3 zero = Vec3.Zero;
			if (this.IsAnchored)
			{
				MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
				bodyWorldTransform.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				Vec3 v2 = this._anchorGlobalFrame.origin - bodyWorldTransform.origin;
				v = this.Mass * this._anchorForceMultiplier * (1.2f * v2 - 3.6f * this.LinearVelocity);
				v.z = 0f;
				float a = v.Normalize();
				float b = 2f * this.Mass * 9.806f;
				v = MathF.Min(a, b) * v;
				float y = this.PhysicsBoundingBoxWithChildrenSize.y;
				float num = 0.6f * y;
				if (v2.LengthSquared <= num * num)
				{
					Vec2 va = bodyWorldTransform.rotation.f.AsVec2.Normalized();
					Vec2 vb = this.AnchorGlobalFrame.rotation.f.AsVec2.Normalized();
					float num2 = MathF.Atan2(Vec2.Determinant(va, vb), Vec2.DotProduct(va, vb));
					float f = (1.4f * num2 - 4.2f * this.AngularVelocity.z) * this._anchorForceMultiplier;
					f = (float)MathF.Sign(f) * MathF.Min(0.34906587f, MathF.Abs(f));
					Vec3 vec2 = f * Vec3.Up;
					Vec3 vb2 = bodyWorldTransform.rotation.TransformToLocal(vec2);
					Vec3 vec3 = Vec3.ElementWiseProduct(this.MassSpaceInertia, vb2);
					Vec3 vec4 = bodyWorldTransform.rotation.TransformToParent(vec3);
					vec = this.LocalCenterOfMass;
					this.ApplyGlobalForceAtLocalPos(vec, v, GameEntityPhysicsExtensions.ForceMode.Force);
					this.ApplyTorque(vec4, GameEntityPhysicsExtensions.ForceMode.Force);
					return;
				}
				Vec3 v3 = ((Vec3.DotProduct(v2.NormalizedCopy(), bodyWorldTransform.rotation.f) >= 0f) ? 1f : -1f) * (0.1f * y * Vec3.Forward);
				vec = this.LocalCenterOfMass + v3;
				this.ApplyGlobalForceAtLocalPos(vec, v, GameEntityPhysicsExtensions.ForceMode.Force);
			}
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00073BB4 File Offset: 0x00071DB4
		public Oriented2DArea GetGlobalMaximal2DArea()
		{
			BoundingBox physicsBoundingBoxWithChildren = this.PhysicsBoundingBoxWithChildren;
			Vec2 asVec = physicsBoundingBoxWithChildren.min.AsVec2;
			physicsBoundingBoxWithChildren = this.PhysicsBoundingBoxWithChildren;
			Vec2 asVec2 = physicsBoundingBoxWithChildren.max.AsVec2;
			Vec2 vec = (asVec2 + asVec) / 2f;
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			Vec2 v = bodyWorldTransform.rotation.f.AsVec2.Normalized();
			Vec2 v2 = -v.LeftVec();
			Vec2 vec2 = bodyWorldTransform.origin.AsVec2 + vec.X * v2 + vec.Y * v;
			Vec2 vec3 = asVec2 - asVec;
			return new Oriented2DArea(ref vec2, ref v, ref vec3);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x00073C7C File Offset: 0x00071E7C
		public int GetPartIndexAtPosition(Vec3 position)
		{
			BoundingBox physicsBoundingBoxWithoutChildren = this.PhysicsBoundingBoxWithoutChildren;
			Vec2 asVec = physicsBoundingBoxWithoutChildren.min.AsVec2;
			physicsBoundingBoxWithoutChildren = this.PhysicsBoundingBoxWithoutChildren;
			Vec2 asVec2 = physicsBoundingBoxWithoutChildren.max.AsVec2;
			float num = asVec2.Y - asVec.Y;
			float num2 = asVec2.X - asVec.X;
			float num3 = num / 3f;
			float num4 = num2 / 2f;
			float num5 = position.y + num * 0.5f - (asVec2.y + asVec.y) * 0.5f;
			float num6 = position.x + num2 * 0.5f - (asVec2.x + asVec.x) * 0.5f;
			int num7 = MathF.Floor(num5 / num3);
			int num8 = MathF.Floor(num6 / num4);
			num7 = MBMath.ClampIndex(num7, 0, 3);
			num8 = MBMath.ClampIndex(num8, 0, 2);
			return num7 * 2 + num8;
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00073D60 File Offset: 0x00071F60
		private void LoadFloaterVolumes()
		{
			this.PhysicsBoundingBoxWithChildren = base.GameEntity.GetLocalPhysicsBoundingBox(true);
			this.PhysicsBoundingBoxWithChildrenSize = this.PhysicsBoundingBoxWithChildren.max - this.PhysicsBoundingBoxWithChildren.min;
			this.PhysicsBoundingBoxWithoutChildren = base.GameEntity.GetLocalPhysicsBoundingBox(false);
			this.PhysicsBoundingBoxSizeWithoutChildren = this.PhysicsBoundingBoxWithoutChildren.max - this.PhysicsBoundingBoxWithoutChildren.min;
			this._totalFloaterVolumeCached = 0f;
			WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
			foreach (WeakGameEntity weakGameEntity2 in base.GameEntity.GetChildren())
			{
				if (weakGameEntity2.Name == "floater_volume_holder")
				{
					weakGameEntity = weakGameEntity2;
					break;
				}
			}
			if (weakGameEntity == WeakGameEntity.Invalid)
			{
				return;
			}
			int num = weakGameEntity.GetChildren().Count<WeakGameEntity>();
			this._floaterVolumesShipPartMap = new NavalPhysics.ShipPart[num];
			this._floaterVolumeData = new VolumeDataForSubmergeComputation[num];
			this._floaterVolumeDataPinnedGCHandler = GCHandle.Alloc(this._floaterVolumeData, GCHandleType.Pinned);
			this._floaterVolumeDataPinnedPointer = (UIntPtr)((ulong)((long)this._floaterVolumeDataPinnedGCHandler.AddrOfPinnedObject()));
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			for (int i = 0; i < num; i++)
			{
				MatrixFrame localFrame = weakGameEntity.GetChild(i).GetLocalFrame();
				this._floaterVolumeData[i].DynamicUpAxis = FloaterVolumeDynamicUpAxis.Z;
				this._floaterVolumeData[i].DynamicLocalBottomPos = localFrame.origin;
				this._floaterVolumeData[i].LocalFrame = localFrame;
				this._floaterVolumeData[i].LocalScale = localFrame.GetScale();
				this._floaterVolumeData[i].OutGlobalWaterSurfaceNormal = Vec3.Up;
				this._floaterVolumeData[i].InOutWaterHeightWrtVolume = this._floaterVolumeData[i].Height * 0.5f;
				this._floaterVolumesShipPartMap[i] = (NavalPhysics.ShipPart)this.GetPartIndexAtPosition(this._floaterVolumeData[i].DynamicLocalBottomPos);
				this._totalFloaterVolumeCached += this._floaterVolumeData[i].Width * this._floaterVolumeData[i].Depth * this._floaterVolumeData[i].Height;
				num2 = Math.Min(num2, this._floaterVolumeData[i].DynamicLocalBottomPos.z);
				num3 = Math.Max(num3, this._floaterVolumeData[i].DynamicLocalBottomPos.z + this._floaterVolumeData[i].Height);
			}
			float waterDensity = NavalPhysics.GetWaterDensity();
			float num4 = this.Mass * 9.806f;
			float num5 = this._totalFloaterVolumeCached * waterDensity * 9.806f;
			this._minimumFloaterDurabilityToFloatWhileNotSinking = num4 * 1.1f / num5;
			this._shipPartsDurabilities = Enumerable.Repeat<float>(1f, 6).ToArray<float>();
			this._shipPartsTargetDurabilities = Enumerable.Repeat<float>(1f, 6).ToArray<float>();
			this.ComputeAndCacheStabilityAvgSubmergedHeight(num2, num3);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00074098 File Offset: 0x00072298
		private void UpdateFloaterVolumeData()
		{
			Mat3 rotation = base.GameEntity.GetBodyWorldTransform().rotation;
			for (int i = 0; i < this._floaterVolumeData.Length; i++)
			{
				Vec3 localScale = this._floaterVolumeData[i].LocalScale;
				int num = (int)this._floaterVolumeData[i].DynamicUpAxis;
				float num2 = localScale[num] * MathF.Abs(rotation[num].z);
				for (int j = 1; j < 3; j++)
				{
					int num3 = (int)((this._floaterVolumeData[i].DynamicUpAxis + (byte)j) % (FloaterVolumeDynamicUpAxis)3);
					float num4 = localScale[num3] * MathF.Abs(rotation[num3].z);
					if (num4 > num2 * 1.1f)
					{
						num2 = num4;
						num = num3;
					}
				}
				if (this._floaterVolumeData[i].DynamicUpAxis != (FloaterVolumeDynamicUpAxis)num)
				{
					float num5 = this._floaterVolumeData[i].InOutWaterHeightWrtVolume / this._floaterVolumeData[i].Height;
					this._floaterVolumeData[i].DynamicUpAxis = (FloaterVolumeDynamicUpAxis)num;
					switch (this._floaterVolumeData[i].DynamicUpAxis)
					{
					case FloaterVolumeDynamicUpAxis.X:
						this._floaterVolumeData[i].DynamicLocalBottomPos = this._floaterVolumeData[i].LocalFrame.origin + new Vec3(-localScale.x * 0.5f, 0f, localScale.z * 0.5f, -1f);
						break;
					case FloaterVolumeDynamicUpAxis.Y:
						this._floaterVolumeData[i].DynamicLocalBottomPos = this._floaterVolumeData[i].LocalFrame.origin + new Vec3(0f, -localScale.y * 0.5f, localScale.z * 0.5f, -1f);
						break;
					case FloaterVolumeDynamicUpAxis.Z:
						this._floaterVolumeData[i].DynamicLocalBottomPos = this._floaterVolumeData[i].LocalFrame.origin;
						break;
					}
					this._floaterVolumeData[i].InOutWaterHeightWrtVolume = this._floaterVolumeData[i].Height * num5;
				}
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x000742E8 File Offset: 0x000724E8
		private void ComputeAndCacheStabilityAvgSubmergedHeight(float minimumEntitialFloaterZ, float maximumEntitialFloaterZ)
		{
			float waterDensity = NavalPhysics.GetWaterDensity();
			float num = this.Mass * 9.806f;
			float num2 = minimumEntitialFloaterZ + 0.01f;
			float floatingForceMultiplier = this._physicsParameters.FloatingForceMultiplier;
			this._stabilityAvgSubmergedHeight = maximumEntitialFloaterZ - minimumEntitialFloaterZ;
			this._stabilitySubmergedFloaterCount = this._floaterVolumeData.Length;
			this._minFloaterEntitialBottomPos = minimumEntitialFloaterZ;
			this._maxFloaterEntitialTopPos = maximumEntitialFloaterZ;
			while (maximumEntitialFloaterZ > num2)
			{
				float num3 = 0f;
				int num4 = 0;
				float num5 = 0f;
				for (int i = 0; i < this._floaterVolumeData.Length; i++)
				{
					float num6 = num2 - this._floaterVolumeData[i].DynamicLocalBottomPos.z;
					if (num6 > 0f)
					{
						float num7 = Math.Min(num6, this._floaterVolumeData[i].Height);
						float num8 = num7 * this._floaterVolumeData[i].Width * this._floaterVolumeData[i].Depth * waterDensity * 9.806f * floatingForceMultiplier;
						num3 += num7;
						num4++;
						num5 += num8;
					}
				}
				if (num5 >= num)
				{
					this.StabilitySubmergedHeightOfShip = num2;
					this._stabilityAvgSubmergedHeight = num3 / (float)num4;
					this._stabilitySubmergedFloaterCount = num4;
					return;
				}
				num2 += 0.01f;
			}
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0007442C File Offset: 0x0007262C
		private void UpdateShipPhysics(NavalPhysics.NavalPhysicsParameters physicsParameters, ShipPhysicsReference basePhysicsRef)
		{
			this._physicsParameters = physicsParameters;
			float overrideMass = this._physicsParameters.OverrideMass;
			float num;
			if (overrideMass > 0f)
			{
				num = overrideMass;
			}
			else
			{
				num = base.GameEntity.Mass;
			}
			num *= this._physicsParameters.MassMultiplier;
			Vec3 centerOfMass = base.GameEntity.CenterOfMass;
			base.GameEntity.SetMassAndUpdateInertiaAndCenterOfMass(num);
			base.GameEntity.SetCenterOfMass(centerOfMass);
			this._cachedMass = base.GameEntity.Mass;
			Vec3 inertia = Vec3.ElementWiseProduct(base.GameEntity.GetMassSpaceInertia(), this._physicsParameters.MomentOfInertiaMultiplier);
			base.GameEntity.SetMassSpaceInertia(inertia);
			this.LinearDragTerm = basePhysicsRef.LinearDragTerm * this._cachedMass;
			this.LinearDampingTerm = basePhysicsRef.LinearDampingTerm * this._cachedMass;
			this.ConstantLinearDampingTerm = basePhysicsRef.ConstantLinearDampingTerm * this._cachedMass;
			base.GameEntity.SetLinearVelocity(Vec3.Zero);
			base.GameEntity.SetAngularVelocity(Vec3.Zero);
			base.GameEntity.DisableGravity();
			PhysicsMaterial physicsMaterial = base.GameEntity.GetPhysicsMaterial();
			base.GameEntity.SetDamping(physicsMaterial.GetLinearDamping(), physicsMaterial.GetAngularDamping());
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00074578 File Offset: 0x00072778
		private void ComputeContinuousDriftForce(float fixedDt)
		{
			this._continuousDriftForceData.ResultForce = Vec3.Zero;
			if (this._continuousDriftForceData.DriftSpeed > 0f && this.IsInitialized && !this._buoyancyComputationResult.SimulatingAirFriction && this.NavalSinkingState == NavalPhysics.SinkingState.Floating)
			{
				Vec2 v = base.GameEntity.GetGlobalWindVelocityOfScene().Normalized();
				Vec2 v2 = v * this._continuousDriftForceData.DriftSpeed;
				Vec2 v3 = v2 - this.LinearVelocity.AsVec2;
				float num = v.DotProduct(v3);
				if (num > 0f)
				{
					Vec2 vec = v * num;
					float num2 = MathF.Clamp(this.LastSubmergedHeightFactorForActuators, 0f, 1f);
					float num3 = MathF.Sin(this._continuousDriftForceData.DriftForceTimer * 3.1415927f * 0.1f);
					this._continuousDriftForceData.DriftForceTimer = this._continuousDriftForceData.DriftForceTimer + fixedDt * num2 * this._continuousDriftForceData.DriftRandom.NextFloat();
					num2 *= num3 * 0.4f + 0.8f;
					float num4 = num3;
					Vec2 vec2 = vec;
					vec2.RotateCCW(num4 * 0.08726646f);
					this._continuousDriftForceData.ResultForce = vec2.ToVec3(0f) * num2 * this.Mass;
				}
			}
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x000746D5 File Offset: 0x000728D5
		private void ApplyContinuousDriftForce()
		{
			if (this._continuousDriftForceData.ResultForce.LengthSquared > 0f)
			{
				this.ApplyForceToDynamicBody(this._continuousDriftForceData.ResultForce, GameEntityPhysicsExtensions.ForceMode.Force);
			}
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00074700 File Offset: 0x00072900
		private static float ComputeLateralDragShift(in Vec3 localVelocity, float maxLateralDragShift, float lateralDragShiftCriticalAngle, float maxLateralShiftSpeed)
		{
			Vec3 vec = localVelocity;
			float num = MathF.Acos(MathF.Max(vec.NormalizedCopy().y, 0f));
			float num2 = 2.5f * num / lateralDragShiftCriticalAngle;
			float num3 = 1f - (float)Math.Exp((double)(-(double)(num2 * num2)));
			return MathF.Clamp(localVelocity.y / maxLateralShiftSpeed, 0f, 1f) * num3 * maxLateralDragShift;
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00074767 File Offset: 0x00072967
		public void SetSinkingState(NavalPhysics.SinkingState state)
		{
			this.NavalSinkingState = state;
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00074770 File Offset: 0x00072970
		public void ForceSink()
		{
			if (this._shipPartsTargetDurabilities != null)
			{
				for (int i = 0; i < this._shipPartsTargetDurabilities.Length; i++)
				{
					this._shipPartsTargetDurabilities[i] = 0f;
				}
			}
			this.NavalSinkingState = NavalPhysics.SinkingState.Sinking;
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x000747AC File Offset: 0x000729AC
		private static Vec3 SubStepIntegrationStepForLinearFriction(Vec3 absLinearVelocityLocal, float subStepFixedDt, float mass, Vec3 submergedLinearDragTerm, Vec3 submergedLinearDampingTerm, Vec3 submergedConstantLinearDampingTerm, Vec3 submergedFactorLinear)
		{
			Vec3 vb = Vec3.ElementWiseProduct(NavalPhysics.ComputeVelocityFactorForClampingDrag(absLinearVelocityLocal), submergedFactorLinear);
			Vec3 vb2 = Vec3.ElementWiseProduct(absLinearVelocityLocal, absLinearVelocityLocal);
			return (Vec3.ElementWiseProduct(submergedLinearDragTerm, vb2) + Vec3.ElementWiseProduct(submergedLinearDampingTerm, absLinearVelocityLocal) + submergedConstantLinearDampingTerm + Vec3.ElementWiseProduct(submergedLinearDragTerm, vb)) / mass * subStepFixedDt;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00074804 File Offset: 0x00072A04
		private static Vec3 SubStepIntegrationStepForAngularFriction(Vec3 absMassLocalAngularVelocity, float subStepFixedDt, Vec3 massLocalInertia, Vec3 angularDragTerm, Vec3 angularDampingTerm, float angularDragYSideComponentTerm, float angularDampingYSideComponentTerm, in NavalPhysics.BuoyancyComputationResult buoyancyComputationResult)
		{
			Vec3 zero = Vec3.Zero;
			zero.x = angularDragTerm.x * absMassLocalAngularVelocity.x * absMassLocalAngularVelocity.x;
			zero.x += angularDampingTerm.x * absMassLocalAngularVelocity.x;
			zero.x *= buoyancyComputationResult.PitchSubmergedAreaFactor;
			float num = angularDragTerm.y * absMassLocalAngularVelocity.y * absMassLocalAngularVelocity.y;
			num += angularDampingTerm.y * absMassLocalAngularVelocity.y;
			num *= buoyancyComputationResult.RollSubmergedAreaFactor;
			zero.y = num;
			float num2 = angularDragYSideComponentTerm * absMassLocalAngularVelocity.y * absMassLocalAngularVelocity.y;
			num2 += angularDampingYSideComponentTerm * absMassLocalAngularVelocity.y;
			num2 *= buoyancyComputationResult.SubmergedHeightFactor;
			zero.y += num2;
			zero.z = angularDragTerm.z * absMassLocalAngularVelocity.z * absMassLocalAngularVelocity.z;
			zero.z += angularDampingTerm.z * absMassLocalAngularVelocity.z;
			zero.z *= buoyancyComputationResult.SubmergedHeightFactor;
			return Vec3.ElementWiseDivision(zero, massLocalInertia) * subStepFixedDt;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0007491C File Offset: 0x00072B1C
		public static void ComputeLinearDrag(float fixedDt, int substepCount, in Vec3 globalLinearVelocity, in MatrixFrame globalFrame, in float mass, in Vec3 localCenterOfMass, in NavalPhysics.NavalPhysicsParameters physicsParameters, in NavalPhysics.BuoyancyComputationResult buoyancyComputationResult, in LinearFrictionTerm linearDragTerm, in LinearFrictionTerm linearDampingTerm, in LinearFrictionTerm constantLinearDampingTerm, float minFloaterEntitialBottomPos, float maxFloaterEntitialTopPos, ref NavalPhysics.DragForceComputationResult dragComputationResult, out float lateralDragForwardShift)
		{
			Vec3 vec = globalLinearVelocity;
			Mat3 rotation = globalFrame.rotation;
			Vec3 vec2 = rotation.TransformToLocal(vec);
			Vec3 vec3 = new Vec3(buoyancyComputationResult.SubmergedHeightFactor, buoyancyComputationResult.SubmergedHeightFactor, buoyancyComputationResult.SubmergedFloaterCountFactor, -1f);
			LinearFrictionTerm linearFrictionTerm = linearDragTerm;
			LinearFrictionTerm linearFrictionTerm2 = linearFrictionTerm.ElementWiseProduct(physicsParameters.LinearFrictionMultiplier);
			linearFrictionTerm = linearDampingTerm;
			LinearFrictionTerm linearFrictionTerm3 = linearFrictionTerm.ElementWiseProduct(physicsParameters.LinearFrictionMultiplier);
			linearFrictionTerm = constantLinearDampingTerm;
			LinearFrictionTerm linearFrictionTerm4 = linearFrictionTerm.ElementWiseProduct(physicsParameters.LinearFrictionMultiplier);
			Vec3 va = new Vec3((vec2.x >= 0f) ? linearFrictionTerm2.Right : linearFrictionTerm2.Left, (vec2.y >= 0f) ? linearFrictionTerm2.Forward : linearFrictionTerm2.Backward, (vec2.z >= 0f) ? linearFrictionTerm2.Up : linearFrictionTerm2.Down, -1f);
			Vec3 va2 = new Vec3((vec2.x >= 0f) ? linearFrictionTerm3.Right : linearFrictionTerm3.Left, (vec2.y >= 0f) ? linearFrictionTerm3.Forward : linearFrictionTerm3.Backward, (vec2.z >= 0f) ? linearFrictionTerm3.Up : linearFrictionTerm3.Down, -1f);
			Vec3 va3 = new Vec3((vec2.x >= 0f) ? linearFrictionTerm4.Right : linearFrictionTerm4.Left, (vec2.y >= 0f) ? linearFrictionTerm4.Forward : linearFrictionTerm4.Backward, (vec2.z >= 0f) ? linearFrictionTerm4.Up : linearFrictionTerm4.Down, -1f);
			Vec3 submergedLinearDragTerm = Vec3.ElementWiseProduct(va, vec3);
			Vec3 submergedLinearDampingTerm = Vec3.ElementWiseProduct(va2, vec3);
			Vec3 submergedConstantLinearDampingTerm = Vec3.ElementWiseProduct(va3, vec3);
			Vec3 vec4 = Vec3.Abs(vec2);
			Vec3 vec5 = Vec3.One;
			vec5.y *= physicsParameters.ForwardDragMultiplier;
			vec5 *= NavalPhysics.GetWaterDensity();
			if (globalFrame.rotation.u.z < -0.4f)
			{
				vec5 *= physicsParameters.UpSideDownFrictionMultiplier;
			}
			float subStepFixedDt = fixedDt / (float)substepCount;
			Vec3 vec6 = vec4;
			for (int i = 0; i < substepCount; i++)
			{
				Vec3 vec7 = NavalPhysics.SubStepIntegrationStepForLinearFriction(vec6, subStepFixedDt, mass, submergedLinearDragTerm, submergedLinearDampingTerm, submergedConstantLinearDampingTerm, vec3);
				vec7 = Vec3.ElementWiseProduct(vec7, vec5);
				vec6 -= vec7;
				if (vec6.x < 0f)
				{
					vec6.x = 0f;
				}
				if (vec6.y < 0f)
				{
					vec6.y = 0f;
				}
				if (vec6.z < 0f)
				{
					vec6.z = 0f;
				}
			}
			Vec3 vec8 = (vec4 - vec6) * (mass / fixedDt);
			Vec3 v = mass * vec4;
			Vec3 vec9 = 1f / fixedDt * v;
			Vec3 vec10 = new Vec3((float)(-(float)MathF.Sign(vec2.x)) * MathF.Min(vec9.x, vec8.x), (float)(-(float)MathF.Sign(vec2.y)) * MathF.Min(vec9.y, vec8.y), (float)(-(float)MathF.Sign(vec2.z)) * MathF.Min(vec9.z, vec8.z), -1f);
			Vec3 lateralDragForceGlobal = vec10.x * globalFrame.rotation.s;
			Vec3 longitudinalDragForceGlobal = vec10.y * globalFrame.rotation.f;
			Vec3 verticalDragForceGlobal = vec10.z * globalFrame.rotation.u;
			float maxLateralShiftSpeed = physicsParameters.MaxLinearSpeedForLateralDragCenterShift * 0.2f;
			lateralDragForwardShift = NavalPhysics.ComputeLateralDragShift(vec2, physicsParameters.MaxLateralDragShift, physicsParameters.LateralDragShiftCriticalAngle, maxLateralShiftSpeed);
			dragComputationResult.LateralDragForceGlobal = lateralDragForceGlobal;
			dragComputationResult.LongitudinalDragForceGlobal = longitudinalDragForceGlobal;
			dragComputationResult.VerticalDragForceGlobal = verticalDragForceGlobal;
			if (buoyancyComputationResult.SimulatingAirFriction)
			{
				dragComputationResult.CenterOfLateralDragLocal = localCenterOfMass;
				dragComputationResult.CenterOfLongitudinalDragLocal = localCenterOfMass;
				dragComputationResult.CenterOfVerticalDragLocal = localCenterOfMass;
				return;
			}
			dragComputationResult.CenterOfLateralDragLocal.x = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.x;
			dragComputationResult.CenterOfLateralDragLocal.y = localCenterOfMass.y - Vec3.Forward.y * lateralDragForwardShift;
			dragComputationResult.CenterOfLateralDragLocal.z = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.z;
			dragComputationResult.CenterOfLongitudinalDragLocal = localCenterOfMass;
			dragComputationResult.CenterOfVerticalDragLocal.x = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.x;
			dragComputationResult.CenterOfVerticalDragLocal.y = buoyancyComputationResult.AvgLocalBuoyancyApplyPosition.y;
			dragComputationResult.CenterOfVerticalDragLocal.z = ((globalFrame.rotation.u.z >= 0f) ? minFloaterEntitialBottomPos : maxFloaterEntitialTopPos);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00074DEC File Offset: 0x00072FEC
		public static void ComputeAngularDrag(float fixedDt, int substepCount, in Vec3 globalAngularVelocity, in MatrixFrame centerOfMassGlobalFrame, in Vec3 massSpaceLocalInertia, in NavalPhysics.NavalPhysicsParameters physicsParameters, in NavalPhysics.BuoyancyComputationResult buoyancyComputationResult, in Vec3 angularDragTerm, in Vec3 angularDampingTerm, float angularDragYSideComponentTerm, float angularDampingYSideComponentTerm, ref NavalPhysics.DragForceComputationResult dragComputationResult)
		{
			Vec3 vec = globalAngularVelocity;
			Mat3 rotation = centerOfMassGlobalFrame.rotation;
			Vec3 vec2 = rotation.TransformToLocal(vec);
			Vec3 vec3 = Vec3.Abs(vec2);
			Vec3 v = Vec3.ElementWiseProduct(massSpaceLocalInertia, vec3);
			Vec3 vec4 = 1f / fixedDt * v;
			Vec3 vec5 = physicsParameters.AngularFrictionMultiplier * NavalPhysics.GetWaterDensity();
			if (centerOfMassGlobalFrame.rotation.u.z < -0.4f)
			{
				vec5 *= physicsParameters.UpSideDownFrictionMultiplier;
			}
			float subStepFixedDt = fixedDt / (float)substepCount;
			Vec3 vec6 = vec3;
			for (int i = 0; i < substepCount; i++)
			{
				Vec3 vec7 = NavalPhysics.SubStepIntegrationStepForAngularFriction(vec6, subStepFixedDt, massSpaceLocalInertia, angularDragTerm, angularDampingTerm, angularDragYSideComponentTerm, angularDampingYSideComponentTerm, buoyancyComputationResult);
				vec7 = Vec3.ElementWiseProduct(vec7, vec5);
				vec6 -= vec7;
				if (vec6.x < 0f)
				{
					vec6.x = 0f;
				}
				if (vec6.y < 0f)
				{
					vec6.y = 0f;
				}
				if (vec6.z < 0f)
				{
					vec6.z = 0f;
				}
			}
			Vec3 vec8 = Vec3.ElementWiseProduct(vec3 - vec6, massSpaceLocalInertia) / fixedDt;
			Vec3 vec9 = new Vec3((float)(-(float)MathF.Sign(vec2.x)) * MathF.Min(vec4.x, vec8.x), (float)(-(float)MathF.Sign(vec2.y)) * MathF.Min(vec4.y, vec8.y), (float)(-(float)MathF.Sign(vec2.z)) * MathF.Min(vec4.z, vec8.z), -1f);
			rotation = centerOfMassGlobalFrame.rotation;
			Vec3 angularDragTorqueGlobal = rotation.TransformToParent(vec9);
			dragComputationResult.AngularDragTorqueGlobal = angularDragTorqueGlobal;
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00074FC0 File Offset: 0x000731C0
		private static Vec3 ComputeVelocityFactorForClampingDrag(Vec3 absLinearVelocityLocal)
		{
			Vec3 vec = new Vec3(7f, 20f, 20f, -1f);
			Vec3 zero = Vec3.Zero;
			for (int i = 0; i < 3; i++)
			{
				float num = absLinearVelocityLocal[i] - vec[i];
				if (num > 0f)
				{
					zero[i] = MathF.Pow(num, 4f);
				}
			}
			return zero;
		}

		// Token: 0x04000945 RID: 2373
		public const byte VerticalPartitionCount = 3;

		// Token: 0x04000946 RID: 2374
		public const byte HorizontalPartitionCount = 2;

		// Token: 0x0400094C RID: 2380
		private NavalPhysics.NavalPhysicsParameters _physicsParameters;

		// Token: 0x0400094E RID: 2382
		private float _stabilityAvgSubmergedHeight;

		// Token: 0x0400094F RID: 2383
		private int _stabilitySubmergedFloaterCount;

		// Token: 0x04000950 RID: 2384
		private float _minFloaterEntitialBottomPos;

		// Token: 0x04000951 RID: 2385
		private Scene _ownScene;

		// Token: 0x04000952 RID: 2386
		private float _maxFloaterEntitialTopPos;

		// Token: 0x04000953 RID: 2387
		private float _minimumFloaterDurabilityToFloatWhileNotSinking;

		// Token: 0x04000958 RID: 2392
		[EditableScriptComponentVariable(false, "")]
		public Vec3 AngularDragTerm;

		// Token: 0x04000959 RID: 2393
		[EditableScriptComponentVariable(true, "Sink")]
		private SimpleButton _sinkButton = new SimpleButton();

		// Token: 0x0400095A RID: 2394
		private float _angularDragYSideComponentTerm;

		// Token: 0x0400095C RID: 2396
		[EditableScriptComponentVariable(false, "")]
		public Vec3 AngularDampingTerm;

		// Token: 0x0400095D RID: 2397
		private float _angularDampingYSideComponentTerm;

		// Token: 0x0400095F RID: 2399
		private float _cachedMass;

		// Token: 0x04000960 RID: 2400
		private float[] _shipPartsDurabilities;

		// Token: 0x04000961 RID: 2401
		private NavalPhysics.ShipPart[] _floaterVolumesShipPartMap;

		// Token: 0x04000962 RID: 2402
		private float[] _shipPartsTargetDurabilities;

		// Token: 0x04000963 RID: 2403
		private VolumeDataForSubmergeComputation[] _floaterVolumeData;

		// Token: 0x04000964 RID: 2404
		private UIntPtr _floaterVolumeDataPinnedPointer = UIntPtr.Zero;

		// Token: 0x04000965 RID: 2405
		private GCHandle _floaterVolumeDataPinnedGCHandler;

		// Token: 0x04000966 RID: 2406
		private float _totalFloaterVolumeCached;

		// Token: 0x04000967 RID: 2407
		private ShipForceRecord _shipForceRecord;

		// Token: 0x04000968 RID: 2408
		private NavalPhysics.BuoyancyComputationResult _buoyancyComputationResult;

		// Token: 0x04000969 RID: 2409
		private NavalPhysics.DragForceComputationResult _dragComputationResult;

		// Token: 0x0400096A RID: 2410
		private MatrixFrame _anchorGlobalFrame;

		// Token: 0x0400096B RID: 2411
		private float _anchorForceMultiplier = 1f;

		// Token: 0x0400096C RID: 2412
		private Vec3 _weightedAgentsPosition;

		// Token: 0x0400096D RID: 2413
		private float _totalMass;

		// Token: 0x0400096E RID: 2414
		private Vec3 _committedWeightedAgentsPosition;

		// Token: 0x0400096F RID: 2415
		private float _committedTotalMass;

		// Token: 0x04000970 RID: 2416
		private NavalPhysics.WaterDriftForceData _continuousDriftForceData;

		// Token: 0x02000252 RID: 594
		public struct NavalPhysicsParameters
		{
			// Token: 0x040010A2 RID: 4258
			public float OverrideMass;

			// Token: 0x040010A3 RID: 4259
			public float MassMultiplier;

			// Token: 0x040010A4 RID: 4260
			public Vec3 MomentOfInertiaMultiplier;

			// Token: 0x040010A5 RID: 4261
			public float FloatingForceMultiplier;

			// Token: 0x040010A6 RID: 4262
			public float MaximumSubmergedVolumeRatio;

			// Token: 0x040010A7 RID: 4263
			public float ForwardDragMultiplier;

			// Token: 0x040010A8 RID: 4264
			public LinearFrictionTerm LinearFrictionMultiplier;

			// Token: 0x040010A9 RID: 4265
			public Vec3 AngularFrictionMultiplier;

			// Token: 0x040010AA RID: 4266
			public float TorqueMultiplierOfLateralBuoyantForces;

			// Token: 0x040010AB RID: 4267
			public Vec3 TorqueMultiplierOfVerticalBuoyantForces;

			// Token: 0x040010AC RID: 4268
			public float UpSideDownFrictionMultiplier;

			// Token: 0x040010AD RID: 4269
			public float MaxLinearSpeedForLateralDragCenterShift;

			// Token: 0x040010AE RID: 4270
			public float MaxLateralDragShift;

			// Token: 0x040010AF RID: 4271
			public float LateralDragShiftCriticalAngle;

			// Token: 0x040010B0 RID: 4272
			public float StepAgentWeightMultiplier;

			// Token: 0x040010B1 RID: 4273
			public bool MakeAgentsStepToEntityEvenUnderWater;
		}

		// Token: 0x02000253 RID: 595
		public struct BuoyancyComputationResult
		{
			// Token: 0x06001C51 RID: 7249 RVA: 0x000C1544 File Offset: 0x000BF744
			public void Reset()
			{
				this.PitchSubmergedAreaFactor = 0f;
				this.RollSubmergedAreaFactor = 0f;
				this.SubmergedHeightFactor = 0f;
				this.SubmergedFloaterCountFactor = 1f;
				this.AvgLocalBuoyancyApplyPosition = Vec3.Zero;
				this.NetGlobalBuoyancyForce = Vec3.Zero;
				this.NetBuoyancyTorque = Vec3.Zero;
				this.SimulatingAirFriction = false;
			}

			// Token: 0x040010B2 RID: 4274
			public float PitchSubmergedAreaFactor;

			// Token: 0x040010B3 RID: 4275
			public float RollSubmergedAreaFactor;

			// Token: 0x040010B4 RID: 4276
			public float SubmergedHeightFactor;

			// Token: 0x040010B5 RID: 4277
			public float SubmergedFloaterCountFactor;

			// Token: 0x040010B6 RID: 4278
			public Vec3 AvgLocalBuoyancyApplyPosition;

			// Token: 0x040010B7 RID: 4279
			public Vec3 NetGlobalBuoyancyForce;

			// Token: 0x040010B8 RID: 4280
			public Vec3 NetBuoyancyTorque;

			// Token: 0x040010B9 RID: 4281
			public bool SimulatingAirFriction;
		}

		// Token: 0x02000254 RID: 596
		public struct DragForceComputationResult
		{
			// Token: 0x06001C52 RID: 7250 RVA: 0x000C15A8 File Offset: 0x000BF7A8
			public void Reset()
			{
				this.CenterOfLateralDragLocal = Vec3.Zero;
				this.LateralDragForceGlobal = Vec3.Zero;
				this.CenterOfVerticalDragLocal = Vec3.Zero;
				this.VerticalDragForceGlobal = Vec3.Zero;
				this.CenterOfLongitudinalDragLocal = Vec3.Zero;
				this.LongitudinalDragForceGlobal = Vec3.Zero;
				this.AngularDragTorqueGlobal = Vec3.Zero;
				this.DriftForceFromAngularDragGlobal = Vec3.Zero;
			}

			// Token: 0x040010BA RID: 4282
			public Vec3 CenterOfLateralDragLocal;

			// Token: 0x040010BB RID: 4283
			public Vec3 LateralDragForceGlobal;

			// Token: 0x040010BC RID: 4284
			public Vec3 CenterOfVerticalDragLocal;

			// Token: 0x040010BD RID: 4285
			public Vec3 VerticalDragForceGlobal;

			// Token: 0x040010BE RID: 4286
			public Vec3 CenterOfLongitudinalDragLocal;

			// Token: 0x040010BF RID: 4287
			public Vec3 LongitudinalDragForceGlobal;

			// Token: 0x040010C0 RID: 4288
			public Vec3 AngularDragTorqueGlobal;

			// Token: 0x040010C1 RID: 4289
			public Vec3 DriftForceFromAngularDragGlobal;
		}

		// Token: 0x02000255 RID: 597
		public struct WaterDriftForceData
		{
			// Token: 0x06001C53 RID: 7251 RVA: 0x000C1610 File Offset: 0x000BF810
			public void Initialize()
			{
				this.DriftSpeed = 0f;
				this.DriftForceTimer = 0f;
				this.DriftRandom = new MBFastRandom();
				this.DriftForceTimer = this.DriftRandom.NextFloatRanged(0f, 31.415928f);
				this.ResultForce = Vec3.Zero;
			}

			// Token: 0x040010C2 RID: 4290
			public float DriftSpeed;

			// Token: 0x040010C3 RID: 4291
			public float DriftForceTimer;

			// Token: 0x040010C4 RID: 4292
			public MBFastRandom DriftRandom;

			// Token: 0x040010C5 RID: 4293
			public Vec3 ResultForce;
		}

		// Token: 0x02000256 RID: 598
		public enum ShipPart : byte
		{
			// Token: 0x040010C7 RID: 4295
			LeftBack,
			// Token: 0x040010C8 RID: 4296
			RightBack,
			// Token: 0x040010C9 RID: 4297
			LeftMid,
			// Token: 0x040010CA RID: 4298
			RightMid,
			// Token: 0x040010CB RID: 4299
			LeftFront,
			// Token: 0x040010CC RID: 4300
			RightFront,
			// Token: 0x040010CD RID: 4301
			Count
		}

		// Token: 0x02000257 RID: 599
		public enum SinkingState : byte
		{
			// Token: 0x040010CF RID: 4303
			Floating,
			// Token: 0x040010D0 RID: 4304
			Sinking,
			// Token: 0x040010D1 RID: 4305
			Sunk
		}
	}
}
