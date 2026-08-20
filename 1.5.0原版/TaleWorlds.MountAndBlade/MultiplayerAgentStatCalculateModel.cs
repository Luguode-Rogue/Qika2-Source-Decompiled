using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000204 RID: 516
	public class MultiplayerAgentStatCalculateModel : AgentStatCalculateModel
	{
		// Token: 0x06001E2F RID: 7727 RVA: 0x00067737 File Offset: 0x00065937
		public override float GetDifficultyModifier()
		{
			return 1f;
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x0006773E File Offset: 0x0006593E
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			return agent.CheckSkillForMounting(targetMount);
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x00067747 File Offset: 0x00065947
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			agentDrivenProperties.ArmorEncumbrance = spawnEquipment.GetTotalWeightOfArmor(agent.IsHuman);
			if (!agent.IsHuman)
			{
				MultiplayerAgentStatCalculateModel.InitializeHorseAgentStats(agent, spawnEquipment, agentDrivenProperties);
			}
			else
			{
				agentDrivenProperties = this.InitializeHumanAgentStats(agent, agentDrivenProperties, agentBuildData);
			}
			agentDrivenProperties.OffhandWeaponDefendSpeedMultiplier = 1f;
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x00067784 File Offset: 0x00065984
		private AgentDrivenProperties InitializeHumanAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			MultiplayerClassDivisions.MPHeroClass mpheroClassForCharacter = MultiplayerClassDivisions.GetMPHeroClassForCharacter(agent.Character);
			if (mpheroClassForCharacter != null)
			{
				this.FillAgentStatsFromData(ref agentDrivenProperties, agent, mpheroClassForCharacter, (agentBuildData != null) ? agentBuildData.AgentMissionPeer : null, (agentBuildData != null) ? agentBuildData.OwningAgentMissionPeer : null);
				agentDrivenProperties.SetStat(DrivenProperty.UseRealisticBlocking, MultiplayerOptions.OptionType.UseRealisticBlocking.GetBoolValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) ? 1f : 0f);
			}
			if (mpheroClassForCharacter != null)
			{
				agent.BaseHealthLimit = (float)mpheroClassForCharacter.Health;
			}
			else
			{
				agent.BaseHealthLimit = 100f;
			}
			agent.HealthLimit = agent.BaseHealthLimit;
			agent.Health = agent.HealthLimit;
			return agentDrivenProperties;
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x00067818 File Offset: 0x00065A18
		private static void InitializeHorseAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties)
		{
			agentDrivenProperties.AiSpeciesIndex = agent.Monster.FamilyType;
			float num = 0.8f;
			EquipmentElement equipmentElement = spawnEquipment[EquipmentIndex.HorseHarness];
			agentDrivenProperties.AttributeRiding = num + ((equipmentElement.Item != null) ? 0.2f : 0f);
			float num2 = 0f;
			for (int i = 1; i < 12; i++)
			{
				equipmentElement = spawnEquipment[i];
				if (equipmentElement.Item != null)
				{
					float num3 = num2;
					equipmentElement = spawnEquipment[i];
					num2 = num3 + (float)equipmentElement.GetModifiedMountBodyArmor();
				}
			}
			agentDrivenProperties.ArmorTorso = num2;
			equipmentElement = spawnEquipment[EquipmentIndex.ArmorItemEndSlot];
			HorseComponent horseComponent = equipmentElement.Item.HorseComponent;
			EquipmentElement equipmentElement2 = spawnEquipment[EquipmentIndex.ArmorItemEndSlot];
			equipmentElement = spawnEquipment[EquipmentIndex.HorseHarness];
			agentDrivenProperties.MountChargeDamage = (float)equipmentElement2.GetModifiedMountCharge(equipmentElement) * 0.01f;
			agentDrivenProperties.MountDifficulty = (float)equipmentElement2.Item.Difficulty;
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x000678EF File Offset: 0x00065AEF
		public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return 1f;
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x000678F6 File Offset: 0x00065AF6
		public override float GetEquipmentStealthBonus(Agent agent)
		{
			return 0f;
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000678FD File Offset: 0x00065AFD
		public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return 1f;
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x00067904 File Offset: 0x00065B04
		public override float GetKnockBackResistance(Agent agent)
		{
			return agent.Character.KnockbackResistance;
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x00067914 File Offset: 0x00065B14
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = StrikeType.Invalid)
		{
			float num = agent.Character.KnockdownResistance;
			if (agent.HasMount)
			{
				num += 0.1f;
			}
			else if (strikeType == StrikeType.Thrust)
			{
				num += 0.25f;
			}
			return num;
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x0006794C File Offset: 0x00065B4C
		public override float GetDismountResistance(Agent agent)
		{
			return agent.Character.DismountResistance;
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x0006795C File Offset: 0x00065B5C
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			float b = 0f;
			if (weapon != null && weapon.IsRangedWeapon)
			{
				float num;
				if (weapon.RelevantSkill == DefaultSkills.Throwing && weapon.WeaponClass == WeaponClass.Sling)
				{
					num = MathF.Max(1f - 0.007f * (float)weaponSkill, 0.2f);
				}
				else
				{
					num = 1f - 0.002f * (float)weaponSkill;
					if (weapon.WeaponClass == WeaponClass.ThrowingAxe)
					{
						num *= 2f;
					}
				}
				b = (100f - (float)weapon.Accuracy) * num * 0.001f;
			}
			else if (weapon != null && weapon.WeaponFlags.HasAllFlags(WeaponFlags.WideGrip))
			{
				b = 1f - (float)weaponSkill * 0.01f;
			}
			return MathF.Max(0f, b);
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x00067A18 File Offset: 0x00065C18
		public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration)
		{
			return baseBreatheHoldMaxDuration;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x00067A1B File Offset: 0x00065C1B
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			if (agent.IsHuman)
			{
				this.UpdateHumanAgentStats(agent, agentDrivenProperties);
				return;
			}
			if (agent.IsMount)
			{
				this.UpdateMountAgentStats(agent, agentDrivenProperties);
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x00067A40 File Offset: 0x00065C40
		private void UpdateMountAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			MPPerkObject.MPPerkHandler perkHandler = MPPerkObject.GetPerkHandler(agent.RiderAgent);
			EquipmentElement equipmentElement = agent.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot];
			EquipmentElement equipmentElement2 = agent.SpawnEquipment[EquipmentIndex.HorseHarness];
			agentDrivenProperties.MountManeuver = (float)equipmentElement.GetModifiedMountManeuver(equipmentElement2) * (1f + ((perkHandler != null) ? perkHandler.GetMountManeuver() : 0f));
			agentDrivenProperties.MountSpeed = (float)(equipmentElement.GetModifiedMountSpeed(equipmentElement2) + 1) * 0.22f * (1f + ((perkHandler != null) ? perkHandler.GetMountSpeed() : 0f));
			Agent riderAgent = agent.RiderAgent;
			int num = (riderAgent != null) ? riderAgent.Character.GetSkillValue(DefaultSkills.Riding) : 100;
			agentDrivenProperties.TopSpeedReachDuration = Game.Current.BasicModels.RidingModel.CalculateAcceleration(equipmentElement, equipmentElement2, num);
			agentDrivenProperties.MountSpeed *= 1f + (float)num * 0.0032f;
			agentDrivenProperties.MountManeuver *= 1f + (float)num * 0.0035f;
			float num2 = equipmentElement.Weight / 2f + (equipmentElement2.IsEmpty ? 0f : equipmentElement2.Weight);
			agentDrivenProperties.MountDashAccelerationMultiplier = ((num2 > 200f) ? ((num2 < 300f) ? (1f - (num2 - 200f) / 111f) : 0.1f) : 1f);
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x00067BA0 File Offset: 0x00065DA0
		public override int GetEffectiveSkillForWeapon(Agent agent, WeaponComponentData weapon)
		{
			int num = base.GetEffectiveSkillForWeapon(agent, weapon);
			if (num > 0 && weapon.IsRangedWeapon)
			{
				MPPerkObject.MPPerkHandler perkHandler = MPPerkObject.GetPerkHandler(agent);
				if (perkHandler != null)
				{
					num = MathF.Ceiling((float)num * (perkHandler.GetRangedAccuracy() + 1f));
				}
			}
			return num;
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x00067BE4 File Offset: 0x00065DE4
		private void UpdateHumanAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			MPPerkObject.MPPerkHandler perkHandler = MPPerkObject.GetPerkHandler(agent);
			BasicCharacterObject character = agent.Character;
			MissionEquipment equipment = agent.Equipment;
			float num = equipment.GetTotalWeightOfWeapons();
			num *= 1f + ((perkHandler != null) ? perkHandler.GetEncumbrance(true) : 0f);
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			EquipmentIndex offhandWieldedItemIndex = agent.GetOffhandWieldedItemIndex();
			if (primaryWieldedItemIndex != EquipmentIndex.None)
			{
				ItemObject item = equipment[primaryWieldedItemIndex].Item;
				WeaponComponent weaponComponent = item.WeaponComponent;
				if (weaponComponent != null)
				{
					float realWeaponLength = weaponComponent.PrimaryWeapon.GetRealWeaponLength();
					float num2 = ((weaponComponent.GetItemType() == ItemObject.ItemTypeEnum.Bow) ? 4f : 1.5f) * item.Weight * MathF.Sqrt(realWeaponLength);
					num2 *= 1f + ((perkHandler != null) ? perkHandler.GetEncumbrance(false) : 0f);
					num += num2;
				}
			}
			if (offhandWieldedItemIndex != EquipmentIndex.None)
			{
				ItemObject item2 = equipment[offhandWieldedItemIndex].Item;
				float num3 = 1.5f * item2.Weight;
				num3 *= 1f + ((perkHandler != null) ? perkHandler.GetEncumbrance(false) : 0f);
				num += num3;
			}
			agentDrivenProperties.WeaponExternalAccelerationAccuracyPenalty = 0f;
			agentDrivenProperties.WeaponsEncumbrance = num;
			EquipmentIndex primaryWieldedItemIndex2 = agent.GetPrimaryWieldedItemIndex();
			WeaponComponentData weaponComponentData = (primaryWieldedItemIndex2 != EquipmentIndex.None) ? equipment[primaryWieldedItemIndex2].CurrentUsageItem : null;
			ItemObject primaryItem = (primaryWieldedItemIndex2 != EquipmentIndex.None) ? equipment[primaryWieldedItemIndex2].Item : null;
			EquipmentIndex offhandWieldedItemIndex2 = agent.GetOffhandWieldedItemIndex();
			WeaponComponentData secondaryItem = (offhandWieldedItemIndex2 != EquipmentIndex.None) ? equipment[offhandWieldedItemIndex2].CurrentUsageItem : null;
			agentDrivenProperties.SwingSpeedMultiplier = 0.93f + 0.0007f * (float)this.GetSkillValueForItem(character, primaryItem);
			agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = agentDrivenProperties.SwingSpeedMultiplier;
			agentDrivenProperties.HandlingMultiplier = 1f;
			agentDrivenProperties.ShieldBashStunDurationMultiplier = 1f;
			agentDrivenProperties.KickStunDurationMultiplier = 1f;
			agentDrivenProperties.ReloadSpeed = 0.93f + 0.0007f * (float)this.GetSkillValueForItem(character, primaryItem);
			agentDrivenProperties.MissileSpeedMultiplier = 1f;
			agentDrivenProperties.ReloadMovementPenaltyFactor = 1f;
			agentDrivenProperties.DamageMultiplierBonus = 0f;
			base.SetAllWeaponInaccuracy(agent, agentDrivenProperties, (int)primaryWieldedItemIndex2, weaponComponentData);
			MultiplayerClassDivisions.MPHeroClass mpheroClassForCharacter = MultiplayerClassDivisions.GetMPHeroClassForCharacter(agent.Character);
			float num4 = mpheroClassForCharacter.IsTroopCharacter(agent.Character) ? mpheroClassForCharacter.TroopMovementSpeedMultiplier : mpheroClassForCharacter.HeroMovementSpeedMultiplier;
			agentDrivenProperties.MaxSpeedMultiplier = 1.05f * (num4 * (100f / (100f + num)));
			int skillValue = character.GetSkillValue(DefaultSkills.Riding);
			bool flag = false;
			bool flag2 = false;
			if (weaponComponentData != null)
			{
				WeaponComponentData weaponComponentData2 = weaponComponentData;
				int effectiveSkillForWeapon = this.GetEffectiveSkillForWeapon(agent, weaponComponentData2);
				if (perkHandler != null)
				{
					agentDrivenProperties.MissileSpeedMultiplier *= perkHandler.GetThrowingWeaponSpeed(weaponComponentData) + 1f;
				}
				if (weaponComponentData2.IsRangedWeapon)
				{
					int thrustSpeed = weaponComponentData2.ThrustSpeed;
					if (!agent.HasMount)
					{
						float num5 = MathF.Max(0f, 1f - (float)effectiveSkillForWeapon / 500f);
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = 0.125f * num5;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = 0.1f * num5;
					}
					else
					{
						float num6 = MathF.Max(0f, (1f - (float)effectiveSkillForWeapon / 500f) * (1f - (float)skillValue / 1800f));
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = 0.025f * num6;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = 0.06f * num6;
					}
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = MathF.Max(0f, agentDrivenProperties.WeaponMaxMovementAccuracyPenalty);
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = MathF.Max(0f, agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty);
					if (weaponComponentData2.RelevantSkill == DefaultSkills.Bow)
					{
						float num7 = ((float)thrustSpeed - 60f) / 75f;
						num7 = MBMath.ClampFloat(num7, 0f, 1f);
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 6f;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 4.5f / MBMath.Lerp(0.75f, 2f, num7, 1E-05f);
					}
					else if (weaponComponentData2.RelevantSkill == DefaultSkills.Throwing)
					{
						if (weaponComponentData2.WeaponClass == WeaponClass.Sling)
						{
							float num8 = ((float)thrustSpeed - 30f) / 90f;
							num8 = MBMath.ClampFloat(num8, 0f, 1f);
							agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 5f;
							agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 2.4f * MBMath.Lerp(2.4f, 1.2f, num8, 1E-05f);
						}
						else
						{
							float num9 = ((float)thrustSpeed - 85f) / 17f;
							num9 = MBMath.ClampFloat(num9, 0f, 1f);
							agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 0.5f;
							agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 1.5f * MBMath.Lerp(1.5f, 0.8f, num9, 1E-05f);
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
						flag = true;
						agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.3f + (95.75f - (float)thrustSpeed) * 0.005f;
						float num10 = ((float)thrustSpeed - 60f) / 75f;
						num10 = MBMath.ClampFloat(num10, 0f, 1f);
						agentDrivenProperties.WeaponUnsteadyBeginTime = 0.1f + (float)effectiveSkillForWeapon * 0.01f * MBMath.Lerp(1f, 2f, num10, 1E-05f);
						if (agent.IsAIControlled)
						{
							agentDrivenProperties.WeaponUnsteadyBeginTime *= 4f;
						}
						agentDrivenProperties.WeaponUnsteadyEndTime = 2f + agentDrivenProperties.WeaponUnsteadyBeginTime;
						agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
						goto IL_6FE;
					}
					case WeaponClass.Sling:
						agentDrivenProperties.WeaponBestAccuracyWaitTime = 2.6f + (89f - (float)thrustSpeed) * 0.12f;
						agentDrivenProperties.WeaponUnsteadyBeginTime = 3f + (float)effectiveSkillForWeapon * 0.064f;
						agentDrivenProperties.WeaponUnsteadyEndTime = 22f + agentDrivenProperties.WeaponUnsteadyBeginTime;
						agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.2f;
						goto IL_6FE;
					case WeaponClass.ThrowingAxe:
					case WeaponClass.ThrowingKnife:
					case WeaponClass.Javelin:
						agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.2f + (89f - (float)thrustSpeed) * 0.009f;
						agentDrivenProperties.WeaponUnsteadyBeginTime = 2.5f + (float)effectiveSkillForWeapon * 0.01f;
						agentDrivenProperties.WeaponUnsteadyEndTime = 10f + agentDrivenProperties.WeaponUnsteadyBeginTime;
						agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.025f;
						if (weaponComponentData2.WeaponClass == WeaponClass.ThrowingAxe)
						{
							agentDrivenProperties.WeaponInaccuracy *= 6.6f;
							goto IL_6FE;
						}
						goto IL_6FE;
					}
					agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.1f;
					agentDrivenProperties.WeaponUnsteadyBeginTime = 0f;
					agentDrivenProperties.WeaponUnsteadyEndTime = 0f;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
				}
				else if (weaponComponentData2.WeaponFlags.HasAllFlags(WeaponFlags.WideGrip))
				{
					flag2 = true;
					agentDrivenProperties.WeaponUnsteadyBeginTime = 1f + (float)effectiveSkillForWeapon * 0.005f;
					agentDrivenProperties.WeaponUnsteadyEndTime = 3f + (float)effectiveSkillForWeapon * 0.01f;
				}
			}
			IL_6FE:
			agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder = 0.3f;
			Agent mountAgent = agent.MountAgent;
			float num11 = (mountAgent != null) ? mountAgent.GetAgentDrivenPropertyValue(DrivenProperty.AttributeRiding) : 1f;
			agentDrivenProperties.AttributeRiding = (float)skillValue * num11;
			agentDrivenProperties.AttributeHorseArchery = MissionGameModels.Current.StrikeMagnitudeModel.CalculateHorseArcheryFactor(character);
			agentDrivenProperties.BipedalRangedReadySpeedMultiplier = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRangedReadySpeedMultiplier);
			agentDrivenProperties.BipedalRangedReloadSpeedMultiplier = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRangedReloadSpeedMultiplier);
			if (perkHandler != null)
			{
				for (int i = 64; i < 98; i++)
				{
					DrivenProperty drivenProperty = (DrivenProperty)i;
					if (((drivenProperty != DrivenProperty.WeaponUnsteadyBeginTime && drivenProperty != DrivenProperty.WeaponUnsteadyEndTime) || flag || flag2) && (drivenProperty != DrivenProperty.WeaponRotationalAccuracyPenaltyInRadians || flag))
					{
						float stat = agentDrivenProperties.GetStat(drivenProperty);
						agentDrivenProperties.SetStat(drivenProperty, stat + perkHandler.GetDrivenPropertyBonus(drivenProperty, stat));
					}
				}
			}
			if (agent.Character != null && agent.HasMount && weaponComponentData != null)
			{
				this.SetMountedWeaponPenaltiesOnAgent(agent, agentDrivenProperties, weaponComponentData);
			}
			base.SetAiRelatedProperties(agent, agentDrivenProperties, weaponComponentData, secondaryItem);
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000683E4 File Offset: 0x000665E4
		private void FillAgentStatsFromData(ref AgentDrivenProperties agentDrivenProperties, Agent agent, MultiplayerClassDivisions.MPHeroClass heroClass, MissionPeer missionPeer, MissionPeer owningMissionPeer)
		{
			MissionPeer missionPeer2 = missionPeer ?? owningMissionPeer;
			if (missionPeer2 != null)
			{
				MPPerkObject.MPOnSpawnPerkHandler onSpawnPerkHandler = MPPerkObject.GetOnSpawnPerkHandler(missionPeer2);
				bool isPlayer = missionPeer != null;
				for (int i = 0; i < 64; i++)
				{
					DrivenProperty drivenProperty = (DrivenProperty)i;
					float stat = agentDrivenProperties.GetStat(drivenProperty);
					if (drivenProperty == DrivenProperty.ArmorHead || drivenProperty == DrivenProperty.ArmorTorso || drivenProperty == DrivenProperty.ArmorLegs || drivenProperty == DrivenProperty.ArmorArms)
					{
						agentDrivenProperties.SetStat(drivenProperty, stat + (float)heroClass.ArmorValue + onSpawnPerkHandler.GetDrivenPropertyBonusOnSpawn(isPlayer, drivenProperty, stat));
					}
					else
					{
						agentDrivenProperties.SetStat(drivenProperty, stat + onSpawnPerkHandler.GetDrivenPropertyBonusOnSpawn(isPlayer, drivenProperty, stat));
					}
				}
			}
			float topSpeedReachDuration = heroClass.IsTroopCharacter(agent.Character) ? heroClass.TroopTopSpeedReachDuration : heroClass.HeroTopSpeedReachDuration;
			agentDrivenProperties.TopSpeedReachDuration = topSpeedReachDuration;
			float managedParameter = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalCombatSpeedMinMultiplier);
			float managedParameter2 = ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalCombatSpeedMaxMultiplier);
			float num = heroClass.IsTroopCharacter(agent.Character) ? heroClass.TroopCombatMovementSpeedMultiplier : heroClass.HeroCombatMovementSpeedMultiplier;
			agentDrivenProperties.CombatMaxSpeedMultiplier = managedParameter + (managedParameter2 - managedParameter) * num;
			agentDrivenProperties.CrouchedSpeedMultiplier = 1f;
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x000684F9 File Offset: 0x000666F9
		private int GetSkillValueForItem(BasicCharacterObject characterObject, ItemObject primaryItem)
		{
			return characterObject.GetSkillValue((primaryItem != null) ? primaryItem.RelevantSkill : DefaultSkills.Athletics);
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x00068514 File Offset: 0x00066714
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

		// Token: 0x06001E43 RID: 7747 RVA: 0x00068608 File Offset: 0x00066808
		public static float CalculateMaximumSpeedMultiplier(Agent agent)
		{
			MultiplayerClassDivisions.MPHeroClass mpheroClassForCharacter = MultiplayerClassDivisions.GetMPHeroClassForCharacter(agent.Character);
			if (!mpheroClassForCharacter.IsTroopCharacter(agent.Character))
			{
				return mpheroClassForCharacter.HeroMovementSpeedMultiplier;
			}
			return mpheroClassForCharacter.TroopMovementSpeedMultiplier;
		}
	}
}
