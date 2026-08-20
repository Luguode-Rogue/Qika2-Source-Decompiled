using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009E RID: 158
	public class MissionShipRam : MissionObject
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x000554EA File Offset: 0x000536EA
		private static float ForwardSpeedThresholdToDamage
		{
			get
			{
				return MissionShipRam._ramQualityThresholds[MissionShipRam._ramQualityThresholds.Length - 1].Item1;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00055504 File Offset: 0x00053704
		private static float DistanceToShipCenterThresholdToDamage
		{
			get
			{
				return MissionShipRam._ramQualityThresholds[MissionShipRam._ramQualityThresholds.Length - 1].Item3;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x0005551E File Offset: 0x0005371E
		public float RamLength
		{
			get
			{
				return this._ramLength;
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00055528 File Offset: 0x00053728
		private CapsuleData GetRamCapsuleData(float fixedDt, bool getDataForNextFrame)
		{
			MatrixFrame matrixFrame = base.GameEntity.ComputePreciseGlobalFrameForFixedTickSlow();
			Vec3 f = matrixFrame.rotation.f;
			Vec3 vec = matrixFrame.TransformToParent(this._ramAttachmentPointOffset);
			Vec3 vec2 = vec + f * this._ramLength;
			float radius = this._ramRadius * Math.Max(matrixFrame.rotation.u.Length, matrixFrame.rotation.s.Length);
			if (getDataForNextFrame)
			{
				vec += this._ownerShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec) * fixedDt;
				vec2 += this._ownerShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec2) * fixedDt;
			}
			return new CapsuleData(radius, vec, vec2);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x000555E8 File Offset: 0x000537E8
		protected override void OnTick(float dt)
		{
			if (this._ramDamageData.IsValid)
			{
				float calculatedDamage = this._ramDamageData.CalculatedDamage;
				if (calculatedDamage > 0f)
				{
					this._ramDamageData.TargetShip.DealCollisionDamage(this._ownerShip, true, this._ramDamageData.SelectedIntersectionPoint, calculatedDamage);
					this._ownerShip.UpdateDamageCooldown(this._ramDamageData.TargetShip);
					Vec3 averageIntersectionPoint = this._ramDamageData.AverageIntersectionPoint;
					foreach (DestructableComponent destructableComponent in this._ramDamageData.TargetShip.AllDestructableComponents)
					{
						if (!destructableComponent.IsDestroyed && destructableComponent.GameEntity.GlobalPosition.DistanceSquared(averageIntersectionPoint) < 25f)
						{
							destructableComponent.DestroyOnAnyHit = true;
							destructableComponent.TriggerOnHit(null, 1, averageIntersectionPoint, this._ramDamageData.RamDirection, MissionWeapon.Invalid, -1, this);
						}
					}
					Agent agent = this._ownerShip.Captain;
					if (agent == null || !agent.IsMainAgent)
					{
						Agent agent2 = null;
						if (this._ownerShip.ShipControllerMachine.PilotAgent != null && (agent2 == null || this._ownerShip.ShipControllerMachine.PilotAgent.IsMainAgent))
						{
							agent2 = this._ownerShip.ShipControllerMachine.PilotAgent;
						}
						if (agent == null || (agent2 != null && agent2.IsMainAgent))
						{
							agent = agent2;
						}
					}
					for (int i = Mission.Current.Agents.Count - 1; i >= 0; i--)
					{
						Agent agent3 = Mission.Current.Agents[i];
						Vec3 position = agent3.Position;
						if (agent3.IsActive() && position.AsVec2.DistanceSquared(averageIntersectionPoint.AsVec2) < 4f)
						{
							agent3.Die(new Blow((agent != null) ? agent.Index : agent3.Index)
							{
								DamageType = DamageTypes.Blunt,
								BaseMagnitude = 200f,
								InflictedDamage = 200,
								GlobalPosition = position,
								DamagedPercentage = 1f
							}, Agent.KillInfo.Invalid);
						}
					}
				}
				this.TriggerRamCollisionParticleAndSoundEffect(this._ramDamageData.TargetShip.Index, this._ramDamageData.TargetShip.GameEntity, this._ramDamageData.CapsuleData, calculatedDamage);
				this._ramDamageData = default(MissionShipRam.RamCollisionData);
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00055864 File Offset: 0x00053A64
		protected override void OnInit()
		{
			base.OnInit();
			this._ownerShip = base.GameEntity.Root.GetFirstScriptOfTypeInFamily<MissionShip>();
			CapsuleData ramCapsuleData = this.GetRamCapsuleData(0f, false);
			this._scaledRamRadius = ramCapsuleData.Radius;
			Vec3 vec = ramCapsuleData.P2 - ramCapsuleData.P1;
			this._scaledRamLength = vec.Length + this._scaledRamRadius;
			MatrixFrame globalFrame = this._ownerShip.GameEntity.GetGlobalFrame();
			WeakGameEntity gameEntity = this._ownerShip.GameEntity;
			vec = ramCapsuleData.P1;
			Vec3 p = globalFrame.TransformToLocal(vec);
			Vec3 p2 = ramCapsuleData.P2;
			gameEntity.PushCapsuleShapeToEntityBody(p, globalFrame.TransformToLocal(p2), ramCapsuleData.Radius, "wood_ship");
			this._ownScene = base.GameEntity.Scene;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0005593C File Offset: 0x00053B3C
		protected override void OnFixedTick(float fixedDt)
		{
			this.RamCollisionHandleFixedTick(fixedDt);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00055945 File Offset: 0x00053B45
		protected override void OnParallelFixedTick(float fixedDt)
		{
			this.RamCollisionCheckTick(fixedDt);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0005594E File Offset: 0x00053B4E
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.FixedTick | ScriptComponentBehavior.TickRequirement.FixedParallelTick;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00055954 File Offset: 0x00053B54
		private void TriggerRamCollisionParticleAndSoundEffect(int targetShipIndex, WeakGameEntity targetEntity, CapsuleData shipRamCapsule, float damage)
		{
			List<WeakGameEntity> list = targetEntity.CollectChildrenEntitiesWithTag("body_mesh");
			if (list.Count != 0)
			{
				WeakGameEntity weakGameEntity = list[0];
				Vec3 vec = shipRamCapsule.P2 - shipRamCapsule.P1;
				vec.Normalize();
				Vec3 p = shipRamCapsule.P1;
				float num = this._scaledRamLength * 3f;
				Vec3 position = p;
				float f = num;
				Vec3 zero = Vec3.Zero;
				if (weakGameEntity.RayHitEntityWithNormal(p, vec, num, ref zero, ref f))
				{
					MatrixFrame identity = MatrixFrame.Identity;
					identity.origin = p + vec * f;
					identity.rotation.u = zero;
					identity.rotation.f = Vec3.Up;
					identity.rotation.s = Vec3.CrossProduct(identity.rotation.f, identity.rotation.u);
					identity.rotation.s.Normalize();
					identity.rotation.f = Vec3.CrossProduct(identity.rotation.u, identity.rotation.s);
					GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, "decal_ship_damaged_b_heap", identity, true);
					targetEntity.AddChild(gameEntity.WeakEntity, true);
					position = identity.origin;
					Color color = Colors.White;
					ColorAssigner firstScriptOfType = base.GameEntity.Root.GetFirstScriptOfType<ColorAssigner>();
					if (firstScriptOfType != null)
					{
						color = firstScriptOfType.RamDebrisColor;
					}
					using (IEnumerator<GameEntity> enumerator = gameEntity.GetChildren().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GameEntity gameEntity2 = enumerator.Current;
							if (gameEntity2.HasTag("plank"))
							{
								MatrixFrame globalFrame = gameEntity2.GetGlobalFrame();
								Vec3 vec2 = globalFrame.origin + zero * 2f;
								float f2 = 0f;
								Vec3 vec3 = globalFrame.origin;
								bool flag = weakGameEntity.RayHitEntity(vec2, -zero, 2.5f, ref f2);
								if (flag)
								{
									vec3 = vec2 - zero * f2;
									Vec3 boundingBoxMax = gameEntity2.GetBoundingBoxMax();
									Vec3 boundingBoxMin = gameEntity2.GetBoundingBoxMin();
									vec3 + boundingBoxMax.z * globalFrame.rotation.u + boundingBoxMax.x * globalFrame.rotation.s;
									Vec3 rayOrigin = vec3 + zero;
									flag = weakGameEntity.RayHitEntity(rayOrigin, -zero, 1.5f, ref f2);
									if (flag)
									{
										vec3 + boundingBoxMin.z * globalFrame.rotation.u + boundingBoxMax.x * globalFrame.rotation.s;
										Vec3 rayOrigin2 = vec3 + zero;
										flag = weakGameEntity.RayHitEntity(rayOrigin2, -zero, 1.5f, ref f2);
									}
									if (flag)
									{
										vec3 + boundingBoxMin.z * globalFrame.rotation.u + boundingBoxMin.x * globalFrame.rotation.s;
										Vec3 rayOrigin3 = vec3 + zero;
										flag = weakGameEntity.RayHitEntity(rayOrigin3, -zero, 1.5f, ref f2);
									}
									if (flag)
									{
										vec3 + boundingBoxMax.z * globalFrame.rotation.u + boundingBoxMin.x * globalFrame.rotation.s;
										Vec3 rayOrigin4 = vec3 + zero;
										flag = weakGameEntity.RayHitEntity(rayOrigin4, -zero, 1.5f, ref f2);
									}
								}
								if (flag)
								{
									globalFrame.origin = vec3;
									gameEntity2.SetGlobalFrame(globalFrame, true);
									gameEntity2.SetFactorColor(color.ToUnsignedInteger());
								}
								else
								{
									gameEntity2.SetVisibilityExcludeParents(false);
								}
							}
							else if (gameEntity2.HasTag("decal"))
							{
								gameEntity2.SetFactorColor(color.ToUnsignedInteger());
							}
						}
						goto IL_423;
					}
				}
				MBDebug.Print("Could not hit body\n", 0, Debug.DebugColor.White, 17592186044416UL);
				IL_423:
				SoundEventParameter soundEventParameter = new SoundEventParameter("Force", MathF.Min(damage * 0.01f, 1f));
				MBSoundEvent.PlaySound(MissionShipRam.RamCollisionSoundEffectSoundId, ref soundEventParameter, position);
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00055DD0 File Offset: 0x00053FD0
		private void RamCollisionHandleFixedTick(float fixedDt)
		{
			MatrixFrame bodyWorldTransform = this._ownerShip.GameEntity.GetBodyWorldTransform();
			Vec3 vec = bodyWorldTransform.rotation.f.NormalizedCopy();
			MissionShip targetShip = this._ramCollisionData.TargetShip;
			CapsuleData capsuleData = this._ramCollisionData.CapsuleData;
			bool flag = this._ramCollisionData.RamWillBeHandled;
			if (this._ramCollisionData.HasPoint)
			{
				Vec3 averageIntersectionPoint = this._ramCollisionData.AverageIntersectionPoint;
				WeakGameEntity gameEntity = targetShip.GameEntity;
				MatrixFrame bodyWorldTransform2 = gameEntity.GetBodyWorldTransform();
				Vec3 v = bodyWorldTransform2.rotation.f.NormalizedCopy();
				if (this._ramStuckTargetShip == null && this._lastRamHitQuality > 0 && MissionShipRam._ramQualityThresholds[MissionShipRam._ramQualityThresholds.Length - this._lastRamHitQuality].Item5 && this._ramCollisionData.PenetrationLength >= this._scaledRamLength * 0.33f && targetShip.HitPoints > 0f)
				{
					this._ramStuckTargetShip = targetShip;
				}
				if (this._ramStuckTargetShip != null)
				{
					if (this._ramStuckTargetShip.HitPoints <= 0f)
					{
						this._ramStuckTargetShip = null;
					}
					flag = true;
				}
				Vec3 pointVelocityOnOwner = this._ramCollisionData.PointVelocityOnOwner;
				Vec3 pointVelocityOnTarget = this._ramCollisionData.PointVelocityOnTarget;
				Vec3 v2 = pointVelocityOnOwner - pointVelocityOnTarget;
				float num = v2.Normalize();
				bool flag2 = true;
				float f = num * 0.03f;
				if (this._ramStuckTargetShip == null)
				{
					flag = true;
					float f2 = 1f / this._ownerShip.GameEntity.Mass + 1f / targetShip.GameEntity.Mass;
					Vec3 globalForce = -v2 * f / f2;
					Vec3 vec2 = v2 * f / f2;
					float num2 = Vec3.DotProduct(vec2, -vec);
					if (num2 > 0f)
					{
						Vec3 v3 = -vec * num2;
						vec2 -= v3;
					}
					gameEntity.ApplyGlobalForceAtLocalPosToDynamicBody(bodyWorldTransform2.TransformToLocal(averageIntersectionPoint), vec2, GameEntityPhysicsExtensions.ForceMode.Impulse);
					this._ownerShip.GameEntity.ApplyGlobalForceAtLocalPosToDynamicBody(bodyWorldTransform.TransformToLocal(averageIntersectionPoint), globalForce, GameEntityPhysicsExtensions.ForceMode.Impulse);
					float num3 = MathF.Abs(Vec3.DotProduct(pointVelocityOnOwner - pointVelocityOnTarget, vec));
					BoundingBox localPhysicsBoundingBox = gameEntity.GetLocalPhysicsBoundingBox(false);
					Vec3 v4 = localPhysicsBoundingBox.center;
					v4 = bodyWorldTransform2.TransformToParent(v4);
					v4.z = this._ramCollisionData.SelectedIntersectionPoint.z;
					float num4 = MathF.Abs(Vec3.DotProduct(this._ramCollisionData.SelectedIntersectionPoint - v4, v));
					float num5 = localPhysicsBoundingBox.max.y - localPhysicsBoundingBox.min.y;
					int num6 = 1;
					float num7 = MathF.Acos(MathF.Abs(Vec3.DotProduct(vec, v))) * 57.295776f;
					float item = MissionShipRam._ramQualityThresholds[MissionShipRam._ramQualityThresholds.Length - 1].Item4;
					for (int i = 0; i < MissionShipRam._ramQualityThresholds.Length; i++)
					{
						ValueTuple<float, float, float, float, bool> valueTuple = MissionShipRam._ramQualityThresholds[i];
						if (num3 >= valueTuple.Item1 && num7 >= valueTuple.Item2 && num4 * 2f <= num5 * valueTuple.Item3)
						{
							if (valueTuple.Item5)
							{
								flag2 = true;
							}
							item = valueTuple.Item4;
							num6 = MissionShipRam._ramQualityThresholds.Length - i;
							break;
						}
					}
					float num8 = 12f * (float)Math.Sqrt((double)(this._ownerShip.Physics.Mass / 500f)) * this._ramTierDamageMultiplier * item * num3;
					bool flag3 = !this._ramCollisionBeingHandled && flag;
					if (flag3 && this._ownerShip.CanDealDamage(targetShip))
					{
						this._lastRamHitQuality = num6;
						if (!this._ramDamageData.IsValid)
						{
							this._ramDamageData = new MissionShipRam.RamCollisionData
							{
								TargetShip = this._ramCollisionData.TargetShip,
								CapsuleData = this._ramCollisionData.CapsuleData,
								RamWillBeHandled = this._ramCollisionData.RamWillBeHandled,
								SelectedIntersectionPoint = this._ramCollisionData.SelectedIntersectionPoint,
								AverageIntersectionPoint = this._ramCollisionData.AverageIntersectionPoint,
								RamDirection = this._ramCollisionData.RamDirection,
								PenetrationLength = this._ramCollisionData.PenetrationLength,
								HasPoint = this._ramCollisionData.HasPoint,
								CalculatedDamage = num8
							};
						}
					}
					this._ownerShip.ShipsLogic.OnShipRamming(this._ownerShip, targetShip, num8 / targetShip.HitPoints, flag3, capsuleData, num6);
				}
				if (flag && this._ramStuckTargetShip != null)
				{
					if (1f - Math.Abs(Vec3.DotProduct(vec, v)) < 0.3f)
					{
						this._ramStuckTargetShip = null;
					}
					else if (flag2)
					{
						Vec3 v5 = pointVelocityOnOwner - pointVelocityOnTarget;
						float f3 = 1f / this._ownerShip.GameEntity.Mass + 1f / targetShip.GameEntity.Mass;
						Vec3 globalForce2 = -0.1f * v5 / f3;
						Vec3 vec3 = 0.1f * v5 / f3;
						float num9 = Vec3.DotProduct(vec3, -vec);
						if (num9 > 0f)
						{
							Vec3 v6 = -vec.NormalizedCopy() * num9;
							vec3 -= v6;
						}
						this._ownerShip.GameEntity.ApplyGlobalForceAtLocalPosToDynamicBody(bodyWorldTransform.TransformToLocal(averageIntersectionPoint), globalForce2, GameEntityPhysicsExtensions.ForceMode.Impulse);
						targetShip.GameEntity.ApplyGlobalForceAtLocalPosToDynamicBody(bodyWorldTransform2.TransformToLocal(averageIntersectionPoint), vec3, GameEntityPhysicsExtensions.ForceMode.Impulse);
					}
				}
			}
			else if (this._ramStuckTargetShip != null)
			{
				this._ramStuckTargetShip = null;
			}
			if (this._ramCollisionBeingHandled != flag)
			{
				if (flag)
				{
					this._ownerShip.GameEntity.PopCapsuleShapeFromEntityBody();
				}
				else
				{
					this._lastRamHitQuality = 0;
					WeakGameEntity gameEntity2 = this._ownerShip.GameEntity;
					Vec3 p = capsuleData.P1;
					Vec3 p2 = bodyWorldTransform.TransformToLocal(p);
					Vec3 p3 = capsuleData.P2;
					gameEntity2.PushCapsuleShapeToEntityBody(p2, bodyWorldTransform.TransformToLocal(p3), capsuleData.Radius, "wood_ship");
					ShipCollisionOutcomeLogic missionBehavior = Mission.Current.GetMissionBehavior<ShipCollisionOutcomeLogic>();
					if (missionBehavior != null)
					{
						missionBehavior.ActivateCooldownForShip(this._ownerShip, 0.2f);
					}
				}
				this._ramCollisionBeingHandled = flag;
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0005640C File Offset: 0x0005460C
		private void RamCollisionCheckTick(float fixedDt)
		{
			bool flag = false;
			int num = -1;
			WeakGameEntity root = base.GameEntity.Root;
			Vec3 vec = this._ownerShip.GameEntity.GetBodyWorldTransform().rotation.f.NormalizedCopy();
			CapsuleData ramCapsuleData = this.GetRamCapsuleData(fixedDt, !this._ramCollisionBeingHandled);
			Vec3 v = ramCapsuleData.P2 - ramCapsuleData.P1;
			Vec3 invalid = Vec3.Invalid;
			WeakGameEntity invalid2 = WeakGameEntity.Invalid;
			float num2 = -1f;
			BodyFlags bodyFlag = this._ownerShip.GameEntity.BodyFlag;
			Scene ownScene = this._ownScene;
			Vec3 vec2 = ramCapsuleData.P1;
			Vec3 vec3 = ramCapsuleData.P1 + v * 2f;
			if (ownScene.RayCastForRamming(vec2, vec3, this._ownerShip.GameEntity, this._scaledRamRadius, out num2, out invalid, out invalid2, (BodyFlags)2147497729U, bodyFlag))
			{
				float num3 = -1f;
				MissionShip missionShip = invalid2.GetFirstScriptWithNameHash(MissionShip.MissionShipScriptNameHash) as MissionShip;
				if (missionShip != null)
				{
					float num4 = 0f;
					int num5 = 0;
					int num6 = this._ownScene.GenerateContactsWithCapsule(ref ramCapsuleData, BodyFlags.OnlyCollideWithRaycast | BodyFlags.AILimiter | BodyFlags.Barrier, true, this._intersectionsCache, this._entitiesCache, this._entityPointersCache);
					for (int i = 0; i < num6; i++)
					{
						WeakGameEntity weakGameEntity = this._entitiesCache[i];
						if (!(weakGameEntity == null))
						{
							WeakGameEntity root2 = weakGameEntity.Root;
							if (!(root == root2))
							{
								MissionShip firstScriptOfType = root2.GetFirstScriptOfType<MissionShip>();
								if (firstScriptOfType != null && firstScriptOfType != this._ownerShip && firstScriptOfType == missionShip)
								{
									if (this._ramCollisionBeingHandled && weakGameEntity.BodyFlag.HasAnyFlag(BodyFlags.DynamicConvexHull))
									{
										flag = true;
									}
									else
									{
										this._selectedIntersectionsCache[num5] = this._intersectionsCache[i];
										num5++;
										num4 += Vec3.DotProduct(this._intersectionsCache[i].IntersectionPoint - ramCapsuleData.P1, vec);
									}
								}
							}
						}
					}
					if (num5 > 0)
					{
						num3 = num4 / (float)num5;
					}
					float num7 = float.MaxValue;
					for (int j = 0; j < num5; j++)
					{
						if (missionShip != null && missionShip != this._ownerShip)
						{
							float num8 = Math.Abs(this._selectedIntersectionsCache[j].IntersectionPoint.DistanceSquared(ramCapsuleData.P1) - num3 * num3);
							if (num8 < num7)
							{
								num7 = num8;
								num = j;
							}
						}
					}
				}
				int num9 = -1;
				Vec3 vec4 = Vec3.Invalid;
				Vec3 selectedIntersectionPoint = Vec3.Invalid;
				Vec3 vec5 = Vec3.Invalid;
				Vec3 vec6 = Vec3.Invalid;
				if (num >= 0)
				{
					vec4 = ramCapsuleData.P1 + vec * num3;
					vec5 = this._ownerShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec4);
					vec6 = missionShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(vec4);
					vec2 = Vec3.DotProduct(vec5 - vec6, vec) * vec;
					if (vec2.Length > MissionShipRam.ForwardSpeedThresholdToDamage)
					{
						Vec3 intersectionPoint = this._selectedIntersectionsCache[num].IntersectionPoint;
						WeakGameEntity gameEntity = missionShip.GameEntity;
						MatrixFrame bodyWorldTransform = gameEntity.GetBodyWorldTransform();
						Vec3 v2 = bodyWorldTransform.rotation.f.NormalizedCopy();
						BoundingBox localPhysicsBoundingBox = gameEntity.GetLocalPhysicsBoundingBox(false);
						Vec3 v3 = localPhysicsBoundingBox.center;
						v3 = bodyWorldTransform.TransformToParent(v3);
						v3.z = intersectionPoint.z;
						float num10 = localPhysicsBoundingBox.max.y - localPhysicsBoundingBox.min.y;
						if (MathF.Abs(Vec3.DotProduct(intersectionPoint - v3, v2)) * 2f <= num10 * MissionShipRam.DistanceToShipCenterThresholdToDamage)
						{
							selectedIntersectionPoint = intersectionPoint;
							num9 = num;
						}
					}
				}
				if (missionShip != null && !flag && !this._ramCollisionBeingHandled)
				{
					Vec2 asVec = vec.AsVec2;
					vec2 = this._ownerShip.Physics.LinearVelocity;
					float speedInRamDirection = asVec.DotProduct(vec2.AsVec2);
					this._ownerShip.ShipsLogic.OnShipAboutToBeRammed(this._ownerShip, missionShip, num2, speedInRamDirection);
				}
				this._ramCollisionData = new MissionShipRam.RamCollisionData
				{
					TargetShip = missionShip,
					CapsuleData = ramCapsuleData,
					RamWillBeHandled = flag,
					SelectedIntersectionPoint = selectedIntersectionPoint,
					AverageIntersectionPoint = vec4,
					RamDirection = vec,
					PenetrationLength = MathF.Max(0f, this._scaledRamLength - num2),
					HasPoint = (num9 >= 0),
					PointVelocityOnOwner = vec5,
					PointVelocityOnTarget = vec6
				};
				return;
			}
			this._ramCollisionData = new MissionShipRam.RamCollisionData
			{
				CapsuleData = ramCapsuleData
			};
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000568A8 File Offset: 0x00054AA8
		protected override bool CanPhysicsCollideBetweenTwoEntities(WeakGameEntity myEntity, BodyFlags myEntityBodyFlags, WeakGameEntity otherEntity, BodyFlags otherEntityBodyFlags)
		{
			return myEntity != base.GameEntity || !otherEntity.IsValid || !otherEntity.Root.HasScriptOfType<MissionShip>();
		}

		// Token: 0x040006D2 RID: 1746
		private const float SpeedFactorOnMagnitude = 0.03f;

		// Token: 0x040006D3 RID: 1747
		private const string ShipDebrisAndParticlePrefabName = "decal_ship_damaged_b_heap";

		// Token: 0x040006D4 RID: 1748
		private const string ShipBodyPhysicsEntityTag = "body_mesh";

		// Token: 0x040006D5 RID: 1749
		private const float RamHitDirectionThresholdPercentage = 0.3f;

		// Token: 0x040006D6 RID: 1750
		private const float RamStickThresholdPercentage = 0.33f;

		// Token: 0x040006D7 RID: 1751
		private const string PhysicsMaterialName = "wood_ship";

		// Token: 0x040006D8 RID: 1752
		private static readonly int RamCollisionSoundEffectSoundId = SoundManager.GetEventGlobalIndex("event:/physics/vessel/ship_ramming");

		// Token: 0x040006D9 RID: 1753
		private const BodyFlags RamRaycastExcludeFlags = BodyFlags.Disabled | BodyFlags.AILimiter | BodyFlags.Barrier | BodyFlags.Barrier3D | BodyFlags.Ragdoll | BodyFlags.RagdollLimiter | BodyFlags.FloatingDebris;

		// Token: 0x040006DA RID: 1754
		private static ValueTuple<float, float, float, float, bool>[] _ramQualityThresholds = new ValueTuple<float, float, float, float, bool>[]
		{
			new ValueTuple<float, float, float, float, bool>(10f, 70f, 0.2f, 5f, true),
			new ValueTuple<float, float, float, float, bool>(8f, 60f, 0.3f, 4f, true),
			new ValueTuple<float, float, float, float, bool>(6f, 45f, 0.45f, 2.5f, false),
			new ValueTuple<float, float, float, float, bool>(5f, 30f, 0.65f, 1.5f, false),
			new ValueTuple<float, float, float, float, bool>(3f, 0f, 0.9f, 0.5f, false)
		};

		// Token: 0x040006DB RID: 1755
		private Intersection[] _intersectionsCache = new Intersection[128];

		// Token: 0x040006DC RID: 1756
		private WeakGameEntity[] _entitiesCache = new WeakGameEntity[128];

		// Token: 0x040006DD RID: 1757
		private UIntPtr[] _entityPointersCache = new UIntPtr[128];

		// Token: 0x040006DE RID: 1758
		private Intersection[] _selectedIntersectionsCache = new Intersection[128];

		// Token: 0x040006DF RID: 1759
		private MissionShip _ownerShip;

		// Token: 0x040006E0 RID: 1760
		private MissionShip _ramStuckTargetShip;

		// Token: 0x040006E1 RID: 1761
		private bool _ramCollisionBeingHandled;

		// Token: 0x040006E2 RID: 1762
		private MissionShipRam.RamCollisionData _ramDamageData;

		// Token: 0x040006E3 RID: 1763
		private MissionShipRam.RamCollisionData _ramCollisionData;

		// Token: 0x040006E4 RID: 1764
		private Scene _ownScene;

		// Token: 0x040006E5 RID: 1765
		private int _lastRamHitQuality;

		// Token: 0x040006E6 RID: 1766
		[EditableScriptComponentVariable(true, "")]
		private float _ramLength = 5f;

		// Token: 0x040006E7 RID: 1767
		[EditableScriptComponentVariable(true, "")]
		private float _ramRadius = 0.5f;

		// Token: 0x040006E8 RID: 1768
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _ramAttachmentPointOffset = Vec3.Zero;

		// Token: 0x040006E9 RID: 1769
		[EditableScriptComponentVariable(true, "")]
		private float _ramTierDamageMultiplier = 1f;

		// Token: 0x040006EA RID: 1770
		private float _scaledRamRadius = -1f;

		// Token: 0x040006EB RID: 1771
		private float _scaledRamLength = -1f;

		// Token: 0x0200022A RID: 554
		private struct RamCollisionData
		{
			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x000BA41B File Offset: 0x000B861B
			public bool IsValid
			{
				get
				{
					return this.TargetShip != null;
				}
			}

			// Token: 0x04000F67 RID: 3943
			public MissionShip TargetShip;

			// Token: 0x04000F68 RID: 3944
			public CapsuleData CapsuleData;

			// Token: 0x04000F69 RID: 3945
			public bool RamWillBeHandled;

			// Token: 0x04000F6A RID: 3946
			public Vec3 SelectedIntersectionPoint;

			// Token: 0x04000F6B RID: 3947
			public Vec3 AverageIntersectionPoint;

			// Token: 0x04000F6C RID: 3948
			public Vec3 RamDirection;

			// Token: 0x04000F6D RID: 3949
			public float PenetrationLength;

			// Token: 0x04000F6E RID: 3950
			public bool HasPoint;

			// Token: 0x04000F6F RID: 3951
			public float CalculatedDamage;

			// Token: 0x04000F70 RID: 3952
			public Vec3 PointVelocityOnOwner;

			// Token: 0x04000F71 RID: 3953
			public Vec3 PointVelocityOnTarget;
		}
	}
}
