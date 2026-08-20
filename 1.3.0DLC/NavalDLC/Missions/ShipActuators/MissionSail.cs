using System;
using System.Collections.Generic;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000093 RID: 147
	public class MissionSail : MissionObject
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0004838D File Offset: 0x0004658D
		public override TextObject HitObjectName
		{
			get
			{
				return new TextObject("{=92jVTPDA}Ship Sails", null);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0004839A File Offset: 0x0004659A
		public ShipSail SailObject
		{
			get
			{
				return this._sailObject;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x000483A2 File Offset: 0x000465A2
		public ShipForce Force
		{
			get
			{
				return this._force;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000483AA File Offset: 0x000465AA
		public float LocalSailRotation
		{
			get
			{
				return this._localSailRotation;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x000483B2 File Offset: 0x000465B2
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x000483BA File Offset: 0x000465BA
		public float Setting { get; private set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x000483C3 File Offset: 0x000465C3
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x000483CB File Offset: 0x000465CB
		public float TargetSailSetting { get; private set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x000483D4 File Offset: 0x000465D4
		public Vec3 CenterOfSailForceShipLocal
		{
			get
			{
				return this._centerOfSailForceShipLocal;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x000483DC File Offset: 0x000465DC
		public float FoldDuration
		{
			get
			{
				return this._sailVisual.TotalFoldDuration;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x000483E9 File Offset: 0x000465E9
		public float UnfoldDuration
		{
			get
			{
				return this._sailVisual.TotalUnfoldDuration;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x000483F6 File Offset: 0x000465F6
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x000483FE File Offset: 0x000465FE
		public GameEntity SailEntity { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00048407 File Offset: 0x00046607
		public float Area
		{
			get
			{
				return this._width * ((this._sailObject.Type == SailType.Lateen) ? (this._height * 0.5f) : this._height);
			}
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0004843C File Offset: 0x0004663C
		internal void InitWithVariables(ShipSail sailObject, MissionShip ownerShip, SailVisual sailVisual)
		{
			this._sailObject = sailObject;
			this._ownerShip = ownerShip;
			this._sailVisual = sailVisual;
			this.SailEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(sailVisual.GameEntity);
			this.InitializeCenterOfSailForceLocal();
			this.Setting = 0f;
			this._sailRotationStateTimer = 7f;
			this._fullSailWeight = 0f;
			this._localSailRotation = (-this._sailObject.RightRotationLimit + this._sailObject.LeftRotationLimit) * 0.5f;
			this._localSailRotation = MathF.Clamp(this._localSailRotation, -this._sailObject.RightRotationLimit, this._sailObject.LeftRotationLimit);
			this._targetSailRotation = this._localSailRotation;
			this._currentSailRotationSpeed = 0f;
			this.TargetSailSetting = 1f;
			this._currentSailTurningState = MissionSail.SailTurningState.Stationary;
			this._gustMode = false;
			this.SetVisualSailEnabled(false);
			this.InitializeSailSounds();
			this.InitSailRotationAccordingToWindDirection();
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00048528 File Offset: 0x00046728
		private void InitSailRotationAccordingToWindDirection()
		{
			Vec2 globalWindVelocity = this._ownerShip.Scene.GetGlobalWindVelocity();
			if (globalWindVelocity.LengthSquared > 1f)
			{
				ref MatrixFrame ptr = ref this._ownerShip.GameEntity.GetGlobalFrame();
				Vec3 vec = globalWindVelocity.ToVec3(0f);
				Vec2 relWindDirection2DShip = ptr.rotation.TransformToLocal(vec).AsVec2.Normalized();
				this.FixedTickTargetSailRotation(relWindDirection2DShip, true);
				this._localSailRotation = this._targetSailRotation;
			}
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x000485AC File Offset: 0x000467AC
		public bool CheckSailFlags(bool editMode)
		{
			List<GameEntity> list = new List<GameEntity>();
			this.SailEntity.GetChildrenRecursive(ref list);
			bool flag = false;
			list.Add(this.SailEntity);
			foreach (GameEntity gameEntity in list)
			{
				if (!gameEntity.EntityFlags.HasAnyFlag(EntityFlags.DontSaveToScene) && !gameEntity.EntityFlags.HasAnyFlag(EntityFlags.DoesNotAffectParentsLocalBb))
				{
					flag = true;
				}
			}
			if (flag)
			{
				string msg = string.Concat(new string[]
				{
					"In Root Entity ",
					this.SailEntity.Root.Name,
					", ",
					this.SailEntity.Name,
					"'s every descendant including itself must have Does not Affect Parent's Local Bounding Box flag."
				});
				if (editMode)
				{
					MBEditor.AddEntityWarning(this.SailEntity.WeakEntity, msg);
				}
			}
			return flag;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0004869C File Offset: 0x0004689C
		public void UpdateForcedWindOfSailsAndTopBanner(float dt)
		{
			Vec3 linearVelocity = this._ownerShip.Physics.LinearVelocity;
			Vec3 angularVelocity = this._ownerShip.Physics.AngularVelocity;
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 localCenterOfMass = this._ownerShip.Physics.LocalCenterOfMass;
			Vec3 v = bodyWorldTransform.TransformToParent(localCenterOfMass);
			Vec3 v2 = this._ownerShip.Scene.GetGlobalWindVelocity().ToVec3(0f);
			Vec3 vb = this.ComputeCenterOfSailForceGlobal() - v;
			Vec3 v3 = Vec3.CrossProduct(angularVelocity, vb) + linearVelocity;
			Vec3 vec = v2 - v3;
			Vec3 vb2 = this._sailVisual.SailTopBannerEntity.GetGlobalFrame().origin - v;
			Vec3 v4 = Vec3.CrossProduct(angularVelocity, vb2) + linearVelocity;
			Vec3 globalBannerRelativeWindVelocity = v2 - v4;
			Vec3 vec2;
			if (this._force.IsApplicable)
			{
				vec2 = this._force.Force / this._force.GamifiedForceMultiplier;
			}
			else
			{
				vec2 = Vec3.Zero;
			}
			this._sailVisual.UpdateForcedWindOfSailsAndTopBanner(dt, globalBannerRelativeWindVelocity, vec, vec2);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000487BF File Offset: 0x000469BF
		private void SetTargetSailSetting(in ShipActuatorRecord actuatorInput)
		{
			if (this._sailObject.Type == SailType.Square)
			{
				this.TargetSailSetting = actuatorInput.SquareSailSetting;
				return;
			}
			if (this._sailObject.Type == SailType.Lateen)
			{
				this.TargetSailSetting = actuatorInput.LateenSailSetting;
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000487F8 File Offset: 0x000469F8
		private void FixedUpdateSailForce(Vec3 windVelocityGlobal, Vec3 sailLinearVelocityGlobal, Vec3 sailLinearVelocityFromAngularGlobal)
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 vec = this.Compute3DSailDirection();
			Vec3 vec2 = Vec3.Zero;
			if (bodyWorldTransform.rotation.u.z > 0f)
			{
				Vec3 vec3 = windVelocityGlobal * bodyWorldTransform.rotation.u.z * bodyWorldTransform.rotation.u.z - sailLinearVelocityGlobal;
				float num = 16f;
				if (vec3.LengthSquared > num * num)
				{
					vec3 = vec3.NormalizedCopy() * num;
				}
				Vec2 asVec = bodyWorldTransform.rotation.TransformToLocal(vec3).AsVec2;
				float num2 = asVec.Normalize();
				Vec2 vec4 = bodyWorldTransform.rotation.TransformToLocal(vec).AsVec2.Normalized();
				float num3 = MathF.Abs(bodyWorldTransform.rotation.u.z);
				float effectiveSailArea = this.Setting * this.Area * num3;
				float relWindSpeed2DShip = num2 * num3;
				Vec3 vec5 = MissionSail.ComputeSailForce(vec4, asVec, relWindSpeed2DShip, bodyWorldTransform, effectiveSailArea, this._sailObject.Type);
				if (this._gustMode)
				{
					vec5 *= 0.5f;
				}
				vec2 += vec5;
			}
			Vec3 vec6 = -sailLinearVelocityFromAngularGlobal;
			Vec2 asVec2 = bodyWorldTransform.rotation.TransformToLocal(vec6).AsVec2;
			float num4 = asVec2.Normalize();
			Vec2 vec7 = bodyWorldTransform.rotation.TransformToLocal(vec).AsVec2.Normalized();
			float effectiveSailArea2 = this.Setting * this.Area;
			float relWindSpeed2DShip2 = num4;
			Vec3 vec8 = MissionSail.ComputeSailForce(vec7, asVec2, relWindSpeed2DShip2, bodyWorldTransform, effectiveSailArea2, this._sailObject.Type);
			if (bodyWorldTransform.rotation.u.z <= 0f)
			{
				vec8 *= 2f;
			}
			vec2 += vec8;
			float num5 = (1f + this._ownerShip.ShipOrigin.SailForceFactor) * this._sailObject.ForceMultiplier;
			vec2 *= num5;
			float num6 = vec2.Normalize();
			float num7 = MissionGameModels.Current.MissionShipParametersModel.CalculateWindBonus(this._ownerShip.ShipOrigin, this._ownerShip.Captain, num6);
			float num8 = (num6 > 0f) ? (num7 / num6) : 1f;
			num5 *= num8;
			vec2 *= num7;
			this._force = new ShipForce(ref this._centerOfSailForceShipLocal, ref vec2, ShipForce.SourceType.Sail, num5);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00048A80 File Offset: 0x00046C80
		public void FixedUpdate(float fixedDt, in ShipActuatorRecord actuatorInput, in Vec3 shipLinearVelocityGlobal, in Vec3 shipAngularVelocityGlobal)
		{
			if (this._ownerShip.ShipSailState != MissionShip.SailState.Intact)
			{
				this._force = new ShipForce(ref this._centerOfSailForceShipLocal, ref Vec3.Zero, ShipForce.SourceType.Sail, 1f);
				return;
			}
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 localCenterOfMass = this._ownerShip.Physics.LocalCenterOfMass;
			Vec3 v = bodyWorldTransform.TransformToParent(localCenterOfMass);
			Vec3 vb = this.ComputeCenterOfSailForceGlobal() - v;
			Vec3 sailLinearVelocityFromAngularGlobal = Vec3.CrossProduct(shipAngularVelocityGlobal, vb);
			Vec3 vec = shipLinearVelocityGlobal;
			Vec3 vec2 = this._ownerShip.GameEntity.GetGlobalWindVelocityOfScene().ToVec3(0f);
			Vec3 vec3 = vec2 - vec;
			this.SetTargetSailSetting(actuatorInput);
			float localSailRotation = this._localSailRotation;
			this.FixedUpdateSailRotation(fixedDt, actuatorInput, vec3);
			if (this.TargetSailSetting == 1f)
			{
				Vec3 force = this._force.Force;
				this.FixedUpdateSailForce(vec2, vec, sailLinearVelocityFromAngularGlobal);
				if (this._ownerShip.ShouldUpdateSoundPos && this._blowSoundEventCooldown <= 0.01f && this._force.Force.LengthSquared / force.LengthSquared > 1.21f)
				{
					this._shouldMakeBlowingSound = true;
					this._blowSoundEventCooldown += 10f;
				}
				this.CalculateSailSoundEventRotationParamAndShouldUpdateSoundPos(fixedDt, MathF.Abs(this._localSailRotation - localSailRotation));
				this._blowSoundEventCooldown -= fixedDt;
				this._blowSoundEventCooldown = ((this._blowSoundEventCooldown < 0f) ? 0f : this._blowSoundEventCooldown);
				return;
			}
			this._force = new ShipForce(ref this._centerOfSailForceShipLocal, ref Vec3.Zero, ShipForce.SourceType.Sail, 1f);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00048C30 File Offset: 0x00046E30
		private void UpdateSailRotationVisual(float dt)
		{
			float value = this._targetSailRotation - this._localSailRotation;
			float val = Math.Abs(value);
			float num = dt * this._currentSailRotationSpeed;
			num = Math.Min(val, num);
			float value2 = this._localSailRotation + (float)Math.Sign(value) * num;
			this._localSailRotation = MathF.Clamp(value2, -this._sailObject.RightRotationLimit, this._sailObject.LeftRotationLimit);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00048C98 File Offset: 0x00046E98
		private void UpdateSailSetting(float dt)
		{
			float targetSailSetting = this.TargetSailSetting;
			float num = (targetSailSetting - this.Setting >= 0f) ? this.UnfoldDuration : this.FoldDuration;
			float num2 = 1f / num;
			this.Setting = ShipActuators.ComputeActuatorParameter(this.Setting, targetSailSetting, dt, num2 * (1f + this._ownerShip.ShipOrigin.FurlUnfurlSpeedFactor));
			this.Setting = MathF.Clamp(this.Setting, 0f, 1f);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00048D18 File Offset: 0x00046F18
		private void UpdateSailVisuals(float dt)
		{
			MatrixFrame localFrame = this._sailVisual.SailYawRotationEntity.GetLocalFrame();
			localFrame.rotation = Mat3.Identity;
			localFrame.rotation.RotateAboutUp(this._localSailRotation);
			this._sailVisual.SailYawRotationEntity.SetLocalFrame(ref localFrame, false);
			this.SetVisualSailEnabled(this.TargetSailSetting > 0.5f);
			this.UpdateForcedWindOfSailsAndTopBanner(dt);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00048D84 File Offset: 0x00046F84
		private void UpdateSoundPos()
		{
			if (this._ownerShip.ShouldUpdateSoundPos && this._sailContinuousSoundEvent == null)
			{
				this._sailContinuousSoundEvent = SoundEvent.CreateEvent(MissionSail._sailContinuousSoundEventId, this._ownerShip.GameEntity.Scene);
				this._sailRotationSoundEvent = SoundEvent.CreateEvent(MissionSail._sailRotationSoundEventId, this._ownerShip.GameEntity.Scene);
				Vec3 position = this.ComputeCenterOfSailForceGlobal();
				this._sailContinuousSoundEvent.SetPosition(position);
				this._sailRotationSoundEvent.SetPosition(position);
				this._sailRotationSoundEvent.SetParameter("SailRotation", this._sailSoundEventRotationParam);
				this._sailRotationSoundEvent.Play();
				this._sailContinuousSoundEvent.Play();
				return;
			}
			if (this._ownerShip.ShouldUpdateSoundPos)
			{
				Vec3 position2 = this.ComputeCenterOfSailForceGlobal();
				this._sailContinuousSoundEvent.SetPosition(position2);
				this._sailRotationSoundEvent.SetPosition(position2);
				this._sailRotationSoundEvent.SetParameter("SailRotation", this._sailSoundEventRotationParam);
				if (this._shouldMakeBlowingSound)
				{
					SoundManager.StartOneShotEvent("event:/mission/movement/vessel/sail/sail_blow", this.SailEntity.GetGlobalFrame().origin);
					this._shouldMakeBlowingSound = false;
					return;
				}
			}
			else if (this._sailContinuousSoundEvent != null)
			{
				this._sailRotationSoundEvent.Stop();
				this._sailContinuousSoundEvent.Stop();
				this._sailRotationSoundEvent = null;
				this._sailContinuousSoundEvent = null;
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00048EDC File Offset: 0x000470DC
		public void Update(float dt)
		{
			this.UpdateSailRotationVisual(dt);
			this.UpdateSailSetting(dt);
			this.UpdateSailVisuals(dt);
			this.UpdateSoundPos();
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00048EFC File Offset: 0x000470FC
		public static Vec3 ComputeSailForce(in Vec2 sailDirection2DShip, in Vec2 relWindDirection2DShip, float relWindSpeed2DShip, in MatrixFrame shipFrame, float effectiveSailArea, SailType sailType)
		{
			Vec2 sailForceCoefficients = SailWindProfile.Instance.GetSailForceCoefficients(sailType, sailDirection2DShip, relWindDirection2DShip);
			float num = relWindSpeed2DShip * relWindSpeed2DShip;
			float airDensity = GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity();
			Vec2 vec = 0.5f * airDensity * num * sailForceCoefficients * effectiveSailArea;
			Mat3 rotation = shipFrame.rotation;
			Vec3 vec2 = vec.ToVec3(0f);
			return rotation.TransformToParent(vec2);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00048F6C File Offset: 0x0004716C
		public float ComputeMaximumForceMagnitudeSailCanApply()
		{
			Vec2 maximumSailForceCoefficients = SailWindProfile.Instance.GetMaximumSailForceCoefficients(this._sailObject.Type);
			float maximumWindSpeed = Scene.MaximumWindSpeed;
			float area = this.Area;
			return 0.5f * GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity() * maximumWindSpeed * maximumWindSpeed * (this._sailObject.ForceMultiplier * maximumSailForceCoefficients.Length) * area * (1f + this._ownerShip.ShipOrigin.SailForceFactor);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00048FE4 File Offset: 0x000471E4
		private Vec3 ComputeWindVectorForSailVisuals(in Vec3 sailForceGlobal)
		{
			Vec3 vec = sailForceGlobal;
			Vec3 v = vec.NormalizedCopy();
			vec = sailForceGlobal;
			float f = MathF.Sqrt(vec.Length * 2f / (GameModels.Instance.ShipPhysicsParametersModel.GetAirDensity() * this._sailObject.ForceMultiplier * this.Area));
			return v * f;
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00049042 File Offset: 0x00047242
		private void SetVisualSailEnabled(bool visualSailEnabled)
		{
			this._sailVisual.SailEnabled = visualSailEnabled;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00049050 File Offset: 0x00047250
		private void FixedTickFullSailInputWeight(float fixedDt, in ShipActuatorRecord actuatorInput)
		{
			float num = actuatorInput.RowerThrust;
			if (this.TargetSailSetting <= 0f || (!this._gustMode && this.TargetSailSetting < 1f))
			{
				num = 0f;
			}
			if (num > 0f)
			{
				float rowerThrustDoubleTap = actuatorInput.RowerThrustDoubleTap;
				if (this._fullSailWeight >= 0f)
				{
					this._fullSailWeight += fixedDt * 0.4f;
					if (rowerThrustDoubleTap > 0f && this._fullSailWeight < 0.5f)
					{
						this._fullSailWeight = 0.5f;
					}
				}
				else
				{
					this._fullSailWeight += fixedDt * 2f;
					this._fullSailMode = false;
				}
				if (this._fullSailWeight >= 1f)
				{
					this._fullSailMode = true;
					this._fullSailWeight = 1f;
					return;
				}
			}
			else if (num < 0f)
			{
				if (this._fullSailWeight <= 0f)
				{
					this._fullSailWeight -= fixedDt * 0.4f;
				}
				else
				{
					this._fullSailWeight -= fixedDt * 2f;
					this._fullSailMode = false;
				}
				if (this._fullSailWeight <= -1f)
				{
					this._fullSailMode = true;
					this._fullSailWeight = -1f;
					return;
				}
			}
			else
			{
				float num2 = fixedDt * 2f;
				if (MathF.Abs(this._fullSailWeight) <= num2)
				{
					this._fullSailMode = false;
					this._fullSailWeight = 0f;
					return;
				}
				this._fullSailWeight -= (float)MathF.Sign(this._fullSailWeight) * num2;
			}
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x000491C9 File Offset: 0x000473C9
		public bool GetVisualSailEnabled()
		{
			return this._sailVisual.SailEnabled;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x000491D8 File Offset: 0x000473D8
		private void FixedTickTargetSailRotation(Vec2 relWindDirection2DShip, bool forceFindTheBestAngle)
		{
			float num = (this._currentSailTurningState != MissionSail.SailTurningState.Stationary) ? this._targetSailRotation : this._localSailRotation;
			Vec2 forward = Vec2.Forward;
			forward.RotateCCW(num);
			float num2 = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward, Vec2.Forward, relWindDirection2DShip);
			float targetSailRotation = num;
			float num3 = 1f;
			if (!forceFindTheBestAngle && !this._gustMode && this._currentSailTurningState == MissionSail.SailTurningState.Stationary)
			{
				if (this._fullSailMode && this._fullSailWeight > 0f)
				{
					num3 = 1.1f;
				}
				else
				{
					num3 = 1.3f;
				}
			}
			float num4 = num2 * num3;
			float num5 = -this._sailObject.RightRotationLimit;
			float num6 = this._sailObject.LeftRotationLimit;
			if (this._currentSailTurningState == MissionSail.SailTurningState.TurningLeft)
			{
				num5 = this._localSailRotation;
			}
			else if (this._currentSailTurningState == MissionSail.SailTurningState.TurningRight)
			{
				num6 = this._localSailRotation;
			}
			float num7 = (num6 - num5) * 0.01f;
			if (num6 - num5 > 0.10471976f)
			{
				for (float num8 = num5; num8 <= num6; num8 += num7)
				{
					Vec2 forward2 = Vec2.Forward;
					forward2.RotateCCW(num8);
					float num9 = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward2, Vec2.Forward, relWindDirection2DShip);
					float num10 = num9;
					if (num10 > num4)
					{
						num4 = num10;
						num2 = num9;
						targetSailRotation = num8;
					}
				}
				if (forceFindTheBestAngle)
				{
					if (num2 > 0f)
					{
						this._targetSailRotation = targetSailRotation;
					}
				}
				else if (!this._gustMode || num2 > 0f)
				{
					this._targetSailRotation = targetSailRotation;
				}
			}
			this._targetSailRotation = MathF.Clamp(this._targetSailRotation, -this._sailObject.RightRotationLimit, this._sailObject.LeftRotationLimit);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00049374 File Offset: 0x00047574
		private void FixedTickSailGustMode(float thrustDirection, float curSailThrustValue, float maxThrustValue)
		{
			if (thrustDirection >= 0f)
			{
				if (this._fullSailMode && this._fullSailWeight > 0f)
				{
					this._gustMode = (curSailThrustValue < 0f);
					return;
				}
				if (this._gustMode && (curSailThrustValue > 0f || maxThrustValue > 0f || curSailThrustValue * this._fullSailWeight > 0f))
				{
					this._gustMode = false;
					return;
				}
			}
			else
			{
				this._gustMode = true;
			}
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x000493E4 File Offset: 0x000475E4
		private Vec3 Compute3DSailDirection()
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 f = bodyWorldTransform.rotation.f;
			Vec3 u = bodyWorldTransform.rotation.u;
			Vec3 result = f.RotateAboutAnArbitraryVector(u, this._localSailRotation);
			result.Normalize();
			return result;
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00049434 File Offset: 0x00047634
		private void InitializeCenterOfSailForceLocal()
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			this._sailVisual.GetDimensions(bodyWorldTransform, this._sailObject.Type == SailType.Lateen, out this._width, out this._height, out this._centerOfSailForceShipLocal);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00049484 File Offset: 0x00047684
		private void FixedUpdateSailRotation(float fixedDt, in ShipActuatorRecord actuatorInput, in Vec3 relWindVelocityGlobal)
		{
			Vec2 vec = this._ownerShip.GameEntity.GetBodyWorldTransform().rotation.TransformToLocal(relWindVelocityGlobal).AsVec2.Normalized();
			float rowerThrust = actuatorInput.RowerThrust;
			if (this.TargetSailSetting <= 0f)
			{
				this._sailRotationStateTimer = float.MaxValue;
			}
			this.FixedTickFullSailInputWeight(fixedDt, actuatorInput);
			bool flag = this.TargetSailSetting == 1f && this.Setting == 0f;
			if (flag)
			{
				this._sailRotationStateTimer = 0f;
			}
			if (this._fullSailMode && this._fullSailWeight > 0f && this._sailRotationStateTimer > 2f && this._currentSailTurningState == MissionSail.SailTurningState.Stationary)
			{
				this._sailRotationStateTimer = 2f;
			}
			this._sailRotationStateTimer -= fixedDt;
			Vec2 forward = Vec2.Forward;
			forward.RotateCCW(this._localSailRotation);
			float num = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward, Vec2.Forward, vec);
			bool flag2 = (this._currentSailTurningState != MissionSail.SailTurningState.Stationary || this._sailRotationStateTimer <= 0f) && this.TargetSailSetting >= 1f;
			float num2 = num;
			if (flag2)
			{
				this.FixedTickTargetSailRotation(vec, flag);
				Vec2 forward2 = Vec2.Forward;
				forward2.RotateCCW(this._targetSailRotation);
				float b = SailWindProfile.Instance.ComputeSailThrustValue(this._sailObject.Type, forward2, Vec2.Forward, vec);
				num2 = MathF.Max(num2, b);
				if (this._currentSailTurningState == MissionSail.SailTurningState.Stationary && !this._targetSailRotation.ApproximatelyEqualsTo(this._localSailRotation, 0.10471976f))
				{
					this._sailRotationStateTimer = 30f;
					this._currentSailTurningState = ((this._targetSailRotation < this._localSailRotation) ? MissionSail.SailTurningState.TurningRight : MissionSail.SailTurningState.TurningLeft);
				}
			}
			this.FixedTickSailGustMode(rowerThrust, num, num2);
			if (this._currentSailTurningState != MissionSail.SailTurningState.Stationary)
			{
				float num3 = this._sailObject.RotationRate * (1f + this._ownerShip.ShipOrigin.SailRotationSpeedFactor);
				float num4 = this._targetSailRotation - this._localSailRotation;
				float num5 = Math.Abs(num4);
				float num6 = num5 / num3;
				if (this.TargetSailSetting < 1f && num6 > 1f)
				{
					num5 = num3;
					num4 = (float)MathF.Sign(num4) * num5;
					this._targetSailRotation = this._localSailRotation + num4;
					num6 = 1f;
				}
				float valueTo;
				if (num6 > 1f)
				{
					valueTo = num3;
				}
				else
				{
					valueTo = num5 / 1f;
				}
				this._currentSailRotationSpeed = MathF.Lerp(this._currentSailRotationSpeed, valueTo, fixedDt * 2f, 1E-05f);
				if (this._currentSailRotationSpeed.ApproximatelyEqualsTo(0f, 0.005f) && num5.ApproximatelyEqualsTo(0f, 0.005f))
				{
					this._sailRotationStateTimer = ((this._fullSailMode && this._fullSailWeight > 0f) ? 2f : 2f);
					this._currentSailTurningState = MissionSail.SailTurningState.Stationary;
					this._currentSailRotationSpeed = 0f;
				}
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0004977C File Offset: 0x0004797C
		private Vec3 ComputeCenterOfSailForceGlobal()
		{
			return this._ownerShip.GameEntity.GetBodyWorldTransform().TransformToParent(this._centerOfSailForceShipLocal);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000497AA File Offset: 0x000479AA
		public void ForceFold()
		{
			this._sailVisual.InstantCloseSails();
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000497B8 File Offset: 0x000479B8
		private void CalculateSailSoundEventRotationParamAndShouldUpdateSoundPos(float dt, float rotationDiff)
		{
			if (this._ownerShip.ShouldUpdateSoundPos)
			{
				float num = dt * this._sailObject.RotationRate;
				this._sailSoundEventRotationParam = ((num > 0f) ? MathF.Clamp(rotationDiff / num, 0f, 1f) : 0f);
			}
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00049807 File Offset: 0x00047A07
		private void InitializeSailSounds()
		{
			this.CalculateSailSoundEventRotationParamAndShouldUpdateSoundPos(0f, 0f);
			this.UpdateSoundPos();
			this._blowSoundEventCooldown = 0f;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0004982C File Offset: 0x00047A2C
		private BoundingBox GetPhysicsBoundingBox()
		{
			BoundingBox result = default(BoundingBox);
			result.BeginRelaxation();
			MatrixFrame globalFrame = this._sailVisual.SailSkeletonEntity.GetGlobalFrame();
			if (this._sailObject.Type == SailType.Square)
			{
				Vec3 v = new Vec3(-0.5f, 0f, -0.5f, -1f);
				for (int i = 0; i < 9; i++)
				{
					for (int j = 0; j < 9; j++)
					{
						Vec3 globalSailPoint = this.GetGlobalSailPoint(v + 0.125f * new Vec3((float)j, 0f, (float)i, -1f), globalFrame);
						result.RelaxMinMaxWithPoint(globalSailPoint);
					}
				}
			}
			else
			{
				Vec3 v2 = new Vec3(-0.5f, 0f, 0f, -1f);
				for (int k = 0; k < 5; k++)
				{
					int num = 9 - k * 2;
					for (int l = 0; l < num; l++)
					{
						Vec3 globalSailPoint2 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k), -1f), globalFrame);
						result.RelaxMinMaxWithPoint(globalSailPoint2);
					}
				}
			}
			return result;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0004995E File Offset: 0x00047B5E
		public bool IsBurningFinished()
		{
			return this._sailVisual.IsBurningFinished();
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0004996B File Offset: 0x00047B6B
		public bool IsBurning()
		{
			return this._sailVisual.IsBurning();
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00049978 File Offset: 0x00047B78
		public void StartFire()
		{
			this._sailVisual.StartFire();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00049988 File Offset: 0x00047B88
		public bool IntersectLineSegmentWithSail(in Vec3 lineSegmentStart, in Vec3 lineSegmentEnd)
		{
			BoundingBox physicsBoundingBox = this.GetPhysicsBoundingBox();
			if (MBMath.IntersectLineSegmentWithBoundingBox(lineSegmentStart, lineSegmentEnd, physicsBoundingBox.min, physicsBoundingBox.max))
			{
				MatrixFrame globalFrame = this._sailVisual.SailSkeletonEntity.GetGlobalFrame();
				if (this._sailObject.Type == SailType.Square)
				{
					Vec3 v = new Vec3(-0.5f, 0f, -0.5f, -1f);
					for (int i = 0; i < 8; i++)
					{
						for (int j = 0; j < 8; j++)
						{
							Vec3 globalSailPoint = this.GetGlobalSailPoint(v + 0.125f * new Vec3((float)j, 0f, (float)i, -1f), globalFrame);
							Vec3 globalSailPoint2 = this.GetGlobalSailPoint(v + 0.125f * new Vec3((float)(j + 1), 0f, (float)i, -1f), globalFrame);
							Vec3 globalSailPoint3 = this.GetGlobalSailPoint(v + 0.125f * new Vec3((float)(j + 1), 0f, (float)(i + 1), -1f), globalFrame);
							if (MBMath.IntersectLineSegmentWithTriangle(lineSegmentStart, lineSegmentEnd, globalSailPoint, globalSailPoint3, globalSailPoint2))
							{
								return true;
							}
							Vec3 globalSailPoint4 = this.GetGlobalSailPoint(v + 0.125f * new Vec3((float)j, 0f, (float)(i + 1), -1f), globalFrame);
							if (MBMath.IntersectLineSegmentWithTriangle(lineSegmentStart, lineSegmentEnd, globalSailPoint, globalSailPoint4, globalSailPoint3))
							{
								return true;
							}
						}
					}
				}
				else
				{
					Vec3 v2 = new Vec3(-0.5f, 0f, 0f, -1f);
					for (int k = 0; k < 4; k++)
					{
						int num = 9 - k * 2 - 1;
						for (int l = 0; l < num; l++)
						{
							if (l == num - 1)
							{
								Vec3 globalSailPoint5 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint6 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k + 1), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint7 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k - 1), -1f), globalFrame);
								if (MBMath.IntersectLineSegmentWithTriangle(lineSegmentStart, lineSegmentEnd, globalSailPoint5, globalSailPoint7, globalSailPoint6))
								{
									return true;
								}
							}
							else
							{
								Vec3 globalSailPoint8 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint9 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k + 1), 0f, (float)(-(float)k), -1f), globalFrame);
								Vec3 globalSailPoint10 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k + 1), 0f, (float)(-(float)k - 1), -1f), globalFrame);
								if (MBMath.IntersectLineSegmentWithTriangle(lineSegmentStart, lineSegmentEnd, globalSailPoint8, globalSailPoint10, globalSailPoint9))
								{
									return true;
								}
								if (l > 0)
								{
									Vec3 globalSailPoint11 = this.GetGlobalSailPoint(v2 + 0.125f * new Vec3((float)(l + k), 0f, (float)(-(float)k - 1), -1f), globalFrame);
									if (MBMath.IntersectLineSegmentWithTriangle(lineSegmentStart, lineSegmentEnd, globalSailPoint8, globalSailPoint11, globalSailPoint10))
									{
										return true;
									}
								}
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00049D14 File Offset: 0x00047F14
		private Vec3 GetGlobalSailPoint(Vec3 point, in MatrixFrame sailGlobalFrame)
		{
			MatrixFrame matrixFrame = sailGlobalFrame;
			Vec3 scale = matrixFrame.GetScale();
			float num = this._width / scale.x;
			float num2 = this._height / scale.z;
			point.x *= num;
			point.z *= num2;
			float num3 = MathF.Min((this._sailObject.Type == SailType.Square) ? (0.5f * num2 - point.z) : (-point.z), (this._sailObject.Type == SailType.Square) ? point.Distance(new Vec3(((point.x > 0f) ? 0.5f : -0.5f) * num, 0f, -0.5f * num2, -1f)) : point.Distance(new Vec3(0f, 0f, -0.5f * num2, -1f)));
			float num4 = (this._sailObject.Type == SailType.Square) ? (0.5f * num2 + ((point.z > 0f) ? (-point.z) : point.z)) : (-point.z);
			num4 = Math.Min(num4, (this._sailObject.Type == SailType.Square) ? (0.5f * num + ((point.x > 0f) ? (-point.x) : point.x)) : (-point.z));
			float num5 = MathF.Sqrt(num3 * (num4 + 0.4f) / (Math.Min(num2, num) * 0.5f + 0.4f));
			point.z += (1f - this.Setting) * ((this._sailObject.Type == SailType.Square) ? (0.25f * num2 - point.z) : (-point.z));
			Vec2 asVec = this._force.Force.AsVec2;
			float x = asVec.Normalize();
			Vec2 vb = asVec * (MathF.Sqrt(x) / 100f);
			matrixFrame = sailGlobalFrame;
			Vec3 vec = matrixFrame.TransformToParent(point);
			if (this._sailObject.Type == SailType.Square)
			{
				Vec3 vec2 = sailGlobalFrame.rotation.s;
				Vec2 vec3 = vec2.AsVec2.Normalized();
				vec2 = sailGlobalFrame.rotation.f;
				Vec2 vec4 = vec2.AsVec2.Normalized();
				float num6 = Math.Max(0f, Vec2.DotProduct(vec4, vb));
				vec += new Vec3(vec3 * (Vec2.DotProduct(vec3, vb) * 0.65f * num5), 0f, -1f);
				vec += new Vec3(vec4 * (num6 * 0.9f * num5), 0f, -1f);
				vec += new Vec3(0f, 0f, (0.5f - point.z / num2) * 0.35f * num6 * 0.9f * num5, -1f);
				vec += (0.5f - point.z / num2) * sailGlobalFrame.rotation.f * 0.6f;
			}
			else
			{
				Vec3 vec2 = sailGlobalFrame.rotation.s;
				Vec2 vec5 = -vec2.AsVec2.Normalized();
				vec2 = sailGlobalFrame.rotation.f;
				Vec2 vec6 = -vec2.AsVec2.Normalized();
				float num7 = Math.Max(0f, Vec2.DotProduct(vec6, vb));
				vec += new Vec3(vec5 * (Vec2.DotProduct(vec5, vb) * 0.1f * num5), 0f, -1f);
				vec += new Vec3(vec6 * (num7 * 0.7f * num5), 0f, -1f);
				vec += new Vec3(0f, 0f, (0.5f - point.z / num2) * 0.1f * num7 * 0.7f * num5, -1f);
				vec += sailGlobalFrame.rotation.f * 0.25f;
			}
			return vec;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0004A15C File Offset: 0x0004835C
		public void OnSailHit(Agent attackerAgent, float rawDamage, float inflictedDamage)
		{
			bool isVictimAgentSameAsAttackerAgent = false;
			bool isHuman = attackerAgent.IsHuman;
			bool isMine = attackerAgent.IsMine;
			bool doesAttackerAgentHaveRiderAgent = attackerAgent.RiderAgent != null;
			Agent riderAgent = attackerAgent.RiderAgent;
			CombatLogData combatLog = new CombatLogData(isVictimAgentSameAsAttackerAgent, isHuman, isMine, doesAttackerAgentHaveRiderAgent, riderAgent != null && riderAgent.IsMine, attackerAgent.IsMount, false, false, false, false, false, false, this, false, false, false, 0f);
			combatLog.InflictedFireDamage = (int)rawDamage;
			combatLog.ModifiedFireDamage = MathF.Round(inflictedDamage - rawDamage);
			Mission.Current.AddCombatLogSafe(attackerAgent, null, combatLog);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0004A1D2 File Offset: 0x000483D2
		public void StartShipCaptureAnimation(Texture newTexture)
		{
			this._sailVisual.StartFlagCaptureAnimation(newTexture);
		}

		// Token: 0x040005F5 RID: 1525
		public const float OptimalDirectionSearchInterval = 1f;

		// Token: 0x040005F6 RID: 1526
		private const int PhysicsPointCountPerAxis = 9;

		// Token: 0x040005F7 RID: 1527
		private const float BlowSoundEventCooldown = 10f;

		// Token: 0x040005F8 RID: 1528
		private static readonly int _sailContinuousSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/sail/sail_movement");

		// Token: 0x040005F9 RID: 1529
		private static readonly int _sailRotationSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/sail/sail_rotation");

		// Token: 0x040005FA RID: 1530
		private const float MinSearchSpaceForTargetSailRotationInRadians = 0.10471976f;

		// Token: 0x040005FE RID: 1534
		private ShipSail _sailObject;

		// Token: 0x040005FF RID: 1535
		private MissionShip _ownerShip;

		// Token: 0x04000600 RID: 1536
		private SailVisual _sailVisual;

		// Token: 0x04000601 RID: 1537
		private float _localSailRotation;

		// Token: 0x04000602 RID: 1538
		private float _currentSailRotationSpeed;

		// Token: 0x04000603 RID: 1539
		private Vec3 _centerOfSailForceShipLocal;

		// Token: 0x04000604 RID: 1540
		private float _width;

		// Token: 0x04000605 RID: 1541
		private float _height;

		// Token: 0x04000606 RID: 1542
		private float _sailRotationStateTimer;

		// Token: 0x04000607 RID: 1543
		private float _fullSailWeight;

		// Token: 0x04000608 RID: 1544
		private bool _fullSailMode;

		// Token: 0x04000609 RID: 1545
		private ShipForce _force;

		// Token: 0x0400060A RID: 1546
		private bool _gustMode;

		// Token: 0x0400060B RID: 1547
		private MissionSail.SailTurningState _currentSailTurningState;

		// Token: 0x0400060C RID: 1548
		private float _targetSailRotation;

		// Token: 0x0400060D RID: 1549
		private SoundEvent _sailContinuousSoundEvent;

		// Token: 0x0400060E RID: 1550
		private SoundEvent _sailRotationSoundEvent;

		// Token: 0x0400060F RID: 1551
		private float _blowSoundEventCooldown;

		// Token: 0x04000610 RID: 1552
		private float _sailSoundEventRotationParam;

		// Token: 0x04000611 RID: 1553
		private bool _shouldMakeBlowingSound;

		// Token: 0x0200021D RID: 541
		public enum SailTurningState : sbyte
		{
			// Token: 0x04000F3C RID: 3900
			Stationary,
			// Token: 0x04000F3D RID: 3901
			TurningLeft,
			// Token: 0x04000F3E RID: 3902
			TurningRight
		}
	}
}
