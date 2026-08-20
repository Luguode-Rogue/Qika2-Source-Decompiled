using System;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200015C RID: 348
	public class NavalCustomBattleAgentStatCalculateModel : AgentStatCalculateModel
	{
		// Token: 0x060016D0 RID: 5840 RVA: 0x0009C569 File Offset: 0x0009A769
		public override float GetDifficultyModifier()
		{
			return base.BaseModel.GetDifficultyModifier();
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x0009C576 File Offset: 0x0009A776
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			return base.BaseModel.CanAgentRideMount(agent, targetMount);
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x0009C588 File Offset: 0x0009A788
		public override void InitializeAgentStatsAfterDeploymentFinished(Agent agent)
		{
			base.BaseModel.InitializeAgentStatsAfterDeploymentFinished(agent);
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			AgentDrivenProperties agentDrivenProperties = agent.AgentDrivenProperties;
			if (missionBehavior != null)
			{
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					if (missionShip.GetIsAgentOnShip(agent, true))
					{
						agentDrivenProperties.MeleeWeaponDamageMultiplierBonus += missionShip.ShipOrigin.CrewMeleeDamageFactor;
						break;
					}
				}
			}
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x0009C61C File Offset: 0x0009A81C
		public override void InitializeMissionEquipmentAfterDeploymentFinished(Agent agent)
		{
			base.BaseModel.InitializeMissionEquipmentAfterDeploymentFinished(agent);
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (missionBehavior != null && !Mission.Current.IsNavalRaidBattle)
			{
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					if (missionShip.GetIsAgentOnShip(agent, true))
					{
						bool flag = MathF.Abs(missionShip.ShipOrigin.CrewShieldHitPointsFactor) > 1E-05f;
						bool flag2 = missionShip.ShipOrigin.AdditionalArcherQuivers != 0;
						bool flag3 = missionShip.ShipOrigin.AdditionalThrowingWeaponStack != 0;
						if (flag || flag2 || flag3)
						{
							for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.ExtraWeaponSlot; equipmentIndex++)
							{
								if (!agent.Equipment[equipmentIndex].IsEmpty)
								{
									WeaponComponentData weaponComponentDataForUsage = agent.Equipment[equipmentIndex].GetWeaponComponentDataForUsage(0);
									if (weaponComponentDataForUsage.IsShield)
									{
										if (flag)
										{
											agent.Equipment.SetHitPointsOfSlot(equipmentIndex, (short)((float)agent.Equipment[equipmentIndex].ModifiedMaxHitPoints * (1f + missionShip.ShipOrigin.CrewShieldHitPointsFactor)), true);
											flag = false;
										}
									}
									else if (weaponComponentDataForUsage.IsConsumable)
									{
										if (weaponComponentDataForUsage.IsRangedWeapon)
										{
											if (flag3)
											{
												agent.Equipment.SetAmountOfSlot(equipmentIndex, (short)((int)agent.Equipment[equipmentIndex].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalThrowingWeaponStack)), true);
												agent.SetWeaponAmountInSlot(equipmentIndex, agent.Equipment[equipmentIndex].Amount, true);
												flag3 = false;
											}
										}
										else if (weaponComponentDataForUsage.IsAmmo && flag2)
										{
											agent.Equipment.SetAmountOfSlot(equipmentIndex, (short)((int)agent.Equipment[equipmentIndex].ModifiedMaxAmount * (1 + missionShip.ShipOrigin.AdditionalArcherQuivers)), true);
											agent.SetWeaponAmountInSlot(equipmentIndex, agent.Equipment[equipmentIndex].Amount, true);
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

		// Token: 0x060016D4 RID: 5844 RVA: 0x0009C868 File Offset: 0x0009AA68
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			base.BaseModel.InitializeAgentStats(agent, spawnEquipment, agentDrivenProperties, agentBuildData);
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0009C87A File Offset: 0x0009AA7A
		public override void InitializeMissionEquipment(Agent agent)
		{
			base.BaseModel.InitializeMissionEquipment(agent);
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0009C888 File Offset: 0x0009AA88
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			base.BaseModel.UpdateAgentStats(agent, agentDrivenProperties);
			if (Mission.Current.IsNavalBattle && agent.IsHuman)
			{
				this.UpdateNavalHumanStats(agent, agentDrivenProperties);
			}
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x0009C8B4 File Offset: 0x0009AAB4
		private void UpdateNavalHumanStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			bool flag = this.GetEffectiveSkill(agent, NavalSkills.Mariner) >= 40;
			MissionEquipment equipment = agent.Equipment;
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			WeaponComponentData weaponComponentData = (primaryWieldedItemIndex != EquipmentIndex.None) ? equipment[primaryWieldedItemIndex].CurrentUsageItem : null;
			if (weaponComponentData != null && weaponComponentData.IsRangedWeapon && !flag)
			{
				float num = 1.3f;
				agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= num;
				agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= num;
				agentDrivenProperties.AiShooterErrorWoRangeUpdate += 0.2f;
				agentDrivenProperties.WeaponInaccuracy *= 1.3f;
				agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians *= 1.3f;
				agentDrivenProperties.WeaponExternalAccelerationAccuracyPenalty += 0.03f;
			}
			if (!flag)
			{
				agentDrivenProperties.MaxSpeedMultiplier *= 0.8f;
				agentDrivenProperties.DamageMultiplierBonus -= 0.2f;
			}
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x0009C99D File Offset: 0x0009AB9D
		public override int GetEffectiveSkill(Agent agent, SkillObject skill)
		{
			return base.BaseModel.GetEffectiveSkill(agent, skill);
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0009C9AC File Offset: 0x0009ABAC
		public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetWeaponDamageMultiplier(agent, weapon);
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0009C9BB File Offset: 0x0009ABBB
		public override float GetEquipmentStealthBonus(Agent agent)
		{
			return base.BaseModel.GetEquipmentStealthBonus(agent);
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0009C9C9 File Offset: 0x0009ABC9
		public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon)
		{
			return base.BaseModel.GetSneakAttackMultiplier(agent, weapon);
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0009C9D8 File Offset: 0x0009ABD8
		public override float GetKnockBackResistance(Agent agent)
		{
			return base.BaseModel.GetKnockBackResistance(agent);
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x0009C9E6 File Offset: 0x0009ABE6
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = StrikeType.Invalid)
		{
			return base.BaseModel.GetKnockDownResistance(agent, strikeType);
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x0009C9F5 File Offset: 0x0009ABF5
		public override float GetDismountResistance(Agent agent)
		{
			return base.BaseModel.GetDismountResistance(agent);
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0009CA03 File Offset: 0x0009AC03
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			return base.BaseModel.GetWeaponInaccuracy(agent, weapon, weaponSkill);
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x0009CA13 File Offset: 0x0009AC13
		public override float GetInteractionDistance(Agent agent)
		{
			return base.BaseModel.GetInteractionDistance(agent);
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x0009CA21 File Offset: 0x0009AC21
		public override float GetMaxCameraZoom(Agent agent)
		{
			return base.BaseModel.GetMaxCameraZoom(agent);
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x0009CA2F File Offset: 0x0009AC2F
		public override string GetMissionDebugInfoForAgent(Agent agent)
		{
			return base.BaseModel.GetMissionDebugInfoForAgent(agent);
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x0009CA3D File Offset: 0x0009AC3D
		public override float GetEffectiveMaxHealth(Agent agent)
		{
			return base.BaseModel.GetEffectiveMaxHealth(agent);
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x0009CA4B File Offset: 0x0009AC4B
		public override float GetEnvironmentSpeedFactor(Agent agent)
		{
			return base.BaseModel.GetEnvironmentSpeedFactor(agent);
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x0009CA5C File Offset: 0x0009AC5C
		public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration)
		{
			if (agent.IsHuman)
			{
				float num = base.BaseModel.GetBreatheHoldMaxDuration(agent, baseBreatheHoldMaxDuration);
				if (this.GetEffectiveSkill(agent, NavalSkills.Mariner) >= 40)
				{
					num += 20f;
				}
				return num;
			}
			return 1E+09f;
		}

		// Token: 0x04000BCA RID: 3018
		private const int MinMarinerSkillToConsiderAgentAsMariner = 40;
	}
}
