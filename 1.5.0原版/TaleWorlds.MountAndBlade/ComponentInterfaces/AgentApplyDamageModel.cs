using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x020003FB RID: 1019
	public abstract class AgentApplyDamageModel : MBGameModel<AgentApplyDamageModel>
	{
		// Token: 0x060037E0 RID: 14304 RVA: 0x000E76E0 File Offset: 0x000E58E0
		public float CalculateDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			AgentApplyDamageModel agentApplyDamageModel = MissionGameModels.Current.AgentApplyDamageModel;
			if (agentApplyDamageModel.IsDamageIgnored(attackInformation, collisionData))
			{
				return 0f;
			}
			float num = agentApplyDamageModel.ApplyDamageAmplifications(attackInformation, collisionData, baseDamage);
			num = agentApplyDamageModel.ApplyDamageScaling(attackInformation, collisionData, num);
			num = agentApplyDamageModel.ApplyDamageReductions(attackInformation, collisionData, num);
			num = agentApplyDamageModel.ApplyGeneralDamageModifiers(attackInformation, collisionData, num);
			return MathF.Max(0f, num);
		}

		// Token: 0x060037E1 RID: 14305
		public abstract bool IsDamageIgnored(in AttackInformation attackInformation, in AttackCollisionData collisionData);

		// Token: 0x060037E2 RID: 14306
		public abstract float ApplyDamageAmplifications(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage);

		// Token: 0x060037E3 RID: 14307
		public abstract float ApplyDamageScaling(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage);

		// Token: 0x060037E4 RID: 14308
		public abstract float ApplyDamageReductions(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage);

		// Token: 0x060037E5 RID: 14309
		public abstract float ApplyGeneralDamageModifiers(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage);

		// Token: 0x060037E6 RID: 14310
		public abstract void DecideMissileWeaponFlags(Agent attackerAgent, in MissionWeapon missileWeapon, ref WeaponFlags missileWeaponFlags);

		// Token: 0x060037E7 RID: 14311
		public abstract void CalculateDefendedBlowStunMultipliers(Agent attackerAgent, Agent defenderAgent, CombatCollisionResult collisionResult, WeaponComponentData attackerWeapon, WeaponComponentData defenderWeapon, ref float attackerStunPeriod, ref float defenderStunPeriod);

		// Token: 0x060037E8 RID: 14312
		public abstract float CalculateStaggerThresholdDamage(Agent defenderAgent, in Blow blow);

		// Token: 0x060037E9 RID: 14313
		public abstract float CalculateAlternativeAttackDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, WeaponComponentData weapon);

		// Token: 0x060037EA RID: 14314
		public abstract float CalculatePassiveAttackDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage);

		// Token: 0x060037EB RID: 14315
		public abstract MeleeCollisionReaction DecidePassiveAttackCollisionReaction(Agent attacker, Agent defender, bool isFatalHit);

		// Token: 0x060037EC RID: 14316
		public abstract void DecideWeaponCollisionReaction(in Blow registeredBlow, in AttackCollisionData collisionData, Agent attacker, Agent defender, in MissionWeapon attackerWeapon, bool isFatalHit, bool isShruggedOff, float momentumRemaining, out MeleeCollisionReaction colReaction);

		// Token: 0x060037ED RID: 14317
		public abstract float CalculateShieldDamage(in AttackInformation attackInformation, float baseDamage);

		// Token: 0x060037EE RID: 14318
		public abstract float CalculateSailFireDamage(Agent attackerAgent, IShipOrigin shipOrigin, float baseDamage, bool damageFromShipMachine);

		// Token: 0x060037EF RID: 14319
		public abstract float CalculateHullFireDamage(float baseFireDamage, IShipOrigin shipOrigin);

		// Token: 0x060037F0 RID: 14320
		public abstract float GetDamageMultiplierForBodyPart(BoneBodyPartType bodyPart, DamageTypes type, bool isHuman, bool isMissile);

		// Token: 0x060037F1 RID: 14321
		public abstract bool CanWeaponIgnoreFriendlyFireChecks(WeaponComponentData weapon);

		// Token: 0x060037F2 RID: 14322
		public abstract bool CanWeaponDealSneakAttack(in AttackInformation attackInformation, WeaponComponentData weapon);

		// Token: 0x060037F3 RID: 14323
		public abstract bool CanWeaponDismount(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData);

		// Token: 0x060037F4 RID: 14324
		public abstract bool CanWeaponKnockback(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData);

		// Token: 0x060037F5 RID: 14325
		public abstract bool CanWeaponKnockDown(Agent attackerAgent, Agent victimAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData);

		// Token: 0x060037F6 RID: 14326
		public abstract bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsageHit);

		// Token: 0x060037F7 RID: 14327
		public abstract float CalculateRemainingMomentum(float originalMomentum, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough);

		// Token: 0x060037F8 RID: 14328 RVA: 0x000E773C File Offset: 0x000E593C
		protected float CalculateDefaultRemainingMomentum(float originalMomentum, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough)
		{
			float num = 0f;
			if (isCrushThrough)
			{
				num = originalMomentum * 0.3f;
			}
			else if (b.InflictedDamage > 0)
			{
				AttackCollisionData attackCollisionData = collisionData;
				if (!attackCollisionData.AttackBlockedWithShield)
				{
					attackCollisionData = collisionData;
					if (!attackCollisionData.CollidedWithShieldOnBack)
					{
						attackCollisionData = collisionData;
						if (attackCollisionData.IsColliderAgent)
						{
							attackCollisionData = collisionData;
							if (!attackCollisionData.IsHorseCharge)
							{
								if (attacker != null && attacker.IsDoingPassiveAttack)
								{
									num = originalMomentum * 0.5f;
								}
								else if (!MissionCombatMechanicsHelper.HitWithAnotherBone(collisionData, attacker, attackerWeapon))
								{
									MissionWeapon missionWeapon = attackerWeapon;
									if (!missionWeapon.IsEmpty && b.StrikeType != StrikeType.Thrust)
									{
										missionWeapon = attackerWeapon;
										if (!missionWeapon.IsEmpty)
										{
											missionWeapon = attackerWeapon;
											if (missionWeapon.CurrentUsageItem.CanHitMultipleTargets)
											{
												num = originalMomentum * (1f - b.AbsorbedByArmor / (float)b.InflictedDamage);
												num *= 0.5f;
												if (num < 0.25f)
												{
													num = 0f;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060037F9 RID: 14329
		public abstract bool DecideAgentShrugOffBlow(Agent victimAgent, in AttackCollisionData collisionData, in Blow blow);

		// Token: 0x060037FA RID: 14330
		public abstract bool DecideAgentDismountedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow);

		// Token: 0x060037FB RID: 14331
		public abstract bool DecideAgentKnockedBackByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow);

		// Token: 0x060037FC RID: 14332
		public abstract bool DecideAgentKnockedDownByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow);

		// Token: 0x060037FD RID: 14333
		public abstract bool DecideMountRearedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow);

		// Token: 0x060037FE RID: 14334
		public abstract bool ShouldMissilePassThroughAfterShieldBreak(Agent attackerAgent, WeaponComponentData attackerWeapon);

		// Token: 0x060037FF RID: 14335
		public abstract float GetDismountPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData);

		// Token: 0x06003800 RID: 14336
		public abstract float GetKnockBackPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData);

		// Token: 0x06003801 RID: 14337
		public abstract float GetKnockDownPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData);

		// Token: 0x06003802 RID: 14338
		public abstract float GetHorseChargePenetration();
	}
}
