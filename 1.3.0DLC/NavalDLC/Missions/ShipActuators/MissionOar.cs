using System;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000092 RID: 146
	public class MissionOar
	{
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x000472CF File Offset: 0x000454CF
		public MissionShip OwnerShip { get; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x000472D7 File Offset: 0x000454D7
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x000472DF File Offset: 0x000454DF
		public float VisualPhase { get; private set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x000472E8 File Offset: 0x000454E8
		public Vec3 GateOffset
		{
			get
			{
				return this._oarGateOffset;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x000472F0 File Offset: 0x000454F0
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x000472F8 File Offset: 0x000454F8
		public float Extraction { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00047301 File Offset: 0x00045501
		public bool IsRetracted
		{
			get
			{
				return this.Extraction <= 0f;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00047313 File Offset: 0x00045513
		public bool IsExtracted
		{
			get
			{
				return this.Extraction >= 1f;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00047325 File Offset: 0x00045525
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0004732D File Offset: 0x0004552D
		public bool IsUsed { get; private set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00047336 File Offset: 0x00045536
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x0004733E File Offset: 0x0004553E
		public bool IsRetracting { get; private set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x00047347 File Offset: 0x00045547
		public Vec3 BladeContact
		{
			get
			{
				if (!this._bladeContact.IsValid)
				{
					this._bladeContact = this.ComputeBladeContactPosition(true);
				}
				return this._bladeContact;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x00047369 File Offset: 0x00045569
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00047371 File Offset: 0x00045571
		public OarDeckParameters DeckParameters { get; private set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0004737A File Offset: 0x0004557A
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x00047382 File Offset: 0x00045582
		public float ForceMultiplierFromUserAgent { get; private set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0004738B File Offset: 0x0004558B
		public float NeededRevolutionRate
		{
			get
			{
				return this._sidePhaseData.NeededRevolutionRate;
			}
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00047398 File Offset: 0x00045598
		private MissionOar(MissionShip ownerShip, GameEntity entity, OarDeckParameters deckParameters, OarSidePhaseController phaseData)
		{
			this.OwnerShip = ownerShip;
			this.DeckParameters = deckParameters;
			this._ownerSceneCached = this.OwnerShip.Scene;
			MatrixFrame globalFrame = entity.GetGlobalFrame();
			MatrixFrame matrixFrame = this.OwnerShip.GameEntity.GetGlobalFrame().TransformToLocal(globalFrame);
			this._oarGateOffset = matrixFrame.origin;
			this._sidePhaseData = phaseData;
			this.VisualPhase = this._sidePhaseData.VisualPhase;
			this.ReRandomizeVisualParameters(-1);
			this._phaseDelayForSlowDown = 0f;
			this.Extraction = 1f;
			this.IsRetracting = false;
			this.IsUsed = true;
			this._slowDownPhaseMultiplier = 1f;
			this._slowDownPhaseDuration = 0f;
			this._timeLeftToCheckForCloseShipsForRetraction = 0f;
			this.ForceMultiplierFromUserAgent = 1f;
			if (!this._ownerSceneCached.IsEditorScene())
			{
				MatrixFrame identity = MatrixFrame.Identity;
				this._oarWaterParticleSmall = ParticleSystem.CreateParticleSystemAttachedToEntity("psys_naval_oar_on_move_small", ownerShip.GameEntity, ref identity);
				this._oarWaterParticleSmall.SetEnable(false);
			}
			for (int i = 0; i < 4; i++)
			{
				this._splashFoamDecals[i] = new MissionOar.OarFoamDecal();
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x000474D8 File Offset: 0x000456D8
		private void ReRandomizeVisualParameters(int userAgentIndex)
		{
			uint seed;
			if (userAgentIndex >= 0)
			{
				seed = (uint)userAgentIndex;
			}
			else
			{
				seed = (uint)((this._oarGateOffset.x + this._oarGateOffset.y + this._oarGateOffset.z) * 1000f);
			}
			this._oarEffectsRandom = new MBFastRandom(seed);
			this._phaseDelayOffset = this._oarEffectsRandom.NextFloatRanged(-10f, 10f) * 0.017453292f;
			this._phaseDelayOffsetTimeScale = this._oarEffectsRandom.NextFloatRanged(0.5f, 1.2f);
			this._visualVerticalBaseAngleOffset = this._oarEffectsRandom.NextFloatRanged(-0.02617994f, 0.02617994f);
			this._visualVerticalAngleMultiplier = this._oarEffectsRandom.NextFloatRanged(1f, 1.1f);
			this._visualLateralAngleMultiplier = this._oarEffectsRandom.NextFloatRanged(0.95f, 1.01f);
			this._visualOarConstantRollAngle = this._oarEffectsRandom.NextFloatRanged(-0.05235988f, 0.05235988f);
			this._visualOarRollAnimationAngleFactor = this._oarEffectsRandom.NextFloatRanged(0.7f, 1f);
			this._visualOarRollAnimationIndex = this._oarEffectsRandom.Next(MissionOar.OarRollAnimManager.RollAnimations.Length);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x000475FF File Offset: 0x000457FF
		public void SetUsed(bool newIsUsed, int userAgentIndex)
		{
			if (this.IsUsed != newIsUsed)
			{
				this.SetRetractOars(this.IsUsed);
				this.IsUsed = newIsUsed;
				if (this.IsUsed)
				{
					this.ReRandomizeVisualParameters(userAgentIndex);
				}
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0004762C File Offset: 0x0004582C
		public void SetRetractOars(bool value)
		{
			this.IsRetracting = value;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00047635 File Offset: 0x00045835
		public void SetSlowDownPhaseForDuration(float slowDownMultiplier, float slowDownDuration)
		{
			this._slowDownPhaseMultiplier = slowDownMultiplier;
			this._slowDownPhaseDuration = slowDownDuration;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00047648 File Offset: 0x00045848
		public void OnParallelTick(float dt)
		{
			float num = this.Extraction;
			if (this.IsRetracting)
			{
				num -= dt * this.DeckParameters.RetractionRate;
				num = MathF.Max(0f, num);
			}
			else
			{
				num += dt * this.DeckParameters.RetractionRate;
				num = MathF.Min(num, 1f);
			}
			this.Extraction = num;
			float num2 = 0f;
			if (!this.IsRetracted)
			{
				float currentTime = Mission.Current.CurrentTime;
				num2 = this._phaseDelayOffset * MathF.Sin(currentTime * this._phaseDelayOffsetTimeScale) * num;
			}
			float num3 = MBMath.WrapAngleSafe(this._sidePhaseData.VisualPhase + num2);
			if (this._slowDownPhaseDuration > 0f || this._phaseDelayForSlowDown != 0f)
			{
				this._slowDownPhaseDuration -= dt;
				if (this._slowDownPhaseDuration > 0f)
				{
					this._phaseDelayForSlowDown -= this._sidePhaseData.PhaseRate * dt * (1f - this._slowDownPhaseMultiplier);
					this._phaseDelayForSlowDown = MBMath.WrapAngleSafe(this._phaseDelayForSlowDown);
				}
				else
				{
					this._slowDownPhaseDuration = 0f;
					float phaseDelayForSlowDown = this._phaseDelayForSlowDown;
					this._phaseDelayForSlowDown += this._sidePhaseData.PhaseRate * dt * (1f - this._slowDownPhaseMultiplier);
					this._phaseDelayForSlowDown = MBMath.WrapAngleSafe(this._phaseDelayForSlowDown);
					if (phaseDelayForSlowDown * this._phaseDelayForSlowDown <= 0f && MathF.Abs(phaseDelayForSlowDown) < 1.5707964f && MathF.Abs(this._phaseDelayForSlowDown) < 1.5707964f)
					{
						this._phaseDelayForSlowDown = 0f;
					}
				}
			}
			num3 += this._phaseDelayForSlowDown;
			this.VisualPhase = MBMath.WrapAngleSafe(num3);
			this.TickFoamDecals(dt);
			MatrixFrame matrixFrame = this.OwnerShip.GlobalFrame;
			Vec3 vec = matrixFrame.TransformToParent(this._bladeContact);
			if (this.IsExtracted && MBMath.IsBetweenInclusive(this.VisualPhase, -0.87266463f, 0.87266463f))
			{
				if (this._wakeActive)
				{
					float lastSubmergedHeightFactorForActuators = this._sidePhaseData.GetLastSubmergedHeightFactorForActuators();
					if (this._sidePhaseData.CycleArcSizeMult > 0.5f && lastSubmergedHeightFactorForActuators > 0.01f)
					{
						float num4 = (1f - this._sidePhaseData.LastSlowDownFactor * this._sidePhaseData.LastSlowDownFactor * this._sidePhaseData.LastSlowDownFactor + 0.4f) * 0.25f * dt * lastSubmergedHeightFactorForActuators;
						this._ownerSceneCached.AddWaterWakeWithCapsule(this._lastGlobalBladeContact, 0.90000004f, vec, num4, num4, 0f);
					}
					if (lastSubmergedHeightFactorForActuators > 0.01f && this._sidePhaseData.CycleArcSizeMult > 0.5f && (MBMath.IsBetweenInclusive(this.VisualPhase, -0.87266463f, -0.5235988f) || MBMath.IsBetweenInclusive(this.VisualPhase, 0.17453295f, 0.87266463f)))
					{
						MatrixFrame globalFrame = this.OwnerShip.GameEntity.GetGlobalFrame();
						MatrixFrame identity = MatrixFrame.Identity;
						identity.rotation.s = globalFrame.rotation.s;
						if (this.GateOffset.x < 0f)
						{
							identity.rotation.s = identity.rotation.s * -1f;
						}
						identity.rotation.s.z = 0f;
						identity.rotation.s.Normalize();
						identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
						identity.origin = vec;
						identity.origin.z = this._ownerSceneCached.GetWaterLevelAtPosition(identity.origin.AsVec2, true, false);
						ParticleSystem oarWaterParticleSmall = this._oarWaterParticleSmall;
						matrixFrame = globalFrame.TransformToLocalNonOrthogonal(identity);
						oarWaterParticleSmall.SetLocalFrame(matrixFrame);
						this._oarWaterParticleSmall.SetEnable(true);
						if (!this._decalSpawned)
						{
							if (this._oarEffectsRandom.NextFloat() > 0.4f)
							{
								this.SpawnNewDecal(vec);
							}
							this._decalSpawned = true;
						}
					}
					else
					{
						this._oarWaterParticleSmall.SetEnable(false);
					}
				}
				this._wakeActive = true;
			}
			else
			{
				this._oarWaterParticleSmall.SetEnable(false);
				this._wakeActive = false;
				this._decalSpawned = false;
			}
			this._lastGlobalBladeContact = vec;
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00047A86 File Offset: 0x00045C86
		private void SpawnNewDecal(in Vec3 spawnPosition)
		{
			this._splashFoamDecals[this._nextDecalIndexToUse].Fill(spawnPosition, this.OwnerShip);
			this._nextDecalIndexToUse = (this._nextDecalIndexToUse + 1) % 4;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00047AB4 File Offset: 0x00045CB4
		private void TickFoamDecals(float dt)
		{
			MissionOar.OarFoamDecal[] splashFoamDecals = this._splashFoamDecals;
			for (int i = 0; i < splashFoamDecals.Length; i++)
			{
				splashFoamDecals[i].Tick(dt, this.OwnerShip);
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00047AE8 File Offset: 0x00045CE8
		public void FixedUpdate(float fixedDt, in MatrixFrame shipGlobalFrame, [TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})] MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> nearbyShips)
		{
			if (!this.IsUsed)
			{
				this.IsRetracting = true;
				this._timeLeftToCheckForCloseShipsForRetraction = 0f;
			}
			else
			{
				this._timeLeftToCheckForCloseShipsForRetraction -= fixedDt;
				if (this._timeLeftToCheckForCloseShipsForRetraction < 0f)
				{
					this._timeLeftToCheckForCloseShipsForRetraction = this._oarEffectsRandom.NextFloatRanged(0.15f, 0.2f);
					this.IsRetracting = false;
					MatrixFrame matrixFrame = shipGlobalFrame;
					Vec3 vec = matrixFrame.TransformToParent(this._oarGateOffset);
					foreach (ValueTuple<MissionShip, OarSidePhaseController.OarSide> valueTuple in nearbyShips)
					{
						if (this._sidePhaseData.Side == valueTuple.Item2)
						{
							MissionShip item = valueTuple.Item1;
							Vec3 v = item.GameEntity.GetBodyWorldTransform().TransformToLocal(vec);
							Vec3 closestPointToBoundingBox = item.Physics.GetClosestPointToBoundingBox(v);
							float num = this.DeckParameters.OarLength + this.DeckParameters.RetractionOffset;
							if (closestPointToBoundingBox.DistanceSquared(v) < num * num)
							{
								this.IsRetracting = true;
								break;
							}
						}
					}
				}
			}
			this._bladeContact = this.ComputeBladeContactPosition(true);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00047C28 File Offset: 0x00045E28
		public Vec3 ComputeBladeContactPosition(bool ignoreRetraction = true)
		{
			float retraction = ignoreRetraction ? 1f : this.Extraction;
			return MissionOar.ComputeBladeContactPositionAux(this._oarGateOffset, this.DeckParameters, this._sidePhaseData.Phase, retraction, 0f, 1f, 1f);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00047C74 File Offset: 0x00045E74
		public Vec3 ComputeBladeVisualContactPosition(bool ignoreRetraction = true)
		{
			float retraction = ignoreRetraction ? 1f : this.Extraction;
			float verticalBaseAngleOffset = this._sidePhaseData.VisualVerticalBaseAngleOffsetFromShipRoll + this._visualVerticalBaseAngleOffset;
			float verticalAngleMultiplier = this._sidePhaseData.CycleArcSizeMult * this._visualVerticalAngleMultiplier;
			float visualLateralAngleMultiplier = this._visualLateralAngleMultiplier;
			return MissionOar.ComputeBladeContactPositionAux(this._oarGateOffset, this.DeckParameters, this.VisualPhase, retraction, verticalBaseAngleOffset, verticalAngleMultiplier, visualLateralAngleMultiplier);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00047CDC File Offset: 0x00045EDC
		public static Vec3 ComputeBladeContactPositionAux(in Vec3 gateOffset, OarDeckParameters deckParameters, float phase = 0f, float retraction = 1f, float verticalBaseAngleOffset = 0f, float verticalAngleMultiplier = 1f, float lateralAngleMultiplier = 1f)
		{
			int num = MathF.Sign(gateOffset.x);
			Vec3 vec = new Vec3((float)num * deckParameters.OarLength * retraction, 0f, 0f, -1f);
			float verticalRotationAngle = deckParameters.VerticalRotationAngle * verticalAngleMultiplier;
			float lateralRotationAngle = deckParameters.LateralRotationAngle * lateralAngleMultiplier;
			float a = (float)num * MissionOar.GetVerticalAngle(phase, deckParameters.VerticalBaseAngle + verticalBaseAngleOffset, verticalRotationAngle);
			float a2 = (float)num * MissionOar.GetLateralAngle(phase, deckParameters.LateralBaseAngle, lateralRotationAngle);
			float num2;
			float num3;
			MathF.SinCos(a, out num2, out num3);
			vec.z = -vec.x * num2;
			vec.x *= num3;
			MathF.SinCos(a2, out num2, out num3);
			vec.y = vec.x * num2;
			vec.x *= num3;
			return gateOffset + vec;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00047DAC File Offset: 0x00045FAC
		public Vec3 ComputeBladeContactVelocity(bool ignoreRetraction = false)
		{
			float retraction = ignoreRetraction ? 1f : this.Extraction;
			return MissionOar.ComputeBladeContactVelocityAux(this.DeckParameters, this._sidePhaseData.Phase, this._sidePhaseData.PhaseRate, retraction);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00047DEC File Offset: 0x00045FEC
		public static Vec3 ComputeBladeContactVelocityAux(OarDeckParameters deckParameters, float phase, float phaseRate, float retraction = 1f)
		{
			float verticalAngle = MissionOar.GetVerticalAngle(phase, deckParameters.VerticalBaseAngle, deckParameters.VerticalRotationAngle);
			float lateralAngle = MissionOar.GetLateralAngle(phase, deckParameters.LateralBaseAngle, deckParameters.LateralRotationAngle);
			float num = MathF.Sin(-phase) * deckParameters.VerticalRotationAngle * phaseRate;
			float num2 = -MathF.Cos(-phase) * deckParameters.LateralRotationAngle * phaseRate;
			float num3 = MathF.Sin(verticalAngle);
			float num4 = MathF.Cos(verticalAngle);
			float num5 = MathF.Sin(lateralAngle);
			float num6 = MathF.Cos(lateralAngle);
			float num7 = retraction * deckParameters.OarLength;
			float x = -num7 * num3 * num * num6 - num7 * num4 * num5 * num2;
			float y = -num7 * num3 * num * num5 + num7 * num4 * num6 * num2;
			float z = -num7 * num4 * num;
			return new Vec3(x, y, z, -1f);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00047EAD File Offset: 0x000460AD
		public static float GetVerticalAngle(float phase, float verticalBaseAngle, float verticalRotationAngle)
		{
			return verticalBaseAngle + MathF.Cos(-phase) * verticalRotationAngle;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00047EBA File Offset: 0x000460BA
		public static float GetLateralAngle(float phase, float lateralBaseAngle, float lateralRotationAngle)
		{
			return lateralBaseAngle + MathF.Sin(-phase) * lateralRotationAngle;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00047EC7 File Offset: 0x000460C7
		public static MissionOar CreateShipOar(MissionShip ownerShip, GameEntity entity, OarDeckParameters deckParameters, OarSidePhaseController sidePhase)
		{
			return new MissionOar(ownerShip, entity, deckParameters, sidePhase);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00047ED4 File Offset: 0x000460D4
		public MatrixFrame ComputeOarEntityFrame(float dt, in MatrixFrame oarMachineLocalFrame, in MatrixFrame oarEntityLocalFrame, in MatrixFrame _oarExtractedEntitialFrame, in MatrixFrame _oarRetractedEntitialFrame, float _lastIdleTime, bool forUnmanned)
		{
			Vec3 vec = this.ComputeBladeVisualContactPosition(true);
			MatrixFrame matrixFrame = oarMachineLocalFrame;
			Vec3 v = matrixFrame.TransformToLocal(vec);
			Mat3 mat;
			if (this.IsExtracted)
			{
				float currentTime = Mission.Current.CurrentTime;
				MatrixFrame matrixFrame2 = _oarExtractedEntitialFrame;
				matrixFrame2.rotation.f = v - matrixFrame2.origin;
				matrixFrame2.rotation.Orthonormalize();
				float num = this._phaseDelayOffset * MathF.Sin(currentTime * this._phaseDelayOffsetTimeScale);
				float num2 = this.ComputeOarRollAccordingToPhase(MBMath.WrapAngleSafe(num + this.VisualPhase)) * this._visualOarRollAnimationAngleFactor + this._visualOarConstantRollAngle;
				if (this._sidePhaseData.Side == OarSidePhaseController.OarSide.Left)
				{
					num2 *= -1f;
				}
				matrixFrame2.rotation.RotateAboutForward(num2);
				float num3 = currentTime - _lastIdleTime;
				if (num3 < 1.5f)
				{
					Quaternion to = matrixFrame2.rotation.ToQuaternion();
					mat = _oarExtractedEntitialFrame.rotation;
					Quaternion from = mat.ToQuaternion();
					matrixFrame2.rotation = Quaternion.Slerp(from, to, num3 / 1.5f).ToMat3();
					matrixFrame2.rotation.Orthonormalize();
				}
				return matrixFrame2;
			}
			Vec3 vec2;
			if (this.IsRetracted)
			{
				MatrixFrame matrixFrame3 = _oarRetractedEntitialFrame;
				if (forUnmanned)
				{
					Vec2 asVec = matrixFrame3.origin.AsVec2;
					vec2 = _oarExtractedEntitialFrame.origin;
					Vec2 vb = asVec - vec2.AsVec2;
					matrixFrame3.origin.z = _oarExtractedEntitialFrame.origin.z + (float)MathF.Sign(Vec2.DotProduct(matrixFrame3.rotation.f.AsVec2, vb)) * (vb.Length / matrixFrame3.rotation.f.AsVec2.Length) * matrixFrame3.rotation.f.z;
				}
				else
				{
					float z = _oarExtractedEntitialFrame.origin.z;
					Vec2 asVec2 = matrixFrame3.origin.AsVec2;
					vec2 = _oarExtractedEntitialFrame.origin;
					matrixFrame3.origin.z = z + asVec2.Distance(vec2.AsVec2) / matrixFrame3.rotation.f.AsVec2.Length * matrixFrame3.rotation.f.z;
				}
				return matrixFrame3;
			}
			mat = oarEntityLocalFrame.rotation;
			Quaternion to2 = mat.ToQuaternion();
			Quaternion quaternion;
			if (!this.IsRetracting)
			{
				mat = _oarExtractedEntitialFrame.rotation;
				quaternion = mat.ToQuaternion();
			}
			else
			{
				mat = _oarRetractedEntitialFrame.rotation;
				quaternion = mat.ToQuaternion();
			}
			Quaternion from2 = quaternion;
			mat = Quaternion.Slerp(from2, to2, MathF.Pow(2f, dt * -3f)).ToMat3();
			vec2 = Vec3.Lerp(_oarRetractedEntitialFrame.origin, _oarExtractedEntitialFrame.origin, this.Extraction);
			MatrixFrame matrixFrame4 = new MatrixFrame(ref mat, ref vec2);
			matrixFrame4.rotation.Orthonormalize();
			if (forUnmanned)
			{
				Vec2 asVec3 = matrixFrame4.origin.AsVec2;
				vec2 = _oarExtractedEntitialFrame.origin;
				Vec2 vb2 = asVec3 - vec2.AsVec2;
				matrixFrame4.origin.z = _oarExtractedEntitialFrame.origin.z + (float)MathF.Sign(Vec2.DotProduct(matrixFrame4.rotation.f.AsVec2, vb2)) * (vb2.Length / matrixFrame4.rotation.f.AsVec2.Length) * matrixFrame4.rotation.f.z;
			}
			else
			{
				float z2 = _oarExtractedEntitialFrame.origin.z;
				Vec2 asVec2 = matrixFrame4.origin.AsVec2;
				vec2 = _oarExtractedEntitialFrame.origin;
				matrixFrame4.origin.z = z2 + asVec2.Distance(vec2.AsVec2) / matrixFrame4.rotation.f.AsVec2.Length * matrixFrame4.rotation.f.z;
			}
			return matrixFrame4;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x000482B0 File Offset: 0x000464B0
		private float ComputeOarRollAccordingToPhase(float phase)
		{
			MissionOar.OarRollAnimKeyFrame[] array = MissionOar.OarRollAnimManager.RollAnimations[this._visualOarRollAnimationIndex];
			float num = (phase + 3.1415927f) / 6.2831855f;
			if (num >= 1f)
			{
				num -= 1f;
			}
			float result = 0f;
			for (int i = 0; i < array.Length - 1; i++)
			{
				MissionOar.OarRollAnimKeyFrame oarRollAnimKeyFrame = array[i];
				MissionOar.OarRollAnimKeyFrame oarRollAnimKeyFrame2 = array[i + 1];
				if (oarRollAnimKeyFrame.KeyProgress <= num && num < oarRollAnimKeyFrame2.KeyProgress)
				{
					float num2 = oarRollAnimKeyFrame2.KeyProgress - oarRollAnimKeyFrame.KeyProgress;
					float amount = (num - oarRollAnimKeyFrame.KeyProgress) / num2;
					result = MathF.Lerp(oarRollAnimKeyFrame.RollAngleInRad, oarRollAnimKeyFrame2.RollAngleInRad, amount, 1E-05f);
					break;
				}
			}
			return result;
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00048363 File Offset: 0x00046563
		public void SetOarForceMultiplierFromUserAgent(float forceMultiplierFromUserAgent)
		{
			this.ForceMultiplierFromUserAgent = forceMultiplierFromUserAgent;
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0004836C File Offset: 0x0004656C
		public void OnPilotAssignedDuringSpawn()
		{
			this.IsRetracting = false;
			this.Extraction = 1f;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00048380 File Offset: 0x00046580
		public bool IsInRowingMotion()
		{
			return this._sidePhaseData.IsInRowingMotion();
		}

		// Token: 0x040005D6 RID: 1494
		private const int NumberOfFoamDecals = 4;

		// Token: 0x040005D9 RID: 1497
		private float _phaseDelayForSlowDown;

		// Token: 0x040005DA RID: 1498
		private float _phaseDelayOffset;

		// Token: 0x040005DB RID: 1499
		private float _phaseDelayOffsetTimeScale;

		// Token: 0x040005DC RID: 1500
		private float _visualVerticalBaseAngleOffset;

		// Token: 0x040005DD RID: 1501
		private float _visualVerticalAngleMultiplier;

		// Token: 0x040005DE RID: 1502
		private float _visualLateralAngleMultiplier;

		// Token: 0x040005DF RID: 1503
		private float _visualOarConstantRollAngle;

		// Token: 0x040005E0 RID: 1504
		private float _visualOarRollAnimationAngleFactor;

		// Token: 0x040005E1 RID: 1505
		private int _visualOarRollAnimationIndex;

		// Token: 0x040005E2 RID: 1506
		private float _slowDownPhaseMultiplier;

		// Token: 0x040005E3 RID: 1507
		private float _slowDownPhaseDuration;

		// Token: 0x040005E7 RID: 1511
		private readonly MissionOar.OarFoamDecal[] _splashFoamDecals = new MissionOar.OarFoamDecal[4];

		// Token: 0x040005E8 RID: 1512
		private int _nextDecalIndexToUse;

		// Token: 0x040005E9 RID: 1513
		private Vec3 _bladeContact = Vec3.Invalid;

		// Token: 0x040005EA RID: 1514
		private readonly Vec3 _oarGateOffset;

		// Token: 0x040005EB RID: 1515
		private OarSidePhaseController _sidePhaseData;

		// Token: 0x040005ED RID: 1517
		private float _timeLeftToCheckForCloseShipsForRetraction;

		// Token: 0x040005EF RID: 1519
		private Vec3 _lastGlobalBladeContact;

		// Token: 0x040005F0 RID: 1520
		private ParticleSystem _oarWaterParticleSmall;

		// Token: 0x040005F1 RID: 1521
		private bool _wakeActive;

		// Token: 0x040005F2 RID: 1522
		private bool _decalSpawned;

		// Token: 0x040005F3 RID: 1523
		private MBFastRandom _oarEffectsRandom;

		// Token: 0x040005F4 RID: 1524
		private Scene _ownerSceneCached;

		// Token: 0x0200021A RID: 538
		private class OarFoamDecal
		{
			// Token: 0x06001BB1 RID: 7089 RVA: 0x000B9664 File Offset: 0x000B7864
			internal OarFoamDecal()
			{
				this._splashFoamDecal = null;
				this._currentFrame = MatrixFrame.Identity;
				this._cumulativeDtTillStart = 0f;
				this._randomScale = 1f;
				this._currentSpeed = Vec3.Zero;
				this._lifeTimeRandomness = 0f;
				this._sideVectorStart = Vec3.Zero;
				this._sideVectorEnd = Vec3.Zero;
			}

			// Token: 0x06001BB2 RID: 7090 RVA: 0x000B96CC File Offset: 0x000B78CC
			internal void Tick(float dt, MissionShip ownerShip)
			{
				float num = 5.8f + this._lifeTimeRandomness;
				if (this._splashFoamDecal != null && this._cumulativeDtTillStart < num)
				{
					Vec3 vec = new Vec3(0.65f, 1f, 1f, -1f);
					Vec3 v = vec * 4.5f;
					this._cumulativeDtTillStart += dt;
					float x;
					if (this._cumulativeDtTillStart > 1.05f)
					{
						float num2 = this._cumulativeDtTillStart - 1.05f;
						x = MathF.Clamp(1f - num2 / (num - 1.05f), 0f, 1f);
					}
					else
					{
						x = MathF.Clamp(this._cumulativeDtTillStart / 1.05f, 0f, 1f);
					}
					float num3 = MathF.Pow(x, 4f);
					this._splashFoamDecal.SetAlpha(num3 * 0.17499998f + 0.475f);
					this._currentFrame.origin.z = ownerShip.Scene.GetWaterLevelAtPosition(this._currentFrame.origin.AsVec2, true, false) - 0.15f;
					this._currentFrame.origin = this._currentFrame.origin + this._currentSpeed * dt;
					Vec3 currentSpeed = this._currentSpeed;
					float num4 = currentSpeed.Normalize();
					num4 = MathF.Max(num4 - dt * 0.5f, 0f);
					this._currentSpeed = num4 * currentSpeed;
					float alpha = MathF.Clamp(this._cumulativeDtTillStart / num, 0f, 1f);
					Vec3 vec2 = Vec3.Lerp(vec, v, alpha) * this._randomScale;
					float percent = MathF.Clamp(this._cumulativeDtTillStart / num, 0f, 1f);
					Vec3 s = Vec3.Slerp(this._sideVectorStart, this._sideVectorEnd, percent);
					s.Normalize();
					this._currentFrame.rotation.s = s;
					this._currentFrame.rotation.u = Vec3.Up;
					this._currentFrame.rotation.f = -this._currentFrame.rotation.s.CrossProductWithUp();
					this._currentFrame.rotation.ApplyScaleLocal(vec2);
					this._splashFoamDecal.Frame = this._currentFrame;
				}
			}

			// Token: 0x06001BB3 RID: 7091 RVA: 0x000B991C File Offset: 0x000B7B1C
			internal void Fill(in Vec3 spawnPosition, MissionShip ownerShip)
			{
				if (this._splashFoamDecal == null)
				{
					Decal decal = Decal.CreateDecal(null);
					decal.SetMaterial(Material.GetFromResource("decal_water_foam"));
					ownerShip.Scene.AddDecalInstance(decal, "editor_set", true);
					this._splashFoamDecal = decal;
				}
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = spawnPosition;
				identity.rotation.u = Vec3.Up;
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = ownerShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(spawnPosition);
				Vec3 s = ownerShip.GameEntity.GetGlobalFrame().rotation.s;
				Vec2 asVec = s.AsVec2;
				asVec.Normalize();
				identity.rotation.s = new Vec3(asVec, 0f, -1f);
				identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
				identity.rotation.f.Normalize();
				identity.origin += (-0.5f + MBRandom.RandomFloat) * identity.rotation.f;
				identity.origin += (-0.5f + MBRandom.RandomFloat) * identity.rotation.s;
				this._cumulativeDtTillStart = 0f;
				MathF.Clamp((linearVelocityAtGlobalPointForEntityWithDynamicBody.Length - 4f) / 8f, 0f, 1f);
				float num = 1f;
				this._randomScale = (0.7f + MBRandom.RandomFloat * 0.6f) * num;
				this._splashFoamDecal.Frame = identity;
				this._splashFoamDecal.SetAlpha(0f);
				this._currentFrame = identity;
				int num2 = MBRandom.RandomInt(3);
				float vectorArgument = (float)(num2 % 2) * 0.5f;
				float vectorArgument2 = (float)(num2 / 2) * 0.5f;
				this._splashFoamDecal.SetVectorArgument(vectorArgument, vectorArgument2, -0.5f, -0.5f);
				float f = 0.1f * (-0.5f + MBRandom.RandomFloat) * 0.25f;
				float f2 = 0.2f * (0.9f + MBRandom.RandomFloat * 0.2f);
				this._currentSpeed = linearVelocityAtGlobalPointForEntityWithDynamicBody * f2 + identity.rotation.s * linearVelocityAtGlobalPointForEntityWithDynamicBody.Length * f;
				this._lifeTimeRandomness = (-0.5f + MBRandom.RandomFloat) * 2f;
				float a = 3.1415927f * (2f * MBRandom.RandomFloat - 1f);
				float a2 = -0.34906584f * (0.8f + MBRandom.RandomFloat * 0.4f);
				this._sideVectorStart = new Vec3(asVec, 0f, -1f);
				this._sideVectorStart.RotateAboutZ(a);
				this._sideVectorEnd = this._sideVectorStart;
				this._sideVectorEnd.RotateAboutZ(a2);
				Vec2 data = new Vec2(2.5f, 2.5f);
				this._splashFoamDecal.OverrideRoadBoundaryP0(data);
				Vec2 data2 = new Vec2(MBRandom.RandomFloat, MBRandom.RandomFloat);
				this._splashFoamDecal.OverrideRoadBoundaryP1(data2);
			}

			// Token: 0x04000F29 RID: 3881
			private Decal _splashFoamDecal;

			// Token: 0x04000F2A RID: 3882
			private MatrixFrame _currentFrame;

			// Token: 0x04000F2B RID: 3883
			private Vec3 _sideVectorStart;

			// Token: 0x04000F2C RID: 3884
			private Vec3 _sideVectorEnd;

			// Token: 0x04000F2D RID: 3885
			private float _cumulativeDtTillStart;

			// Token: 0x04000F2E RID: 3886
			private float _randomScale;

			// Token: 0x04000F2F RID: 3887
			private Vec3 _currentSpeed;

			// Token: 0x04000F30 RID: 3888
			private float _lifeTimeRandomness;
		}

		// Token: 0x0200021B RID: 539
		private struct OarRollAnimKeyFrame
		{
			// Token: 0x06001BB4 RID: 7092 RVA: 0x000B9C4B File Offset: 0x000B7E4B
			public OarRollAnimKeyFrame(float keyProgress, float rollAngleInRad)
			{
				this.KeyProgress = keyProgress;
				this.RollAngleInRad = rollAngleInRad;
			}

			// Token: 0x04000F31 RID: 3889
			public float KeyProgress;

			// Token: 0x04000F32 RID: 3890
			public float RollAngleInRad;
		}

		// Token: 0x0200021C RID: 540
		private static class OarRollAnimManager
		{
			// Token: 0x04000F33 RID: 3891
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.2217305f),
				new MissionOar.OarRollAnimKeyFrame(0.15f, 0.31415927f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, -0.6981317f),
				new MissionOar.OarRollAnimKeyFrame(0.73f, -1.2217305f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.2217305f)
			};

			// Token: 0x04000F34 RID: 3892
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim2 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.134464f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.134464f)
			};

			// Token: 0x04000F35 RID: 3893
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim3 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.2217305f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, 0f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0f),
				new MissionOar.OarRollAnimKeyFrame(0.75f, -0.6981317f),
				new MissionOar.OarRollAnimKeyFrame(0.88f, -1.0471976f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.2217305f)
			};

			// Token: 0x04000F36 RID: 3894
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim4 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.134464f),
				new MissionOar.OarRollAnimKeyFrame(0.27f, 0.5235988f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, 0.5235988f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.134464f)
			};

			// Token: 0x04000F37 RID: 3895
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim5 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.25f, -0.6981317f),
				new MissionOar.OarRollAnimKeyFrame(0.27f, 0.17453292f),
				new MissionOar.OarRollAnimKeyFrame(0.7f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.77f, -0.43633232f),
				new MissionOar.OarRollAnimKeyFrame(1f, -0.34906584f)
			};

			// Token: 0x04000F38 RID: 3896
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim6 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.134464f),
				new MissionOar.OarRollAnimKeyFrame(0.15f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(0.55f, 0.34906584f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.134464f)
			};

			// Token: 0x04000F39 RID: 3897
			private static readonly MissionOar.OarRollAnimKeyFrame[] rollAnim7 = new MissionOar.OarRollAnimKeyFrame[]
			{
				new MissionOar.OarRollAnimKeyFrame(0f, -1.4835298f),
				new MissionOar.OarRollAnimKeyFrame(0.5f, 0.61086524f),
				new MissionOar.OarRollAnimKeyFrame(1f, -1.4835298f)
			};

			// Token: 0x04000F3A RID: 3898
			public static readonly MissionOar.OarRollAnimKeyFrame[][] RollAnimations = new MissionOar.OarRollAnimKeyFrame[][]
			{
				MissionOar.OarRollAnimManager.rollAnim,
				MissionOar.OarRollAnimManager.rollAnim2,
				MissionOar.OarRollAnimManager.rollAnim3,
				MissionOar.OarRollAnimManager.rollAnim4,
				MissionOar.OarRollAnimManager.rollAnim5,
				MissionOar.OarRollAnimManager.rollAnim6,
				MissionOar.OarRollAnimManager.rollAnim7
			};
		}
	}
}
