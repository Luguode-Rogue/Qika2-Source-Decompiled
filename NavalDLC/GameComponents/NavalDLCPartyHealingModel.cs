using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000126 RID: 294
	public class NavalDLCPartyHealingModel : PartyHealingModel
	{
		// Token: 0x060014DD RID: 5341 RVA: 0x0009469C File Offset: 0x0009289C
		public override float GetSurgeryChance(PartyBase party)
		{
			return base.BaseModel.GetSurgeryChance(party);
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000946AA File Offset: 0x000928AA
		public override float GetSurvivalChance(PartyBase party, CharacterObject agentCharacter, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null)
		{
			return base.BaseModel.GetSurvivalChance(party, agentCharacter, damageType, canDamageKillEvenIfBlunt, enemyParty);
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x000946BE File Offset: 0x000928BE
		public override int GetSkillXpFromHealingTroop(PartyBase party)
		{
			return base.BaseModel.GetSkillXpFromHealingTroop(party);
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x000946CC File Offset: 0x000928CC
		public override ExplainedNumber GetDailyHealingForRegulars(PartyBase partyBase, bool isPrisoner, bool includeDescriptions = false)
		{
			ExplainedNumber dailyHealingForRegulars = base.BaseModel.GetDailyHealingForRegulars(partyBase, isPrisoner, includeDescriptions);
			if (partyBase.IsMobile)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.Resilience, partyBase.MobileParty, false, ref dailyHealingForRegulars);
			}
			return dailyHealingForRegulars;
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x00094705 File Offset: 0x00092905
		public override ExplainedNumber GetDailyHealingHpForHeroes(PartyBase partyBase, bool isPrisoners, bool includeDescriptions = false)
		{
			return base.BaseModel.GetDailyHealingHpForHeroes(partyBase, isPrisoners, includeDescriptions);
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x00094715 File Offset: 0x00092915
		public override float GetSiegeBombardmentHitSurgeryChance(PartyBase party)
		{
			return base.BaseModel.GetSiegeBombardmentHitSurgeryChance(party);
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x00094724 File Offset: 0x00092924
		public override ExplainedNumber GetBattleEndHealingAmount(PartyBase partyBase, Hero hero)
		{
			ExplainedNumber battleEndHealingAmount = base.BaseModel.GetBattleEndHealingAmount(partyBase, hero);
			if (hero.GetPerkValue(NavalPerks.Boatswain.Resilience))
			{
				battleEndHealingAmount.Add(NavalPerks.Boatswain.Resilience.PrimaryBonus * (float)(hero.MaxHitPoints - hero.HitPoints), NavalPerks.Boatswain.Resilience.Name, null);
			}
			return battleEndHealingAmount;
		}
	}
}
