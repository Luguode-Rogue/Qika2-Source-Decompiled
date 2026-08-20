using System;
using MBHelpers;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001F6 RID: 502
	public class CustomBattleAgentStatCalculateModel : AgentStatCalculateModel
	{
		// Token: 0x06001DC5 RID: 7621 RVA: 0x00064F03 File Offset: 0x00063103
		public override float GetDifficultyModifier()
		{
			return 1f;
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x00064F0A File Offset: 0x0006310A
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			return agent.CheckSkillForMounting(targetMount);
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x00064F14 File Offset: 0x00063114
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			agentDrivenProperties.ArmorEncumbrance = spawnEquipment.GetTotalWeightOfArmor(agent.IsHuman);
			if (agent.IsHuman)
			{
				agentDrivenProperties.ArmorHead = spawnEquipment.GetHeadArmorSum();
				agentDrivenProperties.ArmorTorso = spawnEquipment.GetHumanBodyArmorSum();
				agentDrivenProperties.ArmorLegs = spawnEquipment.GetLegArmorSum();
				agentDrivenProperties.ArmorArms = spawnEquipment.GetArmArmorSum();
			}
			else
			{
				agentDrivenProperties.AiSpeciesIndex = (int)spawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item.Id.InternalValue;
				agentDrivenProperties.AttributeRiding = 0.8f + ((spawnEquipment[EquipmentIndex.HorseHarness].Item != null) ? 0.2f : 0f);
				float num = 0f;
				for (int i = 1; i < 12; i++)
				{
					if (spawnEquipment[i].Item != null)
					{
						num += (float)spawnEquipment[i].GetModifiedMountBodyArmor();
					}
				}
				agentDrivenProperties.ArmorTorso = num;
				ItemObject item = spawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
				if (item != null)
				{
					HorseComponent horseComponent = item.HorseComponent;
					EquipmentElement equipmentElement = spawnEquipment[EquipmentIndex.ArmorItemEndSlot];
					EquipmentElement equipmentElement2 = spawnEquipment[EquipmentIndex.HorseHarness];
					agentDrivenProperties.MountChargeDamage = (float)equipmentElement.GetModifiedMountCharge(equipmentElement2) * 0.01f;
					agentDrivenProperties.MountDifficulty = (float)equipmentElement.Item.Difficulty;
				}
			}
			agentDrivenProperties.OffhandWeaponDefendSpeedMultiplier = 1f;
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x00065064 File Offset: 0x00063264
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			if (agent.IsHuman)
			{
				this.UpdateHumanStats(agent, agentDrivenProperties);
				return;
			}
			this.UpdateHorseStats(agent, agentDrivenProperties);
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x00065080 File Offset: 0x00063280
		public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon)
		{
			float num = 1f;
			SkillObject skillObject = (weapon != null) ? weapon.RelevantSkill : null;
			if (skillObject != null)
			{
				int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, skillObject);
				if (skillObject == DefaultSkills.OneHanded)
				{
					num += (float)effectiveSkill * 0.0015f;
				}
				else if (skillObject == DefaultSkills.TwoHanded)
				{
					num += (float)effectiveSkill * 0.0016f;
				}
				else if (skillObject == DefaultSkills.Polearm)
				{
					num += (float)effectiveSkill * 0.0007f;
				}
				else if (skillObject == DefaultSkills.Bow)
				{
					num += (float)effectiveSkill * 0.0011f;
				}
				else if (skillObject == DefaultSkills.Throwing)
				{
					num += (float)effectiveSkill * 0.0006f;
				}
			}
			return Math.Max(0f, num);
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x00065127 File Offset: 0x00063327
		public override float GetEquipmentStealthBonus(Agent agent)
		{
			return 0f;
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x00065130 File Offset: 0x00063330
		public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon)
		{
			BasicCharacterObject character = agent.Character;
			float num = 1f;
			if (weapon != null && character != null)
			{
				int skillValue = character.GetSkillValue(DefaultSkills.Roguery);
				num += 0.5f + (float)skillValue * 0.002f;
				if (weapon.WeaponClass == WeaponClass.Dagger)
				{
					num *= 3f;
				}
				else if (weapon.WeaponClass == WeaponClass.ThrowingKnife)
				{
					num *= 2f;
				}
			}
			return Math.Max(0f, num);
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x000651A0 File Offset: 0x000633A0
		public override float GetKnockBackResistance(Agent agent)
		{
			if (agent.IsHuman)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
				float val = 0.15f + (float)effectiveSkill * 0.001f;
				return Math.Max(0f, val);
			}
			return float.MaxValue;
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x000651E4 File Offset: 0x000633E4
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = StrikeType.Invalid)
		{
			if (agent.IsHuman)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
				float num = 0.4f + (float)effectiveSkill * 0.001f;
				if (agent.HasMount)
				{
					num += 0.1f;
				}
				else if (strikeType == StrikeType.Thrust)
				{
					num += 0.15f;
				}
				return Math.Max(0f, num);
			}
			return float.MaxValue;
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x00065244 File Offset: 0x00063444
		public override float GetDismountResistance(Agent agent)
		{
			if (agent.IsHuman)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Riding);
				float val = 0.4f + (float)effectiveSkill * 0.001f;
				return Math.Max(0f, val);
			}
			return float.MaxValue;
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00065288 File Offset: 0x00063488
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			if (weapon == null || !weapon.IsRangedWeapon || weapon.RelevantSkill != DefaultSkills.Throwing || weapon.WeaponClass != WeaponClass.Sling)
			{
				return base.GetWeaponInaccuracy(agent, weapon, weaponSkill);
			}
			float num = MathF.Max(0.2f, 1f - 0.007f * (float)weaponSkill);
			return (100f - (float)weapon.Accuracy) * 0.001f * num;
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x000652F5 File Offset: 0x000634F5
		public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration)
		{
			return baseBreatheHoldMaxDuration;
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x000652F8 File Offset: 0x000634F8
		private int GetSkillValueForItem(Agent agent, ItemObject primaryItem)
		{
			return this.GetEffectiveSkill(agent, (primaryItem != null) ? primaryItem.RelevantSkill : DefaultSkills.Athletics);
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x00065314 File Offset: 0x00063514
		private void UpdateHumanStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			BasicCharacterObject character = agent.Character;
			MissionEquipment equipment = agent.Equipment;
			float num = equipment.GetTotalWeightOfWeapons();
			int weight = agent.Monster.Weight;
			float num2 = agentDrivenProperties.ArmorEncumbrance + num;
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			EquipmentIndex offhandWieldedItemIndex = agent.GetOffhandWieldedItemIndex();
			if (primaryWieldedItemIndex != EquipmentIndex.None)
			{
				ItemObject item = equipment[primaryWieldedItemIndex].Item;
				WeaponComponent weaponComponent = item.WeaponComponent;
				if (weaponComponent != null)
				{
					float realWeaponLength = weaponComponent.PrimaryWeapon.GetRealWeaponLength();
					num += 1.5f * item.Weight * MathF.Sqrt(realWeaponLength);
				}
			}
			if (offhandWieldedItemIndex != EquipmentIndex.None)
			{
				ItemObject item2 = equipment[offhandWieldedItemIndex].Item;
				num += 1.5f * item2.Weight;
			}
			agentDrivenProperties.WeaponExternalAccelerationAccuracyPenalty = 0f;
			agentDrivenProperties.WeaponsEncumbrance = num;
			WeaponComponentData weaponComponentData = (primaryWieldedItemIndex != EquipmentIndex.None) ? equipment[primaryWieldedItemIndex].CurrentUsageItem : null;
			ItemObject primaryItem = (primaryWieldedItemIndex != EquipmentIndex.None) ? equipment[primaryWieldedItemIndex].Item : null;
			WeaponComponentData secondaryItem = (offhandWieldedItemIndex != EquipmentIndex.None) ? equipment[offhandWieldedItemIndex].CurrentUsageItem : null;
			agentDrivenProperties.SwingSpeedMultiplier = 0.93f + 0.0007f * (float)this.GetSkillValueForItem(agent, primaryItem);
			agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = agentDrivenProperties.SwingSpeedMultiplier;
			agentDrivenProperties.HandlingMultiplier = 1f;
			agentDrivenProperties.ShieldBashStunDurationMultiplier = 1f;
			agentDrivenProperties.KickStunDurationMultiplier = 1f;
			agentDrivenProperties.ReloadSpeed = 0.93f + 0.0007f * (float)this.GetSkillValueForItem(agent, primaryItem);
			agentDrivenProperties.MissileSpeedMultiplier = 1f;
			agentDrivenProperties.ReloadMovementPenaltyFactor = 1f;
			agentDrivenProperties.DamageMultiplierBonus = 0f;
			base.SetAllWeaponInaccuracy(agent, agentDrivenProperties, (int)primaryWieldedItemIndex, weaponComponentData);
			int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
			int effectiveSkill2 = this.GetEffectiveSkill(agent, DefaultSkills.Riding);
			if (weaponComponentData != null)
			{
				WeaponComponentData weaponComponentData2 = weaponComponentData;
				int effectiveSkillForWeapon = this.GetEffectiveSkillForWeapon(agent, weaponComponentData2);
				if (weaponComponentData2.IsRangedWeapon)
				{
					int thrustSpeed = weaponComponentData2.ThrustSpeed;
					if (!agent.HasMount)
					{
						float num3 = MathF.Max(0f, 1f - (float)effectiveSkillForWeapon / 500f);
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = 0.125f * num3;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = 0.1f * num3;
					}
					else
					{
						float num4 = MathF.Max(0f, (1f - (float)effectiveSkillForWeapon / 500f) * (1f - (float)effectiveSkill2 / 1800f));
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = 0.025f * num4;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = 0.12f * num4;
					}
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = MathF.Max(0f, agentDrivenProperties.WeaponMaxMovementAccuracyPenalty);
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = MathF.Max(0f, agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty);
					if (weaponComponentData2.RelevantSkill == DefaultSkills.Bow)
					{
						float num5 = ((float)thrustSpeed - 45f) / 90f;
						num5 = MBMath.ClampFloat(num5, 0f, 1f);
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 6f;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 4.5f / MBMath.Lerp(0.75f, 2f, num5, 1E-05f);
					}
					else if (weaponComponentData2.RelevantSkill == DefaultSkills.Throwing)
					{
						if (weaponComponentData2.WeaponClass == WeaponClass.Sling)
						{
							float num6 = ((float)thrustSpeed - 30f) / 90f;
							num6 = MBMath.ClampFloat(num6, 0f, 1f);
							agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 5f;
							agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 2.4f * MBMath.Lerp(2.4f, 1.2f, num6, 1E-05f);
						}
						else
						{
							float num7 = ((float)thrustSpeed - 91f) / 14f;
							num7 = MBMath.ClampFloat(num7, 0f, 1f);
							agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 0.5f;
							agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 1.5f * MBMath.Lerp(1.5f, 0.8f, num7, 1E-05f);
						}
					}
					else if (weaponComponentData2.RelevantSkill == DefaultSkills.Crossbow)
					{
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 2.5f;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 1.2f;
					}
					switch (weaponComponentData2.WeaponClass)
					{
					case WeaponClass.Bow:
					{
						agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.3f + (95.75f - (float)thrustSpeed) * 0.005f;
						float num8 = ((float)thrustSpeed - 45f) / 90f;
						num8 = MBMath.ClampFloat(num8, 0f, 1f);
						agentDrivenProperties.WeaponUnsteadyBeginTime = 0.6f + (float)effectiveSkillForWeapon * 0.01f * MBMath.Lerp(2f, 4f, num8, 1E-05f);
						if (agent.IsAIControlled)
						{
							agentDrivenProperties.WeaponUnsteadyBeginTime *= 4f;
						}
						agentDrivenProperties.WeaponUnsteadyEndTime = 2f + agentDrivenProperties.WeaponUnsteadyBeginTime;
						agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
						goto IL_60C;
					}
					case WeaponClass.Sling:
						agentDrivenProperties.WeaponBestAccuracyWaitTime = 2.6f + (89f - (float)thrustSpeed) * 0.12f;
						agentDrivenProperties.WeaponUnsteadyBeginTime = 3f + (float)effectiveSkillForWeapon * 0.064f;
						agentDrivenProperties.WeaponUnsteadyEndTime = 22f + agentDrivenProperties.WeaponUnsteadyBeginTime;
						agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.2f;
						goto IL_60C;
					case WeaponClass.ThrowingAxe:
					case WeaponClass.ThrowingKnife:
					case WeaponClass.Javelin:
						agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.2f + (89f - (float)thrustSpeed) * 0.009f;
						agentDrivenProperties.WeaponUnsteadyBeginTime = 2.5f + (float)effectiveSkillForWeapon * 0.01f;
						agentDrivenProperties.WeaponUnsteadyEndTime = 10f + agentDrivenProperties.WeaponUnsteadyBeginTime;
						agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.025f;
						goto IL_60C;
					}
					agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.1f;
					agentDrivenProperties.WeaponUnsteadyBeginTime = 0f;
					agentDrivenProperties.WeaponUnsteadyEndTime = 0f;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
				}
				else if (weaponComponentData2.WeaponFlags.HasAllFlags(WeaponFlags.WideGrip))
				{
					agentDrivenProperties.WeaponUnsteadyBeginTime = 1f + (float)effectiveSkillForWeapon * 0.005f;
					agentDrivenProperties.WeaponUnsteadyEndTime = 3f + (float)effectiveSkillForWeapon * 0.01f;
				}
			}
			IL_60C:
			agentDrivenProperties.TopSpeedReachDuration = 2f / MathF.Max((200f + (float)effectiveSkill) / 300f * ((float)weight / ((float)weight + num2)), 0.3f);
			float num9 = 0.7f + 0.00070000015f * (float)effectiveSkill;
			float num10 = MathF.Max(0.2f * (1f - (float)effectiveSkill * 0.001f), 0f) * num2 / (float)weight;
			float num11 = MBMath.ClampFloat(num9 - num10, 0f, 0.91f);
			agentDrivenProperties.MaxSpeedMultiplier = this.GetEnvironmentSpeedFactor(agent) * num11;
			float managedParameter = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalCombatSpeedMinMultiplier);
			float managedParameter2 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalCombatSpeedMaxMultiplier);
			float amount = MathF.Min(num2 / (float)weight, 1f);
			agentDrivenProperties.CombatMaxSpeedMultiplier = MathF.Min(MBMath.Lerp(managedParameter2, managedParameter, amount, 1E-05f), 1f);
			int effectiveSkill3 = this.GetEffectiveSkill(agent, DefaultSkills.Roguery);
			agentDrivenProperties.CrouchedSpeedMultiplier = 1f + (float)effectiveSkill3 * 0.001f;
			agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder = 0.3f;
			Agent mountAgent = agent.MountAgent;
			float num12 = (mountAgent != null) ? mountAgent.GetAgentDrivenPropertyValue(DrivenProperty.AttributeRiding) : 1f;
			agentDrivenProperties.AttributeRiding = (float)effectiveSkill2 * num12;
			agentDrivenProperties.AttributeHorseArchery = MissionGameModels.Current.StrikeMagnitudeModel.CalculateHorseArcheryFactor(character);
			agentDrivenProperties.BipedalRangedReadySpeedMultiplier = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRangedReadySpeedMultiplier);
			agentDrivenProperties.BipedalRangedReloadSpeedMultiplier = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRangedReloadSpeedMultiplier);
			if (agent.Character != null)
			{
				if (agent.HasMount && weaponComponentData != null)
				{
					this.SetMountedWeaponPenaltiesOnAgent(agent, agentDrivenProperties, weaponComponentData);
				}
				this.SetBannerEffectsOnAgent(agent, agentDrivenProperties, weaponComponentData);
			}
			base.SetAiRelatedProperties(agent, agentDrivenProperties, weaponComponentData, secondaryItem);
			float num13 = 1f;
			if (!agent.Mission.Scene.IsAtmosphereIndoor)
			{
				float rainDensity = agent.Mission.Scene.GetRainDensity();
				float fog = agent.Mission.Scene.GetFog();
				if (rainDensity > 0f || fog > 0f)
				{
					num13 += MathF.Min(0.3f, rainDensity + fog);
				}
				if (!agent.Mission.Scene.IsDayTime)
				{
					num13 += 0.1f;
				}
			}
			agentDrivenProperties.AiShooterError *= num13;
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x00065B50 File Offset: 0x00063D50
		private void UpdateHorseStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			Equipment spawnEquipment = agent.SpawnEquipment;
			EquipmentElement equipmentElement = spawnEquipment[EquipmentIndex.ArmorItemEndSlot];
			EquipmentElement equipmentElement2 = spawnEquipment[EquipmentIndex.HorseHarness];
			ItemObject item = equipmentElement.Item;
			float num = (float)(equipmentElement.GetModifiedMountSpeed(equipmentElement2) + 1);
			int modifiedMountManeuver = equipmentElement.GetModifiedMountManeuver(equipmentElement2);
			int num2 = 0;
			float environmentSpeedFactor = this.GetEnvironmentSpeedFactor(agent);
			if (agent.RiderAgent != null)
			{
				num2 = this.GetEffectiveSkill(agent.RiderAgent, DefaultSkills.Riding);
				FactoredNumber factoredNumber = new FactoredNumber(num);
				FactoredNumber factoredNumber2 = new FactoredNumber((float)modifiedMountManeuver);
				factoredNumber.AddFactor((float)num2 * 0.001f);
				factoredNumber2.AddFactor((float)num2 * 0.0004f);
				Formation formation = agent.RiderAgent.Formation;
				BannerComponent activeBanner = MissionGameModels.Current.BattleBannerBearersModel.GetActiveBanner(formation);
				if (activeBanner != null)
				{
					BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedMountMovementSpeed, activeBanner, ref factoredNumber);
				}
				agentDrivenProperties.MountManeuver = factoredNumber2.ResultNumber;
				agentDrivenProperties.MountSpeed = environmentSpeedFactor * 0.22f * (1f + factoredNumber.ResultNumber);
			}
			else
			{
				agentDrivenProperties.MountManeuver = (float)modifiedMountManeuver;
				agentDrivenProperties.MountSpeed = environmentSpeedFactor * 0.22f * (1f + num);
			}
			float num3 = equipmentElement.Weight / 2f + (equipmentElement2.IsEmpty ? 0f : equipmentElement2.Weight);
			agentDrivenProperties.MountDashAccelerationMultiplier = ((num3 > 200f) ? ((num3 < 300f) ? (1f - (num3 - 200f) / 111f) : 0.1f) : 1f);
			agentDrivenProperties.TopSpeedReachDuration = Game.Current.BasicModels.RidingModel.CalculateAcceleration(equipmentElement, equipmentElement2, num2);
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x00065CEC File Offset: 0x00063EEC
		private void SetBannerEffectsOnAgent(Agent agent, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
			BannerComponent activeBanner = MissionGameModels.Current.BattleBannerBearersModel.GetActiveBanner(agent.Formation);
			if (activeBanner != null)
			{
				bool flag = equippedWeaponComponent != null && equippedWeaponComponent.IsRangedWeapon;
				FactoredNumber factoredNumber = new FactoredNumber(agentDrivenProperties.MaxSpeedMultiplier);
				FactoredNumber factoredNumber2 = new FactoredNumber(agentDrivenProperties.WeaponInaccuracy);
				if (flag && equippedWeaponComponent != null)
				{
					BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.DecreasedRangedAccuracyPenalty, activeBanner, ref factoredNumber2);
				}
				BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedTroopMovementSpeed, activeBanner, ref factoredNumber);
				agentDrivenProperties.MaxSpeedMultiplier = factoredNumber.ResultNumber;
				agentDrivenProperties.WeaponInaccuracy = factoredNumber2.ResultNumber;
			}
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00065D74 File Offset: 0x00063F74
		private void SetMountedWeaponPenaltiesOnAgent(Agent agent, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
			int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Riding);
			float num = 0.3f - (float)effectiveSkill * 0.003f;
			if (num > 0f)
			{
				float val = agentDrivenProperties.SwingSpeedMultiplier * (1f - num);
				float val2 = agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier * (1f - num);
				float val3 = agentDrivenProperties.ReloadSpeed * (1f - num);
				float val4 = agentDrivenProperties.WeaponBestAccuracyWaitTime * (1f + num);
				agentDrivenProperties.SwingSpeedMultiplier = Math.Max(0f, val);
				agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = Math.Max(0f, val2);
				agentDrivenProperties.ReloadSpeed = Math.Max(0f, val3);
				agentDrivenProperties.WeaponBestAccuracyWaitTime = Math.Max(0f, val4);
			}
			float num2 = 15f - (float)effectiveSkill * 0.15f;
			if (num2 > 0f)
			{
				float val5 = agentDrivenProperties.WeaponInaccuracy * (1f + num2);
				agentDrivenProperties.WeaponInaccuracy = Math.Max(0f, val5);
			}
		}
	}
}
