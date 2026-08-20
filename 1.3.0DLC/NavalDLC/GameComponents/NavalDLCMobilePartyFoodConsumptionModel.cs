using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000125 RID: 293
	public class NavalDLCMobilePartyFoodConsumptionModel : MobilePartyFoodConsumptionModel
	{
		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00094614 File Offset: 0x00092814
		public override int NumberOfMenOnMapToEatOneFood
		{
			get
			{
				return base.BaseModel.NumberOfMenOnMapToEatOneFood;
			}
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x00094621 File Offset: 0x00092821
		public override ExplainedNumber CalculateDailyBaseFoodConsumptionf(MobileParty party, bool includeDescription = false)
		{
			return base.BaseModel.CalculateDailyBaseFoodConsumptionf(party, includeDescription);
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00094630 File Offset: 0x00092830
		public override ExplainedNumber CalculateDailyFoodConsumptionf(MobileParty party, ExplainedNumber baseConsumption)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyFoodConsumptionf(party, baseConsumption);
			if (party.IsCurrentlyAtSea)
			{
				result.AddFactor(-0.2f, this._partyFoodConsumptionReductionAtSea);
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.SmoothOperator, party, false, ref result);
			}
			return result;
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x00094675 File Offset: 0x00092875
		public override bool DoesPartyConsumeFood(MobileParty mobileParty)
		{
			return base.BaseModel.DoesPartyConsumeFood(mobileParty);
		}

		// Token: 0x04000B3E RID: 2878
		private const float PartyFoodConsumptionReductionAtSea = 0.2f;

		// Token: 0x04000B3F RID: 2879
		private readonly TextObject _partyFoodConsumptionReductionAtSea = new TextObject("{=Z1af4yEX}Food Consumption Reduction At Sea", null);
	}
}
