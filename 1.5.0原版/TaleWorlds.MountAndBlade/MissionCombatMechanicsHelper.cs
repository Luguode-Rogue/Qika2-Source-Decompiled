using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200026C RID: 620
	public static class MissionCombatMechanicsHelper
	{
		// Token: 0x0600230E RID: 8974 RVA: 0x0007AC44 File Offset: 0x00078E44
		public static bool DecideAgentShrugOffBlow(Agent victimAgent, in AttackCollisionData collisionData, in Blow blow)
		{
			bool result = false;
			if (victimAgent.Health - (float)collisionData.InflictedDamage >= 1f)
			{
				float num = MissionGameModels.Current.AgentApplyDamageModel.CalculateStaggerThresholdDamage(victimAgent, blow);
				result = ((float)collisionData.InflictedDamage <= num);
			}
			return result;
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x0007AC90 File Offset: 0x00078E90
		public static bool DecideAgentDismountedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			bool flag = false;
			int inflictedDamage = collisionData.InflictedDamage;
			bool flag2 = victimAgent.Health - (float)inflictedDamage >= 1f;
			bool flag3 = (blow.BlowFlag & BlowFlags.ShrugOff) > BlowFlags.None;
			if (attackerWeapon != null && flag2 && !flag3)
			{
				int num = (int)victimAgent.HealthLimit;
				if (MissionGameModels.Current.AgentApplyDamageModel.CanWeaponDismount(attackerAgent, attackerWeapon, blow, collisionData))
				{
					float dismountPenetration = MissionGameModels.Current.AgentApplyDamageModel.GetDismountPenetration(attackerAgent, attackerWeapon, blow, collisionData);
					float dismountResistance = MissionGameModels.Current.AgentStatCalculateModel.GetDismountResistance(victimAgent);
					flag = MissionCombatMechanicsHelper.DecideCombatEffect((float)inflictedDamage, (float)num, dismountResistance, dismountPenetration);
				}
				if (!flag)
				{
					flag = MissionCombatMechanicsHelper.DecideWeaponKnockDown(attackerAgent, victimAgent, attackerWeapon, collisionData, blow);
				}
			}
			return flag;
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x0007AD3C File Offset: 0x00078F3C
		public static bool DecideAgentKnockedBackByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			bool result = false;
			int num = (int)victimAgent.HealthLimit;
			int inflictedDamage = collisionData.InflictedDamage;
			bool flag = (blow.BlowFlag & BlowFlags.ShrugOff) > BlowFlags.None;
			AttackCollisionData attackCollisionData = collisionData;
			if (attackCollisionData.IsHorseCharge)
			{
				Vec3 position = victimAgent.Position;
				Vec2 movementDirection = attackerAgent.GetMovementDirection();
				attackCollisionData = collisionData;
				Vec3 collisionGlobalPosition = attackCollisionData.CollisionGlobalPosition;
				if (MissionCombatMechanicsHelper.ChargeDamageDotProduct(position, movementDirection, collisionGlobalPosition) >= 0.7f)
				{
					result = true;
				}
			}
			else
			{
				attackCollisionData = collisionData;
				if (attackCollisionData.IsAlternativeAttack)
				{
					result = true;
				}
				else if (attackerWeapon != null && !flag && MissionGameModels.Current.AgentApplyDamageModel.CanWeaponKnockback(attackerAgent, attackerWeapon, blow, collisionData))
				{
					float knockBackPenetration = MissionGameModels.Current.AgentApplyDamageModel.GetKnockBackPenetration(attackerAgent, attackerWeapon, blow, collisionData);
					float knockBackResistance = MissionGameModels.Current.AgentStatCalculateModel.GetKnockBackResistance(victimAgent);
					result = MissionCombatMechanicsHelper.DecideCombatEffect((float)inflictedDamage, (float)num, knockBackResistance, knockBackPenetration);
				}
			}
			return result;
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x0007AE1C File Offset: 0x0007901C
		public static bool DecideAgentKnockedDownByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			bool result = false;
			if ((blow.BlowFlag & BlowFlags.ShrugOff) <= BlowFlags.None)
			{
				int num = (int)victimAgent.HealthLimit;
				float inflictedDamage = (float)collisionData.InflictedDamage;
				bool flag = (blow.BlowFlag & BlowFlags.KnockBack) > BlowFlags.None;
				AttackCollisionData attackCollisionData = collisionData;
				if (attackCollisionData.IsHorseCharge && flag)
				{
					float horseChargePenetration = MissionGameModels.Current.AgentApplyDamageModel.GetHorseChargePenetration();
					float knockDownResistance = MissionGameModels.Current.AgentStatCalculateModel.GetKnockDownResistance(victimAgent, StrikeType.Invalid);
					result = MissionCombatMechanicsHelper.DecideCombatEffect(inflictedDamage, (float)num, knockDownResistance, horseChargePenetration);
				}
				else if (attackerWeapon != null)
				{
					result = MissionCombatMechanicsHelper.DecideWeaponKnockDown(attackerAgent, victimAgent, attackerWeapon, collisionData, blow);
				}
			}
			return result;
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x0007AEB4 File Offset: 0x000790B4
		public static bool DecideMountRearedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			float damageMultiplierOfCombatDifficulty = Mission.Current.GetDamageMultiplierOfCombatDifficulty(victimAgent, attackerAgent);
			if (attackerWeapon != null && attackerWeapon.WeaponFlags.HasAnyFlag(WeaponFlags.WideGrip) && attackerWeapon.WeaponLength > 120 && blow.StrikeType == StrikeType.Thrust)
			{
				AttackCollisionData attackCollisionData = collisionData;
				if (attackCollisionData.ThrustTipHit && attackerAgent != null && !attackerAgent.HasMount && victimAgent.GetAgentFlags().HasAnyFlag(AgentFlag.CanRear) && victimAgent.MovementVelocity.y > 5f && Vec3.DotProduct(blow.Direction, victimAgent.Frame.rotation.f) < -0.35f)
				{
					Vec3 globalPosition = blow.GlobalPosition;
					if (Vec2.DotProduct(globalPosition.AsVec2 - victimAgent.Position.AsVec2, victimAgent.GetMovementDirection()) > 0f)
					{
						return (float)collisionData.InflictedDamage >= ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.MakesRearAttackDamageThreshold) * damageMultiplierOfCombatDifficulty;
					}
				}
			}
			return false;
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x0007AFBC File Offset: 0x000791BC
		public static void DecideWeaponCollisionReaction(in Blow registeredBlow, in AttackCollisionData collisionData, Agent attacker, Agent defender, in MissionWeapon attackerWeapon, bool isFatalHit, bool isShruggedOff, float momentumRemaining, out MeleeCollisionReaction colReaction)
		{
			if (MissionCombatMechanicsHelper.NextBlowCollisionReactionOverride != null)
			{
				colReaction = MissionCombatMechanicsHelper.NextBlowCollisionReactionOverride.Value;
				MissionCombatMechanicsHelper.NextBlowCollisionReactionOverride = null;
				return;
			}
			AttackCollisionData attackCollisionData = collisionData;
			if (attackCollisionData.IsColliderAgent)
			{
				attackCollisionData = collisionData;
				if (attackCollisionData.StrikeType == 1)
				{
					attackCollisionData = collisionData;
					if (attackCollisionData.CollisionHitResultFlags.HasAnyFlag(CombatHitResultFlags.HitWithStartOfTheAnimation))
					{
						colReaction = MeleeCollisionReaction.Staggered;
						return;
					}
				}
			}
			attackCollisionData = collisionData;
			if (!attackCollisionData.IsColliderAgent)
			{
				attackCollisionData = collisionData;
				if (attackCollisionData.PhysicsMaterialIndex != -1)
				{
					attackCollisionData = collisionData;
					if (PhysicsMaterial.GetFromIndex(attackCollisionData.PhysicsMaterialIndex).GetFlags().HasAnyFlag(PhysicsMaterialFlags.AttacksCanPassThrough))
					{
						colReaction = MeleeCollisionReaction.SlicedThrough;
						return;
					}
				}
			}
			attackCollisionData = collisionData;
			if (!attackCollisionData.IsColliderAgent || registeredBlow.InflictedDamage <= 0)
			{
				colReaction = MeleeCollisionReaction.Bounced;
				return;
			}
			attackCollisionData = collisionData;
			if (attackCollisionData.StrikeType == 1 && attacker.IsDoingPassiveAttack)
			{
				colReaction = MissionGameModels.Current.AgentApplyDamageModel.DecidePassiveAttackCollisionReaction(attacker, defender, isFatalHit);
				return;
			}
			attackCollisionData = collisionData;
			if (attackCollisionData.IsAlternativeAttack && momentumRemaining > 0f)
			{
				colReaction = MeleeCollisionReaction.ContinueChecking;
				return;
			}
			if (MissionCombatMechanicsHelper.HitWithAnotherBone(collisionData, attacker, attackerWeapon))
			{
				colReaction = MeleeCollisionReaction.Bounced;
				return;
			}
			MissionWeapon missionWeapon = attackerWeapon;
			WeaponClass weaponClass;
			if (missionWeapon.IsEmpty)
			{
				weaponClass = WeaponClass.Undefined;
			}
			else
			{
				missionWeapon = attackerWeapon;
				weaponClass = missionWeapon.CurrentUsageItem.WeaponClass;
			}
			WeaponClass weaponClass2 = weaponClass;
			missionWeapon = attackerWeapon;
			if (missionWeapon.IsEmpty || isFatalHit || !isShruggedOff)
			{
				missionWeapon = attackerWeapon;
				if (missionWeapon.IsEmpty && defender != null && defender.IsHuman)
				{
					attackCollisionData = collisionData;
					if (!attackCollisionData.IsAlternativeAttack)
					{
						attackCollisionData = collisionData;
						if (attackCollisionData.VictimHitBodyPart == BoneBodyPartType.Chest)
						{
							goto IL_1F1;
						}
						attackCollisionData = collisionData;
						if (attackCollisionData.VictimHitBodyPart == BoneBodyPartType.ShoulderLeft)
						{
							goto IL_1F1;
						}
						attackCollisionData = collisionData;
						if (attackCollisionData.VictimHitBodyPart == BoneBodyPartType.ShoulderRight)
						{
							goto IL_1F1;
						}
						attackCollisionData = collisionData;
						if (attackCollisionData.VictimHitBodyPart == BoneBodyPartType.Abdomen)
						{
							goto IL_1F1;
						}
						attackCollisionData = collisionData;
						if (attackCollisionData.VictimHitBodyPart == BoneBodyPartType.Legs)
						{
							goto IL_1F1;
						}
					}
				}
				if ((weaponClass2 != WeaponClass.OneHandedAxe && weaponClass2 != WeaponClass.TwoHandedAxe) || isFatalHit || (float)collisionData.InflictedDamage >= defender.HealthLimit * 0.5f)
				{
					missionWeapon = attackerWeapon;
					if (missionWeapon.IsEmpty)
					{
						attackCollisionData = collisionData;
						if (!attackCollisionData.IsAlternativeAttack)
						{
							attackCollisionData = collisionData;
							if (attackCollisionData.AttackDirection == Agent.UsageDirection.AttackUp)
							{
								goto IL_294;
							}
						}
					}
					attackCollisionData = collisionData;
					if (attackCollisionData.ThrustTipHit)
					{
						attackCollisionData = collisionData;
						if (attackCollisionData.DamageType == 1)
						{
							missionWeapon = attackerWeapon;
							if (!missionWeapon.IsEmpty)
							{
								attackCollisionData = collisionData;
								if (defender.CanThrustAttackStickToBone(attackCollisionData.VictimHitBodyPart))
								{
									goto IL_294;
								}
							}
						}
					}
					colReaction = MeleeCollisionReaction.SlicedThrough;
					goto IL_29E;
				}
				IL_294:
				colReaction = MeleeCollisionReaction.Stuck;
				goto IL_29E;
			}
			IL_1F1:
			colReaction = MeleeCollisionReaction.Bounced;
			IL_29E:
			attackCollisionData = collisionData;
			if (!attackCollisionData.AttackBlockedWithShield)
			{
				attackCollisionData = collisionData;
				if (!attackCollisionData.CollidedWithShieldOnBack)
				{
					return;
				}
			}
			if (colReaction == MeleeCollisionReaction.SlicedThrough)
			{
				colReaction = MeleeCollisionReaction.Bounced;
			}
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x0007B290 File Offset: 0x00079490
		public static bool IsCollisionBoneDifferentThanWeaponAttachBone(in AttackCollisionData collisionData, int weaponAttachBoneIndex)
		{
			AttackCollisionData attackCollisionData = collisionData;
			if (attackCollisionData.AttackBoneIndex != -1 && weaponAttachBoneIndex != -1)
			{
				attackCollisionData = collisionData;
				return weaponAttachBoneIndex != (int)attackCollisionData.AttackBoneIndex;
			}
			return false;
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x0007B2C8 File Offset: 0x000794C8
		public static bool DecideSweetSpotCollision(in AttackCollisionData collisionData)
		{
			AttackCollisionData attackCollisionData = collisionData;
			if (attackCollisionData.AttackProgress >= 0.22f)
			{
				attackCollisionData = collisionData;
				return attackCollisionData.AttackProgress <= 0.55f;
			}
			return false;
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x0007B304 File Offset: 0x00079504
		public static void GetAttackCollisionResults(in AttackInformation attackInformation, bool crushedThrough, float momentumRemaining, bool cancelDamage, ref AttackCollisionData attackCollisionData, out CombatLogData combatLog, out int speedBonus)
		{
			float distance = 0f;
			if (attackCollisionData.IsMissile)
			{
				distance = (attackCollisionData.MissileStartingPosition - attackCollisionData.CollisionGlobalPosition).Length;
			}
			combatLog = new CombatLogData(attackInformation.IsVictimAgentSameWithAttackerAgent, attackInformation.IsAttackerAgentHuman, attackInformation.IsAttackerAgentMine, attackInformation.DoesAttackerHaveRiderAgent, attackInformation.IsAttackerAgentRiderAgentMine, attackInformation.IsAttackerAgentMount, attackInformation.IsVictimAgentHuman, attackInformation.IsVictimAgentMine, false, attackInformation.DoesVictimHaveRiderAgent, attackInformation.IsVictimAgentRiderAgentMine, attackInformation.IsVictimAgentMount, null, attackInformation.IsVictimRiderAgentSameAsAttackerAgent, false, false, distance);
			bool flag = MissionCombatMechanicsHelper.IsCollisionBoneDifferentThanWeaponAttachBone(attackCollisionData, attackInformation.WeaponAttachBoneIndex);
			Vec2 agentVelocityContribution = MissionCombatMechanicsHelper.GetAgentVelocityContribution(attackInformation.DoesAttackerHaveMountAgent, attackInformation.AttackerAgentMovementVelocity, attackInformation.AttackerAgentMountMovementDirection, attackInformation.AttackerMovementDirectionAsAngle);
			Vec2 agentVelocityContribution2 = MissionCombatMechanicsHelper.GetAgentVelocityContribution(attackInformation.DoesVictimHaveMountAgent, attackInformation.VictimAgentMovementVelocity, attackInformation.VictimAgentMountMovementDirection, attackInformation.VictimMovementDirectionAsAngle);
			if (attackCollisionData.IsColliderAgent)
			{
				combatLog.IsRangedAttack = attackCollisionData.IsMissile;
				combatLog.HitSpeed = (attackCollisionData.IsMissile ? (agentVelocityContribution2.ToVec3(0f) - attackCollisionData.MissileVelocity).Length : (agentVelocityContribution - agentVelocityContribution2).Length);
			}
			float baseMagnitude;
			MissionCombatMechanicsHelper.ComputeBlowMagnitude(attackCollisionData, attackInformation, momentumRemaining, cancelDamage, flag, agentVelocityContribution, agentVelocityContribution2, out attackCollisionData.BaseMagnitude, out baseMagnitude, out attackCollisionData.MovementSpeedDamageModifier, out speedBonus);
			MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
			DamageTypes damageType = (DamageTypes)((attackerWeapon.IsEmpty || flag || attackCollisionData.IsAlternativeAttack || attackCollisionData.IsFallDamage || attackCollisionData.IsHorseCharge) ? 2 : attackCollisionData.DamageType);
			combatLog.DamageType = damageType;
			if (!attackCollisionData.IsColliderAgent && attackCollisionData.EntityExists)
			{
				bool isFlammable = PhysicsMaterial.GetFromIndex(attackCollisionData.PhysicsMaterialIndex).GetFlags().HasAnyFlag(PhysicsMaterialFlags.Flammable);
				float baseMagnitude2 = attackCollisionData.BaseMagnitude;
				bool isAttackerAgentDoingPassiveAttack = attackInformation.IsAttackerAgentDoingPassiveAttack;
				attackerWeapon = attackInformation.AttackerWeapon;
				attackCollisionData.BaseMagnitude = baseMagnitude2 * MissionCombatMechanicsHelper.GetEntityDamageMultiplier(isAttackerAgentDoingPassiveAttack, attackerWeapon.CurrentUsageItem, damageType, isFlammable);
				attackCollisionData.InflictedDamage = MBMath.ClampInt((int)attackCollisionData.BaseMagnitude, 0, 2000);
				combatLog.InflictedDamage = attackCollisionData.InflictedDamage;
			}
			if (attackCollisionData.IsColliderAgent && !attackInformation.IsVictimAgentNull)
			{
				if (attackCollisionData.IsAlternativeAttack)
				{
					baseMagnitude = attackCollisionData.BaseMagnitude;
				}
				if (attackCollisionData.AttackBlockedWithShield)
				{
					attackerWeapon = attackInformation.AttackerWeapon;
					MissionCombatMechanicsHelper.ComputeBlowDamageOnShield(attackInformation, attackCollisionData, attackerWeapon.CurrentUsageItem, attackCollisionData.BaseMagnitude, out attackCollisionData.InflictedDamage);
					attackCollisionData.AbsorbedByArmor = attackCollisionData.InflictedDamage;
				}
				else if (attackCollisionData.MissileBlockedWithWeapon)
				{
					attackCollisionData.InflictedDamage = 0;
					attackCollisionData.AbsorbedByArmor = 0;
				}
				else
				{
					attackerWeapon = attackInformation.AttackerWeapon;
					bool isSneakAttack;
					MissionCombatMechanicsHelper.ComputeBlowDamage(attackInformation, attackCollisionData, attackerWeapon.CurrentUsageItem, damageType, baseMagnitude, speedBonus, cancelDamage, out attackCollisionData.InflictedDamage, out attackCollisionData.AbsorbedByArmor, out isSneakAttack);
					attackCollisionData.IsSneakAttack = isSneakAttack;
					combatLog.IsSneakAttack = isSneakAttack;
				}
				combatLog.InflictedDamage = attackCollisionData.InflictedDamage;
				combatLog.AbsorbedDamage = attackCollisionData.AbsorbedByArmor;
				combatLog.AttackProgress = attackCollisionData.AttackProgress;
			}
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x0007B60C File Offset: 0x0007980C
		internal static void GetDefendCollisionResults(Agent attackerAgent, Agent defenderAgent, CombatCollisionResult collisionResult, int attackerWeaponSlotIndex, bool isAlternativeAttack, StrikeType strikeType, Agent.UsageDirection attackDirection, float collisionDistanceOnWeapon, float attackProgress, bool attackIsParried, bool isPassiveUsageHit, bool isHeavyAttack, ref float defenderStunPeriod, ref float attackerStunPeriod, ref bool crushedThrough, ref bool chamber)
		{
			MissionWeapon missionWeapon = (attackerWeaponSlotIndex >= 0) ? attackerAgent.Equipment[attackerWeaponSlotIndex] : MissionWeapon.Invalid;
			WeaponComponentData weaponComponentData = missionWeapon.IsEmpty ? null : missionWeapon.CurrentUsageItem;
			EquipmentIndex equipmentIndex = defenderAgent.GetOffhandWieldedItemIndex();
			if (equipmentIndex == EquipmentIndex.None)
			{
				equipmentIndex = defenderAgent.GetPrimaryWieldedItemIndex();
			}
			ItemObject itemObject = (equipmentIndex != EquipmentIndex.None) ? defenderAgent.Equipment[equipmentIndex].Item : null;
			WeaponComponentData weaponComponentData2 = (equipmentIndex != EquipmentIndex.None) ? defenderAgent.Equipment[equipmentIndex].CurrentUsageItem : null;
			float num = 10f;
			attackerStunPeriod = ((strikeType == StrikeType.Thrust) ? ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunPeriodAttackerThrust) : ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunPeriodAttackerSwing));
			chamber = false;
			if (!missionWeapon.IsEmpty)
			{
				float z = attackerAgent.GetCurWeaponOffset().z;
				float realWeaponLength = weaponComponentData.GetRealWeaponLength();
				float num2 = realWeaponLength + z;
				float impactPoint = MBMath.ClampFloat((0.2f + collisionDistanceOnWeapon) / num2, 0.1f, 0.98f);
				float exraLinearSpeed = MissionCombatMechanicsHelper.ComputeRelativeSpeedDiffOfAgents(attackerAgent, defenderAgent);
				float num3;
				if (strikeType == StrikeType.Thrust)
				{
					num3 = CombatStatCalculator.CalculateBaseBlowMagnitudeForThrust((float)missionWeapon.GetModifiedThrustSpeedForCurrentUsage() / 11.764706f * MissionCombatMechanicsHelper.SpeedGraphFunction(attackProgress, strikeType, attackDirection), missionWeapon.Item.Weight, exraLinearSpeed);
				}
				else
				{
					num3 = CombatStatCalculator.CalculateBaseBlowMagnitudeForSwing((float)missionWeapon.GetModifiedSwingSpeedForCurrentUsage() / 4.5454545f * MissionCombatMechanicsHelper.SpeedGraphFunction(attackProgress, strikeType, attackDirection), realWeaponLength, missionWeapon.Item.Weight, weaponComponentData.TotalInertia, weaponComponentData.CenterOfMass, impactPoint, exraLinearSpeed);
				}
				if (strikeType == StrikeType.Thrust)
				{
					num3 *= 0.8f;
				}
				else if (attackDirection == Agent.UsageDirection.AttackUp)
				{
					num3 *= 1.25f;
				}
				else if (isHeavyAttack)
				{
					num3 *= ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.HeavyAttackMomentumMultiplier);
				}
				num += num3;
			}
			float num4 = 1f;
			defenderStunPeriod = num * ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunMomentumTransferFactor);
			if (weaponComponentData2 != null)
			{
				if (weaponComponentData2.IsShield)
				{
					float managedParameter = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunDefendWeaponWeightOffsetShield);
					num4 += managedParameter * itemObject.Weight;
				}
				else
				{
					num4 = 0.9f;
					float managedParameter2 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunDefendWeaponWeightMultiplierWeaponWeight);
					num4 += managedParameter2 * itemObject.Weight;
					ItemObject.ItemTypeEnum itemType = itemObject.ItemType;
					if (itemType == ItemObject.ItemTypeEnum.TwoHandedWeapon)
					{
						num4 += ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunDefendWeaponWeightBonusTwoHanded);
					}
					else if (itemType == ItemObject.ItemTypeEnum.Polearm)
					{
						num4 += ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunDefendWeaponWeightBonusPolearm);
					}
				}
				if (collisionResult == CombatCollisionResult.Parried)
				{
					attackerStunPeriod += MathF.Min(0.15f, 0.12f * num4);
					num4 += ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunDefendWeaponWeightBonusActiveBlocked);
				}
				else if (collisionResult == CombatCollisionResult.ChamberBlocked)
				{
					attackerStunPeriod += MathF.Min(0.25f, 0.25f * num4);
					num4 += ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunDefendWeaponWeightBonusChamberBlocked);
					chamber = true;
				}
			}
			if (!defenderAgent.GetIsLeftStance())
			{
				num4 += ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunDefendWeaponWeightBonusRightStance);
			}
			defenderStunPeriod /= num4;
			MissionGameModels.Current.AgentApplyDamageModel.CalculateDefendedBlowStunMultipliers(attackerAgent, defenderAgent, collisionResult, weaponComponentData, weaponComponentData2, ref attackerStunPeriod, ref defenderStunPeriod);
			float managedParameter3 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.StunPeriodMax);
			attackerStunPeriod = MathF.Min(attackerStunPeriod, managedParameter3);
			defenderStunPeriod = MathF.Min(defenderStunPeriod, managedParameter3);
			crushedThrough = (!chamber && MissionGameModels.Current.AgentApplyDamageModel.DecideCrushedThrough(attackerAgent, defenderAgent, num, attackDirection, strikeType, weaponComponentData2, isPassiveUsageHit));
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x0007B950 File Offset: 0x00079B50
		public static void UpdateMomentumRemaining(ref float momentumRemaining, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough)
		{
			momentumRemaining = MissionGameModels.Current.AgentApplyDamageModel.CalculateRemainingMomentum(momentumRemaining, b, collisionData, attacker, victim, attackerWeapon, isCrushThrough);
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x0007B97C File Offset: 0x00079B7C
		public static bool HitWithAnotherBone(in AttackCollisionData collisionData, Agent attacker, in MissionWeapon attackerWeapon)
		{
			MissionWeapon missionWeapon = attackerWeapon;
			int num;
			if (missionWeapon.IsEmpty || attacker == null || !attacker.IsHuman)
			{
				num = -1;
			}
			else
			{
				Monster monster = attacker.Monster;
				missionWeapon = attackerWeapon;
				num = (int)monster.GetBoneToAttachForItemFlags(missionWeapon.Item.ItemFlags);
			}
			int weaponAttachBoneIndex = num;
			return MissionCombatMechanicsHelper.IsCollisionBoneDifferentThanWeaponAttachBone(collisionData, weaponAttachBoneIndex);
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x0007B9D0 File Offset: 0x00079BD0
		private static bool DecideWeaponKnockDown(Agent attackerAgent, Agent victimAgent, WeaponComponentData attackerWeapon, in AttackCollisionData collisionData, in Blow blow)
		{
			if (MissionGameModels.Current.AgentApplyDamageModel.CanWeaponKnockDown(attackerAgent, victimAgent, attackerWeapon, blow, collisionData))
			{
				float knockDownPenetration = MissionGameModels.Current.AgentApplyDamageModel.GetKnockDownPenetration(attackerAgent, attackerWeapon, blow, collisionData);
				float knockDownResistance = MissionGameModels.Current.AgentStatCalculateModel.GetKnockDownResistance(victimAgent, blow.StrikeType);
				return MissionCombatMechanicsHelper.DecideCombatEffect((float)collisionData.InflictedDamage, victimAgent.HealthLimit, knockDownResistance, knockDownPenetration);
			}
			return false;
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x0007BA38 File Offset: 0x00079C38
		private static bool DecideCombatEffect(float inflictedDamage, float victimMaxHealth, float victimResistance, float attackPenetration)
		{
			float num = victimMaxHealth * Math.Max(0f, victimResistance - attackPenetration);
			return inflictedDamage >= num;
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x0007BA5C File Offset: 0x00079C5C
		private static float ChargeDamageDotProduct(in Vec3 victimPosition, in Vec2 chargerMovementDirection, in Vec3 collisionPoint)
		{
			Vec3 vec = victimPosition;
			Vec2 asVec = vec.AsVec2;
			vec = collisionPoint;
			float b = Vec2.DotProduct((asVec - vec.AsVec2).Normalized(), chargerMovementDirection);
			return MathF.Max(0f, b);
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x0007BAAC File Offset: 0x00079CAC
		private static float SpeedGraphFunction(float progress, StrikeType strikeType, Agent.UsageDirection attackDir)
		{
			bool flag = strikeType == StrikeType.Thrust;
			bool flag2 = attackDir == Agent.UsageDirection.AttackUp;
			ManagedParametersEnum managedParameterEnum;
			ManagedParametersEnum managedParameterEnum2;
			ManagedParametersEnum managedParameterEnum3;
			ManagedParametersEnum managedParameterEnum4;
			if (flag)
			{
				managedParameterEnum = ManagedParametersEnum.ThrustCombatSpeedGraphZeroProgressValue;
				managedParameterEnum2 = ManagedParametersEnum.ThrustCombatSpeedGraphFirstMaximumPoint;
				managedParameterEnum3 = ManagedParametersEnum.ThrustCombatSpeedGraphSecondMaximumPoint;
				managedParameterEnum4 = ManagedParametersEnum.ThrustCombatSpeedGraphOneProgressValue;
			}
			else if (flag2)
			{
				managedParameterEnum = ManagedParametersEnum.OverSwingCombatSpeedGraphZeroProgressValue;
				managedParameterEnum2 = ManagedParametersEnum.OverSwingCombatSpeedGraphFirstMaximumPoint;
				managedParameterEnum3 = ManagedParametersEnum.OverSwingCombatSpeedGraphSecondMaximumPoint;
				managedParameterEnum4 = ManagedParametersEnum.OverSwingCombatSpeedGraphOneProgressValue;
			}
			else
			{
				managedParameterEnum = ManagedParametersEnum.SwingCombatSpeedGraphZeroProgressValue;
				managedParameterEnum2 = ManagedParametersEnum.SwingCombatSpeedGraphFirstMaximumPoint;
				managedParameterEnum3 = ManagedParametersEnum.SwingCombatSpeedGraphSecondMaximumPoint;
				managedParameterEnum4 = ManagedParametersEnum.SwingCombatSpeedGraphOneProgressValue;
			}
			float managedParameter = ManagedParameters.Instance.GetManagedParameter(managedParameterEnum);
			float managedParameter2 = ManagedParameters.Instance.GetManagedParameter(managedParameterEnum2);
			float managedParameter3 = ManagedParameters.Instance.GetManagedParameter(managedParameterEnum3);
			float managedParameter4 = ManagedParameters.Instance.GetManagedParameter(managedParameterEnum4);
			float result;
			if (progress < managedParameter2)
			{
				result = (1f - managedParameter) / managedParameter2 * progress + managedParameter;
			}
			else if (managedParameter3 < progress)
			{
				result = (managedParameter4 - 1f) / (1f - managedParameter3) * (progress - managedParameter3) + 1f;
			}
			else
			{
				result = 1f;
			}
			return result;
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x0007BB6E File Offset: 0x00079D6E
		private static float ConvertBaseAttackMagnitude(WeaponComponentData weapon, StrikeType strikeType, float baseMagnitude)
		{
			return baseMagnitude * ((strikeType == StrikeType.Thrust) ? weapon.ThrustDamageFactor : weapon.SwingDamageFactor);
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x0007BB84 File Offset: 0x00079D84
		private static Vec2 GetAgentVelocityContribution(bool hasAgentMountAgent, Vec2 agentMovementVelocity, Vec2 agentMountMovementDirection, float agentMovementDirectionAsAngle)
		{
			Vec2 result = Vec2.Zero;
			if (hasAgentMountAgent)
			{
				result = agentMovementVelocity.y * agentMountMovementDirection;
			}
			else
			{
				result = agentMovementVelocity;
				result.RotateCCW(agentMovementDirectionAsAngle);
			}
			return result;
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x0007BBB4 File Offset: 0x00079DB4
		private static float GetEntityDamageMultiplier(bool isAttackerAgentDoingPassiveAttack, WeaponComponentData weapon, DamageTypes damageType, bool isFlammable)
		{
			float num = 1f;
			if (isAttackerAgentDoingPassiveAttack)
			{
				num *= 0.2f;
			}
			if (weapon != null)
			{
				if (weapon.WeaponFlags.HasAnyFlag(WeaponFlags.BonusAgainstShield))
				{
					num *= 1.2f;
				}
				switch (damageType)
				{
				case DamageTypes.Cut:
					num *= 0.8f;
					break;
				case DamageTypes.Pierce:
					num *= 0.1f;
					break;
				}
				if (isFlammable && weapon.WeaponFlags.HasAnyFlag(WeaponFlags.Burning))
				{
					num *= 1.5f;
				}
			}
			return num;
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x0007BC35 File Offset: 0x00079E35
		private static float ComputeSpeedBonus(float baseMagnitude, float baseMagnitudeWithoutSpeedBonus)
		{
			return baseMagnitude / baseMagnitudeWithoutSpeedBonus - 1f;
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x0007BC40 File Offset: 0x00079E40
		private static float ComputeRelativeSpeedDiffOfAgents(Agent agentA, Agent agentB)
		{
			Vec2 v = Vec2.Zero;
			if (agentA.MountAgent != null)
			{
				v = agentA.MountAgent.MovementVelocity.y * agentA.MountAgent.GetMovementDirection();
			}
			else
			{
				v = agentA.MovementVelocity;
				v.RotateCCW(agentA.MovementDirectionAsAngle);
			}
			Vec2 v2 = Vec2.Zero;
			if (agentB.MountAgent != null)
			{
				v2 = agentB.MountAgent.MovementVelocity.y * agentB.MountAgent.GetMovementDirection();
			}
			else
			{
				v2 = agentB.MovementVelocity;
				v2.RotateCCW(agentB.MovementDirectionAsAngle);
			}
			return (v - v2).Length;
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x0007BCE8 File Offset: 0x00079EE8
		private static void ComputeBlowDamage(in AttackInformation attackInformation, in AttackCollisionData attackCollisionData, WeaponComponentData attackerWeapon, DamageTypes damageType, float magnitude, int speedBonus, bool cancelDamage, out int inflictedDamage, out int absorbedByArmor, out bool isSneakAttack)
		{
			isSneakAttack = false;
			float armorAmountFloat = attackInformation.ArmorAmountFloat;
			WeaponComponentData shieldOnBack = attackInformation.ShieldOnBack;
			AgentFlag victimAgentFlags = attackInformation.VictimAgentFlags;
			float victimAgentAbsorbedDamageRatio = attackInformation.VictimAgentAbsorbedDamageRatio;
			float damageMultiplierOfBone = attackInformation.DamageMultiplierOfBone;
			float combatDifficultyMultiplier = attackInformation.CombatDifficultyMultiplier;
			AttackCollisionData attackCollisionData2 = attackCollisionData;
			bool attackBlockedWithShield = attackCollisionData2.AttackBlockedWithShield;
			attackCollisionData2 = attackCollisionData;
			bool collidedWithShieldOnBack = attackCollisionData2.CollidedWithShieldOnBack;
			attackCollisionData2 = attackCollisionData;
			bool isFallDamage = attackCollisionData2.IsFallDamage;
			BasicCharacterObject attackerAgentCharacter = attackInformation.AttackerAgentCharacter;
			BasicCharacterObject attackerCaptainCharacter = attackInformation.AttackerCaptainCharacter;
			BasicCharacterObject victimAgentCharacter = attackInformation.VictimAgentCharacter;
			BasicCharacterObject victimCaptainCharacter = attackInformation.VictimCaptainCharacter;
			float num = 0f;
			if (!isFallDamage)
			{
				num = MissionGameModels.Current.StrikeMagnitudeModel.CalculateAdjustedArmorForBlow(attackInformation, attackCollisionData, armorAmountFloat, attackerAgentCharacter, attackerCaptainCharacter, victimAgentCharacter, victimCaptainCharacter, attackerWeapon);
			}
			if (collidedWithShieldOnBack && shieldOnBack != null)
			{
				num += 10f;
			}
			float absorbedDamageRatio = victimAgentAbsorbedDamageRatio;
			float num2 = MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(damageType, magnitude, num, absorbedDamageRatio);
			float num3 = 1f;
			if (!attackBlockedWithShield && !isFallDamage)
			{
				num3 *= damageMultiplierOfBone;
				if (MissionGameModels.Current.AgentApplyDamageModel.CanWeaponDealSneakAttack(attackInformation, attackerWeapon))
				{
					float sneakAttackMultiplier = MissionGameModels.Current.AgentStatCalculateModel.GetSneakAttackMultiplier(attackInformation.AttackerAgent, attackerWeapon);
					num3 *= sneakAttackMultiplier;
					isSneakAttack = true;
				}
				num3 *= combatDifficultyMultiplier;
			}
			num2 *= num3;
			inflictedDamage = MBMath.ClampInt(MathF.Ceiling(num2), 0, 2000);
			int num4 = MBMath.ClampInt(MathF.Ceiling(MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(damageType, magnitude, 0f, absorbedDamageRatio) * num3), 0, 2000);
			absorbedByArmor = num4 - inflictedDamage;
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x0007BE6C File Offset: 0x0007A06C
		private static void ComputeBlowDamageOnShield(in AttackInformation attackInformation, in AttackCollisionData attackCollisionData, WeaponComponentData attackerWeapon, float blowMagnitude, out int inflictedDamage)
		{
			inflictedDamage = 0;
			MissionWeapon victimShield = attackInformation.VictimShield;
			if (victimShield.CurrentUsageItem.WeaponFlags.HasAnyFlag(WeaponFlags.CanBlockRanged) && attackInformation.CanGiveDamageToAgentShield)
			{
				AttackCollisionData attackCollisionData2 = attackCollisionData;
				DamageTypes damageType = (DamageTypes)attackCollisionData2.DamageType;
				int getModifiedArmorForCurrentUsage = victimShield.GetGetModifiedArmorForCurrentUsage();
				float absorbedDamageRatio = 1f;
				float num = MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(damageType, blowMagnitude, (float)getModifiedArmorForCurrentUsage, absorbedDamageRatio);
				attackCollisionData2 = attackCollisionData;
				if (attackCollisionData2.IsMissile)
				{
					if (attackerWeapon.WeaponClass == WeaponClass.ThrowingAxe)
					{
						num *= 0.3f;
					}
					else if (attackerWeapon.WeaponClass == WeaponClass.Javelin)
					{
						num *= 0.5f;
					}
					else if (attackerWeapon.WeaponFlags.HasAnyFlag(WeaponFlags.CanPenetrateShield) && attackerWeapon.WeaponFlags.HasAnyFlag(WeaponFlags.MultiplePenetration))
					{
						num *= 0.5f;
					}
					else
					{
						num *= 0.15f;
					}
				}
				else
				{
					attackCollisionData2 = attackCollisionData;
					switch (attackCollisionData2.DamageType)
					{
					case 0:
					case 2:
						num *= 0.7f;
						break;
					case 1:
						num *= 0.5f;
						break;
					}
				}
				if (attackerWeapon != null && attackerWeapon.WeaponFlags.HasAnyFlag(WeaponFlags.BonusAgainstShield))
				{
					num *= 2f;
				}
				if (num > 0f)
				{
					if (!attackInformation.IsVictimAgentLeftStance)
					{
						num *= ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.ShieldRightStanceBlockDamageMultiplier);
					}
					attackCollisionData2 = attackCollisionData;
					if (attackCollisionData2.CorrectSideShieldBlock)
					{
						num *= ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.ShieldCorrectSideBlockDamageMultiplier);
					}
					num = MissionGameModels.Current.AgentApplyDamageModel.CalculateShieldDamage(attackInformation, num);
					inflictedDamage = (int)num;
				}
			}
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x0007C018 File Offset: 0x0007A218
		public static float CalculateBaseMeleeBlowMagnitude(in AttackInformation attackInformation, in AttackCollisionData collisionData, StrikeType strikeType, float progressEffect, float impactPointAsPercent, float exraLinearSpeed)
		{
			MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
			WeaponComponentData currentUsageItem = attackerWeapon.CurrentUsageItem;
			float num = MathF.Sqrt(progressEffect);
			float result;
			if (strikeType == StrikeType.Thrust)
			{
				exraLinearSpeed *= 0.5f;
				attackerWeapon = attackInformation.AttackerWeapon;
				float thrustSpeed = (float)attackerWeapon.GetModifiedThrustSpeedForCurrentUsage() / 11.764706f * num;
				result = MissionGameModels.Current.StrikeMagnitudeModel.CalculateStrikeMagnitudeForThrust(attackInformation, collisionData, attackInformation.AttackerWeapon, thrustSpeed, exraLinearSpeed, false);
			}
			else
			{
				exraLinearSpeed *= 0.7f;
				attackerWeapon = attackInformation.AttackerWeapon;
				float swingSpeed = (float)attackerWeapon.GetModifiedSwingSpeedForCurrentUsage() / 4.5454545f * num;
				float num2 = MBMath.ClampFloat(0.4f / currentUsageItem.GetRealWeaponLength(), 0f, 1f);
				float num3 = MathF.Min(0.93f, impactPointAsPercent);
				float num4 = MathF.Min(0.93f, impactPointAsPercent + num2);
				float num5 = 0f;
				for (int i = 0; i < 5; i++)
				{
					float impactPointAsPercent2 = num3 + (float)i / 4f * (num4 - num3);
					float num6 = MissionGameModels.Current.StrikeMagnitudeModel.CalculateStrikeMagnitudeForSwing(attackInformation, collisionData, attackInformation.AttackerWeapon, swingSpeed, impactPointAsPercent2, exraLinearSpeed);
					if (num5 < num6)
					{
						num5 = num6;
					}
				}
				result = num5;
			}
			return result;
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x0007C13C File Offset: 0x0007A33C
		private static void ComputeBlowMagnitude(in AttackCollisionData acd, in AttackInformation attackInformation, float momentumRemaining, bool cancelDamage, bool hitWithAnotherBone, Vec2 attackerVelocity, Vec2 victimVelocity, out float baseMagnitude, out float specialMagnitude, out float movementSpeedDamageModifier, out int speedBonusInt)
		{
			AttackCollisionData attackCollisionData = acd;
			StrikeType strikeType = (StrikeType)attackCollisionData.StrikeType;
			attackCollisionData = acd;
			Agent.UsageDirection attackDirection = attackCollisionData.AttackDirection;
			bool attackerIsDoingPassiveAttack = !attackInformation.IsAttackerAgentNull && attackInformation.IsAttackerAgentHuman && attackInformation.IsAttackerAgentActive && attackInformation.IsAttackerAgentDoingPassiveAttack;
			movementSpeedDamageModifier = 0f;
			speedBonusInt = 0;
			attackCollisionData = acd;
			if (attackCollisionData.IsMissile)
			{
				MissionCombatMechanicsHelper.ComputeBlowMagnitudeMissile(attackInformation, acd, momentumRemaining, victimVelocity, out baseMagnitude, out specialMagnitude);
			}
			else
			{
				attackCollisionData = acd;
				if (attackCollisionData.IsFallDamage)
				{
					MissionCombatMechanicsHelper.ComputeBlowMagnitudeFromFall(attackInformation, acd, out baseMagnitude, out specialMagnitude);
				}
				else
				{
					attackCollisionData = acd;
					if (attackCollisionData.IsHorseCharge)
					{
						MissionCombatMechanicsHelper.ComputeBlowMagnitudeFromHorseCharge(attackInformation, acd, attackerVelocity, victimVelocity, out baseMagnitude, out specialMagnitude);
					}
					else
					{
						MissionCombatMechanicsHelper.ComputeBlowMagnitudeMelee(attackInformation, acd, momentumRemaining, cancelDamage, hitWithAnotherBone, strikeType, attackDirection, attackerIsDoingPassiveAttack, attackerVelocity, victimVelocity, out baseMagnitude, out specialMagnitude, out movementSpeedDamageModifier, out speedBonusInt);
					}
				}
			}
			specialMagnitude = MBMath.ClampFloat(specialMagnitude, 0f, 500f);
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x0007C224 File Offset: 0x0007A424
		private static void ComputeBlowMagnitudeMelee(in AttackInformation attackInformation, in AttackCollisionData collisionData, float momentumRemaining, bool cancelDamage, bool hitWithAnotherBone, StrikeType strikeType, Agent.UsageDirection attackDirection, bool attackerIsDoingPassiveAttack, Vec2 attackerVelocity, Vec2 victimVelocity, out float baseMagnitude, out float specialMagnitude, out float movementSpeedDamageModifier, out int speedBonusInt)
		{
			Vec3 attackerAgentCurrentWeaponOffset = attackInformation.AttackerAgentCurrentWeaponOffset;
			movementSpeedDamageModifier = 0f;
			speedBonusInt = 0;
			AttackCollisionData attackCollisionData = collisionData;
			MissionWeapon attackerWeapon;
			if (attackCollisionData.IsAlternativeAttack)
			{
				attackerWeapon = attackInformation.AttackerWeapon;
				WeaponComponentData currentUsageItem = attackerWeapon.CurrentUsageItem;
				baseMagnitude = MissionGameModels.Current.AgentApplyDamageModel.CalculateAlternativeAttackDamage(attackInformation, collisionData, currentUsageItem);
				baseMagnitude *= momentumRemaining;
				specialMagnitude = baseMagnitude;
				return;
			}
			attackCollisionData = collisionData;
			Vec3 weaponBlowDir = attackCollisionData.WeaponBlowDir;
			Vec2 vb = attackerVelocity - victimVelocity;
			float num = vb.Normalize();
			float num2 = Vec2.DotProduct(weaponBlowDir.AsVec2, vb);
			if (num2 > 0f)
			{
				num2 += 0.2f;
				num2 = MathF.Min(num2, 1f);
			}
			float num3 = num * num2;
			attackerWeapon = attackInformation.AttackerWeapon;
			if (attackerWeapon.IsEmpty)
			{
				attackCollisionData = collisionData;
				float progressEffect = MissionCombatMechanicsHelper.SpeedGraphFunction(attackCollisionData.AttackProgress, strikeType, attackDirection);
				baseMagnitude = MissionGameModels.Current.StrikeMagnitudeModel.CalculateStrikeMagnitudeForUnarmedAttack(attackInformation, collisionData, progressEffect, momentumRemaining);
				specialMagnitude = baseMagnitude;
				return;
			}
			float z = attackerAgentCurrentWeaponOffset.z;
			attackerWeapon = attackInformation.AttackerWeapon;
			WeaponComponentData currentUsageItem2 = attackerWeapon.CurrentUsageItem;
			float num4 = currentUsageItem2.GetRealWeaponLength() + z;
			attackCollisionData = collisionData;
			float impactPointAsPercent = MBMath.ClampFloat(attackCollisionData.CollisionDistanceOnWeapon, -0.2f, num4) / num4;
			if (attackerIsDoingPassiveAttack)
			{
				if (!attackInformation.DoesAttackerHaveMountAgent && !attackInformation.DoesVictimHaveMountAgent && !attackInformation.IsVictimAgentMount)
				{
					baseMagnitude = 0f;
				}
				else
				{
					baseMagnitude = MissionGameModels.Current.StrikeMagnitudeModel.CalculateBaseBlowMagnitudeForPassiveUsage(attackInformation, collisionData, num3);
				}
				baseMagnitude = MissionGameModels.Current.AgentApplyDamageModel.CalculatePassiveAttackDamage(attackInformation, collisionData, baseMagnitude);
			}
			else
			{
				attackCollisionData = collisionData;
				float num5 = MissionCombatMechanicsHelper.SpeedGraphFunction(attackCollisionData.AttackProgress, strikeType, attackDirection);
				baseMagnitude = MissionCombatMechanicsHelper.CalculateBaseMeleeBlowMagnitude(attackInformation, collisionData, strikeType, num5, impactPointAsPercent, num3);
				if (baseMagnitude >= 0f && num5 > 0.7f)
				{
					float baseMagnitudeWithoutSpeedBonus = MissionCombatMechanicsHelper.CalculateBaseMeleeBlowMagnitude(attackInformation, collisionData, strikeType, num5, impactPointAsPercent, 0f);
					movementSpeedDamageModifier = MissionCombatMechanicsHelper.ComputeSpeedBonus(baseMagnitude, baseMagnitudeWithoutSpeedBonus);
					speedBonusInt = MathF.Round(100f * movementSpeedDamageModifier);
					speedBonusInt = MBMath.ClampInt(speedBonusInt, -1000, 1000);
				}
			}
			baseMagnitude *= momentumRemaining;
			float num6 = 1f;
			if (hitWithAnotherBone)
			{
				if (strikeType == StrikeType.Thrust)
				{
					num6 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.ThrustHitWithArmDamageMultiplier);
				}
				else
				{
					num6 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.SwingHitWithArmDamageMultiplier);
				}
			}
			else if (strikeType == StrikeType.Thrust)
			{
				attackCollisionData = collisionData;
				if (!attackCollisionData.ThrustTipHit)
				{
					attackCollisionData = collisionData;
					if (!attackCollisionData.AttackBlockedWithShield)
					{
						num6 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.NonTipThrustHitDamageMultiplier);
					}
				}
			}
			baseMagnitude *= num6;
			if (attackInformation.AttackerAgent != null)
			{
				float weaponDamageMultiplier = MissionGameModels.Current.AgentStatCalculateModel.GetWeaponDamageMultiplier(attackInformation.AttackerAgent, currentUsageItem2);
				baseMagnitude *= weaponDamageMultiplier;
			}
			specialMagnitude = MissionCombatMechanicsHelper.ConvertBaseAttackMagnitude(currentUsageItem2, strikeType, baseMagnitude);
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x0007C4F4 File Offset: 0x0007A6F4
		private static void ComputeBlowMagnitudeFromHorseCharge(in AttackInformation attackInformation, in AttackCollisionData acd, Vec2 attackerAgentVelocity, Vec2 victimAgentVelocity, out float baseMagnitude, out float specialMagnitude)
		{
			Vec2 attackerAgentMovementDirection = attackInformation.AttackerAgentMovementDirection;
			Vec2 v = attackerAgentMovementDirection * Vec2.DotProduct(victimAgentVelocity, attackerAgentMovementDirection);
			Vec2 vec = attackerAgentVelocity - v;
			AttackCollisionData attackCollisionData = acd;
			Vec3 collisionGlobalPosition = attackCollisionData.CollisionGlobalPosition;
			float num = MissionCombatMechanicsHelper.ChargeDamageDotProduct(attackInformation.VictimAgentPosition, attackerAgentMovementDirection, collisionGlobalPosition);
			float num2 = vec.Length * num;
			baseMagnitude = num2 * num2 * num * attackInformation.AttackerAgentMountChargeDamageProperty;
			specialMagnitude = baseMagnitude;
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x0007C564 File Offset: 0x0007A764
		private static void ComputeBlowMagnitudeMissile(in AttackInformation attackInformation, in AttackCollisionData collisionData, float momentumRemaining, in Vec2 victimVelocity, out float baseMagnitude, out float specialMagnitude)
		{
			float length;
			if (!attackInformation.IsVictimAgentNull)
			{
				Vec2 vec = victimVelocity;
				Vec3 v = vec.ToVec3(0f);
				AttackCollisionData attackCollisionData = collisionData;
				length = (v - attackCollisionData.MissileVelocity).Length;
			}
			else
			{
				AttackCollisionData attackCollisionData = collisionData;
				length = attackCollisionData.MissileVelocity.Length;
			}
			baseMagnitude = MissionGameModels.Current.StrikeMagnitudeModel.CalculateStrikeMagnitudeForMissile(attackInformation, collisionData, attackInformation.AttackerWeapon, length);
			baseMagnitude *= momentumRemaining;
			if (attackInformation.AttackerAgent != null)
			{
				AgentStatCalculateModel agentStatCalculateModel = MissionGameModels.Current.AgentStatCalculateModel;
				Agent attackerAgent = attackInformation.AttackerAgent;
				MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
				float weaponDamageMultiplier = agentStatCalculateModel.GetWeaponDamageMultiplier(attackerAgent, attackerWeapon.CurrentUsageItem);
				baseMagnitude *= weaponDamageMultiplier;
			}
			specialMagnitude = baseMagnitude;
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x0007C624 File Offset: 0x0007A824
		private static void ComputeBlowMagnitudeFromFall(in AttackInformation attackInformation, in AttackCollisionData acd, out float baseMagnitude, out float specialMagnitude)
		{
			float victimAgentScale = attackInformation.VictimAgentScale;
			float num = attackInformation.VictimAgentWeight * victimAgentScale * victimAgentScale;
			float num2 = MathF.Sqrt(1f + attackInformation.VictimAgentTotalEncumbrance / num);
			AttackCollisionData attackCollisionData = acd;
			float num3 = -attackCollisionData.VictimAgentCurVelocity.z;
			if (attackInformation.DoesVictimHaveMountAgent)
			{
				float managedParameter = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.FallSpeedReductionMultiplierForRiderDamage);
				num3 *= managedParameter;
			}
			float num4;
			if (attackInformation.IsVictimAgentHuman)
			{
				num4 = 1f;
			}
			else
			{
				num4 = 1.41f;
			}
			float managedParameter2 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.FallDamageMultiplier);
			float managedParameter3 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.FallDamageAbsorption);
			baseMagnitude = (num3 * num3 * managedParameter2 - managedParameter3) * num2 * num4;
			if (baseMagnitude < 3f)
			{
				baseMagnitude = 0f;
			}
			else if (baseMagnitude > 499.9f)
			{
				baseMagnitude = 499.9f;
			}
			specialMagnitude = baseMagnitude;
		}

		// Token: 0x04000D7F RID: 3455
		private const float SpeedBonusFactorForSwing = 0.7f;

		// Token: 0x04000D80 RID: 3456
		private const float SpeedBonusFactorForThrust = 0.5f;

		// Token: 0x04000D81 RID: 3457
		public static MeleeCollisionReaction? NextBlowCollisionReactionOverride;
	}
}
