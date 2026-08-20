using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000151 RID: 337
	public class DefaultSettlementEconomyModel : SettlementEconomyModel
	{
		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x00085C7A File Offset: 0x00083E7A
		private DefaultSettlementEconomyModel.CategoryValues CategoryValuesCache
		{
			get
			{
				if (this._categoryValues == null)
				{
					this._categoryValues = new DefaultSettlementEconomyModel.CategoryValues();
				}
				return this._categoryValues;
			}
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x00085C98 File Offset: 0x00083E98
		public override ValueTuple<float, float> GetSupplyDemandForCategory(Town town, ItemCategory category, float dailySupply, float dailyDemand, float oldSupply, float oldDemand)
		{
			float num = oldSupply * 0.85f + dailySupply * 0.15f;
			float item = oldDemand * 0.85f + dailyDemand * 0.15f;
			num = MathF.Max(0.1f, num);
			return new ValueTuple<float, float>(num, item);
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x00085CDC File Offset: 0x00083EDC
		public override float GetDailyDemandForCategory(Town town, ItemCategory category, int extraProsperity)
		{
			float num = MathF.Max(0f, town.Prosperity + (float)extraProsperity);
			float num2 = MathF.Max(0f, town.Prosperity - 3000f);
			float num3 = category.BaseDemand * num;
			float num4 = category.LuxuryDemand * num2;
			float result = num3 + num4;
			if (category.BaseDemand < 1E-08f)
			{
				result = num * 0.01f;
			}
			return result;
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x00085D40 File Offset: 0x00083F40
		public override int GetTownGoldChange(Town town)
		{
			float num = 10000f + town.Prosperity * 12f - (float)town.Gold;
			return MathF.Round(0.25f * num);
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x00085D74 File Offset: 0x00083F74
		public override float CalculateDailySettlementBudgetForItemCategory(Town town, float demand, ItemCategory category)
		{
			return demand * MathF.Pow(town.GetItemCategoryPriceIndex(category), 0.3f);
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x00085D89 File Offset: 0x00083F89
		public override float GetDemandChangeFromValue(float purchaseValue)
		{
			return purchaseValue * 0.15f;
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x00085D92 File Offset: 0x00083F92
		public override float GetEstimatedDemandForCategory(Town town, ItemData itemData, ItemCategory category)
		{
			return Campaign.Current.Models.SettlementEconomyModel.GetDailyDemandForCategory(town, category, 1000);
		}

		// Token: 0x040008B2 RID: 2226
		private DefaultSettlementEconomyModel.CategoryValues _categoryValues;

		// Token: 0x040008B3 RID: 2227
		private const int ProsperityLuxuryTreshold = 3000;

		// Token: 0x040008B4 RID: 2228
		private const float dailyChangeFactor = 0.15f;

		// Token: 0x040008B5 RID: 2229
		private const float oneMinusDailyChangeFactor = 0.85f;

		// Token: 0x020005CC RID: 1484
		private class CategoryValues
		{
			// Token: 0x0600517F RID: 20863 RVA: 0x00190358 File Offset: 0x0018E558
			public CategoryValues()
			{
				this.PriceDict = new Dictionary<ItemCategory, int>();
				foreach (ItemObject itemObject in Items.All)
				{
					this.PriceDict[itemObject.GetItemCategory()] = itemObject.Value;
				}
			}

			// Token: 0x06005180 RID: 20864 RVA: 0x001903CC File Offset: 0x0018E5CC
			public int GetValueOfCategory(ItemCategory category)
			{
				int result = 1;
				this.PriceDict.TryGetValue(category, out result);
				return result;
			}

			// Token: 0x0400190E RID: 6414
			public Dictionary<ItemCategory, int> PriceDict;
		}
	}
}
