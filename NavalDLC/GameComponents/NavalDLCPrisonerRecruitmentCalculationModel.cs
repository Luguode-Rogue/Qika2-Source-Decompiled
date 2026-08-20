using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012F RID: 303
	internal class NavalDLCPrisonerRecruitmentCalculationModel : PrisonerRecruitmentCalculationModel
	{
		// Token: 0x06001522 RID: 5410 RVA: 0x000957BA File Offset: 0x000939BA
		public override int GetConformityNeededToRecruitPrisoner(CharacterObject character)
		{
			return base.BaseModel.GetConformityNeededToRecruitPrisoner(character);
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x000957C8 File Offset: 0x000939C8
		public override ExplainedNumber GetConformityChangePerHour(PartyBase party, CharacterObject troopToBoost)
		{
			ExplainedNumber conformityChangePerHour = base.BaseModel.GetConformityChangePerHour(party, troopToBoost);
			if (party.IsMobile && troopToBoost.IsPirate())
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.RollingThunder, party.MobileParty, false, ref conformityChangePerHour);
			}
			return conformityChangePerHour;
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x00095808 File Offset: 0x00093A08
		public override float GetPrisonerRecruitmentMoraleEffect(PartyBase party, CharacterObject character, int num)
		{
			return base.BaseModel.GetPrisonerRecruitmentMoraleEffect(party, character, num);
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x00095818 File Offset: 0x00093A18
		public override bool IsPrisonerRecruitable(PartyBase party, CharacterObject character, out int conformityNeeded)
		{
			return base.BaseModel.IsPrisonerRecruitable(party, character, out conformityNeeded);
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x00095828 File Offset: 0x00093A28
		public override bool ShouldPartyRecruitPrisoners(PartyBase party)
		{
			return base.BaseModel.ShouldPartyRecruitPrisoners(party);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x00095836 File Offset: 0x00093A36
		public override int CalculateRecruitableNumber(PartyBase party, CharacterObject character)
		{
			return base.BaseModel.CalculateRecruitableNumber(party, character);
		}
	}
}
