using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B3 RID: 179
	public class RopePileBaked : ScriptComponentBehavior
	{
		// Token: 0x06000D74 RID: 3444 RVA: 0x00069EB0 File Offset: 0x000680B0
		private static float[] ComputePointParams()
		{
			float[] array = new float[12];
			for (int i = 0; i < 12; i++)
			{
				array[i] = 0.5f * (1f - MathF.Cos(3.1415927f * (float)i / 11f));
			}
			return array;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00069EF8 File Offset: 0x000680F8
		private static float[] ComputeSegmentFractions()
		{
			float[] array = new float[11];
			for (int i = 0; i < 11; i++)
			{
				array[i] = RopePileBaked.PointParam[i + 1] - RopePileBaked.PointParam[i];
			}
			return array;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00069F30 File Offset: 0x00068130
		protected override void OnEditorInit()
		{
			base.OnEditorInit();
			this._ropeMesh = base.GameEntity.GetFirstMesh();
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00069F58 File Offset: 0x00068158
		protected override void OnInit()
		{
			base.OnInit();
			this._ropeMesh = base.GameEntity.GetFirstMesh();
			this._ropeMesh.SetupAdditionalBoneBuffer(4);
			this._posWorld = new Vec3[12];
			this._prevPosWorld = new Vec3[12];
			this._wobbleImpulseWorld = new Vec3[12];
			this._ropePileBaseBoundingBox = base.GameEntity.GetLocalBoundingBox();
			this._localUpdatedBoundingBox = this._ropePileBaseBoundingBox;
			base.GameEntity.SetHasCustomBoundingBoxValidationSystem(true);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00069FE4 File Offset: 0x000681E4
		protected override void OnBoundingBoxValidate()
		{
			BoundingBox boundingBox = default(BoundingBox);
			boundingBox.BeginRelaxation();
			if (base.GameEntity.ChildCount > 0)
			{
				boundingBox = base.GameEntity.ComputeBoundingBoxIncludeChildren();
			}
			boundingBox.RelaxWithBoundingBox(this._localUpdatedBoundingBox);
			boundingBox.RecomputeRadius();
			base.GameEntity.RelaxLocalBoundingBox(boundingBox);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0006A044 File Offset: 0x00068244
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (this._lifetimeRemaining <= 0f)
			{
				return ScriptComponentBehavior.TickRequirement.None;
			}
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0006A058 File Offset: 0x00068258
		protected override void OnTick(float dt)
		{
			if (this._lifetimeRemaining > 0f)
			{
				this._lifetimeRemaining -= dt;
				Vec3 vec = (this._sourceAnchorTracker != null) ? this.ResolveAnchorPosition(this._sourceAnchorTracker, this._sourceAnchorLocalOffset) : (this._sourcePinned ? base.GameEntity.GlobalPosition : this._posWorld[0]);
				Vec3 vec2 = (this._targetAnchorTracker != null) ? this.ResolveAnchorPosition(this._targetAnchorTracker, this._targetAnchorLocalOffset) : (this._targetPinned ? base.GameEntity.GlobalPosition : this._posWorld[11]);
				this.RunChain(vec, vec2, false);
				if (this._fadeDuration > 0f && this._lifetimeRemaining < this._fadeDuration)
				{
					uint factorColor = ((uint)(MathF.Max(0f, this._lifetimeRemaining / this._fadeDuration) * 255f) & 255U) << 24 | 16777215U;
					base.GameEntity.SetFactorColor(factorColor);
					return;
				}
			}
			else
			{
				base.GameEntity.SetVisibilityExcludeParents(false);
				this._lifetimeRemaining = -1f;
				base.SetScriptComponentToTick(this.GetTickRequirement());
				base.GameEntity.SetFactorColor(uint.MaxValue);
			}
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0006A1AE File Offset: 0x000683AE
		public void SetEndPinning(bool sourcePinned, bool targetPinned)
		{
			this._sourcePinned = sourcePinned;
			this._targetPinned = targetPinned;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0006A1BE File Offset: 0x000683BE
		public void SetApplyClipPlanes(bool applyClipPlanes)
		{
			this._applyClipPlanes = applyClipPlanes;
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0006A1C7 File Offset: 0x000683C7
		public void SetSourceAnchorTracker(GameEntity tracker, Vec3 localOffset)
		{
			this._sourceAnchorTracker = tracker;
			this._sourceAnchorLocalOffset = localOffset;
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0006A1D7 File Offset: 0x000683D7
		public void SetTargetAnchorTracker(GameEntity tracker, Vec3 localOffset)
		{
			this._targetAnchorTracker = tracker;
			this._targetAnchorLocalOffset = localOffset;
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0006A1E7 File Offset: 0x000683E7
		public void ClearAnchorTrackers()
		{
			this._sourceAnchorTracker = null;
			this._targetAnchorTracker = null;
			this._sourceAnchorLocalOffset = Vec3.Zero;
			this._targetAnchorLocalOffset = Vec3.Zero;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0006A210 File Offset: 0x00068410
		private Vec3 ResolveAnchorPosition(GameEntity tracker, Vec3 localOffset)
		{
			if (tracker == null)
			{
				return Vec3.Zero;
			}
			if (localOffset.LengthSquared < 1E-06f)
			{
				return tracker.GlobalPosition;
			}
			return tracker.GetGlobalFrame().TransformToParent(localOffset);
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0006A251 File Offset: 0x00068451
		public void SetDampingRamp(float initialRate, float targetRate)
		{
			this._dampingOverride = initialRate;
			this._dampingTargetOverride = targetRate;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0006A261 File Offset: 0x00068461
		public void ClearDampingRamp()
		{
			this._dampingOverride = -1f;
			this._dampingTargetOverride = -1f;
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0006A279 File Offset: 0x00068479
		public void SetDriftAcceleration(Vec3 acceleration)
		{
			this._driftAcceleration = acceleration;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0006A282 File Offset: 0x00068482
		public void ClearDriftAcceleration()
		{
			this._driftAcceleration = Vec3.Zero;
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0006A28F File Offset: 0x0006848F
		public void SetClipPlaneEntities(GameEntity srcHullEntity, GameEntity tgtHullEntity)
		{
			this._clipPlaneSrcEntity = srcHullEntity;
			this._clipPlaneTgtEntity = tgtHullEntity;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0006A29F File Offset: 0x0006849F
		public void ClearClipPlanes()
		{
			this._clipPlaneSrcEntity = null;
			this._clipPlaneTgtEntity = null;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0006A2AF File Offset: 0x000684AF
		public void StartLifetime(float totalSeconds, float fadeSeconds)
		{
			this._lifetimeTotal = totalSeconds;
			this._lifetimeRemaining = totalSeconds;
			this._fadeDuration = fadeSeconds;
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0006A2D2 File Offset: 0x000684D2
		public void SeedChain(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition)
		{
			this._verletInitialized = false;
			this.InitializeChainToStraightLine(sourceGlobalPosition, targetGlobalPosition);
			this._verletInitialized = true;
			Mission mission = Mission.Current;
			this._lastVerletTime = ((mission != null) ? mission.CurrentTime : 0f);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0006A308 File Offset: 0x00068508
		public void SeedChainFromSlice(RopePileBaked sourceRope, float startFraction, float endFraction)
		{
			if (sourceRope != null && sourceRope._posWorld != null && sourceRope._verletInitialized)
			{
				startFraction = MBMath.ClampFloat(startFraction, 0f, 1f);
				endFraction = MBMath.ClampFloat(endFraction, 0f, 1f);
				for (int i = 0; i < 12; i++)
				{
					float fraction = startFraction + RopePileBaked.PointParam[i] * (endFraction - startFraction);
					Vec3 vec = sourceRope.SampleChainAtFraction(fraction);
					this._posWorld[i] = vec;
					this._prevPosWorld[i] = vec;
					this._wobbleImpulseWorld[i] = Vec3.Zero;
				}
				this._verletRestLength = this._targetRestLength;
				this._verletInitialized = true;
				Mission mission = Mission.Current;
				this._lastVerletTime = ((mission != null) ? mission.CurrentTime : 0f);
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0006A3D1 File Offset: 0x000685D1
		public void SetRopeState(RopePileBaked.RopeSlackPolicy policy, float referenceLength, float tension = 0f)
		{
			this._targetRestLength = MathF.Max(RopePileBaked.ComputeRestLength(policy, referenceLength, tension), 0.1f);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0006A3EB File Offset: 0x000685EB
		public void SnapRopeState(RopePileBaked.RopeSlackPolicy policy, float referenceLength, float tension = 0f)
		{
			this._targetRestLength = MathF.Max(RopePileBaked.ComputeRestLength(policy, referenceLength, tension), 0.1f);
			this._verletRestLength = this._targetRestLength;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0006A411 File Offset: 0x00068611
		private static float ComputeRestLength(RopePileBaked.RopeSlackPolicy policy, float reference, float tension)
		{
			switch (policy)
			{
			case RopePileBaked.RopeSlackPolicy.Natural:
				return reference;
			case RopePileBaked.RopeSlackPolicy.Taut:
				return reference * (0.9f - 0.1f * MathF.Clamp(tension, 0f, 1f));
			case RopePileBaked.RopeSlackPolicy.Collapsed:
				return 0.1f;
			default:
				return reference;
			}
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0006A44F File Offset: 0x0006864F
		public void SetMeshUnfurlOverride(float unfurlFraction)
		{
			this._meshUnfurlOverride = unfurlFraction;
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0006A458 File Offset: 0x00068658
		public void ClearMeshUnfurlOverride()
		{
			this._meshUnfurlOverride = -1f;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0006A465 File Offset: 0x00068665
		public void ResetChain()
		{
			this._verletInitialized = false;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0006A470 File Offset: 0x00068670
		public void ApplyWobble(Vec3 globalHitVector, float intensity, float freqScale = 1f, float hitT = 0.5f)
		{
			if (this._wobbleImpulseWorld != null && intensity > 0f)
			{
				float length = globalHitVector.Length;
				if (length >= 1E-05f)
				{
					Vec3 v = globalHitVector * (intensity / length);
					int num = (int)(MBMath.ClampFloat(hitT, 0f, 1f) * 11f);
					int num2 = this._sourcePinned ? 1 : 0;
					int num3 = this._targetPinned ? 10 : 11;
					for (int i = -3; i <= 3; i++)
					{
						int num4 = num + i;
						if (num4 >= num2 && num4 <= num3)
						{
							float f = 1f - (float)MathF.Abs(i) / 4f;
							this._wobbleImpulseWorld[num4] += v * f;
						}
					}
				}
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0006A544 File Offset: 0x00068744
		public MatrixFrame UpdateRopeMeshVisualAccordingToTargetPoint(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition, in Vec3 globalVelocity, float time)
		{
			Vec3 vec = globalVelocity + MBGlobals.GravitationalAcceleration * time;
			float time2 = time - 0.5f / MathF.Max(vec.Length, 0.01f);
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = RopePileBaked.ProjectileSample(globalVelocity, sourceGlobalPosition, time2, 1f);
			identity.rotation.f = vec.NormalizedCopy();
			identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u).NormalizedCopy();
			identity.rotation.u = Vec3.CrossProduct(identity.rotation.s, identity.rotation.f);
			identity.rotation.RotateAboutSide(-1.5707964f);
			this.RunChain(sourceGlobalPosition, identity.origin, false);
			return identity;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0006A628 File Offset: 0x00068828
		public Vec3 UpdateRopeMeshVisualAccordingToTargetPointLinear(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition)
		{
			Vec3 result = RopePileBaked.ComputeEndFromTarget(sourceGlobalPosition, targetGlobalPosition);
			this.RunChain(sourceGlobalPosition, result, false);
			return result;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0006A648 File Offset: 0x00068848
		public Vec3 UpdateRopeMeshVisualAccordingToTargetPointLinearNoHookOffset(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition)
		{
			this.RunChain(sourceGlobalPosition, targetGlobalPosition, false);
			return targetGlobalPosition;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0006A65C File Offset: 0x0006885C
		public Vec3 UpdateRopeMeshVisualAccordingToTargetPointLinearWithoutBoundingBoxUpdate(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition)
		{
			Vec3 result = RopePileBaked.ComputeEndFromTarget(sourceGlobalPosition, targetGlobalPosition);
			this.RunChain(sourceGlobalPosition, result, true);
			return result;
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0006A67C File Offset: 0x0006887C
		private void RunChain(in Vec3 sourceGlobalPosition, in Vec3 endGlobalPosition, bool skipBoundingBox = false)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 vec = sourceGlobalPosition;
			float num = vec.Distance(endGlobalPosition);
			Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
			float num2 = 1f - MathF.Max((vectorArgument.x - num) / vectorArgument.x, 0f);
			vectorArgument.z = ((this._meshUnfurlOverride >= 0f) ? MBMath.ClampFloat(this._meshUnfurlOverride, 0f, 1f) : num2);
			this._ropeMesh.SetVectorArgument(vectorArgument.x, vectorArgument.y, vectorArgument.z, vectorArgument.w);
			Vec3 vec2 = globalFrame.TransformToLocalNonOrthogonal(sourceGlobalPosition);
			Vec3 vec3 = globalFrame.TransformToLocalNonOrthogonal(endGlobalPosition);
			RopePileBaked.RopeLod ropeLod = this.ComputeLod(vec2, vec3);
			if (ropeLod == RopePileBaked.RopeLod.Culled)
			{
				this._lastLodWasFarOrCulled = true;
				return;
			}
			if (ropeLod == RopePileBaked.RopeLod.Far)
			{
				this.WriteStraightBake(vec2, vec3);
				this._lastLodWasFarOrCulled = true;
				return;
			}
			if (!this._verletInitialized || this._lastLodWasFarOrCulled)
			{
				this.InitializeChainToStraightLine(sourceGlobalPosition, endGlobalPosition);
				this._verletInitialized = true;
				Mission mission = Mission.Current;
				this._lastVerletTime = ((mission != null) ? mission.CurrentTime : 0f);
			}
			this._lastLodWasFarOrCulled = false;
			Mission mission2 = Mission.Current;
			float num3 = (mission2 != null) ? mission2.CurrentTime : this._lastVerletTime;
			float num4 = MathF.Clamp(num3 - this._lastVerletTime, 0f, 0.05f);
			this._lastVerletTime = num3;
			if (num4 > 0f)
			{
				this.StepVerlet(sourceGlobalPosition, endGlobalPosition, ropeLod, num4);
			}
			else
			{
				this._posWorld[0] = sourceGlobalPosition;
				this._posWorld[11] = endGlobalPosition;
			}
			this.BakeChain(globalFrame, vec2, vec3, skipBoundingBox);
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0006A834 File Offset: 0x00068A34
		private void DebugRenderPoints(in Vec3 sourceGlobalPosition, in Vec3 endGlobalPosition)
		{
			float num = MathF.Max(0f, 40f - this._verletRestLength);
			float num2 = MathF.Max(this._verletRestLength, 0.001f);
			for (int i = 0; i < 24; i++)
			{
				float num3 = (float)i / 23f * 40f;
				if (num3 > num)
				{
					float fraction = (num3 - num) / num2;
					this.SampleChainAtFraction(fraction);
				}
			}
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0006A89C File Offset: 0x00068A9C
		private Vec3 SampleChainAtFraction(float fraction)
		{
			float num = MBMath.ClampFloat(fraction, 0f, 1f);
			int num2 = 0;
			int num3 = 11;
			for (int i = 0; i < 11; i++)
			{
				if (RopePileBaked.PointParam[i + 1] >= num)
				{
					num2 = i;
					num3 = i + 1;
					break;
				}
			}
			float num4 = RopePileBaked.PointParam[num3] - RopePileBaked.PointParam[num2];
			float alpha = (num4 > 1E-05f) ? ((num - RopePileBaked.PointParam[num2]) / num4) : 0f;
			return Vec3.Lerp(this._posWorld[num2], this._posWorld[num3], alpha);
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x0006A934 File Offset: 0x00068B34
		private void StepVerlet(in Vec3 sourceGlobalPosition, in Vec3 endGlobalPosition, RopePileBaked.RopeLod lod, float dt)
		{
			this._verletRestLength = MathF.Lerp(this._verletRestLength, this._targetRestLength, MathF.Min(1f, 3f * dt), 1E-05f);
			Mission mission = Mission.Current;
			float globalTime = (mission != null) ? mission.CurrentTime : 0f;
			Vec2 globalWindVelocityWithGustNoiseOfScene = base.GameEntity.GetGlobalWindVelocityWithGustNoiseOfScene(globalTime);
			Vec3 v = new Vec3(globalWindVelocityWithGustNoiseOfScene.x * 0.4f, globalWindVelocityWithGustNoiseOfScene.y * 0.4f, 0f, -1f);
			Vec3 v2 = MBGlobals.GravitationalAcceleration + v + this._driftAcceleration;
			float f = dt * dt;
			float num = (this._dampingOverride >= 0f) ? this._dampingOverride : 3f;
			if (this._dampingOverride >= 0f && this._dampingTargetOverride >= 0f)
			{
				this._dampingOverride = MathF.Lerp(this._dampingOverride, this._dampingTargetOverride, MathF.Min(1f, 0.5f * dt), 1E-05f);
			}
			float f2 = MathF.Max(0f, 1f - num * dt);
			int num2 = this._sourcePinned ? 1 : 0;
			int num3 = this._targetPinned ? 11 : 12;
			for (int i = num2; i < num3; i++)
			{
				Vec3 vec = this._posWorld[i];
				Vec3 v3 = this._prevPosWorld[i];
				Vec3 vec2 = vec + (vec - v3) * f2 + v2 * f + this._wobbleImpulseWorld[i] * dt;
				this._wobbleImpulseWorld[i] = Vec3.Zero;
				this._prevPosWorld[i] = vec;
				this._posWorld[i] = vec2;
			}
			if (this._sourcePinned)
			{
				this._posWorld[0] = sourceGlobalPosition;
				this._prevPosWorld[0] = sourceGlobalPosition;
			}
			if (this._targetPinned)
			{
				this._posWorld[11] = endGlobalPosition;
				this._prevPosWorld[11] = endGlobalPosition;
			}
			float verletRestLength = this._verletRestLength;
			int num4 = (lod == RopePileBaked.RopeLod.Near) ? 4 : 3;
			for (int j = 0; j < num4; j++)
			{
				bool flag = (j & 1) == 0;
				int num5 = flag ? 0 : 10;
				int num6 = flag ? 11 : -1;
				int num7 = flag ? 1 : -1;
				for (int num8 = num5; num8 != num6; num8 += num7)
				{
					Vec3 vec3 = this._posWorld[num8];
					Vec3 v4 = this._posWorld[num8 + 1];
					Vec3 v5 = v4 - vec3;
					float length = v5.Length;
					if (length >= 1E-05f)
					{
						float num9 = RopePileBaked.SegmentFraction[num8] * verletRestLength;
						if (length > num9)
						{
							float num10 = (length - num9) * 0.5f / length;
							Vec3 v6 = v5 * num10;
							bool flag2 = num8 == 0 && this._sourcePinned;
							bool flag3 = num8 + 1 == 11 && this._targetPinned;
							if (!flag2 || !flag3)
							{
								if (flag2)
								{
									this._posWorld[num8 + 1] = v4 - v5 * (num10 * 2f);
								}
								else if (flag3)
								{
									this._posWorld[num8] = vec3 + v5 * (num10 * 2f);
								}
								else
								{
									this._posWorld[num8] = vec3 + v6;
									this._posWorld[num8 + 1] = v4 - v6;
								}
							}
						}
					}
				}
			}
			if (this._applyClipPlanes)
			{
				this.ApplyClipPlanes();
			}
			this.ApplyWaterFloor(lod);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0006AD0C File Offset: 0x00068F0C
		private void ApplyClipPlanes()
		{
			if (this._clipPlaneSrcEntity != null || this._clipPlaneTgtEntity != null)
			{
				bool flag = this._clipPlaneSrcEntity != null;
				bool flag2 = this._clipPlaneTgtEntity != null;
				Vec3 v = Vec3.Zero;
				Vec3 vec = Vec3.Zero;
				Vec3 v2 = Vec3.Zero;
				Vec3 vec2 = Vec3.Zero;
				if (flag)
				{
					MatrixFrame globalFrame = this._clipPlaneSrcEntity.GetGlobalFrame();
					v = globalFrame.origin;
					vec = globalFrame.rotation.f.NormalizedCopy();
				}
				if (flag2)
				{
					MatrixFrame globalFrame2 = this._clipPlaneTgtEntity.GetGlobalFrame();
					v2 = globalFrame2.origin;
					vec2 = globalFrame2.rotation.f.NormalizedCopy();
				}
				for (int i = 0; i < 12; i++)
				{
					Vec3 vec3 = this._posWorld[i];
					if (flag)
					{
						float num = Vec3.DotProduct(vec3 - v, vec);
						if (num < 0f)
						{
							vec3 += vec * -num;
						}
					}
					if (flag2)
					{
						float num2 = Vec3.DotProduct(vec3 - v2, vec2);
						if (num2 < 0f)
						{
							vec3 += vec2 * -num2;
						}
					}
					this._posWorld[i] = vec3;
				}
			}
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0006AE58 File Offset: 0x00069058
		private void ApplyWaterFloor(RopePileBaked.RopeLod lod)
		{
			Mission mission = Mission.Current;
			Scene scene = (mission != null) ? mission.Scene : null;
			if (scene != null)
			{
				int num = (lod == RopePileBaked.RopeLod.Near) ? 8 : 4;
				if (num > 0)
				{
					int num2 = 10;
					int num3 = MathF.Max(1, num2 / num);
					int num4 = this._sourcePinned ? num3 : 0;
					int num5 = this._targetPinned ? 11 : 12;
					int num6 = MathF.Max(1, num3);
					float num7 = 0f;
					int num8 = -1;
					for (int i = num4; i < num5; i += num6)
					{
						Vec3 vec = this._posWorld[i];
						float num9 = scene.GetWaterLevelAtPosition(vec.AsVec2, true, false) + 0.05f - vec.z;
						float num10 = (num9 > 0f) ? num9 : 0f;
						if (num10 > 0f)
						{
							Vec3[] posWorld = this._posWorld;
							int num11 = i;
							posWorld[num11].z = posWorld[num11].z + num10;
						}
						if (num8 >= 0 && (num10 > 0f || num7 > 0f))
						{
							for (int j = num8 + 1; j < i; j++)
							{
								float num12 = (float)(j - num8) / (float)(i - num8);
								float num13 = num7 * (1f - num12) + num10 * num12;
								if (num13 > 0f)
								{
									Vec3[] posWorld2 = this._posWorld;
									int num14 = j;
									posWorld2[num14].z = posWorld2[num14].z + num13;
								}
							}
						}
						num7 = num10;
						num8 = i;
					}
				}
			}
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0006AFC0 File Offset: 0x000691C0
		private void BakeChain(in MatrixFrame ropeGlobalFrame, in Vec3 sourceLocalPos, in Vec3 endLocalPos, bool skipBoundingBox)
		{
			Vec3 vec = new Vec3(12f, 0f, 0f, -1f);
			Mat3 mat = new Mat3(ref sourceLocalPos, ref vec, ref endLocalPos);
			MatrixFrame matrixFrame = new MatrixFrame(ref mat, ref endLocalPos);
			this._ropeMesh.SetAdditionalBoneFrame(0, matrixFrame);
			MatrixFrame matrixFrame2 = ropeGlobalFrame;
			Vec3 vec2 = matrixFrame2.TransformToLocalNonOrthogonal(this._posWorld[0]);
			BoundingBox boundingBox = new BoundingBox(ref vec2);
			for (int i = 0; i < 3; i++)
			{
				int num = i * 4;
				matrixFrame2 = ropeGlobalFrame;
				Vec3 vec3 = matrixFrame2.TransformToLocalNonOrthogonal(this._posWorld[num]);
				matrixFrame2 = ropeGlobalFrame;
				Vec3 vec4 = matrixFrame2.TransformToLocalNonOrthogonal(this._posWorld[num + 1]);
				matrixFrame2 = ropeGlobalFrame;
				Vec3 vec5 = matrixFrame2.TransformToLocalNonOrthogonal(this._posWorld[num + 2]);
				matrixFrame2 = ropeGlobalFrame;
				Vec3 vec6 = matrixFrame2.TransformToLocalNonOrthogonal(this._posWorld[num + 3]);
				boundingBox.RelaxMinMaxWithPoint(vec3);
				boundingBox.RelaxMinMaxWithPoint(vec4);
				boundingBox.RelaxMinMaxWithPoint(vec5);
				boundingBox.RelaxMinMaxWithPoint(vec6);
				mat = new Mat3(ref vec3, ref vec4, ref vec5);
				MatrixFrame matrixFrame3 = new MatrixFrame(ref mat, ref vec6);
				this._ropeMesh.SetAdditionalBoneFrame(i + 1, matrixFrame3);
			}
			if (!skipBoundingBox)
			{
				this.UpdateRopeLocalBoundingBox(boundingBox);
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0006B120 File Offset: 0x00069320
		private void WriteStraightBake(in Vec3 sourceLocalPos, in Vec3 endLocalPos)
		{
			Vec3 vec = new Vec3(2f, 0f, 0f, -1f);
			Mat3 mat = new Mat3(ref sourceLocalPos, ref vec, ref endLocalPos);
			MatrixFrame matrixFrame = new MatrixFrame(ref mat, ref endLocalPos);
			this._ropeMesh.SetAdditionalBoneFrame(0, matrixFrame);
			mat = new Mat3(ref sourceLocalPos, ref endLocalPos, ref Vec3.Zero);
			MatrixFrame matrixFrame2 = new MatrixFrame(ref mat, ref Vec3.Zero);
			this._ropeMesh.SetAdditionalBoneFrame(1, matrixFrame2);
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0006B190 File Offset: 0x00069390
		private void InitializeChainToStraightLine(in Vec3 sourceGlobalPosition, in Vec3 endGlobalPosition)
		{
			this._verletRestLength = this._targetRestLength;
			for (int i = 0; i < 12; i++)
			{
				Vec3 vec = Vec3.Lerp(sourceGlobalPosition, endGlobalPosition, RopePileBaked.PointParam[i]);
				this._posWorld[i] = vec;
				this._prevPosWorld[i] = vec;
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0006B1EC File Offset: 0x000693EC
		private RopePileBaked.RopeLod ComputeLod(in Vec3 sourceLocal, in Vec3 endLocal)
		{
			Mission mission = Mission.Current;
			Scene scene = (mission != null) ? mission.Scene : null;
			if (scene == null || !base.GameEntity.IsVisibleIncludeParents())
			{
				return RopePileBaked.RopeLod.Culled;
			}
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 v = globalFrame.TransformToParent(sourceLocal);
			Vec3 vec = globalFrame.TransformToParent(endLocal);
			Vec3 v2 = (v + vec) * 0.5f;
			MatrixFrame lastFinalRenderCameraFrame = scene.LastFinalRenderCameraFrame;
			float num = v2.Distance(lastFinalRenderCameraFrame.origin);
			if (num > 300f)
			{
				return RopePileBaked.RopeLod.Culled;
			}
			Vec3 v3 = v2 - lastFinalRenderCameraFrame.origin;
			float length = v3.Length;
			if (length > 0.001f)
			{
				Vec3 v4 = -lastFinalRenderCameraFrame.rotation.u;
				float num2 = Vec3.DotProduct(v3 * (1f / length), v4);
				float num3 = v.Distance(vec) * 0.6f + 2f;
				float num4 = MathF.Min(1f, num3 / MathF.Max(length, 0.1f));
				float num5 = MathF.Sqrt(MathF.Max(1f - num4 * num4, 0f));
				float num6 = MathF.Sqrt(MathF.Max(0.8775f, 0f));
				float num7 = 0.35f * num5 - num6 * num4;
				if (num2 < num7)
				{
					return RopePileBaked.RopeLod.Culled;
				}
			}
			if (num < 30f)
			{
				return RopePileBaked.RopeLod.Near;
			}
			if (num < 100f)
			{
				return RopePileBaked.RopeLod.Medium;
			}
			return RopePileBaked.RopeLod.Far;
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0006B360 File Offset: 0x00069560
		private static Vec3 ComputeEndFromTarget(in Vec3 sourceGlobalPosition, in Vec3 targetGlobalPosition)
		{
			Vec3 v = targetGlobalPosition - sourceGlobalPosition;
			float length = v.Length;
			if (length < 0.0001f)
			{
				return targetGlobalPosition;
			}
			return targetGlobalPosition - v * (0.5f / length);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0006B3B0 File Offset: 0x000695B0
		private static Vec3 ProjectileSample(in Vec3 globalVelocity, in Vec3 sourceGlobalPosition, float time, float fraction)
		{
			float f = time * MBMath.ClampFloat(fraction, 0f, 1f);
			return sourceGlobalPosition + globalVelocity * f + 0.5f * MBGlobals.GravitationalAcceleration * f * f;
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0006B408 File Offset: 0x00069608
		private void UpdateRopeLocalBoundingBox(in BoundingBox candidateLocalBoundingBox)
		{
			BoundingBox localBoundingBox = base.GameEntity.GetLocalBoundingBox();
			if (BoundingBox.ArrangeWithAnotherBoundingBox(ref localBoundingBox, candidateLocalBoundingBox, 10f))
			{
				this._localUpdatedBoundingBox = localBoundingBox;
				base.GameEntity.SetBoundingboxDirty();
				MissionShip firstScriptOfType = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
				if (firstScriptOfType == null)
				{
					return;
				}
				firstScriptOfType.InvalidateLocalBoundingBoxCache();
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0006B470 File Offset: 0x00069670
		public void SetRopeBoundingBoxToInitialState()
		{
			base.GameEntity.SetManualLocalBoundingBox(this._ropePileBaseBoundingBox);
			WeakGameEntity parent = base.GameEntity.Parent;
			if (parent.IsValid)
			{
				parent.SetBoundingboxDirty();
			}
		}

		// Token: 0x0400084D RID: 2125
		public const float HookLength = 0.5f;

		// Token: 0x0400084E RID: 2126
		private const int NumberOfPoints = 12;

		// Token: 0x0400084F RID: 2127
		private const int NumberOfDataPerFrame = 4;

		// Token: 0x04000850 RID: 2128
		private const int BakedFrameCount = 3;

		// Token: 0x04000851 RID: 2129
		private const int AdditionalBoneFrameCount = 4;

		// Token: 0x04000852 RID: 2130
		private static readonly float[] PointParam = RopePileBaked.ComputePointParams();

		// Token: 0x04000853 RID: 2131
		private static readonly float[] SegmentFraction = RopePileBaked.ComputeSegmentFractions();

		// Token: 0x04000854 RID: 2132
		private const float LodNearDistance = 30f;

		// Token: 0x04000855 RID: 2133
		private const float LodMediumDistance = 100f;

		// Token: 0x04000856 RID: 2134
		private const float LodCullDistance = 300f;

		// Token: 0x04000857 RID: 2135
		private const float LodFrustumCosine = 0.35f;

		// Token: 0x04000858 RID: 2136
		private const float LodBoundingRadiusPadding = 2f;

		// Token: 0x04000859 RID: 2137
		private const int VerletIterationsNear = 4;

		// Token: 0x0400085A RID: 2138
		private const int VerletIterationsMedium = 3;

		// Token: 0x0400085B RID: 2139
		private const int WaterSamplesNear = 8;

		// Token: 0x0400085C RID: 2140
		private const int WaterSamplesMedium = 4;

		// Token: 0x0400085D RID: 2141
		private const float WindForceScale = 0.4f;

		// Token: 0x0400085E RID: 2142
		private const float WaterFloatOffset = 0.05f;

		// Token: 0x0400085F RID: 2143
		private const float RestLengthSmoothing = 3f;

		// Token: 0x04000860 RID: 2144
		private const float MaxVerletDt = 0.05f;

		// Token: 0x04000861 RID: 2145
		private const float DefaultVerletRestLength = 40f;

		// Token: 0x04000862 RID: 2146
		public const float SagCoef = 0.25f;

		// Token: 0x04000863 RID: 2147
		private Mesh _ropeMesh;

		// Token: 0x04000864 RID: 2148
		private Vec3[] _posWorld;

		// Token: 0x04000865 RID: 2149
		private Vec3[] _prevPosWorld;

		// Token: 0x04000866 RID: 2150
		private Vec3[] _wobbleImpulseWorld;

		// Token: 0x04000867 RID: 2151
		private bool _verletInitialized;

		// Token: 0x04000868 RID: 2152
		private bool _lastLodWasFarOrCulled;

		// Token: 0x04000869 RID: 2153
		private float _lastVerletTime;

		// Token: 0x0400086A RID: 2154
		private float _verletRestLength = 40f;

		// Token: 0x0400086B RID: 2155
		private float _targetRestLength = 40f;

		// Token: 0x0400086C RID: 2156
		private float _meshUnfurlOverride = -1f;

		// Token: 0x0400086D RID: 2157
		private bool _sourcePinned = true;

		// Token: 0x0400086E RID: 2158
		private bool _targetPinned = true;

		// Token: 0x0400086F RID: 2159
		private float _lifetimeRemaining = -1f;

		// Token: 0x04000870 RID: 2160
		private float _fadeDuration;

		// Token: 0x04000871 RID: 2161
		private float _lifetimeTotal;

		// Token: 0x04000872 RID: 2162
		private GameEntity _sourceAnchorTracker;

		// Token: 0x04000873 RID: 2163
		private GameEntity _targetAnchorTracker;

		// Token: 0x04000874 RID: 2164
		private Vec3 _sourceAnchorLocalOffset = Vec3.Zero;

		// Token: 0x04000875 RID: 2165
		private Vec3 _targetAnchorLocalOffset = Vec3.Zero;

		// Token: 0x04000876 RID: 2166
		private float _dampingOverride = -1f;

		// Token: 0x04000877 RID: 2167
		private float _dampingTargetOverride = -1f;

		// Token: 0x04000878 RID: 2168
		private Vec3 _driftAcceleration = Vec3.Zero;

		// Token: 0x04000879 RID: 2169
		private GameEntity _clipPlaneSrcEntity;

		// Token: 0x0400087A RID: 2170
		private GameEntity _clipPlaneTgtEntity;

		// Token: 0x0400087B RID: 2171
		private bool _applyClipPlanes;

		// Token: 0x0400087C RID: 2172
		private const float DampingConvergenceRate = 0.5f;

		// Token: 0x0400087D RID: 2173
		private BoundingBox _localUpdatedBoundingBox;

		// Token: 0x0400087E RID: 2174
		private BoundingBox _ropePileBaseBoundingBox;

		// Token: 0x0400087F RID: 2175
		private const int DebugMaterialPointCount = 24;

		// Token: 0x04000880 RID: 2176
		private const float DebugMaxRopeLength = 40f;

		// Token: 0x0200024B RID: 587
		private enum RopeLod
		{
			// Token: 0x0400101A RID: 4122
			Near,
			// Token: 0x0400101B RID: 4123
			Medium,
			// Token: 0x0400101C RID: 4124
			Far,
			// Token: 0x0400101D RID: 4125
			Culled
		}

		// Token: 0x0200024C RID: 588
		public enum RopeSlackPolicy
		{
			// Token: 0x0400101F RID: 4127
			Natural,
			// Token: 0x04001020 RID: 4128
			Taut,
			// Token: 0x04001021 RID: 4129
			Collapsed
		}
	}
}
