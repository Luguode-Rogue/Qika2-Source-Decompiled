using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000107 RID: 263
	public class NavalAgentStatCalculateModel : AgentStatCalculateModel
	{
		// Token: 0x06001357 RID: 4951 RVA: 0x0008D4E0 File Offset: 0x0008B6E0
		public override float GetDifficultyModifier()
		{
			return base.BaseModel.GetDifficultyModifier();
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x0008D4ED File Offset: 0x0008B6ED
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			return base.BaseModel.CanAgentRideMount(agent, targetMount);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x0008D4FC File Offset: 0x0008B6FC
		public override void InitializeAgentStatsAfterDeploymentFinished(Agent agent)
		{
			base.BaseModel.InitializeAgentStatsAfterDeploymentFinished(agent);
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			AgentDrivenProperties agentDrivenProperties = agent.AgentDrivenProperties;
			if (missionBehavior != null)
			{
				object obj;
				if (agent == null)
				{
					obj = null;
				}
				else
				{
					IAgentOriginBase origin = agent.Origin;
					obj = ((origin != null) ? origin.BattleCombatant : null);
				}
				PartyBase partyBase = obj as PartyBase;
				MobileParty mobileParty = (partyBase != null && partyBase.IsMobile) ? partyBase.MobileParty : null;
				CharacterObject characterObject;
				if (mobileParty == null)
				{
					characterObject = null;
				}
				else
				{
					Army army = mobileParty.Army;
					if (army == null)
					{
						characterObject = null;
					}
					else
					{
						MobileParty leaderParty = army.LeaderParty;
						if (leaderParty == null)
						{
							characterObject = null;
						}
						else
						{
							Hero leaderHero = leaderParty.LeaderHero;
							characterObject = ((leaderHero != null) ? leaderHero.CharacterObject : null);
						}
					}
				}
				CharacterObject characterObject2 = characterObject;
				Ship ship = (partyBase != null && partyBase.Ships.Count > 0) ? ((partyBase != null) ? partyBase.FlagShip : null) : null;
				Figurehead figurehead = (ship != null) ? ship.Figurehead : null;
				bool flag = characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Shipmaster.Commodore) && ship != null && figurehead != null;
				if (flag)
				{
					this.ApplyFigureheadBonuses(agent, agentDrivenProperties, figurehead);
				}
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					Ship ship2 = missionShip.ShipOrigin as Ship;
					if ((!flag || ship2 != ship) && missionShip.GetIsAgentOnShip(agent, true))
					{
						Figurehead figurehead2 = (ship2 != null) ? ship2.Figurehead : null;
						if (figurehead2 != null)
						{
							this.ApplyFigureheadBonuses(agent, agentDrivenProperties, figurehead2);
						}
						agentDrivenProperties.MeleeWeaponDamageMultiplierBonus += missionShip.ShipOrigin.CrewMeleeDamageFactor;
						break;
					}
				}
			}
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x0008D68C File Offset: 0x0008B88C
		private void ApplyFigureheadBonuses(Agent agent, AgentDrivenProperties agentDrivenProperties, Figurehead figureHead)
		{
			float effectAmount = figureHead.EffectAmount;
			if (figureHead == DefaultFigureheads.Hawk || figureHead == DefaultFigureheads.Boar)
			{
				this._agentFigureHeadSpawnMap.Add(agent, figureHead);
				return;
			}
			if (figureHead == DefaultFigureheads.Raven)
			{
				agentDrivenProperties.ThrowingWeaponDamageMultiplierBonus += effectAmount;
				return;
			}
			if (figureHead == DefaultFigureheads.SaberToothTiger)
			{
				agentDrivenProperties.ArmorPenetrationMultiplierCrossbow += effectAmount;
				agentDrivenProperties.ArmorPenetrationMultiplierBow += effectAmount;
				return;
			}
			if (figureHead == DefaultFigureheads.Oxen)
			{
				agent.HealthLimit += effectAmount;
				agent.Health += effectAmount;
			}
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x0008D720 File Offset: 0x0008B920
		public override void InitializeMissionEquipmentAfterDeploymentFinished(Agent agent)
		{
			base.BaseModel.InitializeMissionEquipmentAfterDeploymentFinished(agent);
			if (Mission.Current.IsNavalBattle && agent.IsHuman)
			{
				CharacterObject characterObject = agent.Character as CharacterObject;
				BattleEnvironment currentBattleEnvironment = agent.CurrentBattleEnvironment;
				if (characterObject != null)
				{
					Formation formation = agent.Formation;
					object obj;
					if (formation == null)
					{
						obj = null;
					}
					else
					{
						Agent captain = formation.Captain;
						obj = ((captain != null) ? captain.Character : null);
					}
					CharacterObject characterObject2 = obj as CharacterObject;
					if (characterObject == characterObject2)
					{
						characterObject2 = null;
					}
					MissionEquipment equipment = agent.Equipment;
					for (int i = 0; i < 5; i++)
					{
						EquipmentIndex equipmentIndex = (EquipmentIndex)i;
						MissionWeapon missionWeapon = equipment[equipmentIndex];
						if (!missionWeapon.IsEmpty)
						{
							WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
							if (currentUsageItem != null && currentUsageItem.IsConsumable && currentUsageItem.RelevantSkill != null)
							{
								ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
								if (currentUsageItem.RelevantSkill == DefaultSkills.Throwing && characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Boatswain.WellStocked))
								{
									explainedNumber.Add(NavalPerks.Boatswain.WellStocked.SecondaryBonus, null, null);
								}
								int num = MathF.Round(explainedNumber.ResultNumber);
								ExplainedNumber explainedNumber2 = new ExplainedNumber((float)((int)missionWeapon.Amount + num), false, null);
								float value;
								if ((currentUsageItem.RelevantSkill == DefaultSkills.Bow || currentUsageItem.RelevantSkill == DefaultSkills.Crossbow || currentUsageItem.RelevantSkill == DefaultSkills.Throwing) && characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Boatswain.WellStocked, agent.CurrentBattleEnvironment, true, out value))
								{
									explainedNumber2.AddFactor(value, null);
								}
								if (characterObject2 != null && characterObject2.GetPerkValue(NavalPerks.Boatswain.ShipwrightsInsight))
								{
									explainedNumber2.AddFactor(NavalPerks.Boatswain.ShipwrightsInsight.SecondaryBonus, null);
								}
								int num2 = MathF.Round(explainedNumber2.ResultNumber);
								if (num2 != (int)missionWeapon.Amount)
								{
									equipment.SetAmountOfSlot(equipmentIndex, (short)num2, true);
								}
							}
						}
					}
				}
			}
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (missionBehavior != null)
			{
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					if (missionShip.GetIsAgentOnShip(agent, true) && !Mission.Current.IsNavalRaidBattle)
					{
						bool flag = MathF.Abs(missionShip.ShipOrigin.CrewShieldHitPointsFactor) > 1E-05f;
						bool flag2 = missionShip.ShipOrigin.AdditionalArcherQuivers != 0;
						bool flag3 = missionShip.ShipOrigin.AdditionalThrowingWeaponStack != 0;
						if (flag || flag2 || flag3)
						{
							for (EquipmentIndex equipmentIndex2 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex2 < EquipmentIndex.ExtraWeaponSlot; equipmentIndex2++)
							{
								if (!agent.Equipment[equipmentIndex2].IsEmpty)
								{
									WeaponComponentData weaponComponentDataForUsage = agent.Equipment[equipmentIndex2].GetWeaponComponentDataForUsage(0);
									if (weaponComponentDataForUsage.IsShield)
									{
										if (flag)
										{
											agent.Equipment.SetHitPointsOfSlot(equipmentIndex2, (short)((float)agent.Equipment[equipmentIndex2].ModifiedMaxHitPoints * (1f + missionShip.ShipOrigin.CrewShieldHitPointsFactor)), true);
											flag = false;
										}
									}
									else if (weaponComponentDataForUsage.IsConsumable)
									{
										if (weaponComponentDataForUsage.IsRangedWeapon)
										{
											if (flag3)
											{
												agent.Equipment.SetAmountOfSlot(equipmentIndex2, (short)((int)agent.Equipment[equipmentIndex2].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalThrowingWeaponStack)), true);
												agent.SetWeaponAmountInSlot(equipmentIndex2, agent.Equipment[equipmentIndex2].Amount, true);
												flag3 = false;
											}
										}
										else if (weaponComponentDataForUsage.IsAmmo && flag2)
										{
											agent.Equipment.SetAmountOfSlot(equipmentIndex2, (short)((int)agent.Equipment[equipmentIndex2].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalArcherQuivers)), true);
											agent.SetWeaponAmountInSlot(equipmentIndex2, agent.Equipment[equipmentIndex2].Amount, true);
											flag2 = false;
										}
									}
								}
							}
							break;
						}
						break;
					}
				}
			}
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x0008DB28 File Offset: 0x0008BD28
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			base.BaseModel.InitializeAgentStats(agent, spawnEquipment, agentDrivenProperties, agentBuildData);
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0008DB3A File Offset: 0x0008BD3A
		public override void InitializeMissionEquipment(Agent agent)
		{
			base.BaseModel.InitializeMissionEquipment(agent);
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0008DB48 File Offset: 0x0008BD48
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			base.BaseModel.UpdateAgentStats(agent, agentDrivenProperties);
			if (Mission.Current.IsNavalBattle && agent.IsHuman)
			{
				this.UpdateNavalHumanStats(agent, agentDrivenProperties);
				AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
				MissionShip missionShip = (component != null) ? component.SteppedShip : null;
				Ship ship = ((missionShip != null) ? missionShip.ShipOrigin : null) as Ship;
				Figurehead figurehead = (ship != null) ? ship.Figurehead : null;
				if (figurehead != null && figurehead == DefaultFigureheads.Siren)
				{
					BattleSideEnum side = agent.Team.Side;
					Team team = missionShip.Team;
					if (side != ((team != null) ? team.Side : BattleSideEnum.None))
					{
						agentDrivenProperties.DamageMultiplierBonus += figurehead.EffectAmount;
					}
				}
				Figurehead figurehead2;
				if (this._agentFigureHeadSpawnMap.TryGetValue(agent, out figurehead2))
				{
					float num = figurehead2.EffectAmount;
					if (figurehead2 == DefaultFigureheads.Hawk)
					{
						agentDrivenProperties.WeaponInaccuracy *= 1f - num;
						return;
					}
					if (figurehead2 == DefaultFigureheads.Boar)
					{
						num += 1f;
						agentDrivenProperties.ArmorHead *= num;
						agentDrivenProperties.ArmorTorso *= num;
						agentDrivenProperties.ArmorArms *= num;
						agentDrivenProperties.ArmorLegs *= num;
					}
				}
			}
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0008DC70 File Offset: 0x0008BE70
		private void UpdateNavalHumanStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(0.3f, false, null);
			ExplainedNumber explainedNumber2 = new ExplainedNumber(0.3f, false, null);
			ExplainedNumber explainedNumber3 = new ExplainedNumber(0.2f, false, null);
			ExplainedNumber explainedNumber4 = new ExplainedNumber(0.3f, false, null);
			ExplainedNumber explainedNumber5 = new ExplainedNumber(0.03f, false, null);
			ExplainedNumber explainedNumber6 = new ExplainedNumber(0.2f, false, null);
			ExplainedNumber explainedNumber7 = new ExplainedNumber(0.2f, false, null);
			explainedNumber.LimitMin(0f);
			explainedNumber2.LimitMin(0f);
			explainedNumber3.LimitMin(0f);
			explainedNumber4.LimitMin(0f);
			explainedNumber5.LimitMin(0f);
			explainedNumber6.LimitMin(0f);
			explainedNumber7.LimitMin(0f);
			BasicCharacterObject character = agent.Character;
			BattleEnvironment currentBattleEnvironment = agent.CurrentBattleEnvironment;
			CharacterObject characterObject = character as CharacterObject;
			if (agent.IsHero)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, NavalSkills.Mariner);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber, effectiveSkill);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber2, effectiveSkill);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber3, effectiveSkill);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber4, effectiveSkill);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber5, effectiveSkill);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber6, effectiveSkill);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber7, effectiveSkill);
			}
			else if (characterObject.IsMariner)
			{
				int skillLevel = MathF.Round(1f / MathF.Abs(NavalSkillEffects.NavalBattleCombatPenaltyNegation.Bonus));
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber, skillLevel);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber2, skillLevel);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber3, skillLevel);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber4, skillLevel);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber5, skillLevel);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber6, skillLevel);
				SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleCombatPenaltyNegation, ref explainedNumber7, skillLevel);
			}
			MissionEquipment equipment = agent.Equipment;
			Formation formation = agent.Formation;
			Agent agent2 = (formation != null) ? formation.Captain : null;
			CharacterObject captainCharacter = ((agent2 != null) ? agent2.Character : null) as CharacterObject;
			Formation formation2 = agent.Formation;
			if (((formation2 != null) ? formation2.Captain : null) == agent)
			{
				captainCharacter = null;
			}
			PerkHelper.AddPerkBonusForCharacter(NavalPerks.Shipmaster.WindRider, currentBattleEnvironment, characterObject, true, ref explainedNumber6);
			PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.WindRider, currentBattleEnvironment, captainCharacter, ref explainedNumber6);
			PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.RollingThunder, currentBattleEnvironment, characterObject, true, ref explainedNumber3);
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			WeaponComponentData weaponComponentData = (primaryWieldedItemIndex != EquipmentIndex.None) ? equipment[primaryWieldedItemIndex].CurrentUsageItem : null;
			if (weaponComponentData != null && weaponComponentData.IsRangedWeapon)
			{
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.RollingThunder, currentBattleEnvironment, characterObject, true, ref explainedNumber2);
				float num = 1f + explainedNumber2.ResultNumber;
				agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= num;
				agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= num;
				agentDrivenProperties.AiShooterErrorWoRangeUpdate += explainedNumber3.ResultNumber;
				agentDrivenProperties.WeaponInaccuracy *= 1f + explainedNumber4.ResultNumber;
				agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians *= 1f + explainedNumber.ResultNumber;
				agentDrivenProperties.WeaponExternalAccelerationAccuracyPenalty += explainedNumber5.ResultNumber;
			}
			agentDrivenProperties.MaxSpeedMultiplier *= 1f - explainedNumber6.ResultNumber;
			agentDrivenProperties.DamageMultiplierBonus -= explainedNumber7.ResultNumber;
			if (characterObject != null)
			{
				this.SetNavalPerksAndEffectsOnAgent(agent, characterObject, agentDrivenProperties, weaponComponentData);
			}
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0008DFD6 File Offset: 0x0008C1D6
		public override int GetEffectiveSkill(Agent agent, SkillObject skill)
		{
			return base.BaseModel.GetEffectiveSkill(agent, skill);
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0008DFE5 File Offset: 0x0008C1E5
		public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetWeaponDamageMultiplier(agent, weapon);
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0008DFF4 File Offset: 0x0008C1F4
		public override float GetEquipmentStealthBonus(Agent agent)
		{
			return base.BaseModel.GetEquipmentStealthBonus(agent);
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0008E002 File Offset: 0x0008C202
		public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetSneakAttackMultiplier(agent, weapon);
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0008E011 File Offset: 0x0008C211
		public override float GetKnockBackResistance(Agent agent)
		{
			return base.BaseModel.GetKnockBackResistance(agent);
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x0008E01F File Offset: 0x0008C21F
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = StrikeType.Invalid)
		{
			return base.BaseModel.GetKnockDownResistance(agent, strikeType);
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0008E02E File Offset: 0x0008C22E
		public override float GetDismountResistance(Agent agent)
		{
			return base.BaseModel.GetDismountResistance(agent);
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0008E03C File Offset: 0x0008C23C
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			return base.BaseModel.GetWeaponInaccuracy(agent, weapon, weaponSkill);
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0008E04C File Offset: 0x0008C24C
		public override float GetInteractionDistance(Agent agent)
		{
			return base.BaseModel.GetInteractionDistance(agent);
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0008E05A File Offset: 0x0008C25A
		public override float GetMaxCameraZoom(Agent agent)
		{
			return base.BaseModel.GetMaxCameraZoom(agent);
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0008E068 File Offset: 0x0008C268
		public override string GetMissionDebugInfoForAgent(Agent agent)
		{
			return base.BaseModel.GetMissionDebugInfoForAgent(agent);
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0008E076 File Offset: 0x0008C276
		public override float GetEffectiveMaxHealth(Agent agent)
		{
			return base.BaseModel.GetEffectiveMaxHealth(agent);
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0008E084 File Offset: 0x0008C284
		public override float GetEnvironmentSpeedFactor(Agent agent)
		{
			return base.BaseModel.GetEnvironmentSpeedFactor(agent);
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0008E094 File Offset: 0x0008C294
		public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration)
		{
			if (agent.IsHuman)
			{
				Formation formation = agent.Formation;
				Agent agent2 = (formation != null) ? formation.Captain : null;
				CharacterObject characterObject = ((agent2 != null) ? agent2.Character : null) as CharacterObject;
				CharacterObject characterObject2 = agent.Character as CharacterObject;
				float num = base.BaseModel.GetBreatheHoldMaxDuration(agent, baseBreatheHoldMaxDuration);
				if (characterObject2 == characterObject)
				{
					characterObject = null;
				}
				int effectiveSkill = this.GetEffectiveSkill(agent, NavalSkills.Mariner);
				ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
				if (agent.IsHero)
				{
					SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleUnderwaterBreathingDurationBonus, ref explainedNumber, effectiveSkill);
				}
				else if (characterObject2.IsMariner)
				{
					int skillLevel = MathF.Round(NavalSkillEffects.NavalBattleUnderwaterBreathingDurationBonus.LimitMax / NavalSkillEffects.NavalBattleUnderwaterBreathingDurationBonus.Bonus);
					SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.NavalBattleUnderwaterBreathingDurationBonus, ref explainedNumber, skillLevel);
				}
				num += explainedNumber.ResultNumber;
				if (agent.GetBaseArmorEffectivenessForBodyPart(BoneBodyPartType.Chest) > 10f)
				{
					num -= 10f;
				}
				ExplainedNumber explainedNumber2 = new ExplainedNumber(num, false, null);
				if (Mission.Current.IsNavalBattle && characterObject != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.OldSaltsTouch, agent.CurrentBattleEnvironment, characterObject, ref explainedNumber2);
				}
				return explainedNumber2.ResultNumber;
			}
			return 1E+09f;
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0008E1B0 File Offset: 0x0008C3B0
		private void SetNavalPerksAndEffectsOnAgent(Agent agent, CharacterObject agentCharacter, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
			BattleEnvironment currentBattleEnvironment = agent.CurrentBattleEnvironment;
			Formation formation = agent.Formation;
			object obj;
			if (formation == null)
			{
				obj = null;
			}
			else
			{
				Agent captain = formation.Captain;
				obj = ((captain != null) ? captain.Character : null);
			}
			CharacterObject characterObject = obj as CharacterObject;
			Formation formation2 = agent.Formation;
			if (((formation2 != null) ? formation2.Captain : null) == agent)
			{
				characterObject = null;
			}
			bool flag = equippedWeaponComponent != null && equippedWeaponComponent.IsMeleeWeapon;
			if (equippedWeaponComponent != null && flag)
			{
				ExplainedNumber explainedNumber = new ExplainedNumber(agentDrivenProperties.HandlingMultiplier, false, null);
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Mariner.PiratesProwess, currentBattleEnvironment, agentCharacter, true, ref explainedNumber);
				agentDrivenProperties.HandlingMultiplier = explainedNumber.ResultNumber;
			}
			float num = 0f;
			float num2 = 0f;
			bool flag2 = false;
			if (characterObject != null)
			{
				if (agentCharacter.Tier <= 3)
				{
					ExplainedNumber explainedNumber2 = new ExplainedNumber(0f, false, null);
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.SpecialArrows, agent.CurrentBattleEnvironment, characterObject, ref explainedNumber2);
					if (explainedNumber2.ResultNumber > 0f)
					{
						num += explainedNumber2.ResultNumber;
						flag2 = true;
					}
				}
				if (flag2)
				{
					float num3 = 1f + num2;
					agentDrivenProperties.ArmorHead = MathF.Max(0f, (agentDrivenProperties.ArmorHead + num) * num3);
					agentDrivenProperties.ArmorTorso = MathF.Max(0f, (agentDrivenProperties.ArmorTorso + num) * num3);
					agentDrivenProperties.ArmorArms = MathF.Max(0f, (agentDrivenProperties.ArmorArms + num) * num3);
					agentDrivenProperties.ArmorLegs = MathF.Max(0f, (agentDrivenProperties.ArmorLegs + num) * num3);
				}
			}
		}

		// Token: 0x04000B11 RID: 2833
		private Dictionary<Agent, Figurehead> _agentFigureHeadSpawnMap = new Dictionary<Agent, Figurehead>();
	}
}
