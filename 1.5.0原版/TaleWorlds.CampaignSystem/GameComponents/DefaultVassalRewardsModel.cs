using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200016B RID: 363
	public class DefaultVassalRewardsModel : VassalRewardsModel
	{
		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x0008EB05 File Offset: 0x0008CD05
		public override int RelationRewardWithLeader
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x0008EB09 File Offset: 0x0008CD09
		public override float InfluenceReward
		{
			get
			{
				return 10f;
			}
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x0008EB10 File Offset: 0x0008CD10
		public override ItemRoster GetEquipmentRewardsForJoiningKingdom(Kingdom kingdom)
		{
			ItemRoster itemRoster = new ItemRoster();
			foreach (ItemObject item in kingdom.Culture.VassalRewardItems)
			{
				itemRoster.AddToCounts(item, 1);
			}
			ItemObject randomBannerAtLevel = this.GetRandomBannerAtLevel(2, kingdom.Culture);
			if (randomBannerAtLevel != null)
			{
				itemRoster.AddToCounts(randomBannerAtLevel, 1);
			}
			return itemRoster;
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x0008EB8C File Offset: 0x0008CD8C
		private ItemObject GetRandomBannerAtLevel(int bannerLevel, CultureObject culture = null)
		{
			MBList<ItemObject> e = Campaign.Current.Models.BannerItemModel.GetPossibleRewardBannerItems().ToMBList<ItemObject>();
			if (culture == null)
			{
				return e.GetRandomElementWithPredicate((ItemObject i) => (i.ItemComponent as BannerComponent).BannerLevel == bannerLevel);
			}
			return e.GetRandomElementWithPredicate((ItemObject i) => (i.ItemComponent as BannerComponent).BannerLevel == bannerLevel && i.Culture == culture);
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x0008EBF4 File Offset: 0x0008CDF4
		public override TroopRoster GetTroopRewardsForJoiningKingdom(Kingdom kingdom)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			foreach (PartyTemplateStack partyTemplateStack in kingdom.Culture.VassalRewardTroopsPartyTemplate.Stacks)
			{
				troopRoster.AddToCounts(partyTemplateStack.Character, partyTemplateStack.MaxValue, false, 0, 0, true, -1);
			}
			return troopRoster;
		}

		// Token: 0x04000936 RID: 2358
		private const int VassalRewardBannerLevel = 2;
	}
}
