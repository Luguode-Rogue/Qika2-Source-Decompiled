using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NavalDLC.DWA;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A6 RID: 166
	public class ShipDWAAgentDelegate : IDWAAgentDelegate
	{
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00062B34 File Offset: 0x00060D34
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x00062B3C File Offset: 0x00060D3C
		public int Id { get; private set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00062B45 File Offset: 0x00060D45
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x00062B4D File Offset: 0x00060D4D
		public MissionShip OwnerShip { get; private set; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x00062B56 File Offset: 0x00060D56
		// (set) Token: 0x06000CE4 RID: 3300 RVA: 0x00062B5E File Offset: 0x00060D5E
		public float ShapeOffsetY { get; private set; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x00062B67 File Offset: 0x00060D67
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x00062B6F File Offset: 0x00060D6F
		public float ShapeComOffsetY { get; private set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00062B78 File Offset: 0x00060D78
		public ref readonly DWAAgentState State
		{
			get
			{
				return ref this._state;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00062B80 File Offset: 0x00060D80
		public float NeighborDistance
		{
			get
			{
				return this._detectionRadius;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x00062B88 File Offset: 0x00060D88
		public float MaxLinearSpeed
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxLinearSpeed;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00062B9A File Offset: 0x00060D9A
		public float MaxLinearAcceleration
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxLinearAccel;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00062BAC File Offset: 0x00060DAC
		public float MaxAngularSpeed
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxAngularSpeed;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00062BBE File Offset: 0x00060DBE
		public float MaxAngularAcceleration
		{
			get
			{
				return this.OwnerShip.MissionShipObject.MaxAngularAccel;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x00062BD0 File Offset: 0x00060DD0
		bool IDWAAgentDelegate.AvoidAgentCollisions
		{
			get
			{
				return this.OwnerShip.IsAIControlled && this.OwnerShip.AIController.AvoidShipCollisions;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00062BF1 File Offset: 0x00060DF1
		bool IDWAAgentDelegate.AvoidObstacleCollisions
		{
			get
			{
				return this.OwnerShip.IsAIControlled && this.OwnerShip.AIController.AvoidObstacleCollisions;
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00062C14 File Offset: 0x00060E14
		public ShipDWAAgentDelegate(MissionShip ownerShip, in DWASimulatorParameters parameters)
		{
			this.Id = -1;
			this.OwnerShip = ownerShip;
			BoundingBox physicsBoundingBoxWithoutChildren = ownerShip.Physics.PhysicsBoundingBoxWithoutChildren;
			Vec3 physicsBoundingBoxSizeWithoutChildren = ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren;
			Vec3 vec = (physicsBoundingBoxWithoutChildren.min + physicsBoundingBoxWithoutChildren.max) * 0.5f;
			this.ShapeOffsetY = vec.y;
			Vec3 localCenterOfMass = ownerShip.Physics.LocalCenterOfMass;
			this.ShapeComOffsetY = this.ShapeOffsetY - localCenterOfMass.y;
			this._state.ShapeHalfSize = new Vec2(physicsBoundingBoxSizeWithoutChildren.x / 2f, physicsBoundingBoxSizeWithoutChildren.y / 2f);
			this._state.ShapeOffset = new Vec2(0f, this.ShapeComOffsetY);
			DWASimulatorParameters dwasimulatorParameters = parameters;
			this.SetTimeHorizon(dwasimulatorParameters.TimeHorizon);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00062CEC File Offset: 0x00060EEC
		void IDWAAgentDelegate.Initialize(int id)
		{
			this.Id = id;
			this.CacheDynamicParameters();
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00062CFC File Offset: 0x00060EFC
		void IDWAAgentDelegate.SetParameters(in DWASimulatorParameters parameters)
		{
			DWASimulatorParameters dwasimulatorParameters = parameters;
			this.SetTimeHorizon(dwasimulatorParameters.TimeHorizon);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00062D1D File Offset: 0x00060F1D
		float IDWAAgentDelegate.GetSafetyFactor()
		{
			return 1f;
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00062D24 File Offset: 0x00060F24
		bool IDWAAgentDelegate.CanPlanTrajectory()
		{
			return this.OwnerShip.IsAIControlled;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00062D38 File Offset: 0x00060F38
		bool IDWAAgentDelegate.HasArrivedAtTarget()
		{
			float num;
			float num2;
			return this._hasTarget && this.OwnerShip.AIController.HasArrivedAtTarget(out num, out num2);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00062D64 File Offset: 0x00060F64
		bool IDWAAgentDelegate.IsAgentEligibleNeighbor(int targetAgentId, IDWAAgentDelegate targetAgentDelegate)
		{
			using (List<MissionShip>.Enumerator enumerator = this.OwnerShip.AIController.ShipCollisionIgnoreList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.DWAAgentId == targetAgentId)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00062DC8 File Offset: 0x00060FC8
		bool IDWAAgentDelegate.IsObstacleSegmentEligibleNeighbor(IDWAObstacleVertex obstacle1, IDWAObstacleVertex obstacle2)
		{
			return true;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00062DCC File Offset: 0x00060FCC
		void IDWAAgentDelegate.OnStateUpdate()
		{
			this.CacheDynamicParameters();
			this._hasTarget = false;
			if (this.OwnerShip.IsAIControlled)
			{
				Vec2 vec;
				Vec2 vec2;
				float targetSpeed;
				this._hasTarget = this.OwnerShip.AIController.GetNextTarget(out vec, out vec2, out targetSpeed);
				if (this._hasTarget)
				{
					this.CacheShipTrajectoryData(vec, vec2, targetSpeed);
				}
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00062E22 File Offset: 0x00061022
		void IDWAAgentDelegate.UpdateSelectedAction(float dV, float dOmega)
		{
			if (this.OwnerShip.IsAIControlled)
			{
				this.OwnerShip.AIController.UpdateTrajectory(dV, dOmega);
			}
			this._selectedAction = new ValueTuple<float, float>(dV, dOmega);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00062E50 File Offset: 0x00061050
		float IDWAAgentDelegate.GetGoalDirection(out Vec2 goalDir)
		{
			goalDir = this._shipToTargetDir;
			return this._shipToTargetDistance;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00062E64 File Offset: 0x00061064
		[return: TupleElementNames(new string[]
		{
			"dV",
			"dOmega"
		})]
		ValueTuple<float, float> IDWAAgentDelegate.GetSelectedAction()
		{
			return this._selectedAction;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00062E6C File Offset: 0x0006106C
		float IDWAAgentDelegate.ComputeGoalCost(int sampleIndex, in DWAAgentState sampleState, [TupleElementNames(new string[]
		{
			"distance",
			"amount"
		})] ValueTuple<float, float> targetOcclusion)
		{
			if (!this._hasTarget)
			{
				return 0f;
			}
			float num = 8f;
			float num2 = 16f;
			float num3 = 16f;
			float num4 = 1f;
			float num5 = 0.5f;
			float num6 = 0.1f;
			DWAAgentState dwaagentState = sampleState;
			Vec2 shapeCenter = dwaagentState.ShapeCenter;
			Vec2 direction = sampleState.Direction;
			Vec2 linearVelocity = sampleState.LinearVelocity;
			Vec2 vb;
			Vec2 va = vb = this._targetPos - shapeCenter;
			float num7 = vb.Normalize();
			if (num7 <= 1E-06f)
			{
				vb = this._targetHeadingDir;
			}
			float distance = MathF.Abs(Vec2.DotProduct(va, this._shipToTargetNormalDir));
			float x = sampleState.ShapeHalfSize.x;
			float y = sampleState.ShapeHalfSize.y;
			float num8 = 2f * y;
			float num9 = MBMath.SmoothStep(0.15f, 0.85f, targetOcclusion.Item2);
			float num10 = DWAHelpers.GateNear(targetOcclusion.Item1, num8, num8);
			float num11 = MathF.Clamp(num9 * num10, 0f, 1f);
			float num12 = 1f - num11;
			float num13 = this._timeHorizon * this.MaxLinearSpeed;
			float num14 = this._shipToTargetDistance - num7;
			float num15 = 0f;
			if (num14 >= 0f)
			{
				float a = MathF.Min(this._shipToTargetDistance, num13);
				num15 = MathF.Clamp(num14 / MathF.Max(a, 0.001f), 0f, 1f);
			}
			float num16 = num * (1f - num15);
			float num17 = 0f;
			if (num14 < 0f)
			{
				num17 = -num14 / num13;
				num17 = MathF.Min(num17, 1f);
			}
			float num18 = num2 * num17;
			float num19 = MathF.Clamp(Vec2.DotProduct(direction, this._targetHeadingDir), -1f, 1f);
			float num20 = MathF.Clamp(Vec2.DotProduct(direction, vb), -1f, 1f);
			float num21 = 0.5f * (1f - num19);
			float num22 = 0.5f * (1f - num20);
			float num23 = DWAHelpers.GateNear(distance, 0.5f * x, 0.5f * x);
			float num24 = num23 * num21 + (1f - num23) * num22;
			float num25 = 0.2f + 0.8f * DWAHelpers.GateNear(num7, 2.5f * num8, x);
			float num26 = num3 * (num12 * num12) * num25 * num24;
			float num27 = MathF.Clamp(Vec2.DotProduct(linearVelocity, direction) / this.MaxLinearSpeed, -1f, 1f);
			float num28 = DWAHelpers.GateFar(num7, 2f * num8, num8);
			float num29 = num4 * num12 * num28 * MathF.Max(0f, -num27);
			float num30 = Vec2.DotProduct(linearVelocity, this._targetHeadingDir);
			float value = MathF.Abs(this._targetSpeed - num30) / this.MaxLinearSpeed;
			float num31 = DWAHelpers.GateNear(num7, 3f * num8, num8);
			float num32 = num5 * num12 * num31 * MathF.Clamp(value, 0f, 1f);
			Vec2 vb2 = this.OwnerShip.Scene.GetGlobalWindVelocity();
			if (vb2.Normalize() <= 1E-06f)
			{
				vb2 = this._targetHeadingDir;
			}
			float num33 = MathF.Clamp(Vec2.DotProduct(direction, vb2), -1f, 1f);
			float num34 = 0.5f * (1f - num33);
			float num35 = DWAHelpers.GateFar(num7, 2f * num8, num8);
			float num36 = num6 * num12 * num35 * num34;
			return num16 + num18 + num26 + num29 + num32 + num36;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000631D0 File Offset: 0x000613D0
		void IDWAAgentDelegate.ComputeExternalAccelerationsOnState(float dt, in DWAAgentState state, out Vec2 extLinearAcc, out float extAngularAcc)
		{
			extLinearAcc = Vec2.Zero;
			extAngularAcc = 0f;
			MatrixFrame matrixFrame = default(MatrixFrame);
			DWAAgentState dwaagentState = state;
			matrixFrame.origin = dwaagentState.Position3D;
			Vec2 vec = state.Direction;
			matrixFrame.rotation.f = vec.ToVec3(0f);
			matrixFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			NavalPhysics physics = this.OwnerShip.Physics;
			NavalPhysics.BuoyancyComputationResult buoyancyComputationResult = default(NavalPhysics.BuoyancyComputationResult);
			buoyancyComputationResult.NetGlobalBuoyancyForce = physics.Mass * -MBGlobals.GravitationalAcceleration;
			buoyancyComputationResult.SimulatingAirFriction = true;
			buoyancyComputationResult.SubmergedHeightFactor = 1f;
			buoyancyComputationResult.SubmergedFloaterCountFactor = 1f;
			buoyancyComputationResult.PitchSubmergedAreaFactor = 1f;
			buoyancyComputationResult.RollSubmergedAreaFactor = 1f;
			NavalPhysics.DragForceComputationResult dragForceComputationResult = default(NavalPhysics.DragForceComputationResult);
			MatrixFrame matrixFrame2;
			matrixFrame2.rotation = matrixFrame.rotation;
			Vec3 vec2 = physics.LocalCenterOfMass;
			matrixFrame2.origin = matrixFrame.TransformToParent(vec2);
			int substepCount = 1;
			vec2 = state.AngularVelocity * Vec3.Up;
			Vec3 vec3 = physics.MassSpaceInertia;
			NavalPhysics.ComputeAngularDrag(dt, substepCount, vec2, matrixFrame2, vec3, physics.PhysicsParameters, buoyancyComputationResult, physics.AngularDragTerm, physics.AngularDampingTerm, physics.AngularDragYSideComponentTerm, physics.AngularDampingYSideComponentTerm, ref dragForceComputationResult);
			int substepCount2 = 1;
			vec = state.LinearVelocity;
			vec2 = vec.ToVec3(0f);
			float mass = physics.Mass;
			vec3 = physics.LocalCenterOfMass;
			ref readonly NavalPhysics.NavalPhysicsParameters physicsParameters = ref physics.PhysicsParameters;
			LinearFrictionTerm linearDragTerm = physics.LinearDragTerm;
			LinearFrictionTerm linearDampingTerm = physics.LinearDampingTerm;
			LinearFrictionTerm constantLinearDampingTerm = physics.ConstantLinearDampingTerm;
			float num;
			NavalPhysics.ComputeLinearDrag(dt, substepCount2, vec2, matrixFrame, mass, vec3, physicsParameters, buoyancyComputationResult, linearDragTerm, linearDampingTerm, constantLinearDampingTerm, physics.MinFloaterEntitialBottomPos, physics.MaxFloaterEntitialTopPos, ref dragForceComputationResult, out num);
			extLinearAcc += (dragForceComputationResult.LateralDragForceGlobal.AsVec2 + dragForceComputationResult.LongitudinalDragForceGlobal.AsVec2) / physics.Mass;
			extAngularAcc += dragForceComputationResult.AngularDragTorqueGlobal.z / physics.MassSpaceInertia.z;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x000633DC File Offset: 0x000615DC
		private void CacheDynamicParameters()
		{
			MatrixFrame globalFrame = this.OwnerShip.GlobalFrame;
			this._state.Position = globalFrame.origin.AsVec2;
			this._state.PositionZ = globalFrame.origin.z;
			this._state.Direction = globalFrame.rotation.f.AsVec2.Normalized();
			this._state.LinearVelocity = this.OwnerShip.Physics.LinearVelocity.AsVec2;
			this._state.AngularVelocity = this.OwnerShip.Physics.AngularVelocity.z;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00063489 File Offset: 0x00061689
		private static float ComputeDetectionRadius(float halfLength, float timeHorizon, float maxLinearSpeed)
		{
			return 4f * halfLength + timeHorizon * maxLinearSpeed;
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00063498 File Offset: 0x00061698
		private void CacheShipTrajectoryData(in Vec2 targetPos, in Vec2 targetDir, float targetSpeed)
		{
			this._targetPos = targetPos;
			this._targetSpeed = targetSpeed;
			Vec2 vec = this.OwnerShip.GlobalFrame.rotation.f.AsVec2.Normalized();
			this._shipToTargetDir = this._targetPos - this.State.Position;
			this._shipToTargetDistance = this._shipToTargetDir.Normalize();
			if (this._shipToTargetDistance <= 1E-06f)
			{
				this._shipToTargetDir = vec;
				this._shipToTargetDistance = 0f;
			}
			this._targetHeadingDir = targetDir;
			if (this._targetHeadingDir.Normalize() <= 1E-06f)
			{
				this._targetHeadingDir = vec;
			}
			this._dotShipFwdToTargetHeading = Vec2.DotProduct(vec, this._targetHeadingDir);
			Vec2 vec2 = this.State.Position - this._targetPos;
			Vec2 vec3 = Vec2.DotProduct(vec2, this._targetHeadingDir) * this._targetHeadingDir;
			Vec2 v = vec2 - vec3;
			if (vec3.LengthSquared >= 1E-05f)
			{
				this._shipToTargetTangentDir = -vec3;
				this._shipToTargetTangentDir.Normalize();
			}
			else
			{
				this._shipToTargetTangentDir = -this._targetHeadingDir;
			}
			if (v.LengthSquared >= 1E-05f)
			{
				this._shipToTargetNormalDir = -v;
				return;
			}
			this._shipToTargetNormalDir = (-this._targetHeadingDir).LeftVec();
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00063605 File Offset: 0x00061805
		private void SetTimeHorizon(float timeHorizon)
		{
			this._timeHorizon = timeHorizon;
			this._detectionRadius = ShipDWAAgentDelegate.ComputeDetectionRadius(this._state.ShapeHalfSize.y, timeHorizon, this.OwnerShip.MissionShipObject.MaxLinearSpeed);
		}

		// Token: 0x040007B3 RID: 1971
		private DWAAgentState _state;

		// Token: 0x040007B4 RID: 1972
		private float _detectionRadius;

		// Token: 0x040007B5 RID: 1973
		private bool _hasTarget;

		// Token: 0x040007B6 RID: 1974
		private Vec2 _targetPos;

		// Token: 0x040007B7 RID: 1975
		private Vec2 _targetHeadingDir;

		// Token: 0x040007B8 RID: 1976
		private Vec2 _shipToTargetDir;

		// Token: 0x040007B9 RID: 1977
		private Vec2 _shipToTargetNormalDir;

		// Token: 0x040007BA RID: 1978
		private Vec2 _shipToTargetTangentDir;

		// Token: 0x040007BB RID: 1979
		private float _dotShipFwdToTargetHeading;

		// Token: 0x040007BC RID: 1980
		private float _targetSpeed;

		// Token: 0x040007BD RID: 1981
		private float _shipToTargetDistance;

		// Token: 0x040007BE RID: 1982
		private float _timeHorizon;

		// Token: 0x040007BF RID: 1983
		[TupleElementNames(new string[]
		{
			"dV",
			"dOmega"
		})]
		private ValueTuple<float, float> _selectedAction;
	}
}
