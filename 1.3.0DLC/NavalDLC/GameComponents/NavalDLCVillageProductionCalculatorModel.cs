using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200013F RID: 319
	public class NavalDLCVillageProductionCalculatorModel : VillageProductionCalculatorModel
	{
		// Token: 0x060015A3 RID: 5539 RVA: 0x00098444 File Offset: 0x00096644
		public override float CalculateProductionSpeedOfItemCategory(ItemCategory item)
		{
			return base.BaseModel.CalculateProductionSpeedOfItemCategory(item);
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x00098454 File Offset: 0x00096654
		public override ExplainedNumber CalculateDailyProductionAmount(Village village, ItemObject item)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyProductionAmount(village, item);
			if (village.TradeBound != null)
			{
				if (item.ItemCategory == NavalItemCategories.WalrusTusk || item.ItemCategory == NavalItemCategories.WhaleOil)
				{
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.PortAuthority, village.TradeBound.Town, false, ref result);
				}
				if (item.ItemCategory == DefaultItemCategories.Fish)
				{
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.BlessingsOfTheSea, village.TradeBound.Town, false, ref result);
				}
			}
			Clan ownerClan = village.Bound.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null)
			{
				if (kingdom.HasPolicy(NavalPolicies.MaritimeWealEdict))
				{
					result.AddFactor(0.25f, NavalPolicies.MaritimeWealEdict.Name);
				}
				if (kingdom.HasPolicy(NavalPolicies.BolsterTheFyrd))
				{
					result.AddFactor(-0.05f, NavalPolicies.BolsterTheFyrd.Name);
				}
			}
			return result;
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x00098532 File Offset: 0x00096732
		public override float CalculateDailyFoodProductionAmount(Village village)
		{
			return base.BaseModel.CalculateDailyFoodProductionAmount(village);
		}
	}
}
