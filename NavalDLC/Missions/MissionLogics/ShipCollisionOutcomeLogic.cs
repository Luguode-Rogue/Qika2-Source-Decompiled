using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000DC RID: 220
	public class ShipCollisionOutcomeLogic : MissionLogic
	{
		// Token: 0x0600116F RID: 4463 RVA: 0x00081848 File Offset: 0x0007FA48
		public ShipCollisionOutcomeLogic(Mission mission)
		{
			this._mission = mission;
			this._shipCollisionEffectCooldowns = new Dictionary<MissionShip, float>();
			this._agentActionQueue = new Queue<ValueTuple<MissionShip, Vec3, Vec2, float>>();
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00081870 File Offset: 0x0007FA70
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._effectRandom = new MBFastRandom();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipRammingEvent += this.OnShipRamming;
			this._navalShipsLogic.ShipCollisionEvent += this.OnShipCollision;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000818CD File Offset: 0x0007FACD
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this._navalShipsLogic.ShipRammingEvent -= this.OnShipRamming;
			this._navalShipsLogic.ShipCollisionEvent -= this.OnShipCollision;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x00081904 File Offset: 0x0007FB04
		public override void OnMissionTick(float dt)
		{
			while (this._agentActionQueue.Count > 0)
			{
				ValueTuple<MissionShip, Vec3, Vec2, float> valueTuple = this._agentActionQueue.Dequeue();
				this.HandleAgentActions(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3, valueTuple.Item4);
			}
			if (this._cameraShakeStartTime > 0f)
			{
				float currentTime = Mission.Current.CurrentTime;
				if (this._cameraShakeStartTime > currentTime - 2f)
				{
					float num = 1f - MathF.Pow((currentTime - this._cameraShakeStartTime) / 2f, 0.4f);
					float num2 = num * this._cameraShakeIntensity * 0.6f;
					float num3 = num2 * 0.02f;
					this._cameraShakeCurrentTimeWithFrequency += dt * 15f * num;
					if (num2 > 0f)
					{
						Vec3 vec = MBPerlin.NoiseVec3(this._cameraShakeCurrentTimeWithFrequency);
						float num4 = (currentTime - this._cameraShakeStartTime) / 2f;
						this._mission.SetCustomCameraLocalOffset2(new Vec3(vec.x * num2, 0f, vec.z * num2, -1f));
						this._mission.SetCustomCameraGlobalOffset(new Vec3(this._cameraShakeInitialVelocity * (9.821568f * num4 - 32.17632f * num4 * num4 + 41.68837f * num4 * num4 * num4 - 25.76999f * num4 * num4 * num4 * num4 + 6.436929f * num4 * num4 * num4 * num4 * num4), 0f, -1f));
						this._mission.SetCustomCameraLocalRotationalOffset(new Vec3(vec.x * num3, vec.y * num3, 0f, -1f));
						return;
					}
				}
				else
				{
					this._cameraShakeStartTime = 0f;
					this._mission.SetCustomCameraLocalOffset2(Vec3.Zero);
					this._mission.SetCustomCameraGlobalOffset(Vec3.Zero);
					this._mission.SetCustomCameraLocalRotationalOffset(Vec3.Zero);
				}
			}
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00081AF4 File Offset: 0x0007FCF4
		private void OnShipRamming(MissionShip rammingShip, MissionShip rammedShip, float damagePercent, bool isFirstImpact, CapsuleData capsuleData, int ramQuality)
		{
			if (isFirstImpact)
			{
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = rammingShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(capsuleData.P2);
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody2 = rammedShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(capsuleData.P2);
				Vec3 collisionDirection = linearVelocityAtGlobalPointForEntityWithDynamicBody - linearVelocityAtGlobalPointForEntityWithDynamicBody2;
				collisionDirection.Normalize();
				this.ShipCollisionEffect(rammingShip, rammedShip.GameEntity, capsuleData.P2, collisionDirection, false);
				this.ShipCollisionEffect(rammedShip, rammingShip.GameEntity, capsuleData.P2, collisionDirection, false);
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x00081B68 File Offset: 0x0007FD68
		private void OnShipCollision(MissionShip ship, WeakGameEntity targetEntity, BodyFlags bodyFlags, Vec3 averageContactPoint, Vec3 totalImpulseOnShip, bool isFirstImpact)
		{
			if (isFirstImpact)
			{
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = ship.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(averageContactPoint);
				Vec3 v = (!targetEntity.IsValid || !targetEntity.BodyFlag.HasAnyFlag(BodyFlags.Dynamic | BodyFlags.DynamicConvexHull)) ? Vec3.Zero : targetEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(averageContactPoint);
				Vec3 v2 = linearVelocityAtGlobalPointForEntityWithDynamicBody - v;
				v2.Normalize();
				this.ShipCollisionEffect(ship, targetEntity, averageContactPoint, -v2, true);
			}
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00081BD4 File Offset: 0x0007FDD4
		private void ShipCollisionEffect(MissionShip ship, WeakGameEntity targetEntity, Vec3 collisionGlobalPosition, Vec3 collisionDirection, bool shouldMakeSound)
		{
			float currentTime = Mission.Current.CurrentTime;
			float num;
			if (!this._shipCollisionEffectCooldowns.TryGetValue(ship, out num) || currentTime - num >= 2f)
			{
				object obj = targetEntity.IsValid && targetEntity.BodyFlag.HasAnyFlag(BodyFlags.Dynamic | BodyFlags.DynamicConvexHull);
				Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = ship.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(collisionGlobalPosition);
				object obj2 = obj;
				Vec3 v = (obj2 == null) ? Vec3.Zero : targetEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(collisionGlobalPosition);
				float num2 = (linearVelocityAtGlobalPointForEntityWithDynamicBody - v).Normalize();
				float num3 = (obj2 != null) ? targetEntity.GetMass() : float.MaxValue;
				float mass = ship.GameEntity.Mass;
				float num4 = 1f / mass + 1f / num3;
				float num5 = num2 * num2 * (1f / num4);
				float num6 = 0.15f * (num5 / mass);
				if (num6 >= 1f)
				{
					this._shipCollisionEffectCooldowns[ship] = currentTime;
					Vec2 asVec = ship.Physics.LinearVelocity.AsVec2;
					asVec.Normalize();
					Agent mainAgent = this._mission.MainAgent;
					if (mainAgent != null && mainAgent.IsActive() && ship.GetIsAgentOnShip(this._mission.MainAgent, false))
					{
						this._cameraShakeStartTime = currentTime;
						this._cameraShakeIntensity = MathF.Clamp(num6 * 0.3f, 1f, 3f);
						this._cameraShakeInitialVelocity = asVec * num6 * 0.5f;
						this._cameraShakeCurrentTimeWithFrequency = 0f;
					}
					MissionShip firstScriptOfType = targetEntity.GetFirstScriptOfType<MissionShip>();
					shouldMakeSound = (shouldMakeSound && (firstScriptOfType == null || !this._shipCollisionEffectCooldowns.TryGetValue(firstScriptOfType, out num) || currentTime - num >= 2f));
					if (shouldMakeSound)
					{
						SoundEventParameter soundEventParameter = new SoundEventParameter("Force", MathF.Min(num6 * 0.1f, 0.5f));
						MBSoundEvent.PlaySound(ShipCollisionOutcomeLogic._ramCollisionSoundEffectSoundId, ref soundEventParameter, collisionGlobalPosition);
					}
					this._agentActionQueue.Enqueue(new ValueTuple<MissionShip, Vec3, Vec2, float>(ship, collisionGlobalPosition, collisionDirection.AsVec2, num6));
					foreach (ShipUnmannedOar shipUnmannedOar in ship.ShipUnmannedOars)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = shipUnmannedOar.GameEntity.GetGlobalFrameImpreciseForFixedTick();
						float num7 = globalFrameImpreciseForFixedTick.origin.DistanceSquared(collisionGlobalPosition);
						if (num7 < 900f)
						{
							float num8 = num6 * 0.04f * (30f / (MathF.Sqrt(num7) + 0.1f)) * this._effectRandom.NextFloat();
							if (num8 > 1f)
							{
								shipUnmannedOar.SetSlowDownPhaseForDuration(Math.Max(1f - num8 * 0.3f, 0f), Math.Min(num8, 3f));
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine in ship.LeftSideShipOarMachines)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = shipOarMachine.GameEntity.GetGlobalFrameImpreciseForFixedTick();
						float num9 = globalFrameImpreciseForFixedTick.origin.DistanceSquared(collisionGlobalPosition);
						if (num9 < 900f)
						{
							float num10 = num6 * 0.04f * (30f / (MathF.Sqrt(num9) + 0.1f)) * this._effectRandom.NextFloat();
							if (num10 > 1f)
							{
								shipOarMachine.SetSlowDownPhaseForDuration(Math.Max(1f - num10 * 0.3f, 0f), Math.Min(num10, 3f));
							}
						}
					}
					foreach (ShipOarMachine shipOarMachine2 in ship.RightSideShipOarMachines)
					{
						MatrixFrame globalFrameImpreciseForFixedTick = shipOarMachine2.GameEntity.GetGlobalFrameImpreciseForFixedTick();
						float num11 = globalFrameImpreciseForFixedTick.origin.DistanceSquared(collisionGlobalPosition);
						if (num11 < 900f)
						{
							float num12 = num6 * 0.04f * (30f / (MathF.Sqrt(num11) + 0.1f)) * this._effectRandom.NextFloat();
							if (num12 > 1f)
							{
								shipOarMachine2.SetSlowDownPhaseForDuration(Math.Max(1f - num12 * 0.3f, 0f), Math.Min(num12, 3f));
							}
						}
					}
				}
			}
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0008203C File Offset: 0x0008023C
		public void ActivateCooldownForShip(MissionShip ship, float cooldown)
		{
			float currentTime = Mission.Current.CurrentTime;
			float num;
			if (!this._shipCollisionEffectCooldowns.TryGetValue(ship, out num) || currentTime - num > -cooldown)
			{
				this._shipCollisionEffectCooldowns[ship] = currentTime - (2f - cooldown);
			}
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x00082080 File Offset: 0x00080280
		private void HandleAgentActions(MissionShip ship, Vec3 collisionGlobalPosition, Vec2 shipDirection, float impactFactor)
		{
			foreach (Agent agent in this._mission.Agents)
			{
				if (!agent.IsUsingGameObject || !agent.GetCurrentAnimationFlag(0).HasAnyFlag(AnimFlags.anf_align_with_ground))
				{
					float num = agent.Position.DistanceSquared(collisionGlobalPosition);
					if (num < 900f && ship.GetIsAgentOnShip(agent, false))
					{
						int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, NavalSkills.Mariner);
						float num2 = impactFactor * 0.15f * (30f / (MathF.Sqrt(num) + 0.1f)) * (0.5f + this._effectRandom.NextFloat() * 0.5f) * (100f / ((float)effectiveSkill + 100f));
						if (num2 > 1f)
						{
							ShipControllerMachine shipControllerMachine = ship.ShipControllerMachine;
							if (((shipControllerMachine != null) ? shipControllerMachine.PilotAgent : null) == agent)
							{
								num2 = Math.Min(num2, 2f);
							}
							float num3 = agent.GetMovementDirection().DotProduct(shipDirection);
							if (num3 > 0.7f)
							{
								Agent agent2 = agent;
								int channelNo = 0;
								ActionIndexCache actionIndexCache = (num2 >= 3f) ? ActionIndexCache.act_stagger_backward_3 : ((num2 >= 2f) ? ActionIndexCache.act_stagger_backward_2 : ActionIndexCache.act_stagger_backward);
								agent2.SetActionChannel(channelNo, actionIndexCache, false, (AnimFlags)0UL, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
							else if (num3 < -0.7f)
							{
								Agent agent3 = agent;
								int channelNo2 = 0;
								ActionIndexCache actionIndexCache = (num2 >= 3f) ? ActionIndexCache.act_stagger_forward_3 : ((num2 >= 2f) ? ActionIndexCache.act_stagger_forward_2 : ActionIndexCache.act_stagger_forward);
								agent3.SetActionChannel(channelNo2, actionIndexCache, false, (AnimFlags)0UL, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
							else if (agent.GetMovementDirection().RightVec().DotProduct(shipDirection) > 0f)
							{
								Agent agent4 = agent;
								int channelNo3 = 0;
								ActionIndexCache actionIndexCache = (num2 >= 3f) ? ActionIndexCache.act_stagger_left_3 : ((num2 >= 2f) ? ActionIndexCache.act_stagger_left_2 : ActionIndexCache.act_stagger_left);
								agent4.SetActionChannel(channelNo3, actionIndexCache, false, (AnimFlags)0UL, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
							else
							{
								Agent agent5 = agent;
								int channelNo4 = 0;
								ActionIndexCache actionIndexCache = (num2 >= 3f) ? ActionIndexCache.act_stagger_right_3 : ((num2 >= 2f) ? ActionIndexCache.act_stagger_right_2 : ActionIndexCache.act_stagger_right);
								agent5.SetActionChannel(channelNo4, actionIndexCache, false, (AnimFlags)0UL, 0f, this._effectRandom.NextFloatRanged(0.7f, 1.3f), -0.2f, 0.4f, this._effectRandom.NextFloatRanged(0f, 0.3f), false, -0.2f, 0, true);
							}
						}
					}
				}
			}
		}

		// Token: 0x04000A38 RID: 2616
		private const float EffectCooldownForShipInSeconds = 2f;

		// Token: 0x04000A39 RID: 2617
		private static readonly int _ramCollisionSoundEffectSoundId = SoundManager.GetEventGlobalIndex("event:/physics/vessel/ship_ramming");

		// Token: 0x04000A3A RID: 2618
		private readonly Mission _mission;

		// Token: 0x04000A3B RID: 2619
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A3C RID: 2620
		private float _cameraShakeStartTime;

		// Token: 0x04000A3D RID: 2621
		private float _cameraShakeCurrentTimeWithFrequency;

		// Token: 0x04000A3E RID: 2622
		private float _cameraShakeIntensity;

		// Token: 0x04000A3F RID: 2623
		private Vec2 _cameraShakeInitialVelocity;

		// Token: 0x04000A40 RID: 2624
		private readonly Dictionary<MissionShip, float> _shipCollisionEffectCooldowns;

		// Token: 0x04000A41 RID: 2625
		private readonly Queue<ValueTuple<MissionShip, Vec3, Vec2, float>> _agentActionQueue;

		// Token: 0x04000A42 RID: 2626
		private MBFastRandom _effectRandom;
	}
}
