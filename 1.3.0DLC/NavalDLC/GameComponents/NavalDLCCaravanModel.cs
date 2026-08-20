using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000113 RID: 275
	public class NavalDLCCaravanModel : CaravanModel
	{
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x000909B4 File Offset: 0x0008EBB4
		public override int MaxNumberOfItemsToBuyFromSingleCategory
		{
			get
			{
				return base.BaseModel.MaxNumberOfItemsToBuyFromSingleCategory;
			}
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x000909C1 File Offset: 0x0008EBC1
		public override bool CanHeroCreateCaravan(Hero hero)
		{
			return base.BaseModel.CanHeroCreateCaravan(hero);
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x000909D0 File Offset: 0x0008EBD0
		public override int GetCaravanFormingCost(bool eliteCaravan, bool navalCaravan)
		{
			if (!navalCaravan)
			{
				return base.BaseModel.GetCaravanFormingCost(eliteCaravan, navalCaravan);
			}
			int num = eliteCaravan ? 45000 : 30000;
			if (CharacterObject.PlayerCharacter.Culture.HasFeat(DefaultCulturalFeats.AseraiTraderFeat))
			{
				return MathF.Round((float)num * DefaultCulturalFeats.AseraiTraderFeat.EffectBonus);
			}
			return num;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00090A28 File Offset: 0x0008EC28
		public override float GetEliteCaravanSpawnChance(Hero hero)
		{
			return base.BaseModel.GetEliteCaravanSpawnChance(hero);
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00090A38 File Offset: 0x0008EC38
		public override int GetInitialTradeGold(Hero owner, bool navalCaravan, bool largeCaravan)
		{
			if (navalCaravan)
			{
				int num = 30000;
				int num2 = (owner == Hero.MainHero) ? 5000 : 0;
				if (largeCaravan)
				{
					num = 40000;
				}
				return num + num2;
			}
			return base.BaseModel.GetInitialTradeGold(owner, navalCaravan, largeCaravan);
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x00090A7A File Offset: 0x0008EC7A
		public override int GetMaxGoldToSpendOnOneItemCategory(MobileParty caravan, ItemCategory itemCategory)
		{
			if (caravan.HasNavalNavigationCapability)
			{
				return 3000;
			}
			return base.BaseModel.GetMaxGoldToSpendOnOneItemCategory(caravan, itemCategory);
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00090A97 File Offset: 0x0008EC97
		public override int GetPowerChangeAfterCaravanCreation(Hero hero, MobileParty caravanParty)
		{
			return base.BaseModel.GetPowerChangeAfterCaravanCreation(hero, caravanParty);
		}
	}
}
