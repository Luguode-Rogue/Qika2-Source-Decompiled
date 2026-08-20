using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x020003ED RID: 1005
	public class BannerCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06003CF0 RID: 15600 RVA: 0x000FB7CC File Offset: 0x000F99CC
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.GiveBannersToHeroes));
			CampaignEvents.DailyTickHeroEvent.AddNonSerializedListener(this, new Action<Hero>(this.DailyTickHero));
			CampaignEvents.OnCollectLootsItemsEvent.AddNonSerializedListener(this, new Action<PartyBase, ItemRoster>(this.OnCollectLootItems));
			CampaignEvents.HeroComesOfAgeEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeroComesOfAge));
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroCreated));
			CampaignEvents.OnClanCreatedEvent.AddNonSerializedListener(this, new Action<Clan, bool>(this.OnClanCreated));
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x000FB87A File Offset: 0x000F9A7A
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, CampaignTime>>("_heroNextBannerLootTime", ref this._heroNextBannerLootTime);
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x000FB88E File Offset: 0x000F9A8E
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			this.GiveBannersToHeroes();
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x000FB898 File Offset: 0x000F9A98
		private void GiveBannersToHeroes()
		{
			foreach (Hero hero in Hero.AllAliveHeroes)
			{
				if (this.CanBannerBeGivenToHero(hero))
				{
					ItemObject randomBannerItemForHero = BannerHelper.GetRandomBannerItemForHero(hero);
					if (randomBannerItemForHero != null)
					{
						hero.BannerItem = new EquipmentElement(randomBannerItemForHero, null, null, false);
					}
				}
			}
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x000FB908 File Offset: 0x000F9B08
		private void DailyTickHero(Hero hero)
		{
			if (hero.Clan != Clan.PlayerClan)
			{
				EquipmentElement bannerItem = hero.BannerItem;
				BannerItemModel bannerItemModel = Campaign.Current.Models.BannerItemModel;
				if (!bannerItem.IsInvalid() && bannerItemModel.CanBannerBeUpdated(bannerItem.Item) && MBRandom.RandomFloat < 0.1f)
				{
					int bannerLevel = ((BannerComponent)bannerItem.Item.ItemComponent).BannerLevel;
					int bannerItemLevelForHero = bannerItemModel.GetBannerItemLevelForHero(hero);
					if (bannerLevel != bannerItemLevelForHero)
					{
						ItemObject upgradeBannerForHero = this.GetUpgradeBannerForHero(hero, bannerItemLevelForHero);
						if (upgradeBannerForHero != null)
						{
							hero.BannerItem = new EquipmentElement(upgradeBannerForHero, null, null, false);
							return;
						}
					}
				}
				else if (bannerItem.IsInvalid() && this.CanBannerBeGivenToHero(hero) && MBRandom.RandomFloat < 0.25f && !hero.IsPrisoner)
				{
					ItemObject randomBannerItemForHero = BannerHelper.GetRandomBannerItemForHero(hero);
					if (randomBannerItemForHero != null)
					{
						hero.BannerItem = new EquipmentElement(randomBannerItemForHero, null, null, false);
					}
				}
			}
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x000FB9E0 File Offset: 0x000F9BE0
		private ItemObject GetUpgradeBannerForHero(Hero hero, int upgradeBannerLevel)
		{
			ItemObject item = hero.BannerItem.Item;
			foreach (ItemObject itemObject in Campaign.Current.Models.BannerItemModel.GetPossibleRewardBannerItems())
			{
				BannerComponent bannerComponent = (BannerComponent)itemObject.ItemComponent;
				if (itemObject.Culture == item.Culture && bannerComponent.BannerLevel == upgradeBannerLevel && bannerComponent.BannerEffect == ((BannerComponent)item.ItemComponent).BannerEffect)
				{
					return itemObject;
				}
			}
			return BannerHelper.GetRandomBannerItemForHero(hero);
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x000FBA90 File Offset: 0x000F9C90
		private void OnCollectLootItems(PartyBase winnerParty, ItemRoster gainedLoots)
		{
			if (winnerParty == PartyBase.MainParty)
			{
				MapEvent mapEvent = MobileParty.MainParty.MapEvent;
				ItemObject bannerRewardForWinningMapEvent = Campaign.Current.Models.BattleRewardModel.GetBannerRewardForWinningMapEvent(mapEvent);
				if (bannerRewardForWinningMapEvent != null)
				{
					gainedLoots.AddToCounts(bannerRewardForWinningMapEvent, 1);
				}
				Hero hero = null;
				MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.DefeatedSide);
				if (mbreadOnlyList.Exists((MapEventParty x) => x.Party.IsMobile && x.Party.MobileParty.Army != null))
				{
					foreach (MapEventParty mapEventParty in mbreadOnlyList)
					{
						if (mapEventParty.Party.IsMobile && mapEventParty.Party.MobileParty.Army != null && !mapEventParty.Party.MobileParty.Army.ArmyOwner.BannerItem.IsInvalid() && this.CanBannerBeLootedFromHero(mapEventParty.Party.MobileParty.Army.ArmyOwner))
						{
							hero = mapEventParty.Party.MobileParty.Army.ArmyOwner;
							break;
						}
					}
				}
				if (hero == null)
				{
					MapEventParty randomElementWithPredicate = mbreadOnlyList.GetRandomElementWithPredicate((MapEventParty x) => x.Party.LeaderHero != null && !x.Party.LeaderHero.BannerItem.IsInvalid() && this.CanBannerBeLootedFromHero(x.Party.LeaderHero));
					hero = ((randomElementWithPredicate != null) ? randomElementWithPredicate.Party.LeaderHero : null);
				}
				if (hero != null)
				{
					float bannerLootChanceFromDefeatedHero = Campaign.Current.Models.BattleRewardModel.GetBannerLootChanceFromDefeatedHero(hero);
					if (MBRandom.RandomFloat <= bannerLootChanceFromDefeatedHero)
					{
						this.LogBannerLootForHero(hero, ((BannerComponent)hero.BannerItem.Item.ItemComponent).BannerLevel);
						gainedLoots.AddToCounts(hero.BannerItem.Item, 1);
						hero.BannerItem = new EquipmentElement(null, null, null, false);
					}
				}
			}
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x000FBC68 File Offset: 0x000F9E68
		private void OnHeroComesOfAge(Hero hero)
		{
			if (this.CanBannerBeGivenToHero(hero))
			{
				ItemObject randomBannerItemForHero = BannerHelper.GetRandomBannerItemForHero(hero);
				if (randomBannerItemForHero != null)
				{
					hero.BannerItem = new EquipmentElement(randomBannerItemForHero, null, null, false);
				}
			}
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x000FBC98 File Offset: 0x000F9E98
		private void OnHeroCreated(Hero hero, bool isBornNaturally = false)
		{
			if (this.CanBannerBeGivenToHero(hero))
			{
				ItemObject randomBannerItemForHero = BannerHelper.GetRandomBannerItemForHero(hero);
				if (randomBannerItemForHero != null)
				{
					hero.BannerItem = new EquipmentElement(randomBannerItemForHero, null, null, false);
				}
			}
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x000FBCC8 File Offset: 0x000F9EC8
		private void OnClanCreated(Clan clan, bool isCompanion)
		{
			if (isCompanion)
			{
				Hero leader = clan.Leader;
				if (leader.BannerItem.IsInvalid())
				{
					ItemObject randomBannerItemForHero = BannerHelper.GetRandomBannerItemForHero(leader);
					if (randomBannerItemForHero != null)
					{
						leader.BannerItem = new EquipmentElement(randomBannerItemForHero, null, null, false);
					}
				}
			}
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x000FBD08 File Offset: 0x000F9F08
		private bool CanBannerBeLootedFromHero(Hero hero)
		{
			return !this._heroNextBannerLootTime.ContainsKey(hero) || this._heroNextBannerLootTime[hero].IsPast;
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x000FBD39 File Offset: 0x000F9F39
		private int GetCooldownDays(int bannerLevel)
		{
			if (bannerLevel == 1)
			{
				return 4;
			}
			if (bannerLevel == 1)
			{
				return 8;
			}
			return 12;
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x000FBD4C File Offset: 0x000F9F4C
		private void LogBannerLootForHero(Hero hero, int bannerLevel)
		{
			CampaignTime value = CampaignTime.DaysFromNow((float)this.GetCooldownDays(bannerLevel));
			if (!this._heroNextBannerLootTime.ContainsKey(hero))
			{
				this._heroNextBannerLootTime.Add(hero, value);
				return;
			}
			this._heroNextBannerLootTime[hero] = value;
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x000FBD90 File Offset: 0x000F9F90
		private bool CanBannerBeGivenToHero(Hero hero)
		{
			int heroComesOfAge = Campaign.Current.Models.AgeModel.HeroComesOfAge;
			return hero.Occupation == Occupation.Lord && hero.Age >= (float)heroComesOfAge && hero.BannerItem.IsInvalid() && hero.Clan != Clan.PlayerClan;
		}

		// Token: 0x040012A3 RID: 4771
		private const int BannerLevel1CooldownDays = 4;

		// Token: 0x040012A4 RID: 4772
		private const int BannerLevel2CooldownDays = 8;

		// Token: 0x040012A5 RID: 4773
		private const int BannerLevel3CooldownDays = 12;

		// Token: 0x040012A6 RID: 4774
		private const float BannerItemUpdateChance = 0.1f;

		// Token: 0x040012A7 RID: 4775
		private const float GiveBannerItemChance = 0.25f;

		// Token: 0x040012A8 RID: 4776
		private Dictionary<Hero, CampaignTime> _heroNextBannerLootTime = new Dictionary<Hero, CampaignTime>();
	}
}
