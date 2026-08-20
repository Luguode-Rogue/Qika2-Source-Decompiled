using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000142 RID: 322
	public class DefaultPartyTrainingModel : PartyTrainingModel
	{
		// Token: 0x06001A07 RID: 6663 RVA: 0x00082581 File Offset: 0x00080781
		public override int GetXpReward(CharacterObject character)
		{
			int num = character.Level + 6;
			return num * num / 3;
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x00082590 File Offset: 0x00080790
		public override ExplainedNumber GetEffectiveDailyExperience(MobileParty mobileParty, TroopRosterElement troop)
		{
			ExplainedNumber result = default(ExplainedNumber);
			if (mobileParty.IsLordParty && !troop.Character.IsHero && (mobileParty.Army == null || mobileParty.Army.LeaderParty != MobileParty.MainParty) && mobileParty.MapEvent == null && (mobileParty.Party.Owner == null || mobileParty.Party.Owner.Clan != Clan.PlayerClan))
			{
				if (mobileParty.LeaderHero != null && mobileParty.LeaderHero == mobileParty.ActualClan.Leader)
				{
					result.Add(15f + (float)troop.Character.Tier * 3f, null, null);
				}
				else
				{
					result.Add(10f + (float)troop.Character.Tier * 2f, null, null);
				}
			}
			Hero hero = null;
			if (mobileParty.IsActive && mobileParty.HasPerk(DefaultPerks.Leadership.CombatTips, out hero, false))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Leadership.CombatTips), null, null);
			}
			Hero hero2 = null;
			if (mobileParty.IsActive && mobileParty.HasPerk(DefaultPerks.Leadership.RaiseTheMeek, out hero2, false) && troop.Character.Tier < 3)
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Leadership.RaiseTheMeek), null, null);
			}
			if (mobileParty.IsGarrison)
			{
				Settlement currentSettlement = mobileParty.CurrentSettlement;
				if (((currentSettlement != null) ? currentSettlement.Town.Governor : null) != null && mobileParty.CurrentSettlement.Town.Governor.GetPerkValue(DefaultPerks.Bow.BullsEye))
				{
					result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Bow.BullsEye), null, null);
				}
			}
			Hero hero3 = null;
			if (mobileParty.IsActive && mobileParty.HasPerk(DefaultPerks.Polearm.Drills, out hero3, true))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Polearm.Drills), null, null);
			}
			Hero hero4 = null;
			if (mobileParty.IsActive && troop.Character.IsInfantry && mobileParty.HasPerk(DefaultPerks.OneHanded.MilitaryTradition, out hero4, false))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.OneHanded.MilitaryTradition), null, null);
			}
			Hero hero5 = null;
			if (mobileParty.IsActive && mobileParty.IsMoving && !troop.Character.IsMounted && mobileParty.HasPerk(DefaultPerks.Athletics.WalkItOff, out hero5, true))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Athletics.WalkItOff), null, null);
			}
			Hero hero6 = null;
			if (mobileParty.IsActive && troop.Character.IsInfantry && mobileParty.HasPerk(DefaultPerks.Throwing.Saddlebags, out hero6, true))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Throwing.Saddlebags), null, null);
			}
			Hero hero7 = null;
			if (mobileParty.IsActive && !mobileParty.IsMoving && mobileParty.CurrentSettlement != null && !troop.Character.IsMounted && mobileParty.HasPerk(DefaultPerks.Athletics.AGoodDaysRest, out hero7, true))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Athletics.AGoodDaysRest), null, null);
			}
			Hero hero8 = null;
			if (mobileParty.IsActive && mobileParty.HasPerk(DefaultPerks.Bow.Trainer, out hero8, true) && troop.Character.IsRanged)
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Bow.Trainer), null, null);
			}
			Hero hero9 = null;
			if (mobileParty.IsActive && troop.Character.IsRanged && mobileParty.HasPerk(DefaultPerks.Crossbow.RenownMarksmen, out hero9, false))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Crossbow.RenownMarksmen), null, null);
			}
			if (mobileParty.IsActive && mobileParty.IsMoving)
			{
				if (mobileParty.Morale > 75f)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.ForcedMarch, mobileParty, false, ref result);
				}
				if (mobileParty.TotalWeightCarried > (float)mobileParty.InventoryCapacity)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.Unburdened, mobileParty, false, ref result);
				}
			}
			Hero hero10 = null;
			if (mobileParty.IsActive && mobileParty.HasPerk(DefaultPerks.Steward.SevenVeterans, out hero10, false) && troop.Character.Tier >= 4)
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Steward.SevenVeterans), null, null);
			}
			Hero hero11 = null;
			if (mobileParty.IsActive && mobileParty.HasPerk(DefaultPerks.Steward.DrillSergant, out hero11, false))
			{
				result.Add((float)this.GetPerkExperiencesForTroops(DefaultPerks.Steward.DrillSergant), null, null);
			}
			if (troop.Character.Culture.IsBandit)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Roguery.NoRestForTheWicked, mobileParty, true, ref result);
			}
			return result;
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x000829B8 File Offset: 0x00080BB8
		private int GetPerkExperiencesForTroops(PerkObject perk)
		{
			if (perk == DefaultPerks.Leadership.CombatTips || perk == DefaultPerks.Leadership.RaiseTheMeek || perk == DefaultPerks.OneHanded.MilitaryTradition || perk == DefaultPerks.Crossbow.RenownMarksmen || perk == DefaultPerks.Steward.DrillSergant)
			{
				return MathF.Round(perk.PrimaryBonus);
			}
			if (perk == DefaultPerks.Polearm.Drills || perk == DefaultPerks.Athletics.WalkItOff || perk == DefaultPerks.Athletics.AGoodDaysRest || perk == DefaultPerks.Bow.Trainer || perk == DefaultPerks.Bow.BullsEye || perk == DefaultPerks.Throwing.Saddlebags)
			{
				return MathF.Round(perk.SecondaryBonus);
			}
			return 0;
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00082A38 File Offset: 0x00080C38
		public override int GenerateSharedXp(CharacterObject troop, int xp, MobileParty mobileParty)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)xp, false, null);
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.LeaderOfMasses, mobileParty, false, ref explainedNumber);
			if (troop.IsRegular)
			{
				if (troop.IsMounted)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.LeadByExample, mobileParty, false, ref explainedNumber);
				}
				if (troop.IsRanged)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.MakeADifference, mobileParty, false, ref explainedNumber);
				}
			}
			return (int)(explainedNumber.ResultNumber - (float)xp);
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00082AA0 File Offset: 0x00080CA0
		public override ExplainedNumber CalculateXpGainFromBattles(FlattenedTroopRosterElement troopRosterElement, PartyBase party)
		{
			ExplainedNumber result = new ExplainedNumber((float)troopRosterElement.XpGained, false, null);
			if ((party.MapEvent.IsPlayerSimulation || !party.MapEvent.IsPlayerMapEvent) && party.IsMobile)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.TrustedCommander, party.MobileParty, false, ref result);
			}
			return result;
		}
	}
}
