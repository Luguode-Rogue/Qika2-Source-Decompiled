using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000469 RID: 1129
	public class TradeCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600491E RID: 18718 RVA: 0x0016DE72 File Offset: 0x0016C072
		public void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			this.InitializeMarkets();
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x0016DE7C File Offset: 0x0016C07C
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, new Action<Town>(this.DailyTickTown));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x0016DEE8 File Offset: 0x0016C0E8
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter campaignGameStarter, int i)
		{
			if (i == 2)
			{
				this.InitializeTrade();
			}
			if (i % 10 == 0)
			{
				foreach (Town town in Campaign.Current.AllTowns)
				{
					this.UpdateMarketStores(town);
				}
			}
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x0016DF50 File Offset: 0x0016C150
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			foreach (Town town in Town.AllTowns)
			{
				this.UpdateMarketStores(town);
			}
		}

		// Token: 0x06004922 RID: 18722 RVA: 0x0016DFA4 File Offset: 0x0016C1A4
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<ItemCategory, float>>("_numberOfTotalItemsAtGameWorld", ref this._numberOfTotalItemsAtGameWorld);
		}

		// Token: 0x06004923 RID: 18723 RVA: 0x0016DFB8 File Offset: 0x0016C1B8
		private void InitializeTrade()
		{
			this._numberOfTotalItemsAtGameWorld = new Dictionary<ItemCategory, float>();
			(from settlement in Campaign.Current.Settlements
			where settlement.IsTown
			select settlement).ToList<Settlement>();
			foreach (Hero hero in Hero.AllAliveHeroes)
			{
				if (hero.CharacterObject.Occupation == Occupation.Lord && hero.Clan != Clan.PlayerClan)
				{
					Clan clan = hero.Clan;
					int amount;
					if (((clan != null) ? clan.Leader : null) == hero)
					{
						amount = 50000 + 10000 * hero.Clan.Tier + ((hero == hero.MapFaction.Leader) ? 50000 : 0);
					}
					else
					{
						amount = 10000;
					}
					GiveGoldAction.ApplyBetweenCharacters(null, hero, amount, false);
				}
			}
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x0016E0B8 File Offset: 0x0016C2B8
		public void DailyTickTown(Town town)
		{
			this.UpdateMarketStores(town);
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x0016E0C1 File Offset: 0x0016C2C1
		private void UpdateMarketStores(Town town)
		{
			town.MarketData.UpdateStores();
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x0016E0D0 File Offset: 0x0016C2D0
		private void InitializeMarkets()
		{
			foreach (Town town in Town.AllTowns)
			{
				foreach (ItemCategory itemCategory in ItemCategories.All)
				{
					if (itemCategory.IsValid)
					{
						town.MarketData.AddDemand(itemCategory, 3f);
						town.MarketData.AddSupply(itemCategory, 2f);
					}
				}
			}
		}

		// Token: 0x0400148D RID: 5261
		private Dictionary<ItemCategory, float> _numberOfTotalItemsAtGameWorld;

		// Token: 0x0400148E RID: 5262
		public const float MaximumTaxRatioForVillages = 1f;

		// Token: 0x0400148F RID: 5263
		public const float MaximumTaxRatioForTowns = 0.5f;

		// Token: 0x020008A9 RID: 2217
		public enum TradeGoodType
		{
			// Token: 0x040025AD RID: 9645
			Grain,
			// Token: 0x040025AE RID: 9646
			Wood,
			// Token: 0x040025AF RID: 9647
			Meat,
			// Token: 0x040025B0 RID: 9648
			Wool,
			// Token: 0x040025B1 RID: 9649
			Cheese,
			// Token: 0x040025B2 RID: 9650
			Iron,
			// Token: 0x040025B3 RID: 9651
			Salt,
			// Token: 0x040025B4 RID: 9652
			Spice,
			// Token: 0x040025B5 RID: 9653
			Raw_Silk,
			// Token: 0x040025B6 RID: 9654
			Fish,
			// Token: 0x040025B7 RID: 9655
			Flax,
			// Token: 0x040025B8 RID: 9656
			Grape,
			// Token: 0x040025B9 RID: 9657
			Hides,
			// Token: 0x040025BA RID: 9658
			Clay,
			// Token: 0x040025BB RID: 9659
			Date_Fruit,
			// Token: 0x040025BC RID: 9660
			Bread,
			// Token: 0x040025BD RID: 9661
			Beer,
			// Token: 0x040025BE RID: 9662
			Wine,
			// Token: 0x040025BF RID: 9663
			Tools,
			// Token: 0x040025C0 RID: 9664
			Pottery,
			// Token: 0x040025C1 RID: 9665
			Cloth,
			// Token: 0x040025C2 RID: 9666
			Linen,
			// Token: 0x040025C3 RID: 9667
			Leather,
			// Token: 0x040025C4 RID: 9668
			Velvet,
			// Token: 0x040025C5 RID: 9669
			Saddle_Horse,
			// Token: 0x040025C6 RID: 9670
			Steppe_Horse,
			// Token: 0x040025C7 RID: 9671
			Hunter,
			// Token: 0x040025C8 RID: 9672
			Desert_Horse,
			// Token: 0x040025C9 RID: 9673
			Charger,
			// Token: 0x040025CA RID: 9674
			War_Horse,
			// Token: 0x040025CB RID: 9675
			Steppe_Charger,
			// Token: 0x040025CC RID: 9676
			Desert_War_Horse,
			// Token: 0x040025CD RID: 9677
			Unknown,
			// Token: 0x040025CE RID: 9678
			NumberOfTradeItems
		}
	}
}
