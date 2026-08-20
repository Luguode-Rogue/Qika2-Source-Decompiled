using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000148 RID: 328
	public class NavalStrikeMagnitudeModel : StrikeMagnitudeCalculationModel
	{
		// Token: 0x060015D8 RID: 5592 RVA: 0x00099132 File Offset: 0x00097332
		public override float CalculateHorseArcheryFactor(BasicCharacterObject characterObject)
		{
			return base.BaseModel.CalculateHorseArcheryFactor(characterObject);
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x00099140 File Offset: 0x00097340
		public override float CalculateStrikeMagnitudeForMissile(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float missileSpeed)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForMissile(attackInformation, collisionData, weapon, missileSpeed);
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x00099152 File Offset: 0x00097352
		public override float CalculateStrikeMagnitudeForSwing(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float swingSpeed, float impactPointAsPercent, float extraLinearSpeed)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForSwing(attackInformation, collisionData, weapon, swingSpeed, impactPointAsPercent, extraLinearSpeed);
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x00099168 File Offset: 0x00097368
		public override float CalculateStrikeMagnitudeForUnarmedAttack(in AttackInformation attackInformation, in AttackCollisionData collisionData, float progressEffect, float momentumRemaining)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForUnarmedAttack(attackInformation, collisionData, progressEffect, momentumRemaining);
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x0009917A File Offset: 0x0009737A
		public override float CalculateStrikeMagnitudeForThrust(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float thrustWeaponSpeed, float extraLinearSpeed, bool isThrown = false)
		{
			return base.BaseModel.CalculateStrikeMagnitudeForThrust(attackInformation, collisionData, weapon, thrustWeaponSpeed, extraLinearSpeed, isThrown);
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00099190 File Offset: 0x00097390
		public override float CalculateBaseBlowMagnitudeForPassiveUsage(in AttackInformation attackInformation, in AttackCollisionData collisionData, float extraLinearSpeed)
		{
			return base.BaseModel.CalculateBaseBlowMagnitudeForPassiveUsage(attackInformation, collisionData, extraLinearSpeed);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x000991A0 File Offset: 0x000973A0
		public override float ComputeRawDamage(DamageTypes damageType, float magnitude, float armorEffectiveness, float absorbedDamageRatio)
		{
			return base.BaseModel.ComputeRawDamage(damageType, magnitude, armorEffectiveness, absorbedDamageRatio);
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x000991B2 File Offset: 0x000973B2
		public override float GetBluntDamageFactorByDamageType(DamageTypes damageType)
		{
			return base.BaseModel.GetBluntDamageFactorByDamageType(damageType);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x000991C0 File Offset: 0x000973C0
		public override float CalculateAdjustedArmorForBlow(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseArmor, BasicCharacterObject attackerCharacter, BasicCharacterObject attackerCaptainCharacter, BasicCharacterObject victimCharacter, BasicCharacterObject victimCaptainCharacter, WeaponComponentData weaponComponent)
		{
			bool flag = false;
			float num = base.BaseModel.CalculateAdjustedArmorForBlow(attackInformation, collisionData, baseArmor, attackerCharacter, attackerCaptainCharacter, victimCharacter, victimCaptainCharacter, weaponComponent);
			CharacterObject characterObject = attackerCharacter as CharacterObject;
			CharacterObject characterObject2 = attackerCaptainCharacter as CharacterObject;
			BattleEnvironment attackerBattleEnvironment = attackInformation.AttackerBattleEnvironment;
			if (attackerCharacter == characterObject2)
			{
				characterObject2 = null;
			}
			if (num > 0f && characterObject != null)
			{
				if (weaponComponent != null)
				{
					float num2;
					if (weaponComponent.RelevantSkill == DefaultSkills.Crossbow && characterObject.GetPerkValue(DefaultPerks.Crossbow.Piercer, attackInformation.AttackerBattleEnvironment, true, out num2) && baseArmor < num2)
					{
						flag = true;
					}
					else if (weaponComponent.WeaponClass == WeaponClass.SlingStone)
					{
						AttackCollisionData attackCollisionData = collisionData;
						float num3;
						if (attackCollisionData.VictimHitBodyPart == BoneBodyPartType.Head && characterObject.GetPerkValue(DefaultPerks.Throwing.SlingingCompetitions, attackInformation.AttackerBattleEnvironment, true, out num3))
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(baseArmor, false, null);
					PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.Vandal, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
					if (weaponComponent != null)
					{
						if (weaponComponent.RelevantSkill == DefaultSkills.OneHanded)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.ChinkInTheArmor, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
						}
						else if (weaponComponent.RelevantSkill == DefaultSkills.Bow)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.Bodkin, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.Bodkin, attackerBattleEnvironment, characterObject2, ref explainedNumber);
							}
						}
						else if (weaponComponent.RelevantSkill == DefaultSkills.Crossbow)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Puncture, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.Puncture, attackerBattleEnvironment, characterObject2, ref explainedNumber);
							}
						}
						else if (weaponComponent.RelevantSkill == DefaultSkills.Throwing)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.WeakSpot, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.WeakSpot, attackerBattleEnvironment, characterObject2, ref explainedNumber);
							}
						}
						if (weaponComponent.IsMeleeWeapon)
						{
							PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.ShatteringBlow, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.ShatteringBlow, attackerBattleEnvironment, characterObject2, ref explainedNumber);
							}
						}
						else if (weaponComponent.IsConsumable && weaponComponent.RelevantSkill != null)
						{
							PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.ShatteringVolley, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							if (characterObject2 != null)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.ShatteringVolley, attackerBattleEnvironment, characterObject2, ref explainedNumber);
							}
						}
					}
					float num4 = explainedNumber.ResultNumber - baseArmor;
					num = MathF.Max(0f, baseArmor - num4);
				}
			}
			return num;
		}
	}
}
