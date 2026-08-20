using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000AD RID: 173
	[ScriptComponentParams("ship_visual_only", "ship_water_effects")]
	public class ShipWaterEffects : ScriptComponentBehavior
	{
		// Token: 0x06000D37 RID: 3383 RVA: 0x00065D60 File Offset: 0x00063F60
		public void DummyFunc()
		{
			Debug.Print(this._showWaterSimulationBoundingBox.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._movementParticleHeightOffset.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._splashParticleHeightOffset.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._showMovementParticles.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._showSplashParticles.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._showHullWaterDebugPanel.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._hullWaterResScale.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._showWaterBalancePlane.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._movementParticleSideSpeedVector.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._showWetnessDecalValues.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print(this._forceWetnessDecalsToFull.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00065EA7 File Offset: 0x000640A7
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00065EAC File Offset: 0x000640AC
		protected override void OnInit()
		{
			base.OnInit();
			this._showMovementParticles = false;
			this._showSplashParticles = false;
			this._movementParticleEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("movement_particles"));
			this._splashParticleEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("splash_particles"));
			if (this._splashParticleEntity != null)
			{
				foreach (GameEntity gameEntity in this._splashParticleEntity.GetChildren().ToList<GameEntity>())
				{
					gameEntity.Remove(23);
				}
			}
			if (this._movementParticleEntity != null)
			{
				foreach (GameEntity gameEntity2 in this._movementParticleEntity.GetChildren().ToList<GameEntity>())
				{
					gameEntity2.Remove(23);
				}
			}
			this._inCampaignMode = (base.GameEntity.Scene.GetName() == "Main_map");
			this._ownerSceneCached = base.GameEntity.Scene;
			this.FetchEntities();
			if (!this._inCampaignMode)
			{
				if (this._wakeAndParticlesEnabled)
				{
					float num = 0f;
					NavalPhysics firstScriptOfType = base.GameEntity.Root.GetFirstScriptOfType<NavalPhysics>();
					if (firstScriptOfType != null)
					{
						num = firstScriptOfType.StabilitySubmergedHeightOfShip;
					}
					this.PlaceParticles(ShipWaterEffects.ParticleType.Splash, num + this._splashParticleHeightOffset);
					this.PlaceParticles(ShipWaterEffects.ParticleType.Movement, num + this._movementParticleHeightOffset);
					if (this._waterVisualRecord == UIntPtr.Zero)
					{
						this.CheckWaterVisualRegistry();
					}
				}
				this._largeSplashParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_naval_ship_water_splash_large");
				this._mediumSplashParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_naval_ship_water_splash_mid");
				this._smallSplashParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_naval_ship_water_splash_small");
				if (this._ownerSceneCached.HasDecalRenderer())
				{
					for (int i = 0; i < 50; i++)
					{
						this._splashFoamDecals[i] = new ShipWaterEffects.SplashFoamDecal();
					}
				}
				WeakGameEntity parent = base.GameEntity.Parent;
				this._wetnessDecals.Clear();
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				if (parent != null && parent.Scene != null)
				{
					foreach (WeakGameEntity weakGameEntity in parent.GetFirstChildEntityWithTag("wetness_decals").GetChildren())
					{
						Decal decal = weakGameEntity.GetComponentAtIndex(0, TaleWorlds.Engine.GameEntity.ComponentType.Decal) as Decal;
						if (decal != null)
						{
							ShipWaterEffects.WetnessDecalData wetnessDecalData = new ShipWaterEffects.WetnessDecalData();
							wetnessDecalData.Decal = decal;
							decal.CheckAndRegisterToDecalSet();
							wetnessDecalData.CurrentAlpha = 0f;
							ShipWaterEffects.WetnessDecalData wetnessDecalData2 = wetnessDecalData;
							MatrixFrame matrixFrame = weakGameEntity.GetLocalFrame();
							Vec3 vec = matrixFrame.rotation.u.NormalizedCopy();
							wetnessDecalData2.Normal = globalFrame.rotation.TransformToLocal(vec);
							ShipWaterEffects.WetnessDecalData wetnessDecalData3 = wetnessDecalData;
							matrixFrame = weakGameEntity.GetGlobalFrame();
							wetnessDecalData3.LocalPosition = globalFrame.TransformToLocalNonOrthogonal(matrixFrame.origin);
							this._wetnessDecals.Add(wetnessDecalData);
						}
					}
				}
			}
			this.ComputeWakeCapsuleParameters();
			this._previousShipFrame = base.GameEntity.Root.GetGlobalFrame();
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00066224 File Offset: 0x00064424
		protected override void OnTick(float dt)
		{
			if (this._inCampaignMode)
			{
				return;
			}
			if (this._waterVisualRecord == UIntPtr.Zero && this._wakeAndParticlesEnabled)
			{
				this.CheckWaterVisualRegistry();
				this.ComputeWakeCapsuleParameters();
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00066255 File Offset: 0x00064455
		protected override void OnTickParallel(float dt)
		{
			this.OnMissionTick(dt);
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00066260 File Offset: 0x00064460
		protected override void OnRemoved(int removeReason)
		{
			if (this._waterVisualRecord != UIntPtr.Zero)
			{
				base.GameEntity.Scene.DeRegisterShipVisual(this._waterVisualRecord);
			}
			if (this._ownerSceneCached != null)
			{
				if (this._ownerSceneCached.HasDecalRenderer())
				{
					foreach (ShipWaterEffects.SplashFoamDecal splashFoamDecal in this._splashFoamDecals)
					{
						if (splashFoamDecal != null && splashFoamDecal._splashFoamDecal != null)
						{
							this._ownerSceneCached.RemoveDecalInstance(splashFoamDecal._splashFoamDecal, "editor_set");
						}
					}
				}
				if (this._ownerSceneCached != null)
				{
					this._ownerSceneCached.ManualInvalidate();
					this._ownerSceneCached = null;
				}
			}
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00066314 File Offset: 0x00064514
		private void OnMissionTick(float dt)
		{
			if (this._waterVisualRecord == UIntPtr.Zero)
			{
				return;
			}
			this._cumulativeDt += dt;
			if (!this._inCampaignMode)
			{
				if (this._wakeAndParticlesEnabled)
				{
					this.SnapMovementParticlePositionsToWater(dt);
					if (dt > 1E-06f)
					{
						this.CheckAndSpawnSplashes(dt);
					}
				}
				this.TickHullWater(dt, false);
				this.HandleWetnessDecals(dt);
				if (this._ownerSceneCached.HasDecalRenderer())
				{
					this.HandleSplashFoamDecals(dt);
				}
			}
			this._previousShipFrame = base.GameEntity.Root.GetGlobalFrame();
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x000663A7 File Offset: 0x000645A7
		private GameEntity GetParticleParentEntity(ShipWaterEffects.ParticleType particleType)
		{
			if (particleType == ShipWaterEffects.ParticleType.Splash)
			{
				return this._splashParticleEntity;
			}
			if (particleType == ShipWaterEffects.ParticleType.Movement)
			{
				return this._movementParticleEntity;
			}
			return null;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x000663BF File Offset: 0x000645BF
		private List<ShipWaterEffects.ParticleData> GetParticleDataList(ShipWaterEffects.ParticleType particleType)
		{
			if (particleType == ShipWaterEffects.ParticleType.Splash)
			{
				return this._splashParticles;
			}
			if (particleType == ShipWaterEffects.ParticleType.Movement)
			{
				return this._movementParticles;
			}
			return null;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x000663D8 File Offset: 0x000645D8
		private ParticleSystem CreateMovementParticle(GameEntity parentEntity, MatrixFrame localFrame)
		{
			switch (this._movementParticleType)
			{
			case ShipWaterEffects.MovementParticleType.Small:
				return ParticleSystem.CreateParticleSystemAttachedToEntity("psys_naval_ship_emit_on_move_small", parentEntity, ref localFrame);
			case ShipWaterEffects.MovementParticleType.Medium:
				return ParticleSystem.CreateParticleSystemAttachedToEntity("psys_naval_ship_emit_on_move_mid", parentEntity, ref localFrame);
			case ShipWaterEffects.MovementParticleType.Large:
				return ParticleSystem.CreateParticleSystemAttachedToEntity("psys_naval_ship_emit_on_move_large", parentEntity, ref localFrame);
			default:
				return null;
			}
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0006642C File Offset: 0x0006462C
		private void RecomputeWaterSimulationBoundingBox()
		{
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.Root.GetChildrenWithTagRecursive(list, "render_to_depth");
			BoundingBox boundingBox = default(BoundingBox);
			boundingBox.RecomputeRadius();
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			foreach (WeakGameEntity weakGameEntity in list)
			{
				BoundingBox localBoundingBox = weakGameEntity.GetLocalBoundingBox();
				BoundingBox childBoundingBox = localBoundingBox;
				MatrixFrame globalFrame2 = weakGameEntity.GetGlobalFrame();
				boundingBox.RelaxWithChildBoundingBox(childBoundingBox, globalFrame.TransformToLocalNonOrthogonal(globalFrame2));
			}
			float x = MathF.Max(boundingBox.max.x, boundingBox.min.x);
			float y = MathF.Max(boundingBox.max.y, boundingBox.min.y);
			float z = MathF.Max(boundingBox.max.z, boundingBox.min.z);
			float multiplier = 1f;
			switch (this._hullWaterResScale)
			{
			case ShipWaterEffects.ResolutionScale.half:
				multiplier = 0.5f;
				break;
			case ShipWaterEffects.ResolutionScale.quarter:
				multiplier = 0.25f;
				break;
			case ShipWaterEffects.ResolutionScale.one_eight:
				multiplier = 0.125f;
				break;
			case ShipWaterEffects.ResolutionScale.one_sixteenth:
				multiplier = 0.0625f;
				break;
			}
			this._waterSimulationBoundingBox = new Vec3(x, y, z, -1f) * 2f;
			base.GameEntity.ChangeResolutionMultiplierOfWaterVisual(this._waterVisualRecord, multiplier, this._waterSimulationBoundingBox);
			base.GameEntity.RefreshMeshesToRenderToHullWater(this._waterVisualRecord, "render_to_depth");
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x000665E0 File Offset: 0x000647E0
		private void FetchEntities()
		{
			this._movementParticleEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("movement_particles"));
			this._splashParticleEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("splash_particles"));
			if (this._movementParticleEntity != null)
			{
				this._movementParticleEntity.EntityFlags |= EntityFlags.DontSaveToScene;
			}
			else
			{
				this._movementParticleEntity = TaleWorlds.Engine.GameEntity.CreateEmpty(base.GameEntity.Scene, true, true, true);
				this._movementParticleEntity.Name = "movement_parent";
				this._movementParticleEntity.AddTag("movement_particles");
				base.GameEntity.AddChild(this._movementParticleEntity.WeakEntity, false);
				MatrixFrame identity = MatrixFrame.Identity;
				this._movementParticleEntity.SetFrame(ref identity, true);
			}
			if (this._splashParticleEntity != null)
			{
				this._splashParticleEntity.EntityFlags |= EntityFlags.DontSaveToScene;
			}
			else
			{
				this._splashParticleEntity = TaleWorlds.Engine.GameEntity.CreateEmpty(base.GameEntity.Scene, true, true, true);
				this._splashParticleEntity.Name = "movement_parent";
				this._splashParticleEntity.AddTag("splash_particles");
				base.GameEntity.AddChild(this._splashParticleEntity.WeakEntity, false);
				MatrixFrame identity2 = MatrixFrame.Identity;
				this._splashParticleEntity.SetFrame(ref identity2, true);
			}
			MatrixFrame identity3 = MatrixFrame.Identity;
			this._movementParticleEntity.SetLocalFrame(ref identity3, true);
			this._splashParticleEntity.SetLocalFrame(ref identity3, true);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00066770 File Offset: 0x00064970
		private void ComputeWakeCapsuleParameters()
		{
			if (this._waterVisualRecord == UIntPtr.Zero)
			{
				return;
			}
			WeakGameEntity firstChildEntityWithTagRecursive = base.GameEntity.Root.GetFirstChildEntityWithTagRecursive("body_mesh");
			if (!firstChildEntityWithTagRecursive.IsValid)
			{
				return;
			}
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			firstChildEntityWithTagRecursive.ValidateBoundingBox();
			BoundingBox globalBoundingBox = firstChildEntityWithTagRecursive.GetGlobalBoundingBox();
			this._bodyBB = firstChildEntityWithTagRecursive.GetLocalBoundingBox();
			float num = globalBoundingBox.radius + 1f;
			Vec3 center = globalBoundingBox.center;
			center.z = MBMath.Lerp(center.z, globalBoundingBox.min.z, 0.5f, 1E-05f);
			Vec3 vec = -globalFrame.rotation.f;
			Vec3 f = globalFrame.rotation.f;
			Vec3 s = globalFrame.rotation.s;
			Vec3 vec2 = -globalFrame.rotation.s;
			Vec3 vec3 = center - vec * num;
			Vec3 vec4 = center - f * num;
			Vec3 vec5 = center - s * num;
			Vec3 vec6 = center - vec2 * num;
			float num2 = 0f;
			float f2 = 0f;
			bool flag = firstChildEntityWithTagRecursive.RayHitEntity(vec3, vec, num * 2f, ref num2);
			bool flag2 = firstChildEntityWithTagRecursive.RayHitEntity(vec4, f, num * 2f, ref f2);
			float f3 = 0f;
			float f4 = 0f;
			bool flag3 = firstChildEntityWithTagRecursive.RayHitEntity(vec5, s, num * 2f, ref f3);
			bool flag4 = firstChildEntityWithTagRecursive.RayHitEntity(vec6, vec2, num * 2f, ref f4);
			if (flag && flag2 && flag3 && flag4)
			{
				float x = center.Distance(vec3 + vec * (num2 + 4.5f));
				float y = center.Distance(vec4 + f * f2);
				float z = center.Distance(vec5 + s * f3);
				float w = center.Distance(vec6 + vec2 * f4);
				base.GameEntity.SetVisualRecordWakeParams(this._waterVisualRecord, new Vec3(x, y, z, w));
			}
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x000669B0 File Offset: 0x00064BB0
		private bool RayCastToEntities(List<WeakGameEntity> rayCastEntities, Vec3 rayStart, Vec3 rayDirection, float maxLength, ref float resultLength, ref Vec3 surfaceNormal)
		{
			bool result = false;
			resultLength = maxLength;
			foreach (WeakGameEntity weakGameEntity in rayCastEntities)
			{
				float num = maxLength;
				if (weakGameEntity.RayHitEntityWithNormal(rayStart, rayDirection, maxLength, ref surfaceNormal, ref num) && num < resultLength)
				{
					result = true;
					resultLength = num;
				}
			}
			return result;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00066A20 File Offset: 0x00064C20
		private void PlaceParticles(ShipWaterEffects.ParticleType particleType, float waterLineHeight)
		{
			GameEntity particleParentEntity = this.GetParticleParentEntity(particleType);
			if (particleParentEntity == null)
			{
				return;
			}
			MatrixFrame globalFrame = particleParentEntity.GetGlobalFrame();
			List<ShipWaterEffects.ParticleData> particleDataList = this.GetParticleDataList(particleType);
			foreach (ShipWaterEffects.ParticleData particleData in particleDataList)
			{
				if (particleData.MovementParticleSystem != null)
				{
					particleParentEntity.RemoveComponent(particleData.MovementParticleSystem);
				}
			}
			particleDataList.Clear();
			WeakGameEntity root = base.GameEntity.Root;
			WeakGameEntity firstChildEntityWithTagRecursive = root.GetFirstChildEntityWithTagRecursive("body_mesh");
			if (!firstChildEntityWithTagRecursive.IsValid)
			{
				return;
			}
			MatrixFrame globalFrame2 = root.GetGlobalFrame();
			BoundingBox boundingBox = (firstChildEntityWithTagRecursive.GetComponentAtIndex(0, TaleWorlds.Engine.GameEntity.ComponentType.MetaMesh) as MetaMesh).GetBoundingBox();
			float radius = boundingBox.radius;
			Vec3 center = boundingBox.center;
			center.z = waterLineHeight;
			Vec3 vec = boundingBox.max - boundingBox.min;
			Vec3 vec2 = vec;
			float num = MathF.Min(MathF.Min(vec2.x, vec2.y), vec2.z);
			if (num > 0f)
			{
				vec2 /= num;
			}
			vec2 = Vec3.Lerp(vec2, Vec3.One, 0.5f);
			float f = (particleType == ShipWaterEffects.ParticleType.Splash) ? this._splashParticleSurfaceDistanceOffset : this._movementParticleSurfaceDistanceOffset;
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			list.Add(firstChildEntityWithTagRecursive);
			float num2 = 0f;
			WeakGameEntity parent = base.GameEntity.Parent;
			if (parent != null)
			{
				foreach (WeakGameEntity weakGameEntity in parent.GetChildren())
				{
					if (weakGameEntity.ChildCount > 0)
					{
						WeakGameEntity child = weakGameEntity.GetChild(0);
						if (child.HasTag("bow"))
						{
							using (IEnumerator<WeakGameEntity> enumerator3 = child.GetChildren().GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									WeakGameEntity weakGameEntity2 = enumerator3.Current;
									if (weakGameEntity2.IsVisibleIncludeParents())
									{
										MissionShipRam firstScriptOfType = weakGameEntity2.GetFirstScriptOfType<MissionShipRam>();
										if (firstScriptOfType != null)
										{
											num2 = MathF.Max(firstScriptOfType.RamLength, num2);
										}
									}
								}
								break;
							}
						}
					}
				}
			}
			float num3 = 0f;
			int num4 = 5;
			for (int i = 0; i < num4; i++)
			{
				float num5 = 0f;
				Vec3 zero = Vec3.Zero;
				Vec3 rayStart = new Vec3(0f, 1f, 0f, -1f) * vec.y;
				rayStart.z = waterLineHeight - 0.5f + (float)i * 0.2f;
				Vec3 rayDirection = new Vec3(0f, -1f, 0f, -1f);
				rayStart = globalFrame2.TransformToParent(rayStart);
				rayDirection = globalFrame2.rotation.TransformToParent(rayDirection);
				rayDirection.Normalize();
				if (this.RayCastToEntities(list, rayStart, rayDirection, radius * 8f, ref num5, ref zero))
				{
					num3 = MathF.Max(num3, vec.y - num5);
				}
			}
			num3 += num2;
			float num6 = 0f;
			int num7 = 5;
			for (int j = 0; j < num7; j++)
			{
				float num8 = 0f;
				Vec3 zero2 = Vec3.Zero;
				Vec3 rayStart2 = new Vec3(0f, -1f, 0f, -1f) * vec.y;
				rayStart2.z = waterLineHeight - 0.5f + (float)j * 0.2f;
				Vec3 rayDirection2 = new Vec3(0f, 1f, 0f, -1f);
				rayStart2 = globalFrame2.TransformToParent(rayStart2);
				rayDirection2 = globalFrame2.rotation.TransformToParent(rayDirection2);
				rayDirection2.Normalize();
				if (this.RayCastToEntities(list, rayStart2, rayDirection2, radius * 8f, ref num8, ref zero2))
				{
					num6 = MathF.Max(num6, vec.y - num8);
				}
			}
			float num9 = num3 + num6;
			float num10 = 1f;
			int num11 = (int)(vec.y / 5.5f);
			int num12;
			if (particleType == ShipWaterEffects.ParticleType.Movement)
			{
				num12 = num11 * 2 + 1;
			}
			else
			{
				float num13 = num9 - 3f;
				num12 = (int)(num13 / num10);
				num10 = num13 / (float)num12;
				num12 *= 2;
			}
			int num14 = num12 / 2;
			int num15 = 0;
			int num16 = 0;
			for (int k = 0; k < num12; k++)
			{
				bool flag = false;
				bool flag2 = false;
				Vec3 vec3 = new Vec3(0f, 0f, 0f, -1f);
				Vec3 vec4;
				if (particleType == ShipWaterEffects.ParticleType.Splash)
				{
					float num17 = (k >= num14) ? -1f : 1f;
					int num18 = k % num14;
					float y = num3 - 1.5f - (float)num18 * num10;
					vec3.x = vec.x * 2f * num17;
					vec3.y = y;
					vec3.z = center.z;
					vec4 = new Vec3(-num17, 0f, 0f, -1f);
				}
				else if (k == 0)
				{
					vec3.x = 0f;
					vec3.y = num3 + 4f;
					vec3.z = center.z;
					vec4 = new Vec3(0f, -1f, 0f, -1f);
				}
				else
				{
					float num19 = (k - 1 >= num11) ? -1f : 1f;
					int num20 = (k - 1) % num11;
					float y2 = num3 - (0.7f + (float)num20) * 2.05f;
					vec3.x = vec.x * 2f * num19;
					vec3.y = y2;
					vec3.z = center.z;
					vec4 = new Vec3(-num19, 0f, 0f, -1f);
					flag = (num20 == num15 && num19 == -1f);
					flag2 = (num20 == num16 && num19 == 1f);
				}
				Vec3 vec5 = vec3;
				vec3 = globalFrame2.TransformToParent(vec3);
				vec4 = globalFrame2.rotation.TransformToParent(vec4);
				vec4.Normalize();
				float num21 = 0f;
				Vec3 zero3 = Vec3.Zero;
				int num22 = 5;
				bool flag3 = false;
				while (!flag3 && num22 > 0)
				{
					flag3 = this.RayCastToEntities(list, vec3, vec4, radius * 8f, ref num21, ref zero3);
					if (!flag3)
					{
						vec3.z += 0.05f;
					}
					num22--;
				}
				if (flag3)
				{
					Vec3 vec6 = -vec4;
					if (particleType == ShipWaterEffects.ParticleType.Movement && k == 0)
					{
						num21 -= num2;
					}
					vec6.z = 0f;
					vec6.Normalize();
					MatrixFrame identity = MatrixFrame.Identity;
					identity.origin = vec3 + num21 * vec4 + vec6 * f;
					identity.rotation.s = vec6;
					identity.rotation.u = Vec3.Up;
					identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
					ShipWaterEffects.ParticleData particleData2 = new ShipWaterEffects.ParticleData();
					particleData2.LocalFrame = globalFrame.TransformToLocalNonOrthogonal(identity);
					particleData2.SurfaceNormal = globalFrame.rotation.TransformToLocal(zero3);
					if (particleType == ShipWaterEffects.ParticleType.Movement)
					{
						particleData2.MovementParticleSystem = this.CreateMovementParticle(particleParentEntity, particleData2.LocalFrame);
					}
					particleData2.LastSpawnTime = 0f;
					if (flag)
					{
						this._leftDecalParticleIndex = particleDataList.Count;
					}
					if (flag2)
					{
						this._rightDecalParticleIndex = particleDataList.Count;
					}
					particleData2.PerSlicePositions = new List<KeyValuePair<float, ShipWaterEffects.SliceSampleData>>();
					for (float num23 = boundingBox.min.z; num23 < boundingBox.max.z; num23 += 0.25f)
					{
						Vec3 vec7 = vec5;
						vec7.z = num23;
						vec7 = globalFrame2.TransformToParent(vec7);
						Vec3 zero4 = Vec3.Zero;
						float f2 = 0f;
						if (this.RayCastToEntities(list, vec7, vec4, radius * 8f, ref f2, ref zero4))
						{
							Vec3 vec8 = vec7 + f2 * vec4 + zero4 * f;
							Vec3 localPosition = globalFrame.TransformToLocalNonOrthogonal(vec8);
							Vec3 vec9 = Vec3.Up;
							Vec3 v = Vec3.Zero;
							float num24 = 0f;
							if (firstChildEntityWithTagRecursive.RayHitEntity(vec8, vec9, 8f, ref num24))
							{
								Vec3 vec10 = (Vec3.Up + vec6) * 0.5f;
								v = vec6;
								Vec3 vec11 = vec9;
								vec9 = vec10;
								do
								{
									float num25 = 0f;
									Vec3 zero5 = Vec3.Zero;
									if (!this.RayCastToEntities(list, vec8, vec9, 8f, ref num25, ref zero5))
									{
										Vec3 vec12 = (vec9 + vec11) * 0.5f;
										v = vec9;
										vec9 = vec12;
									}
									else
									{
										Vec3 vec13 = (vec9 + v) * 0.5f;
										vec11 = vec9;
										vec9 = vec13;
									}
								}
								while (MathF.Abs(MathF.Asin(Vec3.CrossProduct(vec11, vec9).Length)) >= 0.05235988f);
							}
							Vec3 vec14 = Vec3.CrossProduct(vec6, vec9);
							vec14.Normalize();
							vec9 = vec9.RotateAboutAnArbitraryVector(vec14, -0.34906584f);
							Vec3 limitingUpVector = globalFrame.rotation.TransformToLocal(vec9);
							ShipWaterEffects.SliceSampleData value = default(ShipWaterEffects.SliceSampleData);
							value.localPosition = localPosition;
							value.limitingUpVector = limitingUpVector;
							particleData2.PerSlicePositions.Add(new KeyValuePair<float, ShipWaterEffects.SliceSampleData>(num23, value));
						}
					}
					particleDataList.Add(particleData2);
				}
				else
				{
					if (flag)
					{
						num15++;
					}
					if (flag2)
					{
						num16++;
					}
				}
			}
			if (particleType == ShipWaterEffects.ParticleType.Movement && this._movementParticles.Count > 0)
			{
				this._lastDecalLeftSpawnPosition = globalFrame.TransformToParent(this._movementParticles[0].LocalFrame.origin);
				this._lastDecalRightSpawnPosition = this._lastDecalLeftSpawnPosition;
				this._previousShipFrameForDecalSpawn = base.GameEntity.GetGlobalFrame().origin;
			}
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x00067408 File Offset: 0x00065608
		private float GetFloaterForceMultiplier()
		{
			if (MBObjectManager.Instance != null)
			{
				MBReadOnlyList<MissionShipObject> objects = MBObjectManager.Instance.GetObjects<MissionShipObject>((MissionShipObject x) => x.Prefab == base.GameEntity.Root.Name);
				if (objects.Count > 0)
				{
					return objects[0].FloatingForceMultiplier;
				}
			}
			return 1f;
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x00067450 File Offset: 0x00065650
		private float CalculateWaterBalancePoint()
		{
			WeakGameEntity root = base.GameEntity.Root;
			MatrixFrame globalFrame = root.GetGlobalFrame();
			WeakGameEntity firstChildEntityWithName = root.GetFirstChildEntityWithName("floater_volume_holder");
			if (!firstChildEntityWithName.IsValid)
			{
				return 0f;
			}
			float floaterForceMultiplier = this.GetFloaterForceMultiplier();
			List<ShipWaterEffects.FloaterData> list = new List<ShipWaterEffects.FloaterData>();
			float num = 1000f;
			float num2 = -1000f;
			foreach (WeakGameEntity weakGameEntity in firstChildEntityWithName.GetChildren())
			{
				MatrixFrame globalFrame2 = weakGameEntity.GetGlobalFrame();
				MatrixFrame frame = weakGameEntity.GetFrame();
				Vec3 vec = globalFrame.TransformToLocalNonUnit(globalFrame2.origin);
				Vec3 scaleVector = frame.rotation.GetScaleVector();
				ShipWaterEffects.FloaterData floaterData = new ShipWaterEffects.FloaterData
				{
					HeightMin = vec.z,
					VerticalLength = scaleVector.z,
					HorizontalArea = scaleVector.x * scaleVector.y
				};
				list.Add(floaterData);
				num = MathF.Min(num, floaterData.HeightMin);
				num2 = MathF.Max(num2, floaterData.HeightMin + floaterData.VerticalLength);
			}
			float num3 = root.Mass * 9.806f;
			float num4 = 0.01f;
			float num5 = num;
			while (num2 > num5)
			{
				float num6 = 0f;
				foreach (ShipWaterEffects.FloaterData floaterData2 in list)
				{
					if (num5 > floaterData2.HeightMin)
					{
						float num7 = MathF.Min(num5 - floaterData2.HeightMin, floaterData2.VerticalLength) * floaterData2.HorizontalArea * 1020f * 9.806f * floaterForceMultiplier;
						num6 += num7;
					}
				}
				if (num6 > num3)
				{
					break;
				}
				num5 += num4;
			}
			return num5;
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x00067648 File Offset: 0x00065848
		private void CheckAndSpawnSplashes(float dt)
		{
			base.GameEntity.GetGlobalWindVelocityOfScene().Normalize();
			base.GameEntity.Root.GetGlobalFrame();
			GameEntity particleParentEntity = this.GetParticleParentEntity(ShipWaterEffects.ParticleType.Splash);
			MatrixFrame globalFrame = particleParentEntity.GetGlobalFrame();
			Vec3 origin = SoundManager.GetListenerFrame().origin;
			foreach (ShipWaterEffects.ParticleData particleData in this._splashParticles)
			{
				if (particleData.SplashTimer > 0.001f)
				{
					particleData.SplashTimer -= dt;
				}
				else
				{
					particleData.SplashTimer -= dt;
					if (particleData.CurrentSplashParticle != null)
					{
						if (!particleData.CurrentSplashParticle.HasAliveParticles())
						{
							if (particleData.CurrentSplashParticle.GetEntity() == particleParentEntity)
							{
								particleParentEntity.RemoveComponent(particleData.CurrentSplashParticle);
							}
							particleData.CurrentSplashParticle = null;
						}
					}
					else
					{
						MatrixFrame localFrame = particleData.LocalFrame;
						Vec3 origin2 = Vec3.Zero;
						Vec3 vec = Vec3.Zero;
						Vec3 zero = Vec3.Zero;
						Vec3 vec2 = globalFrame.TransformToParent(particleData.LocalFrame.origin);
						float waterLevelAtPosition = base.GameEntity.GetWaterLevelAtPosition(vec2.AsVec2, true, false);
						vec2.z = waterLevelAtPosition;
						bool flag = false;
						origin2 = this.GetHeightCorrectedPosForSlice(particleData, globalFrame.TransformToLocalNonOrthogonal(vec2).z, ref flag, ref zero);
						if (flag)
						{
							vec = globalFrame.TransformToParent(origin2);
							Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = base.GameEntity.Root.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec);
							Vec3 waterSpeedAtPosition = this._ownerSceneCached.GetWaterSpeedAtPosition(origin2.AsVec2, true);
							Vec3 vec3 = (particleData.SurfaceNormal + particleData.LocalFrame.rotation.s) * 0.5f;
							Vec3 v = globalFrame.rotation.TransformToParent(vec3);
							Vec3 vec4 = linearVelocityAtGlobalPointForEntityWithDynamicBody - waterSpeedAtPosition;
							float num = MathF.Max(-vec4.z, 0f);
							float num2 = MathF.Max(Vec3.DotProduct(v, vec4), 0f);
							float num3 = num + num2;
							particleData.WasAboveWater = false;
							bool flag2 = false;
							int num4;
							float num5;
							if (num3 > 8f)
							{
								num4 = this._largeSplashParticleIndex;
								num5 = 3f;
							}
							else if (num3 > 5f)
							{
								num4 = this._mediumSplashParticleIndex;
								num5 = 2f;
							}
							else
							{
								if (num3 <= 2f)
								{
									continue;
								}
								num4 = this._smallSplashParticleIndex;
								num5 = 1f;
								flag2 = (num3 > 4f);
							}
							MatrixFrame localFrame2 = particleData.LocalFrame;
							localFrame2.origin = origin2;
							ParticleSystem particleSystem = ParticleSystem.CreateParticleSystemAttachedToEntity(num4, particleParentEntity, ref localFrame2);
							particleSystem.SetDontRemoveFromEntity(true);
							particleData.CurrentSplashParticle = particleSystem;
							particleData.LastSpawnTime = this._cumulativeDt;
							particleData.SplashPosition = particleData.PerSlicePositions[particleData.PerSlicePositions.Count - 1].Value.localPosition;
							particleData.SplashVelocity = -particleData.LocalFrame.rotation.s;
							particleData.SplashVelocity.Normalize();
							particleData.SplashVelocity *= (0.75f + this._splashRandom.NextFloat() * 0.5f) * 0.6f;
							particleData.SplashPosition -= particleData.LocalFrame.rotation.s * this._hullWaterSplashPointInitialOffset;
							MatrixFrame matrixFrame = this._previousShipFrame.TransformToParent(localFrame2);
							Vec3 vec5 = linearVelocityAtGlobalPointForEntityWithDynamicBody;
							vec5.z = MathF.Abs(vec5.z);
							Vec3 v2 = globalFrame.rotation.TransformToParent(zero);
							v2.z = 0f;
							v2.Normalize();
							float num6 = MathF.Clamp(num3, 3f, 20f);
							if (num4 == this._smallSplashParticleIndex)
							{
								num3 *= 1.35f;
							}
							float num7 = num / num3;
							float num8 = num2 / num3;
							Vec3 v3 = (num7 * 0.75f + 0.25f) * Vec3.Up + v2 * (num8 * 0.75f + 0.25f);
							v3.Normalize();
							float amount = MathF.Clamp((num6 - 2f) / 8f, 0.01f, 1f);
							float f = MathF.Lerp(3.5f, 4.5f, amount, 1E-05f);
							Vec3 v4 = v3 * num6 * f;
							Vec3 vec6 = Vec3.CrossProduct(particleData.LocalFrame.rotation.s, zero);
							if (vec6.LengthSquared > 0f)
							{
								vec6.Normalize();
								Vec3 v5 = globalFrame.rotation.TransformToLocal(v4);
								Vec3 v6 = Vec3.DotProduct(v5, vec6) * vec6;
								Vec3 vec7 = v5 - v6;
								Vec3 v7 = Vec3.CrossProduct(vec7, zero);
								if (v7.LengthSquared > 0f && Vec3.DotProduct(v7, vec6) < 0f)
								{
									vec7 = zero * vec7.Length;
									v5 = vec7 + v6;
									v4 = globalFrame.rotation.TransformToParent(v5);
								}
							}
							matrixFrame.origin = vec - v4 * dt;
							particleSystem.SetPreviousGlobalFrame(matrixFrame);
							particleData.SplashTimer = num5 * 0.5f;
							if (flag2 && origin.DistanceSquared(matrixFrame.origin) < 400f)
							{
								SoundManager.StartOneShotEvent("event:/mission/ambient/special/wash_splash_small", matrixFrame.origin);
							}
							particleData.Size = num5;
							if (this._splashRandom.NextFloat() < 0.5f * num5)
							{
								particleData.SplashWaterMultiplier = (0.5f + 0.5f * this._splashRandom.NextFloat()) * 0.53f * num5;
							}
							else
							{
								particleData.SplashWaterMultiplier = 0f;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00067C60 File Offset: 0x00065E60
		private void SnapMovementParticlePositionsToWater(float dt)
		{
			float f = 1.5f;
			if (this._movementParticleType == ShipWaterEffects.MovementParticleType.Small)
			{
				f = 1f;
			}
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			bool flag = true;
			foreach (ShipWaterEffects.ParticleData particleData in this._movementParticles)
			{
				if (!(particleData.MovementParticleSystem == null))
				{
					Vec3 vec = globalFrame.TransformToParent(particleData.LocalFrame.origin);
					float z = base.GameEntity.GetWaterLevelAtPosition(vec.AsVec2, true, false) + this._movementParticleHeightOffset;
					Vec3 vec2 = vec;
					vec2.z = z;
					float z2 = globalFrame.TransformToLocal(vec2).z;
					bool flag2 = false;
					Vec3 zero = Vec3.Zero;
					Vec3 heightCorrectedPosForSlice = this.GetHeightCorrectedPosForSlice(particleData, z2, ref flag2, ref zero);
					if (flag2)
					{
						particleData.MovementParticleSystem.SetEnable(true);
						MatrixFrame localFrame = particleData.LocalFrame;
						if (!flag)
						{
							localFrame.origin = heightCorrectedPosForSlice;
						}
						particleData.MovementParticleSystem.SetLocalFrame(localFrame);
						float runtimeEmissionRateMultiplier = 1f;
						MatrixFrame matrixFrame = globalFrame.TransformToParent(localFrame);
						Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = base.GameEntity.Root.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(matrixFrame.origin);
						MatrixFrame identity = MatrixFrame.Identity;
						float length = linearVelocityAtGlobalPointForEntityWithDynamicBody.Length;
						Vec3 v = linearVelocityAtGlobalPointForEntityWithDynamicBody;
						v.z = 0f;
						identity.origin = matrixFrame.origin - v * dt * 0.35f * f;
						Vec3 v2 = globalFrame.rotation.TransformToParent(zero);
						v2.Normalize();
						identity.origin -= length * v2 * 0.06f * dt;
						if (!flag)
						{
							identity.origin -= length * matrixFrame.rotation.s * 0.25f * dt * f;
						}
						particleData.MovementParticleSystem.SetPreviousGlobalFrame(identity);
						flag = false;
						particleData.MovementParticleSystem.SetRuntimeEmissionRateMultiplier(runtimeEmissionRateMultiplier);
					}
					else
					{
						particleData.MovementParticleSystem.SetEnable(false);
					}
				}
			}
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00067ED4 File Offset: 0x000660D4
		private void TickHullWater(float dt, bool fromEditor)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			base.GameEntity.SetWaterVisualRecordFrameAndDt(this._waterVisualRecord, globalFrame, dt);
			if (fromEditor)
			{
				base.GameEntity.UpdateHullWaterEffectFrames(this._waterVisualRecord);
			}
			else if (!this._hullLocalFramesSetForMission)
			{
				base.GameEntity.UpdateHullWaterEffectFrames(this._waterVisualRecord);
				this._hullLocalFramesSetForMission = true;
			}
			MatrixFrame globalFrame2 = this.GetParticleParentEntity(ShipWaterEffects.ParticleType.Splash).GetGlobalFrame();
			float num = 0.1f;
			foreach (ShipWaterEffects.ParticleData particleData in this._splashParticles)
			{
				float num2 = 0.4f * particleData.Size;
				float num3 = 1f;
				if (this._shipHullHeightType == ShipWaterEffects.ShipHullHeightType.Large)
				{
					if (particleData.Size == 1f)
					{
						num3 = 0.5f;
					}
					else if (particleData.Size == 0f)
					{
						num3 = 0f;
					}
				}
				if (num3 > 0f)
				{
					if (this._cumulativeDt - particleData.LastSpawnTime > num && this._cumulativeDt - particleData.LastSpawnTime < num2)
					{
						particleData.SplashPosition += particleData.SplashVelocity * dt * this._hullWaterSplashPointSpeedMultiplier;
						Vec3 position = globalFrame2.TransformToParent(particleData.SplashPosition);
						position.z = 1f;
						position.w = particleData.SplashWaterMultiplier * this._hullWaterSplashWaterMultiplier * 2.75f * num3;
						base.GameEntity.AddSplashPositionToWaterVisualRecord(this._waterVisualRecord, position);
					}
					else
					{
						particleData.SplashPosition += particleData.SplashVelocity * dt;
					}
				}
			}
			if (this._ownerSceneCached.GetFallDensity() > 0.5f)
			{
				float num4 = MathF.Clamp(0.016f / dt, 0f, 1f) * 0.9f;
				int num5 = 13;
				for (int i = 0; i < num5; i++)
				{
					Vec3 vec = this._bodyBB.max - this._bodyBB.min;
					Vec3 min = this._bodyBB.min;
					min.x += vec.x * this._splashRandom.NextFloatRanged(0.1f, 0.9f);
					min.y += vec.y * this._splashRandom.NextFloatRanged(0.1f, 0.9f);
					Vec3 position2 = globalFrame2.TransformToParent(min);
					position2.w = this._splashRandom.NextFloatRanged(3.25f, 10.65f) * num4;
					position2.z = this._splashRandom.NextFloatRanged(0.05f, 0.07f);
					base.GameEntity.AddSplashPositionToWaterVisualRecord(this._waterVisualRecord, position2);
				}
				if ((float)this._splashRandom.Next() > 0.2f)
				{
					Vec3 vec2 = this._bodyBB.max - this._bodyBB.min;
					Vec3 min2 = this._bodyBB.min;
					min2.x += vec2.x * this._splashRandom.NextFloatRanged(0.1f, 0.9f);
					min2.y += vec2.y * this._splashRandom.NextFloatRanged(0.1f, 0.9f);
					Vec3 position3 = globalFrame2.TransformToParent(min2);
					position3.w = this._splashRandom.NextFloatRanged(1.05f, 2.05f) * num4;
					position3.z = this._splashRandom.NextFloatRanged(0.45f, 0.85f);
					base.GameEntity.AddSplashPositionToWaterVisualRecord(this._waterVisualRecord, position3);
				}
			}
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x000682DC File Offset: 0x000664DC
		private Vec3 GetHeightCorrectedPosForSlice(ShipWaterEffects.ParticleData particleData, float height, ref bool pointIsValid, ref Vec3 limitingVector)
		{
			int num = particleData.PerSlicePositions.BinarySearch(new KeyValuePair<float, ShipWaterEffects.SliceSampleData>(height, default(ShipWaterEffects.SliceSampleData)), ShipWaterEffects._cacheCompareDelegate);
			if (num >= 0)
			{
				pointIsValid = true;
				limitingVector = particleData.PerSlicePositions[num].Value.limitingUpVector;
				return particleData.PerSlicePositions[num].Value.localPosition;
			}
			int num2 = ~num;
			if (num2 > 0 && num2 < particleData.PerSlicePositions.Count)
			{
				int index = num2 - 1;
				KeyValuePair<float, ShipWaterEffects.SliceSampleData> keyValuePair = particleData.PerSlicePositions[index];
				KeyValuePair<float, ShipWaterEffects.SliceSampleData> keyValuePair2 = particleData.PerSlicePositions[num2];
				float alpha = (height - keyValuePair.Key) / (keyValuePair2.Key - keyValuePair.Key);
				pointIsValid = true;
				limitingVector = Vec3.Lerp(keyValuePair.Value.limitingUpVector, keyValuePair2.Value.limitingUpVector, alpha);
				return Vec3.Lerp(keyValuePair.Value.localPosition, keyValuePair2.Value.localPosition, alpha);
			}
			pointIsValid = false;
			return Vec3.Zero;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x000683F4 File Offset: 0x000665F4
		private void CheckWaterVisualRegistry()
		{
			this._waterVisualRecord = base.GameEntity.Scene.RegisterShipVisualToWaterRenderer(base.GameEntity, this._waterSimulationBoundingBox);
			if (this._waterVisualRecord != UIntPtr.Zero)
			{
				float multiplier = 1f;
				switch (this._hullWaterResScale)
				{
				case ShipWaterEffects.ResolutionScale.half:
					multiplier = 0.5f;
					break;
				case ShipWaterEffects.ResolutionScale.quarter:
					multiplier = 0.25f;
					break;
				case ShipWaterEffects.ResolutionScale.one_eight:
					multiplier = 0.125f;
					break;
				case ShipWaterEffects.ResolutionScale.one_sixteenth:
					multiplier = 0.0625f;
					break;
				}
				base.GameEntity.ChangeResolutionMultiplierOfWaterVisual(this._waterVisualRecord, multiplier, this._waterSimulationBoundingBox);
				this.SetMeshesToRenderForInHullWater();
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x000684A0 File Offset: 0x000666A0
		private void SetMeshesToRenderForInHullWater()
		{
			base.GameEntity.RefreshMeshesToRenderToHullWater(this._waterVisualRecord, "render_to_depth");
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x000684C8 File Offset: 0x000666C8
		public void EnableWakeAndParticles()
		{
			if (!this._wakeAndParticlesEnabled)
			{
				float num = 0f;
				NavalPhysics firstScriptOfType = base.GameEntity.Root.GetFirstScriptOfType<NavalPhysics>();
				if (firstScriptOfType != null)
				{
					num = firstScriptOfType.StabilitySubmergedHeightOfShip;
				}
				this.PlaceParticles(ShipWaterEffects.ParticleType.Splash, num + this._splashParticleHeightOffset);
				this.PlaceParticles(ShipWaterEffects.ParticleType.Movement, num + this._movementParticleHeightOffset);
			}
			this._wakeAndParticlesEnabled = true;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0006852C File Offset: 0x0006672C
		public void DeregisterWaterMeshMaterials()
		{
			if (this._waterVisualRecord != UIntPtr.Zero)
			{
				base.GameEntity.DeRegisterWaterMeshMaterials(this._waterVisualRecord);
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00068560 File Offset: 0x00066760
		private void HandleSplashFoamDecals(float dt)
		{
			if (this._movementParticles.Count == 0)
			{
				return;
			}
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 vec = new Vec3(1.564f, 1.428f, 2f, -1f);
			Vec3 v = new Vec3(vec.x * 17.5f, vec.y * 17.5f, vec.z, -1f);
			foreach (ShipWaterEffects.SplashFoamDecal splashFoamDecal in this._splashFoamDecals)
			{
				float num = 11.5f;
				if (this._movementParticleType == ShipWaterEffects.MovementParticleType.Large)
				{
					num += 3f;
				}
				else if (this._movementParticleType == ShipWaterEffects.MovementParticleType.Medium)
				{
					num += 1.5f;
				}
				float num2 = num - 0.75f;
				if (splashFoamDecal._splashFoamDecal != null && splashFoamDecal._cumulativeDtTillStart < num)
				{
					splashFoamDecal._cumulativeDtTillStart += dt;
					if (splashFoamDecal._cumulativeDtTillStart > 0.75f)
					{
						float num3 = splashFoamDecal._cumulativeDtTillStart - 0.75f;
						float x = MathF.Clamp(1f - num3 / num2, 0f, 1f);
						float y = 4f;
						float num4 = 0.475f;
						float alpha = MathF.Pow(x, y) * (0.95f - num4) + num4;
						splashFoamDecal._splashFoamDecal.SetAlpha(alpha);
					}
					else
					{
						float num5 = MathF.Clamp(splashFoamDecal._cumulativeDtTillStart / 0.75f, 0f, 1f);
						float y2 = 4f;
						float num6 = 0.475f;
						float alpha2 = (1f - MathF.Pow(1f - num5, y2)) * (0.95f - num6) + num6;
						splashFoamDecal._splashFoamDecal.SetAlpha(alpha2);
					}
					ShipWaterEffects.SplashFoamDecal splashFoamDecal2 = splashFoamDecal;
					splashFoamDecal2._currentFrame.origin = splashFoamDecal2._currentFrame.origin + splashFoamDecal._currentSpeed * dt;
					splashFoamDecal._currentFrame.origin.z = this._ownerSceneCached.GetWaterLevelAtPosition(splashFoamDecal._currentFrame.origin.AsVec2, true, false) - 0.15f;
					Vec3 currentSpeed = splashFoamDecal._currentSpeed;
					float num7 = currentSpeed.Normalize();
					num7 = MathF.Max(num7 - dt * 2.5f, 0f);
					splashFoamDecal._currentSpeed = num7 * currentSpeed;
					float alpha3 = MathF.Clamp(splashFoamDecal._cumulativeDtTillStart / num, 0f, 1f);
					Vec3 vec2 = Vec3.Lerp(vec, v, alpha3);
					vec2.x *= splashFoamDecal._randomScale.x;
					vec2.y *= splashFoamDecal._randomScale.y;
					vec2.z *= splashFoamDecal._randomScale.z;
					float num8 = num;
					float percent = MathF.Clamp(splashFoamDecal._cumulativeDtTillStart / num8, 0f, 1f);
					Vec3 s = Vec3.Slerp(splashFoamDecal._sideVectorStart, splashFoamDecal._sideVectorEnd, percent);
					s.Normalize();
					splashFoamDecal._currentFrame.rotation.s = s;
					splashFoamDecal._currentFrame.rotation.u = Vec3.Up;
					splashFoamDecal._currentFrame.rotation.f = -splashFoamDecal._currentFrame.rotation.s.CrossProductWithUp();
					splashFoamDecal._currentFrame.rotation.ApplyScaleLocal(vec2);
					splashFoamDecal._splashFoamDecal.Frame = splashFoamDecal._currentFrame;
				}
				else if (splashFoamDecal._splashFoamDecal != null)
				{
					splashFoamDecal._splashFoamDecal.SetIsVisible(false);
				}
			}
			Vec3 vec3 = globalFrame.TransformToParent(this._movementParticles[0].LocalFrame.origin);
			float num9 = this._lastDecalLeftSpawnPosition.DistanceSquared(vec3);
			if (this._nextDecalLeftSpawnMetersSq < num9)
			{
				Vec3 v2 = (globalFrame.origin - this._previousShipFrameForDecalSpawn) / dt;
				Vec3 s2 = globalFrame.rotation.s;
				s2.z = 0f;
				s2.Normalize();
				ShipWaterEffects.SplashFoamDecal splashFoamDecal3 = this._splashFoamDecals[this._nextDecalToUse];
				if (splashFoamDecal3._splashFoamDecal == null)
				{
					Decal decal = Decal.CreateDecal(null);
					decal.SetMaterial(Material.GetFromResource("decal_water_foam"));
					this._ownerSceneCached.AddDecalInstance(decal, "editor_set", true);
					splashFoamDecal3._splashFoamDecal = decal;
				}
				Vec3 vec4 = this._movementParticles[this._leftDecalParticleIndex].LocalFrame.origin;
				bool flag = true;
				Vec3 vec5 = globalFrame.TransformToParent(vec4);
				float waterLevelAtPosition = base.GameEntity.GetWaterLevelAtPosition(vec5.AsVec2, true, false);
				vec5.z = waterLevelAtPosition + 2.5f;
				Vec3 zero = Vec3.Zero;
				vec4 = this.GetHeightCorrectedPosForSlice(this._movementParticles[this._leftDecalParticleIndex], globalFrame.TransformToLocalNonOrthogonal(vec5).z, ref flag, ref zero);
				if (flag)
				{
					float num10 = 4f + (MBRandom.RandomFloat - 0.5f) * 1.5f;
					this._nextDecalLeftSpawnMetersSq = num10 * num10;
					Vec3 surfaceNormal = this._movementParticles[this._leftDecalParticleIndex].SurfaceNormal;
					MatrixFrame identity = MatrixFrame.Identity;
					identity.origin = globalFrame.TransformToParent(vec4);
					identity.rotation.u = Vec3.Up;
					Vec3 vec6 = globalFrame.rotation.TransformToParent(surfaceNormal);
					vec6.z = 0f;
					vec6.Normalize();
					identity.rotation.s = vec6;
					identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
					identity.rotation.f.Normalize();
					identity.origin -= 0.35f * vec6;
					splashFoamDecal3._cumulativeDtTillStart = 0f;
					splashFoamDecal3._splashFoamDecal.SetIsVisible(true);
					float num11 = MathF.Clamp((v2.Length - 4f) / 8f, 0f, 1f);
					float f = 0.6f + num11 * 0.2f;
					splashFoamDecal3._randomScale = Vec3.One * (0.9f + MBRandom.RandomFloat * 0.2f) * f;
					ShipWaterEffects.SplashFoamDecal splashFoamDecal4 = splashFoamDecal3;
					splashFoamDecal4._randomScale.x = splashFoamDecal4._randomScale.x * (1f * MBRandom.RandomFloat + 0.4f);
					identity.rotation.ApplyScaleLocal(vec);
					splashFoamDecal3._splashFoamDecal.Frame = identity;
					splashFoamDecal3._splashFoamDecal.SetAlpha(0f);
					splashFoamDecal3._currentFrame = identity;
					int num12 = MBRandom.RandomInt(3);
					float vectorArgument = (float)(num12 % 2) * 0.5f;
					float vectorArgument2 = (float)(num12 / 2) * 0.5f;
					splashFoamDecal3._splashFoamDecal.SetVectorArgument(vectorArgument, vectorArgument2, -0.5f, -0.5f);
					float f2 = 0.16f * (0.8f + MBRandom.RandomFloat * 0.4f);
					float f3 = 0.45f * (0.8f + MBRandom.RandomFloat * 0.4f);
					splashFoamDecal3._currentSpeed = v2 * f3 + identity.rotation.s * v2.Length * f2;
					float a = -0.34906584f * (0.8f + MBRandom.RandomFloat * 0.4f);
					splashFoamDecal3._sideVectorStart = vec6;
					splashFoamDecal3._sideVectorStart.RotateAboutZ(1.5707964f);
					splashFoamDecal3._sideVectorEnd = splashFoamDecal3._sideVectorStart;
					splashFoamDecal3._sideVectorEnd.RotateAboutZ(a);
					splashFoamDecal3._isLeft = true;
					Vec2 data = new Vec2(2.5f, 2.5f);
					splashFoamDecal3._splashFoamDecal.OverrideRoadBoundaryP0(data);
					Vec2 data2 = new Vec2(MBRandom.RandomFloat, MBRandom.RandomFloat);
					splashFoamDecal3._splashFoamDecal.OverrideRoadBoundaryP1(data2);
					this._nextDecalToUse = (this._nextDecalToUse + 1) % 50;
					this._lastDecalLeftSpawnPosition = vec3;
				}
			}
			num9 = this._lastDecalRightSpawnPosition.DistanceSquared(vec3);
			if (this._nextDecalRightSpawnMetersSq < num9)
			{
				Vec3 v3 = (globalFrame.origin - this._previousShipFrameForDecalSpawn) / dt;
				Vec3 s3 = globalFrame.rotation.s;
				s3.z = 0f;
				s3.Normalize();
				ShipWaterEffects.SplashFoamDecal splashFoamDecal5 = this._splashFoamDecals[this._nextDecalToUse];
				if (splashFoamDecal5._splashFoamDecal == null)
				{
					Decal decal2 = Decal.CreateDecal(null);
					decal2.SetMaterial(Material.GetFromResource("decal_water_foam"));
					this._ownerSceneCached.AddDecalInstance(decal2, "editor_set", true);
					splashFoamDecal5._splashFoamDecal = decal2;
				}
				Vec3 vec7 = this._movementParticles[this._rightDecalParticleIndex].LocalFrame.origin;
				bool flag2 = true;
				Vec3 vec8 = globalFrame.TransformToParent(vec7);
				float waterLevelAtPosition2 = base.GameEntity.GetWaterLevelAtPosition(vec8.AsVec2, true, false);
				vec8.z = waterLevelAtPosition2 + 2.5f;
				Vec3 zero2 = Vec3.Zero;
				vec7 = this.GetHeightCorrectedPosForSlice(this._movementParticles[this._rightDecalParticleIndex], globalFrame.TransformToLocalNonOrthogonal(vec8).z, ref flag2, ref zero2);
				if (flag2)
				{
					float num13 = 4f + (MBRandom.RandomFloat - 0.5f) * 1.5f;
					this._nextDecalRightSpawnMetersSq = num13 * num13;
					Vec3 surfaceNormal2 = this._movementParticles[this._rightDecalParticleIndex].SurfaceNormal;
					MatrixFrame identity2 = MatrixFrame.Identity;
					identity2.origin = globalFrame.TransformToParent(vec7);
					identity2.rotation.u = Vec3.Up;
					Vec3 vec9 = globalFrame.rotation.TransformToParent(surfaceNormal2);
					vec9.z = 0f;
					vec9.Normalize();
					identity2.rotation.s = vec9;
					identity2.rotation.f = -identity2.rotation.s.CrossProductWithUp();
					identity2.rotation.f.Normalize();
					identity2.origin -= 0.35f * vec9;
					splashFoamDecal5._cumulativeDtTillStart = 0f;
					splashFoamDecal5._splashFoamDecal.SetIsVisible(true);
					float num14 = MathF.Clamp((v3.Length - 4f) / 8f, 0f, 1f);
					float f4 = 0.6f + num14 * 0.2f;
					splashFoamDecal5._randomScale = Vec3.One * (0.9f + MBRandom.RandomFloat * 0.2f) * f4;
					ShipWaterEffects.SplashFoamDecal splashFoamDecal6 = splashFoamDecal5;
					splashFoamDecal6._randomScale.x = splashFoamDecal6._randomScale.x * (1f * MBRandom.RandomFloat + 0.4f);
					identity2.rotation.ApplyScaleLocal(vec);
					splashFoamDecal5._splashFoamDecal.Frame = identity2;
					splashFoamDecal5._splashFoamDecal.SetAlpha(0f);
					splashFoamDecal5._currentFrame = identity2;
					float f5 = 0.16f * (0.8f + MBRandom.RandomFloat * 0.4f);
					float f6 = 0.45f * (0.8f + MBRandom.RandomFloat * 0.4f);
					splashFoamDecal5._currentSpeed = v3 * f6 + identity2.rotation.s * v3.Length * f5;
					int num15 = MBRandom.RandomInt(3);
					float vectorArgument3 = (float)(num15 % 2) * 0.5f;
					float vectorArgument4 = (float)(num15 / 2) * 0.5f;
					splashFoamDecal5._splashFoamDecal.SetVectorArgument(vectorArgument3, vectorArgument4, -0.5f, 0.5f);
					float a2 = 0.34906584f * (0.8f + MBRandom.RandomFloat * 0.4f);
					splashFoamDecal5._sideVectorStart = vec9;
					splashFoamDecal5._sideVectorStart.RotateAboutZ(-1.5707964f);
					splashFoamDecal5._sideVectorEnd = splashFoamDecal5._sideVectorStart;
					splashFoamDecal5._sideVectorEnd.RotateAboutZ(a2);
					splashFoamDecal5._isLeft = false;
					Vec2 data3 = new Vec2(2.5f, 2.5f);
					splashFoamDecal5._splashFoamDecal.OverrideRoadBoundaryP0(data3);
					Vec2 data4 = new Vec2(MBRandom.RandomFloat, MBRandom.RandomFloat);
					splashFoamDecal5._splashFoamDecal.OverrideRoadBoundaryP1(data4);
					this._nextDecalToUse = (this._nextDecalToUse + 1) % 50;
					this._lastDecalRightSpawnPosition = vec3;
				}
			}
			this._previousShipFrameForDecalSpawn = globalFrame.origin;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0006919C File Offset: 0x0006739C
		private void HandleWetnessDecals(float dt)
		{
			base.GameEntity.IsInEditorScene();
			float num = dt / 6f;
			foreach (ShipWaterEffects.WetnessDecalData wetnessDecalData in this._wetnessDecals)
			{
				foreach (ShipWaterEffects.ParticleData particleData in this._splashParticles)
				{
					if (particleData.CurrentSplashParticle != null && particleData.CurrentSplashParticle.HasAliveParticles())
					{
						float num2 = 0.13f * particleData.Size * dt;
						float num3 = particleData.Size * 2.1f;
						if (Vec3.DotProduct(wetnessDecalData.Normal, particleData.LocalFrame.rotation.s) > 0f && wetnessDecalData.LocalPosition.AsVec2.Distance(particleData.LocalFrame.origin.AsVec2) < num3)
						{
							float num4 = 1f;
							wetnessDecalData.CurrentAlpha = Math.Min(wetnessDecalData.CurrentAlpha + num2 * num4, 1f);
						}
					}
				}
				wetnessDecalData.CurrentAlpha = MathF.Max(wetnessDecalData.CurrentAlpha - num, 0f);
				float num5 = MathF.Pow(wetnessDecalData.CurrentAlpha, 0.5f);
				float a = 0.2f + num5 * 0.8f;
				wetnessDecalData.Decal.SetAlpha(MathF.Min(a, 1f));
			}
		}

		// Token: 0x040007FB RID: 2043
		private const string FloaterHolderTag = "floater_volume_holder";

		// Token: 0x040007FC RID: 2044
		private const string FloaterTag = "floater_volume";

		// Token: 0x040007FD RID: 2045
		private const string BodyMeshTag = "body_mesh";

		// Token: 0x040007FE RID: 2046
		private const string SplashEntityTag = "splash_particles";

		// Token: 0x040007FF RID: 2047
		private const string MovementEntityTag = "movement_particles";

		// Token: 0x04000800 RID: 2048
		private const string WaterDepthRenderMeshTag = "render_to_depth";

		// Token: 0x04000801 RID: 2049
		private const float ParticleSliceHeightDx = 0.5f;

		// Token: 0x04000802 RID: 2050
		private const int NumberOfSplashDecal = 50;

		// Token: 0x04000803 RID: 2051
		private const float SmallSplashSoundEventMaxDistanceSquared = 400f;

		// Token: 0x04000804 RID: 2052
		private static readonly Comparer<KeyValuePair<float, ShipWaterEffects.SliceSampleData>> _cacheCompareDelegate = Comparer<KeyValuePair<float, ShipWaterEffects.SliceSampleData>>.Create((KeyValuePair<float, ShipWaterEffects.SliceSampleData> x, KeyValuePair<float, ShipWaterEffects.SliceSampleData> y) => x.Key.CompareTo(y.Key));

		// Token: 0x04000805 RID: 2053
		[EditableScriptComponentVariable(true, "Water Simulation Bounding Box")]
		private Vec3 _waterSimulationBoundingBox = Vec3.One;

		// Token: 0x04000806 RID: 2054
		[EditableScriptComponentVariable(true, "Show Water Simulation Bounding Box")]
		private bool _showWaterSimulationBoundingBox;

		// Token: 0x04000807 RID: 2055
		[EditableScriptComponentVariable(true, "Reset Water Simulation Bounding Box")]
		private SimpleButton _resetWaterSimulationBoundingBox = new SimpleButton();

		// Token: 0x04000808 RID: 2056
		[EditableScriptComponentVariable(true, "Re-render Depth Texture")]
		private SimpleButton _reRenderDepthTexture = new SimpleButton();

		// Token: 0x04000809 RID: 2057
		[EditableScriptComponentVariable(true, "Reset In-Hull Water")]
		private SimpleButton _resetInHullWater = new SimpleButton();

		// Token: 0x0400080A RID: 2058
		[EditableScriptComponentVariable(true, "Show Hull Water Debug Panel")]
		private bool _showHullWaterDebugPanel;

		// Token: 0x0400080B RID: 2059
		[EditableScriptComponentVariable(true, "Hull Water Simulation Resolution Scale")]
		private ShipWaterEffects.ResolutionScale _hullWaterResScale = ShipWaterEffects.ResolutionScale.half;

		// Token: 0x0400080C RID: 2060
		[EditableScriptComponentVariable(true, "Hull Water Splash Water Multiplier")]
		private float _hullWaterSplashWaterMultiplier = 1.75f;

		// Token: 0x0400080D RID: 2061
		[EditableScriptComponentVariable(true, "Hull Water Splash Point Initial Offset")]
		private float _hullWaterSplashPointInitialOffset = 0.5f;

		// Token: 0x0400080E RID: 2062
		[EditableScriptComponentVariable(true, "Hull Water Splash Point Speed Multiplier")]
		private float _hullWaterSplashPointSpeedMultiplier = 1f;

		// Token: 0x0400080F RID: 2063
		[EditableScriptComponentVariable(true, "Ship Hull Height Type")]
		private ShipWaterEffects.ShipHullHeightType _shipHullHeightType;

		// Token: 0x04000810 RID: 2064
		[EditableScriptComponentVariable(true, "Movement Particle Height Offset")]
		private float _movementParticleHeightOffset = 0.34f;

		// Token: 0x04000811 RID: 2065
		[EditableScriptComponentVariable(true, "Splash Particle Height Offset")]
		private float _splashParticleHeightOffset = 0.4f;

		// Token: 0x04000812 RID: 2066
		[EditableScriptComponentVariable(true, "Movement Particle Surface Distance Offset")]
		private float _movementParticleSurfaceDistanceOffset = 0.7f;

		// Token: 0x04000813 RID: 2067
		[EditableScriptComponentVariable(true, "Splash Particle Surface Distance Offset")]
		private float _splashParticleSurfaceDistanceOffset = 0.7f;

		// Token: 0x04000814 RID: 2068
		[EditableScriptComponentVariable(true, "Movement Particle Type")]
		private ShipWaterEffects.MovementParticleType _movementParticleType;

		// Token: 0x04000815 RID: 2069
		[EditableScriptComponentVariable(true, "Movement Particle Side Speed Vector")]
		private float _movementParticleSideSpeedVector = 0.5f;

		// Token: 0x04000816 RID: 2070
		[EditableScriptComponentVariable(true, "Show Movement Particles")]
		private bool _showMovementParticles;

		// Token: 0x04000817 RID: 2071
		[EditableScriptComponentVariable(true, "Show Splash Particles")]
		private bool _showSplashParticles;

		// Token: 0x04000818 RID: 2072
		[EditableScriptComponentVariable(true, "Show Water Balance Plane")]
		private bool _showWaterBalancePlane;

		// Token: 0x04000819 RID: 2073
		[EditableScriptComponentVariable(true, "Show Wetness Decal Values")]
		private bool _showWetnessDecalValues;

		// Token: 0x0400081A RID: 2074
		[EditableScriptComponentVariable(true, "Force Wetness Decal To Full")]
		private bool _forceWetnessDecalsToFull;

		// Token: 0x0400081B RID: 2075
		private UIntPtr _waterVisualRecord = UIntPtr.Zero;

		// Token: 0x0400081C RID: 2076
		private GameEntity _movementParticleEntity;

		// Token: 0x0400081D RID: 2077
		private GameEntity _splashParticleEntity;

		// Token: 0x0400081E RID: 2078
		private readonly List<ShipWaterEffects.ParticleData> _movementParticles = new List<ShipWaterEffects.ParticleData>();

		// Token: 0x0400081F RID: 2079
		private readonly List<ShipWaterEffects.ParticleData> _splashParticles = new List<ShipWaterEffects.ParticleData>();

		// Token: 0x04000820 RID: 2080
		private readonly MBFastRandom _splashRandom = new MBFastRandom();

		// Token: 0x04000821 RID: 2081
		private readonly List<ShipWaterEffects.WetnessDecalData> _wetnessDecals = new List<ShipWaterEffects.WetnessDecalData>();

		// Token: 0x04000822 RID: 2082
		private MatrixFrame _previousShipFrame = MatrixFrame.Identity;

		// Token: 0x04000823 RID: 2083
		private float _cumulativeDt;

		// Token: 0x04000824 RID: 2084
		private bool _inCampaignMode;

		// Token: 0x04000825 RID: 2085
		private Scene _ownerSceneCached;

		// Token: 0x04000826 RID: 2086
		private int _smallSplashParticleIndex = -1;

		// Token: 0x04000827 RID: 2087
		private int _mediumSplashParticleIndex = -1;

		// Token: 0x04000828 RID: 2088
		private int _largeSplashParticleIndex = -1;

		// Token: 0x04000829 RID: 2089
		private bool _hullLocalFramesSetForMission;

		// Token: 0x0400082A RID: 2090
		private bool _wakeAndParticlesEnabled;

		// Token: 0x0400082B RID: 2091
		private BoundingBox _bodyBB;

		// Token: 0x0400082C RID: 2092
		private readonly ShipWaterEffects.SplashFoamDecal[] _splashFoamDecals = new ShipWaterEffects.SplashFoamDecal[50];

		// Token: 0x0400082D RID: 2093
		private int _nextDecalToUse;

		// Token: 0x0400082E RID: 2094
		private Vec3 _lastDecalLeftSpawnPosition = Vec3.Zero;

		// Token: 0x0400082F RID: 2095
		private Vec3 _lastDecalRightSpawnPosition = Vec3.Zero;

		// Token: 0x04000830 RID: 2096
		private float _nextDecalLeftSpawnMetersSq = 49f;

		// Token: 0x04000831 RID: 2097
		private float _nextDecalRightSpawnMetersSq = 49f;

		// Token: 0x04000832 RID: 2098
		private Vec3 _previousShipFrameForDecalSpawn = Vec3.Zero;

		// Token: 0x04000833 RID: 2099
		private int _leftDecalParticleIndex = -1;

		// Token: 0x04000834 RID: 2100
		private int _rightDecalParticleIndex = -1;

		// Token: 0x02000241 RID: 577
		internal enum ParticleType
		{
			// Token: 0x04000FEB RID: 4075
			Movement,
			// Token: 0x04000FEC RID: 4076
			Splash
		}

		// Token: 0x02000242 RID: 578
		internal enum MovementParticleType
		{
			// Token: 0x04000FEE RID: 4078
			Small,
			// Token: 0x04000FEF RID: 4079
			Medium,
			// Token: 0x04000FF0 RID: 4080
			Large
		}

		// Token: 0x02000243 RID: 579
		internal enum ShipHullHeightType
		{
			// Token: 0x04000FF2 RID: 4082
			Small,
			// Token: 0x04000FF3 RID: 4083
			Medium,
			// Token: 0x04000FF4 RID: 4084
			Large
		}

		// Token: 0x02000244 RID: 580
		internal enum ResolutionScale
		{
			// Token: 0x04000FF6 RID: 4086
			one,
			// Token: 0x04000FF7 RID: 4087
			half,
			// Token: 0x04000FF8 RID: 4088
			quarter,
			// Token: 0x04000FF9 RID: 4089
			one_eight,
			// Token: 0x04000FFA RID: 4090
			one_sixteenth
		}

		// Token: 0x02000245 RID: 581
		private struct FloaterData
		{
			// Token: 0x04000FFB RID: 4091
			internal float HeightMin;

			// Token: 0x04000FFC RID: 4092
			internal float VerticalLength;

			// Token: 0x04000FFD RID: 4093
			internal float HorizontalArea;
		}

		// Token: 0x02000246 RID: 582
		private class WetnessDecalData
		{
			// Token: 0x04000FFE RID: 4094
			internal Decal Decal;

			// Token: 0x04000FFF RID: 4095
			internal Vec3 Normal;

			// Token: 0x04001000 RID: 4096
			internal Vec3 LocalPosition;

			// Token: 0x04001001 RID: 4097
			internal float CurrentAlpha;
		}

		// Token: 0x02000247 RID: 583
		private struct SliceSampleData
		{
			// Token: 0x04001002 RID: 4098
			internal Vec3 localPosition;

			// Token: 0x04001003 RID: 4099
			internal Vec3 limitingUpVector;
		}

		// Token: 0x02000248 RID: 584
		private class ParticleData
		{
			// Token: 0x04001004 RID: 4100
			internal ParticleSystem MovementParticleSystem;

			// Token: 0x04001005 RID: 4101
			internal MatrixFrame LocalFrame = MatrixFrame.Identity;

			// Token: 0x04001006 RID: 4102
			internal Vec3 SurfaceNormal = Vec3.Zero;

			// Token: 0x04001007 RID: 4103
			internal ParticleSystem CurrentSplashParticle;

			// Token: 0x04001008 RID: 4104
			internal float SplashTimer;

			// Token: 0x04001009 RID: 4105
			internal float LastSpawnTime;

			// Token: 0x0400100A RID: 4106
			internal bool WasAboveWater = true;

			// Token: 0x0400100B RID: 4107
			internal Vec3 SplashVelocity = Vec3.Zero;

			// Token: 0x0400100C RID: 4108
			internal Vec3 SplashPosition = Vec3.Zero;

			// Token: 0x0400100D RID: 4109
			internal float SplashWaterMultiplier;

			// Token: 0x0400100E RID: 4110
			internal List<KeyValuePair<float, ShipWaterEffects.SliceSampleData>> PerSlicePositions;

			// Token: 0x0400100F RID: 4111
			internal float Size;
		}

		// Token: 0x02000249 RID: 585
		private class SplashFoamDecal
		{
			// Token: 0x06001BD6 RID: 7126 RVA: 0x000BA5B0 File Offset: 0x000B87B0
			internal SplashFoamDecal()
			{
				this._splashFoamDecal = null;
				this._currentFrame = MatrixFrame.Identity;
				this._sideVectorStart = Vec3.Zero;
				this._sideVectorEnd = Vec3.Zero;
				this._cumulativeDtTillStart = 0f;
				this._randomScale = new Vec3(1f, 1f, 1f, -1f);
				this._currentSpeed = Vec3.Zero;
				this._isLeft = false;
			}

			// Token: 0x04001010 RID: 4112
			internal Decal _splashFoamDecal;

			// Token: 0x04001011 RID: 4113
			internal MatrixFrame _currentFrame;

			// Token: 0x04001012 RID: 4114
			internal float _cumulativeDtTillStart;

			// Token: 0x04001013 RID: 4115
			internal Vec3 _randomScale;

			// Token: 0x04001014 RID: 4116
			internal Vec3 _currentSpeed;

			// Token: 0x04001015 RID: 4117
			internal Vec3 _sideVectorStart;

			// Token: 0x04001016 RID: 4118
			internal Vec3 _sideVectorEnd;

			// Token: 0x04001017 RID: 4119
			internal bool _isLeft;
		}
	}
}
