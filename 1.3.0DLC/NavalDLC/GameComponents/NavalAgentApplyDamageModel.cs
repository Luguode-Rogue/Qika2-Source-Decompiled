using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000106 RID: 262
	public class NavalAgentApplyDamageModel : AgentApplyDamageModel
	{
		// Token: 0x06001331 RID: 4913 RVA: 0x0008C8B9 File Offset: 0x0008AAB9
		private NavalShipsLogic GetNavalShipsLogic()
		{
			return Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0008C8C5 File Offset: 0x0008AAC5
		public override bool IsDamageIgnored(in AttackInformation attackInformation, in AttackCollisionData collisionData)
		{
			return base.BaseModel.IsDamageIgnored(attackInformation, collisionData);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0008C8D4 File Offset: 0x0008AAD4
		public override float ApplyDamageAmplifications(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			float baseNumber = base.BaseModel.ApplyDamageAmplifications(attackInformation, collisionData, baseDamage);
			bool isNavalBattle = Mission.Current.IsNavalBattle;
			Agent agent = attackInformation.IsAttackerAgentMount ? attackInformation.AttackerAgent.RiderAgent : attackInformation.AttackerAgent;
			CharacterObject characterObject = (attackInformation.IsAttackerAgentMount ? attackInformation.AttackerRiderAgentCharacter : attackInformation.AttackerAgentCharacter) as CharacterObject;
			CharacterObject captainCharacter = attackInformation.AttackerCaptainCharacter as CharacterObject;
			BattleEnvironment attackerBattleEnvironment = attackInformation.AttackerBattleEnvironment;
			Agent agent2 = attackInformation.IsVictimAgentMount ? attackInformation.AttackerAgent.RiderAgent : attackInformation.VictimAgent;
			bool isVictimAgentMount = attackInformation.IsVictimAgentMount;
			CharacterObject captainCharacter2 = attackInformation.VictimCaptainCharacter as CharacterObject;
			BattleEnvironment victimBattleEnvironment = attackInformation.VictimBattleEnvironment;
			AttackCollisionData attackCollisionData = collisionData;
			bool flag;
			if (!attackCollisionData.AttackBlockedWithShield)
			{
				attackCollisionData = collisionData;
				flag = attackCollisionData.CollidedWithShieldOnBack;
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
			WeaponComponentData currentUsageItem = attackerWeapon.CurrentUsageItem;
			if (characterObject != null)
			{
				if (currentUsageItem != null)
				{
					if (currentUsageItem.IsMeleeWeapon)
					{
						if (Mission.Current.IsNavalBattle)
						{
							if (currentUsageItem.RelevantSkill == DefaultSkills.OneHanded)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Shipmaster.TheCorsairsEdge, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							}
							if (currentUsageItem.WeaponClass == WeaponClass.OneHandedAxe || currentUsageItem.WeaponClass == WeaponClass.TwoHandedAxe)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.AxeOfTheNorthwind, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							}
							if (currentUsageItem.WeaponClass == WeaponClass.OneHandedSword || currentUsageItem.WeaponClass == WeaponClass.TwoHandedSword)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.SunnyDisposition, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							}
							if (currentUsageItem.WeaponClass == WeaponClass.TwoHandedAxe || currentUsageItem.WeaponClass == WeaponClass.TwoHandedMace || currentUsageItem.WeaponClass == WeaponClass.TwoHandedPolearm || currentUsageItem.WeaponClass == WeaponClass.TwoHandedSword)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.MightyBlows, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
							}
							if (currentUsageItem.IsMeleeWeapon)
							{
								PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.WarriorsMight, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
							}
						}
					}
					else if (currentUsageItem.IsConsumable)
					{
						if (currentUsageItem.RelevantSkill == DefaultSkills.Bow)
						{
							attackCollisionData = collisionData;
							if (attackCollisionData.CollisionBoneIndex != -1)
							{
								if (isNavalBattle)
								{
									PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.TheSkysFury, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
									goto IL_278;
								}
								goto IL_278;
							}
						}
						if (currentUsageItem.RelevantSkill == DefaultSkills.Crossbow)
						{
							attackCollisionData = collisionData;
							if (attackCollisionData.CollisionBoneIndex != -1)
							{
								if (isNavalBattle)
								{
									PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.TheSkysFury, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
									goto IL_278;
								}
								goto IL_278;
							}
						}
						if (currentUsageItem.RelevantSkill == DefaultSkills.Throwing && isNavalBattle)
						{
							PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.CrewOfSpears, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
							PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.WarriorsMight, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
						}
						IL_278:
						if (isNavalBattle && (currentUsageItem.RelevantSkill == DefaultSkills.Bow || currentUsageItem.RelevantSkill == DefaultSkills.Crossbow || currentUsageItem.RelevantSkill == DefaultSkills.Throwing))
						{
							if (flag2)
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.AccuracyTraining, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
							}
							if (!this.IsAgentCrewBoarded(agent2))
							{
								PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.SeaborneFortress, victimBattleEnvironment, captainCharacter2, ref explainedNumber);
							}
							PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.TheSkysFury, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
						}
					}
				}
				if ((currentUsageItem == null || currentUsageItem.IsMeleeWeapon) && Mission.Current.IsNavalBattle)
				{
					if (this.IsAgentOnEnemyShip(agent))
					{
						agent.Name == "Itsul Ironeye";
						PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.BoardingMaster, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
						PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.BoardingMaster, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
					}
					else if (this.IsAgentOnOwnShip(agent))
					{
						PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.HomeTurfAdvantage, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
						PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.HomeTurfAdvantage, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
					}
				}
				attackCollisionData = collisionData;
				if (attackCollisionData.IsAlternativeAttack)
				{
					PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.BruteForce, attackerBattleEnvironment, characterObject, true, ref explainedNumber);
				}
				if (flag2 && isNavalBattle)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.Forceful, attackerBattleEnvironment, captainCharacter, ref explainedNumber);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0008CC8A File Offset: 0x0008AE8A
		public override float ApplyDamageScaling(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			return base.BaseModel.ApplyDamageScaling(attackInformation, collisionData, baseDamage);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0008CC9C File Offset: 0x0008AE9C
		public override float ApplyDamageReductions(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			float baseNumber = base.BaseModel.ApplyDamageReductions(attackInformation, collisionData, baseDamage);
			bool isNavalBattle = Mission.Current.IsNavalBattle;
			bool isAttackerAgentMount = attackInformation.IsAttackerAgentMount;
			Agent agent = attackInformation.IsVictimAgentMount ? attackInformation.VictimAgent.RiderAgent : attackInformation.VictimAgent;
			Agent agent2 = attackInformation.IsAttackerAgentMount ? attackInformation.AttackerAgent.RiderAgent : attackInformation.AttackerAgent;
			CharacterObject characterObject = (attackInformation.IsVictimAgentMount ? attackInformation.VictimRiderAgentCharacter : attackInformation.VictimAgentCharacter) as CharacterObject;
			CharacterObject characterObject2 = attackInformation.VictimCaptainCharacter as CharacterObject;
			BattleEnvironment victimBattleEnvironment = attackInformation.VictimBattleEnvironment;
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
			WeaponComponentData currentUsageItem = attackerWeapon.CurrentUsageItem;
			if (characterObject != null && currentUsageItem != null)
			{
				if (currentUsageItem.IsConsumable)
				{
					if (isNavalBattle)
					{
						if (agent.CurrentlyUsedGameObject != null && agent.CurrentlyUsedGameObject.GetComponent<UserDamageCalculateComponent>() != null)
						{
							UserDamageCalculateComponent component = agent.CurrentlyUsedGameObject.GetComponent<UserDamageCalculateComponent>();
							component.ApplyPerkBonusForCharacter(NavalPerks.Shipmaster.TheHelmsmansShield, true, characterObject, BattleEnvironment.Naval, ref explainedNumber);
							if (agent == Agent.Main)
							{
								explainedNumber.AddFactor(component.DamageReductionFactor, null);
								if (currentUsageItem.WeaponClass == WeaponClass.BallistaBoulder && NavalStorylineData.GetNavalStorylineSetPieceBattleMissionType() == NavalStorylineData.NavalStorylineSetPieceBattleMissionTypes.Act3Quest4)
								{
									explainedNumber.AddFactor(-0.9f, null);
								}
							}
						}
						if (agent2 != null && agent2.IsAIControlled && (currentUsageItem.WeaponClass == WeaponClass.Bolt || currentUsageItem.WeaponClass == WeaponClass.Arrow))
						{
							explainedNumber.AddFactor(-0.15f, null);
						}
					}
				}
				else if (currentUsageItem.IsMeleeWeapon)
				{
					float num;
					if (Mission.Current.IsNavalBattle && this.IsAgentOnEnemyShip(agent))
					{
						PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.TerrorOfTheSeas, victimBattleEnvironment, characterObject2, ref explainedNumber);
					}
					else if (Mission.Current.IsNavalBattle && this.IsAgentOnOwnShip(agent) && characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Mariner.RallyingCry, victimBattleEnvironment, false, out num))
					{
						explainedNumber.AddFactor(NavalPerks.Mariner.RallyingCry.SecondaryBonus, null);
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0008CE86 File Offset: 0x0008B086
		public override float ApplyGeneralDamageModifiers(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			return base.BaseModel.ApplyGeneralDamageModifiers(attackInformation, collisionData, baseDamage);
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0008CE96 File Offset: 0x0008B096
		public override bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsage)
		{
			return base.BaseModel.DecideCrushedThrough(attackerAgent, defenderAgent, totalAttackEnergy, attackDirection, strikeType, defendItem, isPassiveUsage);
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0008CEB0 File Offset: 0x0008B0B0
		public override void DecideMissileWeaponFlags(Agent attackerAgent, in MissionWeapon missileWeapon, ref WeaponFlags missileWeaponFlags)
		{
			base.BaseModel.DecideMissileWeaponFlags(attackerAgent, missileWeapon, ref missileWeaponFlags);
			CharacterObject characterObject = ((attackerAgent != null) ? attackerAgent.Character : null) as CharacterObject;
			if (characterObject != null)
			{
				MissionWeapon missionWeapon = missileWeapon;
				if (missionWeapon.CurrentUsageItem.WeaponClass == WeaponClass.Javelin && Mission.Current.IsNavalBattle && characterObject.GetPerkValue(NavalPerks.Mariner.CrewOfSpears))
				{
					missileWeaponFlags |= WeaponFlags.CanPenetrateShield;
				}
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0008CF1B File Offset: 0x0008B11B
		public override bool CanWeaponIgnoreFriendlyFireChecks(WeaponComponentData weapon)
		{
			return base.BaseModel.CanWeaponIgnoreFriendlyFireChecks(weapon);
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0008CF29 File Offset: 0x0008B129
		public override bool CanWeaponDealSneakAttack(in AttackInformation attackInformation, WeaponComponentData weapon)
		{
			return base.BaseModel.CanWeaponDealSneakAttack(attackInformation, weapon);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0008CF38 File Offset: 0x0008B138
		public override bool CanWeaponDismount(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.CanWeaponDismount(attackerAgent, attackerWeapon, blow, collisionData);
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0008CF4A File Offset: 0x0008B14A
		public override void CalculateDefendedBlowStunMultipliers(Agent attackerAgent, Agent defenderAgent, CombatCollisionResult collisionResult, WeaponComponentData attackerWeapon, WeaponComponentData defenderWeapon, ref float attackerStunPeriod, ref float defenderStunPeriod)
		{
			base.BaseModel.CalculateDefendedBlowStunMultipliers(attackerAgent, defenderAgent, collisionResult, attackerWeapon, defenderWeapon, ref attackerStunPeriod, ref defenderStunPeriod);
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0008CF62 File Offset: 0x0008B162
		public override bool CanWeaponKnockback(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.CanWeaponKnockback(attackerAgent, attackerWeapon, blow, collisionData);
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0008CF74 File Offset: 0x0008B174
		public override bool CanWeaponKnockDown(Agent attackerAgent, Agent victimAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.CanWeaponKnockDown(attackerAgent, victimAgent, attackerWeapon, blow, collisionData);
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x0008CF88 File Offset: 0x0008B188
		public override float GetDismountPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.GetDismountPenetration(attackerAgent, attackerWeapon, blow, collisionData);
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0008CF9A File Offset: 0x0008B19A
		public override float GetKnockBackPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.GetKnockBackPenetration(attackerAgent, attackerWeapon, blow, collisionData);
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x0008CFAC File Offset: 0x0008B1AC
		public override float GetKnockDownPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			return base.BaseModel.GetKnockDownPenetration(attackerAgent, attackerWeapon, blow, collisionData);
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0008CFBE File Offset: 0x0008B1BE
		public override float GetHorseChargePenetration()
		{
			return base.BaseModel.GetHorseChargePenetration();
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0008CFCB File Offset: 0x0008B1CB
		public override float CalculateStaggerThresholdDamage(Agent defenderAgent, in Blow blow)
		{
			return base.BaseModel.CalculateStaggerThresholdDamage(defenderAgent, blow);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0008CFDA File Offset: 0x0008B1DA
		public override float CalculateAlternativeAttackDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, WeaponComponentData weapon)
		{
			return base.BaseModel.CalculateAlternativeAttackDamage(attackInformation, collisionData, weapon);
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x0008CFEA File Offset: 0x0008B1EA
		public override float CalculatePassiveAttackDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			return base.BaseModel.CalculatePassiveAttackDamage(attackInformation, collisionData, baseDamage);
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0008CFFA File Offset: 0x0008B1FA
		public override MeleeCollisionReaction DecidePassiveAttackCollisionReaction(Agent attacker, Agent defender, bool isFatalHit)
		{
			return base.BaseModel.DecidePassiveAttackCollisionReaction(attacker, defender, isFatalHit);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0008D00A File Offset: 0x0008B20A
		public override float CalculateShieldDamage(in AttackInformation attackInformation, float baseDamage)
		{
			return base.BaseModel.CalculateShieldDamage(attackInformation, baseDamage);
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0008D01C File Offset: 0x0008B21C
		public override float CalculateSailFireDamage(Agent agent, IShipOrigin shipOrigin, float baseDamage, bool damageFromShipMachine)
		{
			float baseNumber = base.BaseModel.CalculateSailFireDamage(agent, shipOrigin, baseDamage, damageFromShipMachine);
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			Formation formation = agent.Formation;
			Agent agent2 = (formation != null) ? formation.Captain : null;
			CharacterObject characterObject = ((agent2 != null) ? agent2.Character : null) as CharacterObject;
			BattleEnvironment battleEnvironment = (agent2 != null) ? agent2.CurrentBattleEnvironment : BattleEnvironment.None;
			if (characterObject != null)
			{
				PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.EnemyOfTheWood, battleEnvironment, characterObject, ref explainedNumber);
				if (!damageFromShipMachine)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.SpecialArrows, battleEnvironment, characterObject, ref explainedNumber);
				}
			}
			Figurehead figurehead = (shipOrigin as Ship).Figurehead;
			if (figurehead != null && figurehead == DefaultFigureheads.SeaSerpent)
			{
				explainedNumber.AddFactor(-figurehead.EffectAmount, null);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0008D0D0 File Offset: 0x0008B2D0
		public override float CalculateHullFireDamage(float baseFireDamage, IShipOrigin shipOrigin)
		{
			base.BaseModel.CalculateHullFireDamage(baseFireDamage, shipOrigin);
			ExplainedNumber explainedNumber = new ExplainedNumber(baseFireDamage, false, null);
			Figurehead figurehead = (shipOrigin as Ship).Figurehead;
			if (figurehead != null && figurehead == DefaultFigureheads.SeaSerpent)
			{
				explainedNumber.AddFactor(-figurehead.EffectAmount, null);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0008D122 File Offset: 0x0008B322
		public override float GetDamageMultiplierForBodyPart(BoneBodyPartType bodyPart, DamageTypes type, bool isHuman, bool isMissile)
		{
			return base.BaseModel.GetDamageMultiplierForBodyPart(bodyPart, type, isHuman, isMissile);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x0008D134 File Offset: 0x0008B334
		public override bool DecideAgentShrugOffBlow(Agent victimAgent, in AttackCollisionData collisionData, in Blow blow)
		{
			return base.BaseModel.DecideAgentShrugOffBlow(victimAgent, collisionData, blow);
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0008D144 File Offset: 0x0008B344
		public override bool DecideAgentDismountedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideAgentDismountedByBlow(attackerAgent, victimAgent, collisionData, attackerWeapon, blow);
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0008D158 File Offset: 0x0008B358
		public override bool DecideAgentKnockedBackByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideAgentKnockedBackByBlow(attackerAgent, victimAgent, collisionData, attackerWeapon, blow);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0008D16C File Offset: 0x0008B36C
		public override bool DecideAgentKnockedDownByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideAgentKnockedDownByBlow(attackerAgent, victimAgent, collisionData, attackerWeapon, blow);
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x0008D180 File Offset: 0x0008B380
		public override bool DecideMountRearedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			return base.BaseModel.DecideMountRearedByBlow(attackerAgent, victimAgent, collisionData, attackerWeapon, blow);
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x0008D194 File Offset: 0x0008B394
		public override void DecideWeaponCollisionReaction(in Blow registeredBlow, in AttackCollisionData collisionData, Agent attacker, Agent defender, in MissionWeapon attackerWeapon, bool isFatalHit, bool isShruggedOff, float momentumRemaining, out MeleeCollisionReaction colReaction)
		{
			base.BaseModel.DecideWeaponCollisionReaction(registeredBlow, collisionData, attacker, defender, attackerWeapon, isFatalHit, isShruggedOff, momentumRemaining, out colReaction);
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x0008D1BC File Offset: 0x0008B3BC
		public override bool ShouldMissilePassThroughAfterShieldBreak(Agent attackerAgent, WeaponComponentData attackerWeapon)
		{
			bool flag = base.BaseModel.ShouldMissilePassThroughAfterShieldBreak(attackerAgent, attackerWeapon);
			CharacterObject characterObject = (CharacterObject)attackerAgent.Character;
			return (characterObject != null && Mission.Current.IsNavalBattle && attackerWeapon != null && attackerWeapon.WeaponClass == WeaponClass.ThrowingAxe && characterObject.GetPerkValue(NavalPerks.Mariner.CrewOfSpears)) || flag;
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x0008D210 File Offset: 0x0008B410
		public override float CalculateRemainingMomentum(float originalMomentum, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough)
		{
			float num = base.BaseModel.CalculateRemainingMomentum(originalMomentum, b, collisionData, attacker, victim, attackerWeapon, isCrushThrough);
			CharacterObject characterObject = (CharacterObject)attacker.Character;
			BattleEnvironment currentBattleEnvironment = attacker.CurrentBattleEnvironment;
			AttackCollisionData attackCollisionData = collisionData;
			if (attackCollisionData.IsColliderAgent)
			{
				attackCollisionData = collisionData;
				if (!attackCollisionData.IsHorseCharge && (attacker == null || !attacker.IsDoingPassiveAttack) && !MissionCombatMechanicsHelper.HitWithAnotherBone(collisionData, attacker, attackerWeapon))
				{
					MissionWeapon missionWeapon = attackerWeapon;
					if (!missionWeapon.IsEmpty && b.StrikeType != StrikeType.Thrust)
					{
						missionWeapon = attackerWeapon;
						if (!missionWeapon.IsEmpty)
						{
							missionWeapon = attackerWeapon;
							if (missionWeapon.CurrentUsageItem.RelevantSkill == DefaultSkills.TwoHanded)
							{
								ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
								explainedNumber.LimitMin(0f);
								if ((float)b.InflictedDamage > 0f)
								{
									explainedNumber.Add(b.AbsorbedByArmor / (float)b.InflictedDamage, null, null);
									if (characterObject != null)
									{
										PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.MightyBlows, currentBattleEnvironment, characterObject, true, ref explainedNumber);
									}
								}
								num = originalMomentum - explainedNumber.ResultNumber;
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
			return num;
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x0008D354 File Offset: 0x0008B554
		private bool IsAgentOnEnemyShip(Agent agent)
		{
			foreach (MissionShip missionShip in this.GetNavalShipsLogic().AllShips)
			{
				if (missionShip.GameEntity != null && missionShip.Team != null && missionShip.GetIsAgentOnShip(agent, false) && agent.Team.IsEnemyOf(missionShip.Team))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x0008D3E0 File Offset: 0x0008B5E0
		private bool IsAgentOnOwnShip(Agent agent)
		{
			foreach (MissionShip missionShip in this.GetNavalShipsLogic().AllShips)
			{
				if (missionShip.GameEntity != null && missionShip.Team != null && missionShip.GetIsAgentOnShip(agent, false) && agent.Team.IsFriendOf(missionShip.Team))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x0008D46C File Offset: 0x0008B66C
		private bool IsAgentCrewBoarded(Agent agent)
		{
			NavalShipsLogic navalShipsLogic = this.GetNavalShipsLogic();
			bool result = false;
			foreach (MissionShip missionShip in navalShipsLogic.AllShips)
			{
				if (missionShip.GameEntity != null && missionShip.GetIsConnectedToEnemy())
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x04000B10 RID: 2832
		private const float SallyOutSiegeEngineDamageMultiplier = 4.5f;
	}
}
