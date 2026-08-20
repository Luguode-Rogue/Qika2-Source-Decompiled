using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012E RID: 302
	public class NavalDLCPartyWageModel : PartyWageModel
	{
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x000955B5 File Offset: 0x000937B5
		public override int MaxWagePaymentLimit
		{
			get
			{
				return base.BaseModel.MaxWagePaymentLimit;
			}
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x000955C2 File Offset: 0x000937C2
		public override int GetCharacterWage(CharacterObject character)
		{
			return base.BaseModel.GetCharacterWage(character);
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x000955D0 File Offset: 0x000937D0
		public override ExplainedNumber GetTotalWage(MobileParty mobileParty, TroopRoster troopRoster, bool includeDescriptions = false)
		{
			ExplainedNumber totalWage = base.BaseModel.GetTotalWage(mobileParty, troopRoster, includeDescriptions);
			Hero hero = null;
			bool flag = !mobileParty.HasPerk(DefaultPerks.Steward.AidCorps, out hero, false);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < troopRoster.Count; i++)
			{
				TroopRosterElement elementCopyAtIndex = troopRoster.GetElementCopyAtIndex(i);
				CharacterObject character = elementCopyAtIndex.Character;
				int num3 = flag ? elementCopyAtIndex.Number : (elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber);
				if (!character.IsHero)
				{
					int num4 = character.TroopWage * num3;
					if (!character.IsMariner)
					{
						num += num4;
					}
					if (character.IsMounted)
					{
						num2 += num4;
					}
				}
			}
			if (mobileParty.IsCurrentlyAtSea)
			{
				totalWage.AddFactor(-0.2f, this._partyWageReductionAtSea);
				if (mobileParty.IsCaravan)
				{
					totalWage.AddFactor(-0.8f, this._convoyPartyWageCutText);
				}
				Hero hero2 = null;
				if (mobileParty.HasPerk(NavalPerks.Boatswain.Optimization, out hero2, false))
				{
					float num5 = (float)num / totalWage.BaseNumber;
					if (num5 > 0f)
					{
						float value = NavalPerks.Boatswain.Optimization.PrimaryBonus * num5;
						totalWage.AddFactor(value, NavalPerks.Boatswain.Optimization.Name);
					}
				}
				Hero hero3 = null;
				if (mobileParty.HasPerk(NavalPerks.Boatswain.NavalHorde, out hero3, false))
				{
					float num6 = (float)num2 / totalWage.BaseNumber;
					if (num6 > 0f)
					{
						float value2 = NavalPerks.Boatswain.NavalHorde.PrimaryBonus * num6;
						totalWage.AddFactor(value2, NavalPerks.Boatswain.NavalHorde.Name);
					}
				}
			}
			return totalWage;
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x0009574C File Offset: 0x0009394C
		public override ExplainedNumber GetTroopRecruitmentCost(CharacterObject troop, Hero buyerHero, bool withoutItemCost = false)
		{
			ExplainedNumber troopRecruitmentCost = base.BaseModel.GetTroopRecruitmentCost(troop, buyerHero, withoutItemCost);
			if (troop.IsMariner && buyerHero != null && buyerHero.PartyBelongedTo != null)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.PopularCaptain, buyerHero.PartyBelongedTo, true, ref troopRecruitmentCost);
			}
			return troopRecruitmentCost;
		}

		// Token: 0x04000B56 RID: 2902
		private const float PartyWageReductionAtSea = 0.2f;

		// Token: 0x04000B57 RID: 2903
		private const float ConvoyPartyWageCut = -0.8f;

		// Token: 0x04000B58 RID: 2904
		private readonly TextObject _convoyPartyWageCutText = new TextObject("{=lDxu6pez}Convoy Wage Multiplier", null);

		// Token: 0x04000B59 RID: 2905
		private readonly TextObject _partyWageReductionAtSea = new TextObject("{=sWhNhHkV}Wage Reduction At Sea", null);
	}
}
