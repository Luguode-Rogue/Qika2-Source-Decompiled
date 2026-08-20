using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000134 RID: 308
	public class NavalDLCSettlementProsperityModel : SettlementProsperityModel
	{
		// Token: 0x06001540 RID: 5440 RVA: 0x00095D33 File Offset: 0x00093F33
		public override ExplainedNumber CalculateProsperityChange(Town fortification, bool includeDescriptions = false)
		{
			return base.BaseModel.CalculateProsperityChange(fortification, includeDescriptions);
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x00095D44 File Offset: 0x00093F44
		public override ExplainedNumber CalculateHearthChange(Village village, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateHearthChange(village, includeDescriptions);
			if (village.Bound.HasPort && village.Bound.IsFortification)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Shipmaster.FairWinds, village.Bound.Town, false, ref result);
			}
			return result;
		}
	}
}
