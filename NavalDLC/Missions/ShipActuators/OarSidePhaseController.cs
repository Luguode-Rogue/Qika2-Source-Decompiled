using System;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000095 RID: 149
	public class OarSidePhaseController
	{
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x0004A2F8 File Offset: 0x000484F8
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x0004A300 File Offset: 0x00048500
		public float Phase { get; private set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x0004A309 File Offset: 0x00048509
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x0004A311 File Offset: 0x00048511
		public float CycleArcSizeMult { get; private set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x0004A31A File Offset: 0x0004851A
		// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x0004A322 File Offset: 0x00048522
		public float LastSlowDownFactor { get; private set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0004A32B File Offset: 0x0004852B
		// (set) Token: 0x06000AA6 RID: 2726 RVA: 0x0004A333 File Offset: 0x00048533
		public float VisualPhase { get; private set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x0004A33C File Offset: 0x0004853C
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x0004A344 File Offset: 0x00048544
		public float PhaseRate { get; private set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0004A34D File Offset: 0x0004854D
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x0004A355 File Offset: 0x00048555
		public float NeededRevolutionRate { get; private set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0004A35E File Offset: 0x0004855E
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x0004A366 File Offset: 0x00048566
		public float VisualVerticalBaseAngleOffsetFromShipRoll { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x0004A36F File Offset: 0x0004856F
		public OarSidePhaseController.OarSide Side { get; }

		// Token: 0x06000AAE RID: 2734 RVA: 0x0004A378 File Offset: 0x00048578
		public OarSidePhaseController(MissionShip ownerShip, OarSidePhaseController.OarSide side)
		{
			this.Phase = 3.1415927f;
			this._lastPhase = 3.1415927f;
			this.VisualPhase = 3.1415927f;
			this.PhaseRate = 0f;
			this.NeededRevolutionRate = 0f;
			this._ownerShip = ownerShip;
			this.Side = side;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0004A3D0 File Offset: 0x000485D0
		public void SetAverageOarDeckParameters(OarDeckParameters averageDeckParameters)
		{
			this._averageDeckParameters = averageDeckParameters;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0004A3DC File Offset: 0x000485DC
		public ValueTuple<float, float> ComputeForceAndSlowDownFactor(float rowerNeededPhaseRate, float shipForwardSpeed, float syncPhase, float targetPhaseRate, float oarsmenForceMultiplier, float oarFrictionMultiplier, float maxTipSpeed)
		{
			float num = 0f;
			float num2 = 1f;
			if (rowerNeededPhaseRate != 0f)
			{
				Vec3 vec = MissionOar.ComputeBladeContactVelocityAux(this._averageDeckParameters, syncPhase, targetPhaseRate, 1f);
				if (vec.y <= 0f)
				{
					if (vec.y < -maxTipSpeed)
					{
						num2 = MathF.Abs(maxTipSpeed / vec.y);
						vec.y = -maxTipSpeed;
					}
					float num3 = vec.y * (float)MathF.Sign(rowerNeededPhaseRate);
					float num4 = num3 + shipForwardSpeed;
					if (num4 * rowerNeededPhaseRate <= 0f)
					{
						float num5 = MathF.Abs(MathF.Cos(syncPhase));
						float num6 = 1000f * oarsmenForceMultiplier;
						float num7 = 1.2f * oarFrictionMultiplier * 0.5f * NavalPhysics.GetWaterDensity() * (0.45f * num5);
						num = num7 * num4 * num4 * (float)MathF.Sign(rowerNeededPhaseRate);
						if (MathF.Abs(num) > num6)
						{
							float num8 = MathF.Sqrt(num6 / num7);
							float num9 = (float)MathF.Sign(num4) * num8 - shipForwardSpeed;
							if (num9 * num3 < 0f || MathF.Abs(num9) < 0.8f)
							{
								num9 = (float)MathF.Sign(num9) * 0.8f;
							}
							num2 *= MathF.Abs(num9 / num3);
							if (num2 > 1f)
							{
								num2 = 1f;
							}
							num = (float)MathF.Sign(num) * num6;
						}
					}
				}
			}
			this.LastSlowDownFactor = num2;
			return new ValueTuple<float, float>(num, num2);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0004A532 File Offset: 0x00048732
		public void SetPhaseData(float phase, float phaseRate, float cycleArcSizeMult, float neededRevolutionRate)
		{
			this.PhaseRate = phaseRate;
			this._lastPhase = this.Phase;
			this.Phase = phase;
			this.CycleArcSizeMult = cycleArcSizeMult;
			this.NeededRevolutionRate = neededRevolutionRate;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0004A560 File Offset: 0x00048760
		public void OnParallelTick(float dt)
		{
			float amount;
			float num;
			Mission.Current.Scene.GetInterpolationFactorForBodyWorldTransformSmoothing(out amount, out num);
			float num2 = MathF.Abs(this._lastPhase - this.Phase);
			float num3 = MathF.Abs(this._lastPhase - 6.2831855f - this.Phase);
			float num4 = MathF.Abs(this._lastPhase + 6.2831855f - this.Phase);
			if (num2 < num3)
			{
				if (num4 < num2)
				{
					this.VisualPhase = MathF.Lerp(this._lastPhase + 6.2831855f, this.Phase, amount, 1E-05f);
				}
				else
				{
					this.VisualPhase = MathF.Lerp(this._lastPhase, this.Phase, amount, 1E-05f);
				}
			}
			else if (num4 < num2)
			{
				this.VisualPhase = MathF.Lerp(this._lastPhase + 6.2831855f, this.Phase, amount, 1E-05f);
			}
			else
			{
				this.VisualPhase = MathF.Lerp(this._lastPhase - 6.2831855f, this.Phase, amount, 1E-05f);
			}
			this.VisualPhase = MBMath.WrapAngleSafe(this.VisualPhase);
			float num5 = 0f;
			if (this.PhaseRate != 0f)
			{
				num5 = -this._ownerShip.GameEntity.GetLocalFrame().rotation.GetEulerAngles().y;
				if (this.Side == OarSidePhaseController.OarSide.Left)
				{
					num5 = -num5;
				}
				if (num5 < 0f)
				{
					num5 = 0f;
				}
			}
			this.VisualVerticalBaseAngleOffsetFromShipRoll = MBMath.Lerp(this.VisualVerticalBaseAngleOffsetFromShipRoll, num5, dt * 3f, 1E-05f);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0004A6E8 File Offset: 0x000488E8
		public void Stop()
		{
			this.PhaseRate = 0f;
			this.NeededRevolutionRate = 0f;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0004A700 File Offset: 0x00048900
		public bool IsInRowingMotion()
		{
			return this.PhaseRate != 0f || (!this.Phase.ApproximatelyEqualsTo(3.1415927f, 1E-05f) && !MBMath.WrapAngleSafe(this.Phase).ApproximatelyEqualsTo(3.1415927f, 1E-05f)) || (!this.VisualPhase.ApproximatelyEqualsTo(3.1415927f, 1E-05f) && !MBMath.WrapAngleSafe(this.VisualPhase).ApproximatelyEqualsTo(3.1415927f, 1E-05f));
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0004A787 File Offset: 0x00048987
		public float GetLastSubmergedHeightFactorForActuators()
		{
			return MathF.Clamp(this._ownerShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1f);
		}

		// Token: 0x04000620 RID: 1568
		public const float RaisedPhase = 3.1415927f;

		// Token: 0x04000621 RID: 1569
		public const float LoweredPhase = 0f;

		// Token: 0x04000622 RID: 1570
		private OarDeckParameters _averageDeckParameters;

		// Token: 0x04000624 RID: 1572
		private float _lastPhase;

		// Token: 0x0400062C RID: 1580
		private readonly MissionShip _ownerShip;

		// Token: 0x0200021E RID: 542
		public enum OarSide
		{
			// Token: 0x04000F40 RID: 3904
			Left,
			// Token: 0x04000F41 RID: 3905
			Right
		}
	}
}
