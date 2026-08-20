using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x020000F9 RID: 249
	public class DefaultBannerItemModel : BannerItemModel
	{
		// Token: 0x060016EC RID: 5868 RVA: 0x0006A5C5 File Offset: 0x000687C5
		public override IEnumerable<ItemObject> GetPossibleRewardBannerItems()
		{
			return Items.All.WhereQ((ItemObject i) => i.IsBannerItem && i.StringId != "campaign_banner_small");
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x0006A5F0 File Offset: 0x000687F0
		public override IEnumerable<ItemObject> GetPossibleRewardBannerItemsForHero(Hero hero)
		{
			IEnumerable<ItemObject> possibleRewardBannerItems = this.GetPossibleRewardBannerItems();
			int bannerItemLevelForHero = this.GetBannerItemLevelForHero(hero);
			List<ItemObject> list = new List<ItemObject>();
			foreach (ItemObject itemObject in possibleRewardBannerItems)
			{
				if ((itemObject.Culture == null || itemObject.Culture == hero.Culture) && (itemObject.ItemComponent as BannerComponent).BannerLevel == bannerItemLevelForHero)
				{
					list.Add(itemObject);
				}
			}
			return list;
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x0006A678 File Offset: 0x00068878
		public override int GetBannerItemLevelForHero(Hero hero)
		{
			if (hero.Clan == null || hero.Clan.Leader != hero)
			{
				return 1;
			}
			if (hero.MapFaction.IsKingdomFaction && hero.Clan.Kingdom.RulingClan == hero.Clan)
			{
				return 3;
			}
			return 2;
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x0006A6C5 File Offset: 0x000688C5
		public override bool CanBannerBeUpdated(ItemObject item)
		{
			return true;
		}

		// Token: 0x040007A0 RID: 1952
		public const int BannerLevel1 = 1;

		// Token: 0x040007A1 RID: 1953
		public const int BannerLevel2 = 2;

		// Token: 0x040007A2 RID: 1954
		public const int BannerLevel3 = 3;

		// Token: 0x040007A3 RID: 1955
		private const string MapBannerId = "campaign_banner_small";
	}
}
