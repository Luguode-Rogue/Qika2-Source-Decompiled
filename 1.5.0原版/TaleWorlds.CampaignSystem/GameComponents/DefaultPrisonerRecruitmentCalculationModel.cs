using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200014B RID: 331
	public class DefaultPrisonerRecruitmentCalculationModel : PrisonerRecruitmentCalculationModel
	{
		// Token: 0x06001A3E RID: 6718 RVA: 0x00084310 File Offset: 0x00082510
		public override int GetConformityNeededToRecruitPrisoner(CharacterObject character)
		{
			return (character.Level + 6) * (character.Level + 6) - 10;
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x00084328 File Offset: 0x00082528
		public override ExplainedNumber GetConformityChangePerHour(PartyBase party, CharacterObject troopToBoost)
		{
			ExplainedNumber result = new ExplainedNumber(10f, false, null);
			if (party.LeaderHero != null)
			{
				result.Add((float)party.LeaderHero.GetSkillValue(DefaultSkills.Leadership) * 0.05f, null, null);
			}
			if (troopToBoost.Tier <= 3)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.FerventAttacker, party.MobileParty, false, ref result);
			}
			if (troopToBoost.Tier >= 4)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.StoutDefender, party.MobileParty, false, ref result);
			}
			if (troopToBoost.Occupation != Occupation.Bandit)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.LoyaltyAndHonor, party.MobileParty, false, ref result);
			}
			if (troopToBoost.IsInfantry)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.LeadByExample, party.MobileParty, true, ref result);
			}
			if (troopToBoost.IsRanged)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.TrustedCommander, party.MobileParty, true, ref result);
			}
			if (troopToBoost.Occupation == Occupation.Bandit)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Roguery.Promises, party.MobileParty, false, ref result);
			}
			return result;
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x0008441C File Offset: 0x0008261C
		public override float GetPrisonerRecruitmentMoraleEffect(PartyBase party, CharacterObject character, int num)
		{
			Hero hero = null;
			Hero hero2 = null;
			CultureObject culture = character.Culture;
			Hero leaderHero = party.LeaderHero;
			bool flag = culture == ((leaderHero != null) ? leaderHero.Culture : null) && party.MobileParty != null && party.MobileParty.HasPerk(DefaultPerks.Leadership.Presence, out hero, true);
			bool flag2 = character.Occupation == Occupation.Bandit && party.MobileParty != null && party.MobileParty.HasPerk(DefaultPerks.Roguery.TwoFaced, out hero2, true);
			if (flag || flag2)
			{
				return 0f;
			}
			float num2;
			if (character.Occupation == Occupation.Bandit)
			{
				num2 = -2f;
			}
			else
			{
				num2 = -1f;
			}
			float num3 = num2 * (float)num;
			if (party.LeaderHero != null)
			{
				float traitEffectBonus = TraitEffectHelper.GetTraitEffectBonus(party.LeaderHero, DefaultPersonalityTraitEffects.HonorRecruitPenaltyReductionEffect);
				if (traitEffectBonus != 0f)
				{
					num3 *= 1f + traitEffectBonus;
				}
			}
			return num3;
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x000844E8 File Offset: 0x000826E8
		public override bool IsPrisonerRecruitable(PartyBase party, CharacterObject character, out int conformityNeeded)
		{
			if (!character.IsRegular || character.Tier > Campaign.Current.Models.CharacterStatsModel.MaxCharacterTier || character.Tier < 2 || character.Culture.IsBandit)
			{
				conformityNeeded = 0;
				return false;
			}
			int elementXp = party.MobileParty.PrisonRoster.GetElementXp(character);
			conformityNeeded = this.GetConformityNeededToRecruitPrisoner(character);
			return elementXp >= conformityNeeded;
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x00084558 File Offset: 0x00082758
		public override bool ShouldPartyRecruitPrisoners(PartyBase party)
		{
			return party.IsMobile && party.PartySizeLimit > party.MobileParty.MemberRoster.TotalManCount && !party.MobileParty.IsWageLimitExceeded() && !party.MobileParty.IsPatrolParty && (party.MobileParty.Morale > 30f || DefaultPrisonerRecruitmentCalculationModel.ShouldRecruitDueToPresencePerk(party.MobileParty));
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x000845C0 File Offset: 0x000827C0
		public override int CalculateRecruitableNumber(PartyBase party, CharacterObject character)
		{
			if (character.IsHero || party.PrisonRoster.Count == 0 || party.PrisonRoster.TotalRegulars <= 0)
			{
				return 0;
			}
			int conformityNeededToRecruitPrisoner = Campaign.Current.Models.PrisonerRecruitmentCalculationModel.GetConformityNeededToRecruitPrisoner(character);
			int elementXp = party.PrisonRoster.GetElementXp(character);
			int elementNumber = party.PrisonRoster.GetElementNumber(character);
			return MathF.Min(elementXp / conformityNeededToRecruitPrisoner, elementNumber);
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x0008462C File Offset: 0x0008282C
		private static bool ShouldRecruitDueToPresencePerk(MobileParty mobileParty)
		{
			Hero hero = null;
			return mobileParty.HasPerk(DefaultPerks.Leadership.Presence, out hero, true);
		}

		// Token: 0x040008AF RID: 2223
		private const int AILordMinTierRequirementForRecruitPrisoners = 2;
	}
}
