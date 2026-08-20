using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200010F RID: 271
	public class DefaultCombatXpModel : CombatXpModel
	{
		// Token: 0x060017E1 RID: 6113 RVA: 0x00070E58 File Offset: 0x0006F058
		public override SkillObject GetSkillForWeapon(WeaponComponentData weapon, bool isSiegeEngineHit)
		{
			SkillObject result = DefaultSkills.Athletics;
			if (isSiegeEngineHit)
			{
				result = DefaultSkills.Engineering;
			}
			else if (weapon != null)
			{
				result = weapon.RelevantSkill;
			}
			return result;
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x00070E84 File Offset: 0x0006F084
		public override ExplainedNumber GetXpFromHit(CharacterObject attackerTroop, CharacterObject captain, CharacterObject attackedTroop, PartyBase attackerParty, int damage, bool isFatal, CombatXpModel.MissionTypeEnum missionType)
		{
			int num = attackedTroop.MaxHitPoints();
			float leaderModifier = 0f;
			BattleSideEnum side = BattleSideEnum.Attacker;
			MapEvent.PowerCalculationContext context = MapEvent.PowerCalculationContext.PlainBattle;
			if (((attackerParty != null) ? attackerParty.MapEvent : null) != null)
			{
				leaderModifier = attackerParty.MapEventSide.LeaderSimulationModifier;
				side = attackerParty.Side;
				context = attackerParty.MapEvent.SimulationContext;
			}
			float troopPower = Campaign.Current.Models.MilitaryPowerModel.GetTroopPower(attackedTroop, side.GetOppositeSide(), context, leaderModifier);
			float num2 = Campaign.Current.Models.MilitaryPowerModel.GetTroopPower(attackerTroop, side, context, leaderModifier) + 0.5f;
			float num3 = troopPower + 0.5f;
			int num4 = MathF.Min(damage, num) + (isFatal ? num : 0);
			float num5 = 0.4f * num2 * num3 * (float)num4;
			num5 *= DefaultCombatXpModel.GetXpfMultiplierForMissionType(missionType);
			ExplainedNumber result = new ExplainedNumber(num5, false, null);
			if (attackerParty != null)
			{
				DefaultCombatXpModel.GetBattleXpBonusFromPerks(attackerParty, ref result, attackerTroop);
			}
			bool flag = attackerParty == null || !attackerParty.IsMobile || attackerParty.MobileParty.IsCurrentlyAtSea;
			if (captain != null && captain.IsHero && !flag)
			{
				BattleEnvironment battleEnvironment = (attackerParty != null && attackerParty.MobileParty != null) ? attackerParty.MobileParty.CurrentBattleEnvironment : BattleEnvironment.Any;
				PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Leadership.InspiringLeader, battleEnvironment, captain, ref result);
			}
			return result;
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x00070FC0 File Offset: 0x0006F1C0
		private static float GetXpfMultiplierForMissionType(CombatXpModel.MissionTypeEnum missionType)
		{
			float result;
			if (missionType == CombatXpModel.MissionTypeEnum.NoXp)
			{
				result = 0f;
			}
			else if (missionType == CombatXpModel.MissionTypeEnum.PracticeFight)
			{
				result = 0.0625f;
			}
			else if (missionType == CombatXpModel.MissionTypeEnum.Tournament)
			{
				result = 0.33f;
			}
			else if (missionType == CombatXpModel.MissionTypeEnum.SimulationBattle)
			{
				result = 0.9f;
			}
			else if (missionType == CombatXpModel.MissionTypeEnum.Battle)
			{
				result = 1f;
			}
			else
			{
				result = 1f;
			}
			return result;
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0007100F File Offset: 0x0006F20F
		public override float GetXpMultiplierFromShotDifficulty(float shotDifficulty)
		{
			if (shotDifficulty > 14.4f)
			{
				shotDifficulty = 14.4f;
			}
			return MBMath.Lerp(0f, 2f, (shotDifficulty - 1f) / 13.4f, 1E-05f);
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060017E5 RID: 6117 RVA: 0x00071041 File Offset: 0x0006F241
		public override float CaptainRadius
		{
			get
			{
				return 10f;
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x00071048 File Offset: 0x0006F248
		private static void GetBattleXpBonusFromPerks(PartyBase party, ref ExplainedNumber xpToGain, CharacterObject troop)
		{
			if (party.IsMobile && party.MobileParty.LeaderHero != null)
			{
				if (!troop.IsRanged)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.OneHanded.Trainer, party.MobileParty, false, ref xpToGain);
					PerkHelper.AddPerkBonusForParty(DefaultPerks.TwoHanded.BaptisedInBlood, party.MobileParty, false, ref xpToGain);
				}
				if (troop.HasThrowingWeapon())
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Throwing.Resourceful, party.MobileParty, false, ref xpToGain);
				}
				if (troop.IsInfantry)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.OneHanded.CorpsACorps, party.MobileParty, true, ref xpToGain);
				}
				PerkHelper.AddPerkBonusForParty(DefaultPerks.OneHanded.LeadByExample, party.MobileParty, true, ref xpToGain);
				if (troop.IsRanged)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Crossbow.MountedCrossbowman, party.MobileParty, false, ref xpToGain);
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Bow.BullsEye, party.MobileParty, true, ref xpToGain);
				}
				if (troop.Culture.IsBandit)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Roguery.NoRestForTheWicked, party.MobileParty, true, ref xpToGain);
				}
			}
			if (party.IsMobile && party.MobileParty.IsGarrison)
			{
				Settlement currentSettlement = party.MobileParty.CurrentSettlement;
				if (((currentSettlement != null) ? currentSettlement.Town.Governor : null) != null)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.TwoHanded.ProjectileDeflection, party.MobileParty.CurrentSettlement.Town, false, ref xpToGain);
					if (troop.IsMounted)
					{
						PerkHelper.AddPerkBonusForTown(DefaultPerks.Polearm.Guards, party.MobileParty.CurrentSettlement.Town, false, ref xpToGain);
					}
				}
			}
		}
	}
}
