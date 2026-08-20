using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000133 RID: 307
	public class NavalDLCSettlementMilitiaModel : SettlementMilitiaModel
	{
		// Token: 0x0600153B RID: 5435 RVA: 0x00095BE0 File Offset: 0x00093DE0
		public override int MilitiaToSpawnAfterSiege(Town town)
		{
			return base.BaseModel.MilitiaToSpawnAfterSiege(town);
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x00095BF0 File Offset: 0x00093DF0
		public override ExplainedNumber CalculateMilitiaChange(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateMilitiaChange(settlement, includeDescriptions);
			if (settlement.IsTown && settlement.HasPort)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.AccuracyTraining, settlement.Town, false, ref result);
			}
			else if (settlement.IsVillage)
			{
				Town town = settlement.Village.Bound.Town;
				if (town != null && town.Settlement.HasPort)
				{
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.AccuracyTraining, town, false, ref result);
				}
			}
			Clan ownerClan = settlement.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null && kingdom.HasPolicy(NavalPolicies.BolsterTheFyrd))
			{
				result.AddFactor(0.25f, NavalPolicies.BolsterTheFyrd.Name);
			}
			return result;
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x00095CA4 File Offset: 0x00093EA4
		public override ExplainedNumber CalculateVeteranMilitiaSpawnChance(Settlement settlement)
		{
			ExplainedNumber result = base.BaseModel.CalculateVeteranMilitiaSpawnChance(settlement);
			if (settlement.IsTown && settlement.HasPort)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Mariner.NavalFightingTraining, settlement.Town, false, ref result);
			}
			if (settlement.IsVillage && settlement.Village.Bound.HasPort)
			{
				PerkHelper.AddPerkBonusForTown(NavalPerks.Mariner.NavalFightingTraining, settlement.Village.Bound.Town, false, ref result);
			}
			return result;
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x00095D1B File Offset: 0x00093F1B
		public override void CalculateMilitiaSpawnRate(Settlement settlement, out float meleeTroopRate, out float rangedTroopRate)
		{
			base.BaseModel.CalculateMilitiaSpawnRate(settlement, out meleeTroopRate, out rangedTroopRate);
		}
	}
}
