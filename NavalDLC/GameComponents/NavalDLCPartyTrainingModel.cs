using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012B RID: 299
	public class NavalDLCPartyTrainingModel : PartyTrainingModel
	{
		// Token: 0x0600150A RID: 5386 RVA: 0x00095259 File Offset: 0x00093459
		public override int GenerateSharedXp(CharacterObject troop, int xp, MobileParty mobileParty)
		{
			return base.BaseModel.GenerateSharedXp(troop, xp, mobileParty);
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0009526C File Offset: 0x0009346C
		public override ExplainedNumber CalculateXpGainFromBattles(FlattenedTroopRosterElement troopRosterElement, PartyBase party)
		{
			ExplainedNumber result = base.BaseModel.CalculateXpGainFromBattles(troopRosterElement, party);
			CharacterObject troop = troopRosterElement.Troop;
			if (!troop.IsHero)
			{
				if (troop.IsMariner)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.Arr, party.MobileParty, false, ref result);
				}
				if (troop.IsRegular)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.PirateHunter, party.MobileParty, false, ref result);
				}
			}
			return result;
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x000952D0 File Offset: 0x000934D0
		public override int GetXpReward(CharacterObject character)
		{
			return base.BaseModel.GetXpReward(character);
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x000952DE File Offset: 0x000934DE
		public override ExplainedNumber GetEffectiveDailyExperience(MobileParty party, TroopRosterElement troop)
		{
			return base.BaseModel.GetEffectiveDailyExperience(party, troop);
		}
	}
}
