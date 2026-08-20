using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012D RID: 301
	internal class NavalDLCPartyTroopUpgradeModel : PartyTroopUpgradeModel
	{
		// Token: 0x06001514 RID: 5396 RVA: 0x000954F3 File Offset: 0x000936F3
		public override bool CanPartyUpgradeTroopToTarget(PartyBase party, CharacterObject character, CharacterObject target)
		{
			return base.BaseModel.CanPartyUpgradeTroopToTarget(party, character, target);
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x00095503 File Offset: 0x00093703
		public override bool IsTroopUpgradeable(PartyBase party, CharacterObject character)
		{
			return base.BaseModel.IsTroopUpgradeable(party, character);
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x00095512 File Offset: 0x00093712
		public override bool DoesPartyHaveRequiredItemsForUpgrade(PartyBase party, CharacterObject upgradeTarget)
		{
			return base.BaseModel.DoesPartyHaveRequiredItemsForUpgrade(party, upgradeTarget);
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x00095521 File Offset: 0x00093721
		public override bool DoesPartyHaveRequiredPerksForUpgrade(PartyBase party, CharacterObject character, CharacterObject upgradeTarget, out PerkObject requiredPerk)
		{
			return base.BaseModel.DoesPartyHaveRequiredPerksForUpgrade(party, character, upgradeTarget, out requiredPerk);
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x00095534 File Offset: 0x00093734
		public override ExplainedNumber GetGoldCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
		{
			ExplainedNumber goldCostForUpgrade = base.BaseModel.GetGoldCostForUpgrade(party, characterObject, upgradeTarget);
			if (party.IsMobile && characterObject.IsMariner && !characterObject.IsHero)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.EfficientCaptain, party.MobileParty, true, ref goldCostForUpgrade);
			}
			return goldCostForUpgrade;
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0009557D File Offset: 0x0009377D
		public override int GetXpCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
		{
			return base.BaseModel.GetXpCostForUpgrade(party, characterObject, upgradeTarget);
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0009558D File Offset: 0x0009378D
		public override int GetSkillXpFromUpgradingTroops(PartyBase party, CharacterObject troop, int numberOfTroops)
		{
			return base.BaseModel.GetSkillXpFromUpgradingTroops(party, troop, numberOfTroops);
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0009559D File Offset: 0x0009379D
		public override float GetUpgradeChanceForTroopUpgrade(PartyBase party, CharacterObject troop, int upgradeTargetIndex)
		{
			return base.BaseModel.GetUpgradeChanceForTroopUpgrade(party, troop, upgradeTargetIndex);
		}
	}
}
