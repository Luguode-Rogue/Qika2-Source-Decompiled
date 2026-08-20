using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A8 RID: 168
	public class ShipFloatsamManager : ScriptComponentBehavior
	{
		// Token: 0x06000D03 RID: 3331 RVA: 0x00063654 File Offset: 0x00061854
		internal ShipFloatsamManager()
		{
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x000636F0 File Offset: 0x000618F0
		protected override void OnInit()
		{
			this._identityFrameParticleParent = TaleWorlds.Engine.GameEntity.CreateEmpty(base.GameEntity.Scene, false, false, false);
			this._identityFrameParticleParent.EntityFlags |= EntityFlags.DontSaveToScene;
			this._scrapeParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_ship_scrape_emit_on_move");
			this._collisionHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_ship_collision");
			this._midCollisionHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_naval_ship_hit_mid");
			this._bigCollisionHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_naval_ship_hit_large");
			WeakGameEntity firstChildEntityWithTagRecursive = base.GameEntity.GetFirstChildEntityWithTagRecursive("body_mesh");
			if (firstChildEntityWithTagRecursive != null)
			{
				this._bodyEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(firstChildEntityWithTagRecursive);
			}
			ColorAssigner firstScriptOfType = base.GameEntity.GetFirstScriptOfType<ColorAssigner>();
			if (firstScriptOfType != null)
			{
				this._shipColor = firstScriptOfType.ShipColor.ToUnsignedInteger();
				this._shipDecalColor = firstScriptOfType.RamDebrisColor.ToUnsignedInteger();
			}
			this._floatsamMissionLogic = Mission.Current.GetMissionBehavior<NavalFloatsamLogic>();
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				ShipShieldComponent firstScriptOfType2 = weakGameEntity.GetFirstScriptOfType<ShipShieldComponent>();
				if (firstScriptOfType2 != null)
				{
					firstScriptOfType2.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnShieldDestroyed);
					this._shieldName = weakGameEntity.Name;
				}
			}
			this._ownMissionShipCached = base.GameEntity.GetFirstScriptOfType<MissionShip>();
			if (this._ownMissionShipCached != null)
			{
				NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
				if (missionBehavior != null)
				{
					missionBehavior.ShipHitEvent += this.OnShipHit;
					missionBehavior.ShipRammingEvent += this.OnShipRamming;
				}
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x000638B8 File Offset: 0x00061AB8
		protected override void OnTick(float dt)
		{
			if (!this._floatsamSystemEnabled)
			{
				return;
			}
			this.CheckSinking();
			this.ProcessImpulseEffects();
			this.ProcessShieldBreakRecords();
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x000638D5 File Offset: 0x00061AD5
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x000638D8 File Offset: 0x00061AD8
		protected override void OnPhysicsCollision(ref PhysicsContact contact, WeakGameEntity entity0, WeakGameEntity entity1)
		{
			if (!entity1.HasScriptComponent(MissionShip.MissionShipScriptNameHash))
			{
				return;
			}
			if (!this._floatsamSystemEnabled)
			{
				return;
			}
			MatrixFrame bodyWorldTransform = entity0.GetBodyWorldTransform();
			bool flag = true;
			Vec3 vec = Vec3.Zero;
			Vec3 vec2 = Vec3.Zero;
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < contact.NumberOfContactPairs; i++)
			{
				PhysicsContactPair physicsContactPair = contact[i];
				for (int j = 0; j < physicsContactPair.NumberOfContacts; j++)
				{
					PhysicsContactInfo physicsContactInfo = physicsContactPair[j];
					vec += physicsContactInfo.Position;
					num += physicsContactInfo.Impulse.Length;
					vec2 += physicsContactInfo.Normal;
					Color white = Colors.White;
					if (physicsContactPair.ContactEventType == PhysicsEventType.CollisionStart)
					{
						flag = false;
					}
					else if (physicsContactPair.ContactEventType == PhysicsEventType.CollisionStay)
					{
						flag = false;
					}
					num2 += 1f;
				}
			}
			if (num2 > 0f)
			{
				vec /= num2;
				vec2 /= num2;
				vec2.Normalize();
				vec2 *= -1f;
			}
			ShipFloatsamManager.ScrapeRecord scrapeRecord;
			if (this._scrapeRecords.TryGetValue(entity1, out scrapeRecord))
			{
				if (flag || num2 == 0f)
				{
					base.GameEntity.RemoveComponent(scrapeRecord.Particle);
					this._scrapeRecords.Remove(entity1);
					return;
				}
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.u = Vec3.Up;
				identity.rotation.s = vec2;
				identity.rotation.f = -identity.rotation.s.CrossProductWithUp();
				identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
				identity.origin = vec;
				scrapeRecord.AccumulatedDistance += scrapeRecord.PreviousPosition.Distance(vec);
				scrapeRecord.PreviousPosition = vec;
				scrapeRecord.Particle.SetLocalFrame(identity);
				if (scrapeRecord.AccumulatedDistance > 2.5f)
				{
					scrapeRecord.AccumulatedDistance = 0f;
					if (this._numberOfPendingImpulseRecords < 10)
					{
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AveragePosition = vec;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AverageNormal = vec2;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].TotalImpulse = 150000f;
						Vec3 speed = Vec3.Zero;
						if (entity0.HasDynamicRigidBody())
						{
							speed = base.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec);
						}
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].Speed = speed;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DebrisType = ShipFloatsamManager.DebrisType.Scrape;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DecalType = ShipFloatsamManager.DecalType.Scrape;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].InitialSpeedMultiplier = 0.25f;
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalPosition = bodyWorldTransform.TransformToLocal(vec);
						this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalNormal = bodyWorldTransform.rotation.TransformToLocal(vec2);
						this._numberOfPendingImpulseRecords++;
						return;
					}
				}
			}
			else if (num2 > 0f)
			{
				ShipFloatsamManager.ScrapeRecord scrapeRecord2 = new ShipFloatsamManager.ScrapeRecord();
				MatrixFrame identity2 = MatrixFrame.Identity;
				identity2.rotation.u = Vec3.Up;
				identity2.rotation.s = vec2;
				identity2.rotation.f = -identity2.rotation.s.CrossProductWithUp();
				identity2.rotation.s = Vec3.CrossProduct(identity2.rotation.f, identity2.rotation.u);
				identity2.origin = vec;
				scrapeRecord2.Particle = ParticleSystem.CreateParticleSystemAttachedToEntity(this._scrapeParticleIndex, this._identityFrameParticleParent, ref identity2);
				scrapeRecord2.PreviousPosition = vec;
				this._scrapeRecords.Add(entity1, scrapeRecord2);
				if (num > 15000f)
				{
					base.GameEntity.Scene.CreateBurstParticle(this._collisionHitParticleIndex, identity2);
				}
				Vec3 v = Vec3.Zero;
				if (entity0.HasDynamicRigidBody())
				{
					v = base.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec);
				}
				Vec3 v2 = Vec3.Zero;
				if (entity1.HasDynamicRigidBody())
				{
					v2 = base.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec);
				}
				if (this._numberOfPendingImpulseRecords < 10)
				{
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AveragePosition = vec;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AverageNormal = vec2;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].TotalImpulse = num;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].Speed = v - v2;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DebrisType = ShipFloatsamManager.DebrisType.Scrape;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DecalType = ShipFloatsamManager.DecalType.Collision;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].InitialSpeedMultiplier = 1f;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalPosition = bodyWorldTransform.TransformToLocal(vec);
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalNormal = bodyWorldTransform.rotation.TransformToLocal(vec2);
					this._numberOfPendingImpulseRecords++;
				}
			}
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00063E44 File Offset: 0x00062044
		private void ProcessImpulseEffects()
		{
			while (this._numberOfPendingImpulseRecords > 0)
			{
				int num = this._numberOfPendingImpulseRecords - 1;
				this.ProcessImpactEffect(this._impulseRecordsToProcess[num]);
				this._numberOfPendingImpulseRecords--;
			}
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00063E88 File Offset: 0x00062088
		private void ProcessShieldBreakRecords()
		{
			while (this._numberOfPendingShieldBreakRecords > 0)
			{
				int num = this._numberOfPendingShieldBreakRecords - 1;
				this.SpawnBrokenShield(this._shieldBreakRecords[num]);
				this._numberOfPendingShieldBreakRecords--;
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00063ECC File Offset: 0x000620CC
		private void SpawnBrokenShield(ShipFloatsamManager.ShieldBreakRecord record)
		{
			GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, record.PrefabName, true, true, "");
			MatrixFrame matrixFrame = base.GameEntity.GetGlobalFrame().TransformToParent(record.ShipLocalSpawnFrame);
			Vec3 v = ShipFloatsamManager.ComputeRandomPositionOffset(this._randomGenerator, 0.75f);
			matrixFrame.origin += v;
			gameEntity.SetFrame(ref matrixFrame, true);
			gameEntity.SetLinearVelocity(record.LinearVelocity);
			this.SetRandomAngularVelocityToEntity(gameEntity);
			if (record.BannerTexture != null)
			{
				foreach (Mesh mesh in gameEntity.GetFirstChildEntityWithTag("shield_mesh_entity").GetAllMeshesWithTag("banner_with_faction_color"))
				{
					Material material = mesh.GetMaterial().CreateCopy();
					material.SetTexture(Material.MBTextureType.DiffuseMap2, record.BannerTexture);
					uint num = (uint)material.GetShader().GetMaterialShaderFlagMask("use_tableau_blending", true);
					ulong shaderFlags = material.GetShaderFlags();
					material.SetShaderFlags(shaderFlags | (ulong)num);
					mesh.SetMaterial(material);
				}
			}
			if (this._floatsamMissionLogic != null)
			{
				this._floatsamMissionLogic.RegisterFloatsamInstance(gameEntity);
			}
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0006401C File Offset: 0x0006221C
		private static Vec3 ComputeRandomPositionOffset(in MBFastRandom randGenerator, float halfRange)
		{
			return new Vec3
			{
				x = randGenerator.NextFloatRanged(-halfRange, halfRange),
				y = randGenerator.NextFloatRanged(-halfRange, halfRange),
				z = randGenerator.NextFloatRanged(-halfRange, halfRange)
			};
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00064068 File Offset: 0x00062268
		private void ProcessImpactEffect(ShipFloatsamManager.ImpulseRecord record)
		{
			int b = (record.DebrisType == ShipFloatsamManager.DebrisType.Ramming) ? 10 : 7;
			int num = MathF.Min((int)(record.TotalImpulse / 150000f), b);
			for (int i = 0; i < num; i++)
			{
				string randomDebrisPrefab = this.GetRandomDebrisPrefab(record.DebrisType);
				GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, randomDebrisPrefab, true, true, "");
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.RotateAboutSide(this._randomGenerator.NextFloatRanged(0f, 6.2831855f));
				identity.rotation.RotateAboutForward(this._randomGenerator.NextFloatRanged(0f, 6.2831855f));
				identity.rotation.RotateAboutUp(this._randomGenerator.NextFloatRanged(0f, 6.2831855f));
				identity.rotation.Orthonormalize();
				Vec3 v = ShipFloatsamManager.ComputeRandomPositionOffset(this._randomGenerator, 0.75f);
				identity.origin = record.AveragePosition + v;
				gameEntity.SetFrame(ref identity, true);
				Vec3 v2 = record.TotalImpulse * record.AverageNormal;
				float num2 = (0.27f + this._randomGenerator.NextFloatRanged(0f, 0.3f)) * 0.032f;
				Vec3 vec = record.Speed + v2 / gameEntity.GetMass();
				float num3 = vec.Normalize();
				vec = vec.RotateAboutAnArbitraryVector(record.AverageNormal, this._randomGenerator.NextFloatRanged(-1.5707964f, 1.5707964f));
				num3 *= num2;
				num3 = MathF.Min(num3, 30f);
				Vec3 vec2 = vec + Vec3.Up * 0.75f;
				vec = vec2.NormalizedCopy() * num3;
				gameEntity.SetLinearVelocity(vec);
				foreach (Mesh mesh in gameEntity.GetAllMeshesWithTag("auto_factor_color"))
				{
					mesh.Color = this._shipColor;
				}
				this.SetRandomAngularVelocityToEntity(gameEntity);
				if (this._floatsamMissionLogic != null)
				{
					this._floatsamMissionLogic.RegisterFloatsamInstance(gameEntity);
				}
			}
			if (this._collisionDecals.Count < 30)
			{
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				Vec3 origin = record.ShipLocalPosition;
				Vec3 u = record.ShipLocalNormal;
				if (this._bodyEntity != null)
				{
					float num4 = 2.5f;
					Vec3 vec2 = globalFrame.rotation.TransformToParent(record.ShipLocalNormal);
					Vec3 vec3 = -vec2.NormalizedCopy();
					Vec3 vec4 = globalFrame.TransformToParent(record.ShipLocalPosition) - vec3 * num4;
					Vec3 zero = Vec3.Zero;
					float f = 0f;
					if (this._bodyEntity.RayHitEntityWithNormal(vec4, vec3, num4, ref zero, ref f))
					{
						vec2 = vec4 + vec3 * f;
						origin = globalFrame.TransformToLocalNonOrthogonal(vec2);
						vec2 = globalFrame.rotation.TransformToLocal(zero);
						u = vec2.NormalizedCopy();
					}
				}
				MatrixFrame identity2 = MatrixFrame.Identity;
				identity2.origin = origin;
				identity2.rotation.u = u;
				identity2.rotation.f = Vec3.Up;
				identity2.rotation.s = Vec3.CrossProduct(identity2.rotation.u, identity2.rotation.s);
				identity2.rotation.f.Normalize();
				identity2.rotation.s = Vec3.CrossProduct(identity2.rotation.f, identity2.rotation.u);
				if (record.DecalType == ShipFloatsamManager.DecalType.Scrape)
				{
					float x = this._randomGenerator.NextFloatRanged(1.75f, 2.75f);
					float y = this._randomGenerator.NextFloatRanged(1.25f, 1.75f);
					Vec3 vec2 = new Vec3(x, y, 0.2f, -1f);
					identity2.rotation.ApplyScaleLocal(vec2);
				}
				else if (record.DecalType == ShipFloatsamManager.DecalType.Collision)
				{
					float x2 = this._randomGenerator.NextFloatRanged(1.55f, 2.55f);
					Vec3 vec2 = new Vec3(x2, 1f, 0.2f, -1f);
					identity2.rotation.ApplyScaleLocal(vec2);
				}
				string prefabName = "";
				if (record.DecalType == ShipFloatsamManager.DecalType.Collision)
				{
					prefabName = this.GetRandomCollisionDecalPrefab();
				}
				else if (record.DecalType == ShipFloatsamManager.DecalType.Scrape)
				{
					prefabName = this.GetRandomScrapeDecalPrefab();
				}
				GameEntity gameEntity2 = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, prefabName, MatrixFrame.Identity, true);
				base.GameEntity.AddChild(gameEntity2.WeakEntity, false);
				gameEntity2.SetFrame(ref identity2, true);
				gameEntity2.SetFactorColor(this._shipDecalColor);
				this._collisionDecals.Add(gameEntity2);
			}
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00064548 File Offset: 0x00062748
		private string GetRandomDebrisPrefab(ShipFloatsamManager.DebrisType type)
		{
			switch (type)
			{
			case ShipFloatsamManager.DebrisType.Generic:
			{
				int num = this._randomGenerator.Next(ShipFloatsamManager.GenericPrefabNames.Length);
				return ShipFloatsamManager.GenericPrefabNames[num];
			}
			case ShipFloatsamManager.DebrisType.Scrape:
			{
				int num2 = this._randomGenerator.Next(ShipFloatsamManager.ScrapeDebrisPrefabNames.Length);
				return ShipFloatsamManager.ScrapeDebrisPrefabNames[num2];
			}
			case ShipFloatsamManager.DebrisType.Ramming:
			{
				int num3 = this._randomGenerator.Next(ShipFloatsamManager.RammingPrefabNames.Length);
				return ShipFloatsamManager.RammingPrefabNames[num3];
			}
			default:
				return "";
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x000645C0 File Offset: 0x000627C0
		private string GetRandomCollisionDecalPrefab()
		{
			int num = this._randomGenerator.Next(ShipFloatsamManager.CollisionDecalPrefabNames.Length);
			return ShipFloatsamManager.CollisionDecalPrefabNames[num];
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x000645E8 File Offset: 0x000627E8
		private string GetRandomScrapeDecalPrefab()
		{
			int num = this._randomGenerator.Next(ShipFloatsamManager.ScrapeDecalPrefabNames.Length);
			return ShipFloatsamManager.ScrapeDecalPrefabNames[num];
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00064610 File Offset: 0x00062810
		private void SetRandomAngularVelocityToEntity(GameEntity entity)
		{
			float num = 0.8f;
			entity.SetAngularVelocity(new Vec3(this._randomGenerator.NextFloatRanged(-num, num), this._randomGenerator.NextFloatRanged(-num, num), this._randomGenerator.NextFloatRanged(-num, num), -1f));
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00064660 File Offset: 0x00062860
		private void CheckSinking()
		{
			if (!this._sinkingFloatsamSpawned && this._ownMissionShipCached.Physics.NavalSinkingState != NavalPhysics.SinkingState.Floating)
			{
				Vec3 globalPosition = base.GameEntity.GlobalPosition;
				BoundingBox physicsBoundingBoxWithoutChildren = this._ownMissionShipCached.Physics.PhysicsBoundingBoxWithoutChildren;
				float num = (physicsBoundingBoxWithoutChildren.max.z - physicsBoundingBoxWithoutChildren.min.z) * 0.75f;
				if (globalPosition.z + num < base.GameEntity.GetWaterLevelAtPosition(globalPosition.AsVec2, true, false))
				{
					Vec3 min = physicsBoundingBoxWithoutChildren.min;
					Vec3 max = physicsBoundingBoxWithoutChildren.max;
					max.z = min.z;
					Vec3 vec = max - min;
					float num2 = MathF.Max(Vec2.DotProduct(vec.AsVec2, vec.AsVec2) / 1000f, 1f);
					this._sinkingFloatsamSpawned = true;
					int num3 = (int)((float)this._randomGenerator.Next(7, 10) * num2);
					for (int i = 0; i < num3; i++)
					{
						GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, "floatable_debris_oar_a", true, true, "");
						if (gameEntity != null)
						{
							Vec3 v = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
							MatrixFrame identity = MatrixFrame.Identity;
							identity.origin = globalPosition + v;
							float waterLevelAtPosition = base.GameEntity.GetWaterLevelAtPosition(identity.origin.AsVec2, true, false);
							identity.origin.z = waterLevelAtPosition - 1.5f * this._randomGenerator.NextFloatRanged(1f, 4.5f);
							gameEntity.SetFrame(ref identity, true);
							gameEntity.SetFactorColor(this._shipColor);
							this.SetRandomAngularVelocityToEntity(gameEntity);
							if (this._floatsamMissionLogic != null)
							{
								this._floatsamMissionLogic.RegisterFloatsamInstance(gameEntity);
							}
						}
					}
					Vec3 v2 = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
					GameEntity gameEntity2 = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, "floatable_debris_rudder", true, true, "");
					MatrixFrame identity2 = MatrixFrame.Identity;
					identity2.origin = globalPosition + v2;
					float waterLevelAtPosition2 = base.GameEntity.GetWaterLevelAtPosition(identity2.origin.AsVec2, true, false);
					identity2.origin.z = waterLevelAtPosition2 - 1.5f * this._randomGenerator.NextFloatRanged(1f, 4.5f);
					gameEntity2.SetFrame(ref identity2, true);
					gameEntity2.SetFactorColor(this._shipColor);
					this.SetRandomAngularVelocityToEntity(gameEntity2);
					if (this._floatsamMissionLogic != null)
					{
						this._floatsamMissionLogic.RegisterFloatsamInstance(gameEntity2);
					}
					GameEntity gameEntity3 = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, "floatable_debris_mast", true, true, "");
					if (gameEntity3 != null)
					{
						Vec3 v3 = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
						MatrixFrame identity3 = MatrixFrame.Identity;
						identity3.origin = globalPosition + v3;
						float waterLevelAtPosition3 = base.GameEntity.GetWaterLevelAtPosition(identity3.origin.AsVec2, true, false);
						identity3.origin.z = waterLevelAtPosition3 - 1.5f * this._randomGenerator.NextFloatRanged(3.5f, 5.5f);
						gameEntity3.SetFrame(ref identity3, true);
						gameEntity3.SetFactorColor(this._shipColor);
						this.SetRandomAngularVelocityToEntity(gameEntity3);
						if (this._floatsamMissionLogic != null)
						{
							this._floatsamMissionLogic.RegisterFloatsamInstance(gameEntity3);
						}
					}
					int num4 = (int)((float)this._randomGenerator.Next(10, 16) * num2);
					for (int j = 0; j < num4; j++)
					{
						Vec3 v4 = min + new Vec3(vec.x * this._randomGenerator.NextFloat(), vec.y * this._randomGenerator.NextFloat(), 0f, -1f);
						GameEntity gameEntity4 = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, this.GetRandomDebrisPrefab(ShipFloatsamManager.DebrisType.Generic), true, true, "");
						MatrixFrame identity4 = MatrixFrame.Identity;
						identity4.origin = globalPosition + v4;
						float waterLevelAtPosition4 = base.GameEntity.GetWaterLevelAtPosition(identity4.origin.AsVec2, true, false);
						identity4.origin.z = waterLevelAtPosition4 - 1.5f * this._randomGenerator.NextFloatRanged(1f, 4.5f);
						gameEntity4.SetFrame(ref identity4, true);
						gameEntity4.SetFactorColor(this._shipColor);
						this.SetRandomAngularVelocityToEntity(gameEntity4);
						if (this._floatsamMissionLogic != null)
						{
							this._floatsamMissionLogic.RegisterFloatsamInstance(gameEntity4);
						}
					}
				}
			}
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00064B80 File Offset: 0x00062D80
		private void OnShieldDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			if (!this._floatsamSystemEnabled)
			{
				return;
			}
			if (this._numberOfPendingShieldBreakRecords < 10)
			{
				Texture bannerTexture = null;
				MetaMesh metaMesh = target.GameEntity.GetComponentAtIndex(0, TaleWorlds.Engine.GameEntity.ComponentType.MetaMesh) as MetaMesh;
				if (metaMesh != null && metaMesh.MeshCount > 0)
				{
					bannerTexture = metaMesh.GetMeshAtIndex(0).GetMaterial().GetTexture(Material.MBTextureType.DiffuseMap2);
				}
				string text = "floatable_debris_";
				text += this._shieldName;
				if (this._randomGenerator.NextFloat() > 0.15f)
				{
					int num = this._randomGenerator.Next(0, 3);
					if (num == 0)
					{
						text += "_broken_a";
					}
					else if (num == 1)
					{
						text += "_broken_b";
					}
					else if (num == 2)
					{
						text += "_broken_c";
					}
				}
				Vec3 vec = target.GameEntity.Root.GetLinearVelocity();
				vec += Vec3.Up * 1.5f;
				ShipFloatsamManager.ShieldBreakRecord[] shieldBreakRecords = this._shieldBreakRecords;
				int numberOfPendingShieldBreakRecords = this._numberOfPendingShieldBreakRecords;
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				MatrixFrame globalFrame2 = target.GameEntity.GetGlobalFrame();
				shieldBreakRecords[numberOfPendingShieldBreakRecords].ShipLocalSpawnFrame = globalFrame.TransformToLocal(globalFrame2);
				this._shieldBreakRecords[this._numberOfPendingShieldBreakRecords].BannerTexture = bannerTexture;
				this._shieldBreakRecords[this._numberOfPendingShieldBreakRecords].LinearVelocity = vec;
				this._shieldBreakRecords[this._numberOfPendingShieldBreakRecords].PrefabName = text;
				this._numberOfPendingShieldBreakRecords++;
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00064D0C File Offset: 0x00062F0C
		private void OnShipRamming(MissionShip rammingShip, MissionShip rammedShip, float damagePercent, bool isFirstImpact, CapsuleData capsuleData, int ramQuality)
		{
			if (isFirstImpact && rammedShip == this._ownMissionShipCached)
			{
				Vec3 linearVelocity = rammingShip.Physics.LinearVelocity;
				Vec3 v = linearVelocity.NormalizedCopy();
				this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AveragePosition = capsuleData.P2 + new Vec3(0f, 0f, 1f, -1f);
				ShipFloatsamManager.ImpulseRecord[] impulseRecordsToProcess = this._impulseRecordsToProcess;
				int numberOfPendingImpulseRecords = this._numberOfPendingImpulseRecords;
				Vec3 vec = -v + new Vec3(0f, 0f, 1.75f, -1f);
				impulseRecordsToProcess[numberOfPendingImpulseRecords].AverageNormal = vec.NormalizedCopy();
				this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].TotalImpulse = (float)(ramQuality + 5) * 150000f;
				this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].Speed = linearVelocity * 2f;
				this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DebrisType = ShipFloatsamManager.DebrisType.Ramming;
				this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DecalType = ShipFloatsamManager.DecalType.Collision;
				this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].InitialSpeedMultiplier = 1f;
				MatrixFrame bodyWorldTransform = rammedShip.GameEntity.GetBodyWorldTransform();
				ShipFloatsamManager.ImpulseRecord[] impulseRecordsToProcess2 = this._impulseRecordsToProcess;
				int numberOfPendingImpulseRecords2 = this._numberOfPendingImpulseRecords;
				vec = capsuleData.P2;
				impulseRecordsToProcess2[numberOfPendingImpulseRecords2].ShipLocalPosition = bodyWorldTransform.TransformToLocal(vec);
				this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalNormal = bodyWorldTransform.rotation.TransformToLocal(linearVelocity);
				this._numberOfPendingImpulseRecords++;
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00064EB4 File Offset: 0x000630B4
		private void OnShipHit(MissionShip ship, Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, MissionWeapon weapon, int missileIndex)
		{
			if (!this._floatsamSystemEnabled)
			{
				return;
			}
			if (ship == this._ownMissionShipCached && weapon.CurrentUsageItem != null)
			{
				WeaponClass weaponClass = weapon.CurrentUsageItem.WeaponClass;
				if ((weaponClass == WeaponClass.Boulder || weaponClass == WeaponClass.Stone || weaponClass == WeaponClass.BallistaBoulder || weaponClass == WeaponClass.BallistaStone) && this._numberOfPendingImpulseRecords < 10)
				{
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					Vec3 vec = -impactDirection;
					Vec3 vec2 = vec;
					if (this._bodyEntity != null)
					{
						Vec3 zero = Vec3.Zero;
						float num = 0f;
						if (this._bodyEntity.RayHitEntityWithNormal(impactPosition - impactDirection, impactDirection.NormalizedCopy(), 2f, ref zero, ref num))
						{
							vec = zero;
							vec2 = zero;
							vec.Normalize();
						}
					}
					int particleId;
					if (weapon.Item.StringId.Contains("grape"))
					{
						particleId = this._collisionHitParticleIndex;
					}
					else
					{
						particleId = this._midCollisionHitParticleIndex;
					}
					MatrixFrame identity = MatrixFrame.Identity;
					identity.rotation.u = Vec3.Up;
					identity.rotation.s = vec;
					identity.rotation.f = -globalFrame.rotation.s.CrossProductWithUp();
					identity.rotation.s = Vec3.CrossProduct(globalFrame.rotation.f, globalFrame.rotation.u);
					identity.origin = impactPosition;
					base.GameEntity.Scene.CreateBurstParticle(particleId, identity);
					Vec3 speed = Vec3.Zero;
					if (base.GameEntity.HasDynamicRigidBody())
					{
						speed = base.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(impactPosition);
					}
					float num2 = (float)damage / 150f;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AveragePosition = impactPosition;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].AverageNormal = vec;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].TotalImpulse = 150000f * num2;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].Speed = speed;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DebrisType = ShipFloatsamManager.DebrisType.Scrape;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].DecalType = ShipFloatsamManager.DecalType.Collision;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].InitialSpeedMultiplier = 1f;
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalPosition = globalFrame.TransformToLocal(impactPosition);
					this._impulseRecordsToProcess[this._numberOfPendingImpulseRecords].ShipLocalNormal = globalFrame.rotation.TransformToLocal(vec2);
					this._numberOfPendingImpulseRecords++;
				}
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00065162 File Offset: 0x00063362
		public void EnableFloatsamSystem()
		{
			this._floatsamSystemEnabled = true;
		}

		// Token: 0x040007C0 RID: 1984
		private static readonly string[] GenericPrefabNames = new string[]
		{
			"floatable_debris_broken_barrel",
			"floatable_debris_door",
			"floatable_debris_barrel_a"
		};

		// Token: 0x040007C1 RID: 1985
		private static readonly string[] RammingPrefabNames = new string[]
		{
			"floatable_debris_plank_b",
			"floatable_debris_plank_e",
			"floatable_debris_plank_f",
			"floatable_debris_plank_g",
			"floatable_debris_plank_h",
			"floatable_debris_plank_j",
			"floatable_debris_plank_k"
		};

		// Token: 0x040007C2 RID: 1986
		private static readonly string[] ScrapeDebrisPrefabNames = new string[]
		{
			"floatable_debris_plank_b",
			"floatable_debris_plank_e",
			"floatable_debris_plank_f",
			"floatable_debris_plank_g",
			"floatable_debris_plank_h",
			"floatable_debris_plank_j",
			"floatable_debris_plank_k"
		};

		// Token: 0x040007C3 RID: 1987
		private static readonly string[] CollisionDecalPrefabNames = new string[]
		{
			"decal_ship_damaged_a",
			"decal_ship_damaged_b",
			"decal_ship_damaged_c"
		};

		// Token: 0x040007C4 RID: 1988
		private static readonly string[] ScrapeDecalPrefabNames = new string[]
		{
			"decal_ship_damage_02",
			"decal_ship_damage_03",
			"decal_ship_damage_04"
		};

		// Token: 0x040007C5 RID: 1989
		private const string RudderPrefabName = "floatable_debris_rudder";

		// Token: 0x040007C6 RID: 1990
		private const string ShieldPrefabName = "floatable_debris_";

		// Token: 0x040007C7 RID: 1991
		private const string OarPrefabName = "floatable_debris_oar_a";

		// Token: 0x040007C8 RID: 1992
		private const string MastPrefabName = "floatable_debris_mast";

		// Token: 0x040007C9 RID: 1993
		private const string BodyMeshTag = "body_mesh";

		// Token: 0x040007CA RID: 1994
		private const string BannerTag = "banner_with_faction_color";

		// Token: 0x040007CB RID: 1995
		private const int MaxNumberOfPendingImpulseRecords = 10;

		// Token: 0x040007CC RID: 1996
		private const float DebrisBreakImpulseThreshold = 150000f;

		// Token: 0x040007CD RID: 1997
		private const int MaxDecalCount = 30;

		// Token: 0x040007CE RID: 1998
		private Dictionary<WeakGameEntity, ShipFloatsamManager.ScrapeRecord> _scrapeRecords = new Dictionary<WeakGameEntity, ShipFloatsamManager.ScrapeRecord>();

		// Token: 0x040007CF RID: 1999
		private GameEntity _identityFrameParticleParent;

		// Token: 0x040007D0 RID: 2000
		private int _scrapeParticleIndex = -1;

		// Token: 0x040007D1 RID: 2001
		private int _collisionHitParticleIndex = -1;

		// Token: 0x040007D2 RID: 2002
		private int _midCollisionHitParticleIndex = -1;

		// Token: 0x040007D3 RID: 2003
		private int _bigCollisionHitParticleIndex = -1;

		// Token: 0x040007D4 RID: 2004
		private readonly MBFastRandom _randomGenerator = new MBFastRandom();

		// Token: 0x040007D5 RID: 2005
		private ShipFloatsamManager.ImpulseRecord[] _impulseRecordsToProcess = new ShipFloatsamManager.ImpulseRecord[10];

		// Token: 0x040007D6 RID: 2006
		private ShipFloatsamManager.ShieldBreakRecord[] _shieldBreakRecords = new ShipFloatsamManager.ShieldBreakRecord[10];

		// Token: 0x040007D7 RID: 2007
		private uint _shipColor = Colors.White.ToUnsignedInteger();

		// Token: 0x040007D8 RID: 2008
		private int _numberOfPendingImpulseRecords;

		// Token: 0x040007D9 RID: 2009
		private int _numberOfPendingShieldBreakRecords;

		// Token: 0x040007DA RID: 2010
		private uint _shipDecalColor = Colors.White.ToUnsignedInteger();

		// Token: 0x040007DB RID: 2011
		private bool _sinkingFloatsamSpawned;

		// Token: 0x040007DC RID: 2012
		private List<GameEntity> _collisionDecals = new List<GameEntity>();

		// Token: 0x040007DD RID: 2013
		private string _shieldName = "";

		// Token: 0x040007DE RID: 2014
		private NavalFloatsamLogic _floatsamMissionLogic;

		// Token: 0x040007DF RID: 2015
		private GameEntity _bodyEntity;

		// Token: 0x040007E0 RID: 2016
		private MissionShip _ownMissionShipCached;

		// Token: 0x040007E1 RID: 2017
		private bool _floatsamSystemEnabled;

		// Token: 0x0200023C RID: 572
		private enum DebrisType
		{
			// Token: 0x04000FD4 RID: 4052
			Generic,
			// Token: 0x04000FD5 RID: 4053
			Scrape,
			// Token: 0x04000FD6 RID: 4054
			Ramming
		}

		// Token: 0x0200023D RID: 573
		private enum DecalType
		{
			// Token: 0x04000FD8 RID: 4056
			Collision,
			// Token: 0x04000FD9 RID: 4057
			Scrape
		}

		// Token: 0x0200023E RID: 574
		private struct ImpulseRecord
		{
			// Token: 0x04000FDA RID: 4058
			internal Vec3 AveragePosition;

			// Token: 0x04000FDB RID: 4059
			internal Vec3 AverageNormal;

			// Token: 0x04000FDC RID: 4060
			internal float TotalImpulse;

			// Token: 0x04000FDD RID: 4061
			internal Vec3 Speed;

			// Token: 0x04000FDE RID: 4062
			internal ShipFloatsamManager.DebrisType DebrisType;

			// Token: 0x04000FDF RID: 4063
			internal float InitialSpeedMultiplier;

			// Token: 0x04000FE0 RID: 4064
			internal Vec3 ShipLocalPosition;

			// Token: 0x04000FE1 RID: 4065
			internal Vec3 ShipLocalNormal;

			// Token: 0x04000FE2 RID: 4066
			internal ShipFloatsamManager.DecalType DecalType;
		}

		// Token: 0x0200023F RID: 575
		private struct ShieldBreakRecord
		{
			// Token: 0x04000FE3 RID: 4067
			internal Vec3 LinearVelocity;

			// Token: 0x04000FE4 RID: 4068
			internal Texture BannerTexture;

			// Token: 0x04000FE5 RID: 4069
			internal MatrixFrame ShipLocalSpawnFrame;

			// Token: 0x04000FE6 RID: 4070
			internal string PrefabName;
		}

		// Token: 0x02000240 RID: 576
		private class ScrapeRecord
		{
			// Token: 0x04000FE7 RID: 4071
			internal ParticleSystem Particle;

			// Token: 0x04000FE8 RID: 4072
			internal float AccumulatedDistance;

			// Token: 0x04000FE9 RID: 4073
			internal Vec3 PreviousPosition;
		}
	}
}
