using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001F4 RID: 500
	public abstract class AgentStatCalculateModel : MBGameModel<AgentStatCalculateModel>
	{
		// Token: 0x06001D82 RID: 7554
		public abstract void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData);

		// Token: 0x06001D83 RID: 7555 RVA: 0x00063EBE File Offset: 0x000620BE
		public virtual void InitializeMissionEquipment(Agent agent)
		{
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x00063EC0 File Offset: 0x000620C0
		public virtual void InitializeAgentStatsAfterDeploymentFinished(Agent agent)
		{
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x00063EC2 File Offset: 0x000620C2
		public virtual void InitializeMissionEquipmentAfterDeploymentFinished(Agent agent)
		{
		}

		// Token: 0x06001D86 RID: 7558
		public abstract void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties);

		// Token: 0x06001D87 RID: 7559
		public abstract float GetDifficultyModifier();

		// Token: 0x06001D88 RID: 7560
		public abstract bool CanAgentRideMount(Agent agent, Agent targetMount);

		// Token: 0x06001D89 RID: 7561 RVA: 0x00063EC4 File Offset: 0x000620C4
		public virtual bool HasHeavyArmor(Agent agent)
		{
			return agent.GetBaseArmorEffectivenessForBodyPart(BoneBodyPartType.Chest) >= 24f;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x00063ED7 File Offset: 0x000620D7
		public virtual float GetEffectiveArmorEncumbrance(Agent agent, Equipment equipment)
		{
			return equipment.GetTotalWeightOfArmor(agent.IsHuman);
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x00063EE5 File Offset: 0x000620E5
		public virtual float GetEffectiveMaxHealth(Agent agent)
		{
			return agent.BaseHealthLimit;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x00063EF0 File Offset: 0x000620F0
		public virtual float GetEnvironmentSpeedFactor(Agent agent)
		{
			Scene scene = agent.Mission.Scene;
			float num = 1f;
			if (!scene.IsAtmosphereIndoor)
			{
				if (scene.GetRainDensity() > 0f)
				{
					num *= 0.9f;
				}
				if (!agent.IsHuman && !scene.IsDayTime)
				{
					num *= 0.9f;
				}
			}
			return num;
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x00063F45 File Offset: 0x00062145
		public float CalculateAIAttackOnDecideMaxValue()
		{
			if (this.GetDifficultyModifier() <= 0.5f)
			{
				return 0.16f;
			}
			return 0.48f;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x00063F60 File Offset: 0x00062160
		public virtual float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			float a = 0f;
			if (weapon.IsRangedWeapon)
			{
				if (weapon.WeaponClass == WeaponClass.Sling)
				{
					a = (100f - (float)weapon.Accuracy) * (1f - 0.003f * (float)weaponSkill) * 0.001f;
				}
				else
				{
					a = (100f - (float)weapon.Accuracy) * (1f - 0.002f * (float)weaponSkill) * 0.001f;
				}
			}
			else if (weapon.WeaponFlags.HasAllFlags(WeaponFlags.WideGrip))
			{
				a = 1f - (float)weaponSkill * 0.01f;
			}
			return MathF.Max(a, 0f);
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x00063FF9 File Offset: 0x000621F9
		public virtual float GetDetachmentCostMultiplierOfAgent(Agent agent, IDetachment detachment)
		{
			if (agent.Banner != null)
			{
				return 10f;
			}
			return 1f;
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0006400E File Offset: 0x0006220E
		public virtual float GetInteractionDistance(Agent agent)
		{
			return 1.5f;
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x00064015 File Offset: 0x00062215
		public virtual float GetMaxCameraZoom(Agent agent)
		{
			return 1f;
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0006401C File Offset: 0x0006221C
		public virtual int GetEffectiveSkill(Agent agent, SkillObject skill)
		{
			return agent.Character.GetSkillValue(skill);
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0006402A File Offset: 0x0006222A
		public virtual int GetEffectiveSkillForWeapon(Agent agent, WeaponComponentData weapon)
		{
			return this.GetEffectiveSkill(agent, weapon.RelevantSkill);
		}

		// Token: 0x06001D94 RID: 7572
		public abstract float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon);

		// Token: 0x06001D95 RID: 7573
		public abstract float GetEquipmentStealthBonus(Agent agent);

		// Token: 0x06001D96 RID: 7574
		public abstract float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon);

		// Token: 0x06001D97 RID: 7575
		public abstract float GetKnockBackResistance(Agent agent);

		// Token: 0x06001D98 RID: 7576
		public abstract float GetKnockDownResistance(Agent agent, StrikeType strikeType = StrikeType.Invalid);

		// Token: 0x06001D99 RID: 7577
		public abstract float GetDismountResistance(Agent agent);

		// Token: 0x06001D9A RID: 7578
		public abstract float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration);

		// Token: 0x06001D9B RID: 7579 RVA: 0x00064039 File Offset: 0x00062239
		public virtual string GetMissionDebugInfoForAgent(Agent agent)
		{
			return "Debug info not supported in this model";
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x00064040 File Offset: 0x00062240
		public void ResetAILevelMultiplier()
		{
			this._AILevelMultiplier = 1f;
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x0006404D File Offset: 0x0006224D
		public void SetAILevelMultiplier(float multiplier)
		{
			this._AILevelMultiplier = multiplier;
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x00064058 File Offset: 0x00062258
		protected int GetMeleeSkill(Agent agent, WeaponComponentData equippedItem, WeaponComponentData secondaryItem)
		{
			SkillObject skill = DefaultSkills.Athletics;
			if (equippedItem != null)
			{
				SkillObject relevantSkill = equippedItem.RelevantSkill;
				if (relevantSkill == DefaultSkills.OneHanded || relevantSkill == DefaultSkills.Polearm)
				{
					skill = relevantSkill;
				}
				else if (relevantSkill == DefaultSkills.TwoHanded)
				{
					skill = ((secondaryItem == null) ? DefaultSkills.TwoHanded : DefaultSkills.OneHanded);
				}
				else
				{
					skill = DefaultSkills.OneHanded;
				}
			}
			return this.GetEffectiveSkill(agent, skill);
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x000640B4 File Offset: 0x000622B4
		protected float CalculateAILevel(Agent agent, int relevantSkillLevel)
		{
			float difficultyModifier = this.GetDifficultyModifier();
			return MBMath.ClampFloat((float)relevantSkillLevel / 300f * ((difficultyModifier <= 0f) ? 0.1f : ((difficultyModifier <= 0.5f) ? 0.32f : 0.96f)), 0f, 1f);
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x00064104 File Offset: 0x00062304
		protected void SetAiRelatedProperties(Agent agent, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedItem, WeaponComponentData secondaryItem)
		{
			int meleeSkill = this.GetMeleeSkill(agent, equippedItem, secondaryItem);
			SkillObject skill = (equippedItem == null) ? DefaultSkills.Athletics : equippedItem.RelevantSkill;
			int effectiveSkill = this.GetEffectiveSkill(agent, skill);
			agentDrivenProperties.AiShooterErrorWoRangeUpdate = 0f;
			float num = this.CalculateAILevel(agent, meleeSkill) * this._AILevelMultiplier;
			float num2 = this.CalculateAILevel(agent, effectiveSkill) * this._AILevelMultiplier;
			float num3 = num + agent.Defensiveness;
			float difficultyModifier = this.GetDifficultyModifier();
			agentDrivenProperties.AiRangedHorsebackMissileRange = 0.3f + 0.4f * num2;
			agentDrivenProperties.AiFacingMissileWatch = -0.96f + num * 0.06f;
			agentDrivenProperties.AiFlyingMissileCheckRadius = 8f - 6f * num;
			agentDrivenProperties.AiShootFreq = 0.3f + 0.7f * num2;
			agentDrivenProperties.AiWaitBeforeShootFactor = (agent.PropertyModifiers.resetAiWaitBeforeShootFactor ? 0f : (1f - 0.5f * num2));
			agentDrivenProperties.AIBlockOnDecideAbility = MBMath.Lerp(0.5f, 0.99f, MBMath.ClampFloat(MathF.Pow(num, 0.5f), 0f, 1f), 1E-05f);
			agentDrivenProperties.AIParryOnDecideAbility = MBMath.Lerp(0.5f, 0.95f, MBMath.ClampFloat(num, 0f, 1f), 1E-05f);
			agentDrivenProperties.AiTryChamberAttackOnDecide = (num - 0.15f) * 0.1f;
			agentDrivenProperties.AIAttackOnParryChance = 0.08f - 0.02f * agent.Defensiveness;
			agentDrivenProperties.AiAttackOnParryTiming = -0.2f + 0.3f * num;
			agentDrivenProperties.AIDecideOnAttackChance = 0.5f * agent.Defensiveness;
			agentDrivenProperties.AIParryOnAttackAbility = MBMath.ClampFloat(num, 0f, 1f);
			agentDrivenProperties.AiKick = -0.1f + ((num > 0.4f) ? 0.4f : num);
			agentDrivenProperties.AiAttackCalculationMaxTimeFactor = num;
			agentDrivenProperties.AiDecideOnAttackWhenReceiveHitTiming = -0.25f * (1f - num);
			agentDrivenProperties.AiDecideOnAttackContinueAction = -0.5f * (1f - num);
			agentDrivenProperties.AiDecideOnAttackingContinue = 0.1f * num;
			agentDrivenProperties.AIParryOnAttackingContinueAbility = MBMath.Lerp(0.5f, 0.95f, MBMath.ClampFloat(num, 0f, 1f), 1E-05f);
			agentDrivenProperties.AIDecideOnRealizeEnemyBlockingAttackAbility = MBMath.ClampFloat(MathF.Pow(num, 2.5f) - 0.1f, 0f, 1f);
			agentDrivenProperties.AIRealizeBlockingFromIncorrectSideAbility = MBMath.ClampFloat(MathF.Pow(num, 2.5f) - 0.01f, 0f, 1f);
			agentDrivenProperties.AiAttackingShieldDefenseChance = 0.2f + 0.3f * num;
			agentDrivenProperties.AiAttackingShieldDefenseTimer = -0.3f + 0.3f * num;
			agentDrivenProperties.AiRandomizedDefendDirectionChance = 1f - MathF.Pow(num, 3f);
			agentDrivenProperties.AiShooterError = 0.008f;
			agentDrivenProperties.AISetNoAttackTimerAfterBeingHitAbility = MBMath.Lerp(0.33f, 1f, num, 1E-05f);
			agentDrivenProperties.AISetNoAttackTimerAfterBeingParriedAbility = MBMath.Lerp(0.2f, 1f, num * num, 1E-05f);
			agentDrivenProperties.AISetNoDefendTimerAfterHittingAbility = MBMath.Lerp(0.1f, 0.99f, num * num, 1E-05f);
			agentDrivenProperties.AISetNoDefendTimerAfterParryingAbility = MBMath.Lerp(0.15f, 1f, num * num, 1E-05f);
			agentDrivenProperties.AIEstimateStunDurationPrecision = 1f - MBMath.Lerp(0.2f, 1f, num, 1E-05f);
			agentDrivenProperties.AIHoldingReadyMaxDuration = MBMath.Lerp(0.25f, 0f, MathF.Min(1f, num * 2f), 1E-05f);
			agentDrivenProperties.AIHoldingReadyVariationPercentage = num;
			agentDrivenProperties.AiRaiseShieldDelayTimeBase = -0.75f + 0.5f * num;
			agentDrivenProperties.AiUseShieldAgainstEnemyMissileProbability = 0.1f + num * 0.6f + num3 * 0.2f;
			agentDrivenProperties.AiCheckApplyMovementInterval = (2f - difficultyModifier) * (0.05f + 0.005f * (1.1f - num));
			agentDrivenProperties.AiCheckCalculateMovementInterval = ((agent.HasMount || agent.IsMount) ? 0.25f : ((2f - difficultyModifier) * 0.25f));
			agentDrivenProperties.AiCheckDecideSimpleBehaviorInterval = (2f - difficultyModifier) * (agent.GetAgentFlags().HasAnyFlag(AgentFlag.CanWieldWeapon) ? 1.5f : 0.2f);
			agentDrivenProperties.AiCheckDoSimpleBehaviorInterval = 2f - difficultyModifier;
			agentDrivenProperties.AiMovementDelayFactor = 4f / (3f + num2);
			agentDrivenProperties.AiParryDecisionChangeValue = 0.05f + 0.7f * num;
			agentDrivenProperties.AiDefendWithShieldDecisionChanceValue = MathF.Min(2f, 0.5f + num + 0.6f * num3);
			agentDrivenProperties.AiMoveEnemySideTimeValue = -2.5f + 0.5f * num;
			agentDrivenProperties.AiMinimumDistanceToContinueFactor = 2f + 0.3f * (3f - num);
			agentDrivenProperties.AiChargeHorsebackTargetDistFactor = 1.5f * (3f - num);
			agentDrivenProperties.AiWaitBeforeShootFactor = (agent.PropertyModifiers.resetAiWaitBeforeShootFactor ? 0f : (1f - 0.5f * num2));
			float num4 = 1f - num2;
			agentDrivenProperties.AiRangerLeadErrorMin = -num4 * 0.35f;
			agentDrivenProperties.AiRangerLeadErrorMax = num4 * 0.2f;
			agentDrivenProperties.AiRangerVerticalErrorMultiplier = num4 * 0.1f;
			agentDrivenProperties.AiRangerHorizontalErrorMultiplier = num4 * 0.034906585f;
			agentDrivenProperties.AIAttackOnDecideChance = MathF.Clamp(0.1f * this.CalculateAIAttackOnDecideMaxValue() * (3f - agent.Defensiveness), 0.05f, 1f);
			agentDrivenProperties.SetStat(DrivenProperty.UseRealisticBlocking, (agent.Controller != AgentControllerType.Player) ? 1f : 0f);
			agentDrivenProperties.AiWeaponFavorMultiplierMelee = 1f;
			agentDrivenProperties.AiWeaponFavorMultiplierRanged = 1f;
			agentDrivenProperties.AiWeaponFavorMultiplierPolearm = 1f;
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x0006469B File Offset: 0x0006289B
		protected void SetAllWeaponInaccuracy(Agent agent, AgentDrivenProperties agentDrivenProperties, int equippedIndex, WeaponComponentData equippedWeaponComponent)
		{
			if (equippedWeaponComponent != null)
			{
				agentDrivenProperties.WeaponInaccuracy = this.GetWeaponInaccuracy(agent, equippedWeaponComponent, this.GetEffectiveSkillForWeapon(agent, equippedWeaponComponent));
				return;
			}
			agentDrivenProperties.WeaponInaccuracy = 0f;
		}

		// Token: 0x04000A53 RID: 2643
		protected const float MaxHorizontalErrorRadian = 0.034906585f;

		// Token: 0x04000A54 RID: 2644
		private float _AILevelMultiplier = 1f;
	}
}
