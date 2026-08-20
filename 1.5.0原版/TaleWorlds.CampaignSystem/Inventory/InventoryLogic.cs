using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Inventory
{
	// Token: 0x020000DE RID: 222
	public class InventoryLogic
	{
		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x00062504 File Offset: 0x00060704
		// (set) Token: 0x06001516 RID: 5398 RVA: 0x0006250C File Offset: 0x0006070C
		public bool DisableNetwork { get; set; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x00062515 File Offset: 0x00060715
		// (set) Token: 0x06001518 RID: 5400 RVA: 0x0006251D File Offset: 0x0006071D
		public Action<int> TotalAmountChange { get; set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x00062526 File Offset: 0x00060726
		// (set) Token: 0x0600151A RID: 5402 RVA: 0x0006252E File Offset: 0x0006072E
		public Action DonationXpChange { get; set; }

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600151B RID: 5403 RVA: 0x00062538 File Offset: 0x00060738
		// (remove) Token: 0x0600151C RID: 5404 RVA: 0x00062570 File Offset: 0x00060770
		public event InventoryLogic.AfterResetDelegate AfterReset;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600151D RID: 5405 RVA: 0x000625A8 File Offset: 0x000607A8
		// (remove) Token: 0x0600151E RID: 5406 RVA: 0x000625E0 File Offset: 0x000607E0
		public event InventoryLogic.ProcessResultListDelegate AfterTransfer;

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x00062615 File Offset: 0x00060815
		// (set) Token: 0x06001520 RID: 5408 RVA: 0x0006261D File Offset: 0x0006081D
		public TroopRoster RightMemberRoster { get; private set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x00062626 File Offset: 0x00060826
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x0006262E File Offset: 0x0006082E
		public TroopRoster LeftMemberRoster { get; private set; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x00062637 File Offset: 0x00060837
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x0006263F File Offset: 0x0006083F
		public CharacterObject InitialEquipmentCharacter { get; private set; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x00062648 File Offset: 0x00060848
		// (set) Token: 0x06001526 RID: 5414 RVA: 0x00062650 File Offset: 0x00060850
		public bool IsTrading { get; private set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x00062659 File Offset: 0x00060859
		// (set) Token: 0x06001528 RID: 5416 RVA: 0x00062661 File Offset: 0x00060861
		public bool IsSpecialActionsPermitted { get; private set; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0006266A File Offset: 0x0006086A
		// (set) Token: 0x0600152A RID: 5418 RVA: 0x00062672 File Offset: 0x00060872
		public CharacterObject OwnerCharacter { get; private set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x0006267B File Offset: 0x0006087B
		// (set) Token: 0x0600152C RID: 5420 RVA: 0x00062683 File Offset: 0x00060883
		public MobileParty OwnerParty { get; private set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x0006268C File Offset: 0x0006088C
		// (set) Token: 0x0600152E RID: 5422 RVA: 0x00062694 File Offset: 0x00060894
		public PartyBase OtherParty { get; private set; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x0006269D File Offset: 0x0006089D
		// (set) Token: 0x06001530 RID: 5424 RVA: 0x000626A5 File Offset: 0x000608A5
		public IMarketData MarketData { get; private set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x000626AE File Offset: 0x000608AE
		// (set) Token: 0x06001532 RID: 5426 RVA: 0x000626B6 File Offset: 0x000608B6
		public InventoryLogic.CapacityData OtherSideCapacityData { get; private set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x000626C0 File Offset: 0x000608C0
		public int OtherSideCurrentWeight
		{
			get
			{
				float num = 0f;
				PartyBase otherParty = this.OtherParty;
				MobileParty mobileParty = (otherParty != null) ? otherParty.MobileParty : null;
				if (mobileParty != null)
				{
					ItemRoster itemRoster = this._rosters[0];
					InventoryCapacityModel inventoryCapacityModel = Campaign.Current.Models.InventoryCapacityModel;
					for (int i = 0; i < itemRoster.Count; i++)
					{
						TextObject textObject;
						num += inventoryCapacityModel.GetItemEffectiveWeight(itemRoster[i].EquipmentElement, mobileParty, mobileParty.IsCurrentlyAtSea, out textObject) * (float)itemRoster[i].Amount;
					}
				}
				else if (this._inventoryMode == InventoryScreenHelper.InventoryMode.Warehouse && this._workshopWarehouseBehavior != null)
				{
					num = this._workshopWarehouseBehavior.GetWarehouseItemRosterWeight(MobileParty.MainParty.CurrentSettlement);
				}
				return MathF.Ceiling(num);
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x0006277C File Offset: 0x0006097C
		// (set) Token: 0x06001535 RID: 5429 RVA: 0x00062784 File Offset: 0x00060984
		public TextObject LeftRosterName { get; private set; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001536 RID: 5430 RVA: 0x0006278D File Offset: 0x0006098D
		// (set) Token: 0x06001537 RID: 5431 RVA: 0x00062795 File Offset: 0x00060995
		public bool CanGainXpFromDiscarding { get; private set; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001538 RID: 5432 RVA: 0x0006279E File Offset: 0x0006099E
		// (set) Token: 0x06001539 RID: 5433 RVA: 0x000627A6 File Offset: 0x000609A6
		public bool IsOtherPartyFromPlayerClan { get; private set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600153A RID: 5434 RVA: 0x000627AF File Offset: 0x000609AF
		// (set) Token: 0x0600153B RID: 5435 RVA: 0x000627B7 File Offset: 0x000609B7
		public InventoryListener InventoryListener { get; private set; }

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600153C RID: 5436 RVA: 0x000627C0 File Offset: 0x000609C0
		public int TotalAmount
		{
			get
			{
				return this.TransactionDebt;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x000627C8 File Offset: 0x000609C8
		public PartyBase OppositePartyFromListener
		{
			get
			{
				return this.InventoryListener.GetOppositeParty();
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x000627D5 File Offset: 0x000609D5
		public SettlementComponent CurrentSettlementComponent
		{
			get
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				if (currentSettlement == null)
				{
					return null;
				}
				return currentSettlement.SettlementComponent;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x000627E8 File Offset: 0x000609E8
		public MobileParty CurrentMobileParty
		{
			get
			{
				if (PlayerEncounter.Current != null)
				{
					return PlayerEncounter.EncounteredParty.MobileParty;
				}
				MapEvent mapEvent = PartyBase.MainParty.MapEvent;
				bool flag;
				if (mapEvent == null)
				{
					flag = (null != null);
				}
				else
				{
					PartyBase leaderParty = mapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide);
					flag = (((leaderParty != null) ? leaderParty.MobileParty : null) != null);
				}
				if (flag)
				{
					return PartyBase.MainParty.MapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide).MobileParty;
				}
				return null;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x00062855 File Offset: 0x00060A55
		// (set) Token: 0x06001541 RID: 5441 RVA: 0x0006285D File Offset: 0x00060A5D
		public int TransactionDebt
		{
			get
			{
				return this._transactionDebt;
			}
			private set
			{
				if (value != this._transactionDebt)
				{
					this._transactionDebt = value;
					this.TotalAmountChange(this._transactionDebt);
				}
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x00062880 File Offset: 0x00060A80
		// (set) Token: 0x06001543 RID: 5443 RVA: 0x00062888 File Offset: 0x00060A88
		public float XpGainFromDonations
		{
			get
			{
				return this._xpGainFromDonations;
			}
			private set
			{
				if (value != this._xpGainFromDonations)
				{
					this._xpGainFromDonations = value;
					if (this._xpGainFromDonations < 0f)
					{
						this._xpGainFromDonations = 0f;
					}
					Action donationXpChange = this.DonationXpChange;
					if (donationXpChange == null)
					{
						return;
					}
					donationXpChange();
				}
			}
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x000628C4 File Offset: 0x00060AC4
		public InventoryLogic(MobileParty ownerParty, CharacterObject ownerCharacter, PartyBase merchantParty)
		{
			this._rosters = new ItemRoster[2];
			this._rostersBackup = new ItemRoster[2];
			this.OwnerParty = ownerParty;
			this.OwnerCharacter = ownerCharacter;
			this.OtherParty = merchantParty;
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x00062921 File Offset: 0x00060B21
		public InventoryLogic(PartyBase merchantParty) : this(MobileParty.MainParty, CharacterObject.PlayerCharacter, merchantParty)
		{
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x00062934 File Offset: 0x00060B34
		public void Initialize(ItemRoster leftItemRoster, MobileParty party, bool isTrading, bool isSpecialActionsPermitted, CharacterObject initialCharacterOfRightRoster, InventoryScreenHelper.InventoryCategoryType merchantItemType, IMarketData marketData, bool useBasePrices, InventoryScreenHelper.InventoryMode inventoryMode, TextObject leftRosterName = null, TroopRoster leftMemberRoster = null, InventoryLogic.CapacityData otherSideCapacityData = null)
		{
			this.Initialize(leftItemRoster, party.ItemRoster, party.MemberRoster, isTrading, isSpecialActionsPermitted, initialCharacterOfRightRoster, merchantItemType, marketData, useBasePrices, inventoryMode, leftRosterName, leftMemberRoster, otherSideCapacityData);
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x00062968 File Offset: 0x00060B68
		public void Initialize(ItemRoster leftItemRoster, ItemRoster rightItemRoster, TroopRoster rightMemberRoster, bool isTrading, bool isSpecialActionsPermitted, CharacterObject initialCharacterOfRightRoster, InventoryScreenHelper.InventoryCategoryType merchantItemType, IMarketData marketData, bool useBasePrices, InventoryScreenHelper.InventoryMode inventoryMode, TextObject leftRosterName = null, TroopRoster leftMemberRoster = null, InventoryLogic.CapacityData otherSideCapacityData = null)
		{
			this.OtherSideCapacityData = otherSideCapacityData;
			this.MarketData = marketData;
			this.TransactionDebt = 0;
			this.MerchantItemType = merchantItemType;
			this.InventoryListener = new FakeInventoryListener();
			this._useBasePrices = useBasePrices;
			this.LeftRosterName = leftRosterName;
			this.IsTrading = isTrading;
			this.IsSpecialActionsPermitted = isSpecialActionsPermitted;
			this._inventoryMode = inventoryMode;
			PartyBase otherParty = this.OtherParty;
			Clan clan;
			if (otherParty == null)
			{
				clan = null;
			}
			else
			{
				MobileParty mobileParty = otherParty.MobileParty;
				clan = ((mobileParty != null) ? mobileParty.ActualClan : null);
			}
			this.IsOtherPartyFromPlayerClan = (clan == Hero.MainHero.Clan);
			this.InitializeRosters(leftItemRoster, rightItemRoster, rightMemberRoster, initialCharacterOfRightRoster, leftMemberRoster);
			this._transactionHistory.Clear();
			this.InitializeCategoryAverages();
			this.CanGainXpFromDiscarding = (this._inventoryMode == InventoryScreenHelper.InventoryMode.Loot || (this._inventoryMode == InventoryScreenHelper.InventoryMode.Default && this.OtherParty == null));
			this.InitializeXpGainFromDonations();
			if (this._inventoryMode == InventoryScreenHelper.InventoryMode.Warehouse)
			{
				this._workshopWarehouseBehavior = Campaign.Current.GetCampaignBehavior<IWorkshopWarehouseCampaignBehavior>();
			}
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x00062A5A File Offset: 0x00060C5A
		private void InitializeRosters(ItemRoster leftItemRoster, ItemRoster rightItemRoster, TroopRoster rightMemberRoster, CharacterObject initialCharacterOfRightRoster, TroopRoster leftMemberRoster = null)
		{
			this._rosters[0] = leftItemRoster;
			this._rosters[1] = rightItemRoster;
			this.RightMemberRoster = rightMemberRoster;
			this.LeftMemberRoster = leftMemberRoster;
			this.InitialEquipmentCharacter = initialCharacterOfRightRoster;
			this.SetCurrentStateAsInitial();
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x00062A8B File Offset: 0x00060C8B
		public int GetItemTotalPrice(ItemRosterElement itemRosterElement, int absStockChange, out int lastPrice, bool isBuying)
		{
			lastPrice = this.GetItemPrice(itemRosterElement.EquipmentElement, isBuying);
			return lastPrice;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x00062AA0 File Offset: 0x00060CA0
		public void SetPlayerAcceptTraderOffer()
		{
			this._playerAcceptsTraderOffer = true;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x00062AAC File Offset: 0x00060CAC
		public bool DoneLogic()
		{
			if (this.IsPreviewingItem)
			{
				return false;
			}
			SettlementComponent currentSettlementComponent = this.CurrentSettlementComponent;
			MobileParty currentMobileParty = this.CurrentMobileParty;
			PartyBase partyBase = null;
			if (currentMobileParty != null)
			{
				partyBase = currentMobileParty.Party;
			}
			else if (currentSettlementComponent != null)
			{
				partyBase = currentSettlementComponent.Owner;
			}
			if (!this._playerAcceptsTraderOffer)
			{
				InventoryListener inventoryListener = this.InventoryListener;
				int? num = ((inventoryListener != null) ? new int?(inventoryListener.GetGold()) : null) + this.TotalAmount;
				int num2 = 0;
				bool flag = num.GetValueOrDefault() < num2 & num != null;
			}
			if (this.InventoryListener != null && this.IsTrading && this.OwnerCharacter.HeroObject.Gold - this.TotalAmount < 0)
			{
				MBInformationManager.AddQuickInformation(GameTexts.FindText("str_warning_you_dont_have_enough_money", null), 0, null, null, "");
				return false;
			}
			if (this._playerAcceptsTraderOffer)
			{
				this._playerAcceptsTraderOffer = false;
				if (this.InventoryListener != null)
				{
					int gold = this.InventoryListener.GetGold();
					this.TransactionDebt = -gold;
				}
			}
			if (this.OwnerCharacter != null && this.OwnerCharacter.HeroObject != null && this.IsTrading)
			{
				GiveGoldAction.ApplyBetweenCharacters(null, this.OwnerCharacter.HeroObject, MathF.Min(-this.TotalAmount, this.InventoryListener.GetGold()), false);
				if (currentSettlementComponent != null && currentSettlementComponent.IsTown && this.OwnerCharacter.GetPerkValue(DefaultPerks.Trade.TrickleDown))
				{
					int num3 = 0;
					List<ValueTuple<ItemRosterElement, int>> boughtItems = this._transactionHistory.GetBoughtItems();
					int num4 = 0;
					while (boughtItems != null && num4 < boughtItems.Count)
					{
						ItemObject item = boughtItems[num4].Item1.EquipmentElement.Item;
						if (item != null && item.IsTradeGood)
						{
							num3 += boughtItems[num4].Item2;
						}
						num4++;
					}
					if (num3 >= 10000)
					{
						for (int i = 0; i < currentSettlementComponent.Settlement.Notables.Count; i++)
						{
							if (currentSettlementComponent.Settlement.Notables[i].IsMerchant)
							{
								int relationChange = MathF.Floor(DefaultPerks.Trade.TrickleDown.PrimaryBonus);
								ChangeRelationAction.ApplyRelationChangeBetweenHeroes(currentSettlementComponent.Settlement.Notables[i], this.OwnerCharacter.HeroObject, relationChange, true);
							}
						}
					}
				}
			}
			if (this.CanGainXpFromDiscarding)
			{
				CampaignEventDispatcher.Instance.OnItemsDiscardedByPlayer(this._rosters[0]);
			}
			CampaignEventDispatcher.Instance.OnPlayerInventoryExchange(this._transactionHistory.GetBoughtItems(), this._transactionHistory.GetSoldItems(), this.IsTrading);
			if (currentSettlementComponent != null && this.InventoryListener != null && this.IsTrading)
			{
				this.InventoryListener.SetGold(this.InventoryListener.GetGold() + this.TotalAmount);
			}
			else if (((currentMobileParty != null) ? currentMobileParty.Party.LeaderHero : null) != null && this.IsTrading)
			{
				GiveGoldAction.ApplyBetweenCharacters(null, this.CurrentMobileParty.Party.LeaderHero, this.TotalAmount, false);
				if (this.CurrentMobileParty.Party.LeaderHero.CompanionOf != null)
				{
					this.CurrentMobileParty.AddTaxGold((int)((float)this.TotalAmount * 0.1f));
				}
			}
			else if (partyBase != null && partyBase.LeaderHero == null && this.IsTrading)
			{
				GiveGoldAction.ApplyForCharacterToParty(null, partyBase, this.TotalAmount, false);
			}
			this._partyInitialEquipment = new InventoryLogic.PartyEquipment(this.OwnerParty);
			if (this.IsOtherPartyFromPlayerClan && this.LeftMemberRoster != null)
			{
				this._otherPartyInitialEquipment = new InventoryLogic.PartyEquipment(this.OtherParty.MobileParty);
			}
			return true;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00062E57 File Offset: 0x00061057
		public List<ValueTuple<ItemRosterElement, int>> GetBoughtItems()
		{
			return this._transactionHistory.GetBoughtItems();
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00062E64 File Offset: 0x00061064
		public List<ValueTuple<ItemRosterElement, int>> GetSoldItems()
		{
			return this._transactionHistory.GetSoldItems();
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x00062E71 File Offset: 0x00061071
		public bool CanInventoryCapacityIncrease(InventoryLogic.InventorySide side)
		{
			return this._inventoryMode != InventoryScreenHelper.InventoryMode.Warehouse || side > InventoryLogic.InventorySide.OtherInventory;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00062E82 File Offset: 0x00061082
		public bool GetCanItemIncreaseInventoryCapacity(ItemObject item)
		{
			return item.HasHorseComponent;
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00062E8C File Offset: 0x0006108C
		private void InitializeCategoryAverages()
		{
			if (Campaign.Current != null && Settlement.CurrentSettlement != null)
			{
				Town town = Settlement.CurrentSettlement.IsVillage ? Settlement.CurrentSettlement.Village.Bound.Town : Settlement.CurrentSettlement.Town;
				foreach (ItemCategory itemCategory in ItemCategories.All)
				{
					float num = 0f;
					for (int i = 0; i < Town.AllTowns.Count; i++)
					{
						if (Town.AllTowns[i] != town)
						{
							num += Town.AllTowns[i].MarketData.GetPriceFactor(itemCategory);
						}
					}
					float num2 = num / (float)(Town.AllTowns.Count - 1);
					this._itemCategoryAverages.Add(itemCategory, num2);
					Debug.Print(string.Format("Average value of {0} : {1}", itemCategory.GetName(), num2), 0, Debug.DebugColor.White, 17592186044416UL);
				}
			}
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x00062FB0 File Offset: 0x000611B0
		private void InitializeXpGainFromDonations()
		{
			this.XpGainFromDonations = 0f;
			bool flag = PerkHelper.PlayerHasAnyItemDonationPerk();
			bool flag2 = this._inventoryMode == InventoryScreenHelper.InventoryMode.Loot;
			if (flag && flag2)
			{
				this.XpGainFromDonations = (float)Campaign.Current.Models.ItemDiscardModel.GetXpBonusForDiscardingItems(this._rosters[0]);
			}
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x00063000 File Offset: 0x00061200
		private void HandleDonationOnTransferItem(ItemRosterElement rosterElement, int amount, bool isBuying, bool isSelling)
		{
			ItemObject item = rosterElement.EquipmentElement.Item;
			ItemDiscardModel itemDiscardModel = Campaign.Current.Models.ItemDiscardModel;
			if (this.CanGainXpFromDiscarding && (isSelling || isBuying) && item != null)
			{
				this.XpGainFromDonations += (float)(itemDiscardModel.GetXpBonusForDiscardingItem(item, amount) * (isSelling ? 1 : -1));
			}
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x0006305D File Offset: 0x0006125D
		public float GetAveragePriceFactorItemCategory(ItemCategory category)
		{
			if (this._itemCategoryAverages.ContainsKey(category))
			{
				return this._itemCategoryAverages[category];
			}
			return -99f;
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x00063080 File Offset: 0x00061280
		public bool IsThereAnyChanges()
		{
			if (this.IsThereAnyChangeBetweenRosters(this._rosters[1], this._rostersBackup[1]) || !this._partyInitialEquipment.IsEqual(new InventoryLogic.PartyEquipment(this.OwnerParty)))
			{
				return true;
			}
			InventoryLogic.PartyEquipment otherPartyInitialEquipment = this._otherPartyInitialEquipment;
			if (otherPartyInitialEquipment == null)
			{
				return false;
			}
			PartyBase otherParty = this.OtherParty;
			return !otherPartyInitialEquipment.IsEqual(new InventoryLogic.PartyEquipment((otherParty != null) ? otherParty.MobileParty : null));
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x000630EC File Offset: 0x000612EC
		private bool IsThereAnyChangeBetweenRosters(ItemRoster roster1, ItemRoster roster2)
		{
			if (roster1.Count != roster2.Count)
			{
				return true;
			}
			using (IEnumerator<ItemRosterElement> enumerator = roster1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemRosterElement item = enumerator.Current;
					if (!roster2.Any((ItemRosterElement e) => e.IsEqualTo(item)))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x00063164 File Offset: 0x00061364
		public void Reset(bool fromCancel)
		{
			this.ResetLogic(fromCancel);
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00063170 File Offset: 0x00061370
		private void ResetLogic(bool fromCancel)
		{
			Debug.Print("InventoryLogic::Reset", 0, Debug.DebugColor.White, 17592186044416UL);
			for (int i = 0; i < 2; i++)
			{
				this._rosters[i].Clear();
				this._rosters[i].Add(this._rostersBackup[i]);
			}
			this.TransactionDebt = 0;
			this._transactionHistory.Clear();
			this.InitializeXpGainFromDonations();
			this._partyInitialEquipment.ResetEquipment();
			InventoryLogic.PartyEquipment otherPartyInitialEquipment = this._otherPartyInitialEquipment;
			if (otherPartyInitialEquipment != null)
			{
				otherPartyInitialEquipment.ResetEquipment();
			}
			InventoryLogic.AfterResetDelegate afterReset = this.AfterReset;
			if (afterReset != null)
			{
				afterReset(this, fromCancel);
			}
			List<TransferCommandResult> resultList = new List<TransferCommandResult>();
			if (!fromCancel)
			{
				this.OnAfterTransfer(resultList);
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x00063218 File Offset: 0x00061418
		public bool CanPlayerCompleteTransaction()
		{
			InventoryLogic.CapacityData otherSideCapacityData = this.OtherSideCapacityData;
			int num = (otherSideCapacityData != null) ? otherSideCapacityData.GetCapacity() : -1;
			return (num == -1 || this.OtherSideCurrentWeight <= num || this.OtherSideCapacityData.CanForceTransaction()) && (!this.IsPreviewingItem || !this.IsTrading || this.TotalAmount <= 0 || (this.TotalAmount >= 0 && this.OwnerCharacter.HeroObject.Gold - this.TotalAmount >= 0));
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x00063298 File Offset: 0x00061498
		public bool CanSlaughterItem(ItemRosterElement element, InventoryLogic.InventorySide sideOfItem)
		{
			return (!this.IsTrading || this._transactionHistory.IsEmpty) && (this.IsSpecialActionsPermitted && this.IsSlaughterable(element.EquipmentElement.Item) && sideOfItem == InventoryLogic.InventorySide.PlayerInventory && element.Amount > 0) && !this._transactionHistory.GetBoughtItems().Any((ValueTuple<ItemRosterElement, int> i) => i.Item1.EquipmentElement.Item == element.EquipmentElement.Item);
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0006331F File Offset: 0x0006151F
		public bool IsSlaughterable(ItemObject item)
		{
			return item.Type == ItemObject.ItemTypeEnum.Animal || item.Type == ItemObject.ItemTypeEnum.Horse;
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x00063338 File Offset: 0x00061538
		public bool CanDonateItem(ItemRosterElement element, InventoryLogic.InventorySide sideOfItem)
		{
			return Game.Current.IsDevelopmentMode && this.IsSpecialActionsPermitted && element.Amount > 0 && this.IsDonatable(element.EquipmentElement.Item) && sideOfItem == InventoryLogic.InventorySide.PlayerInventory;
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x00063380 File Offset: 0x00061580
		public bool IsDonatable(ItemObject item)
		{
			return item.Type == ItemObject.ItemTypeEnum.Arrows || item.Type == ItemObject.ItemTypeEnum.BodyArmor || item.Type == ItemObject.ItemTypeEnum.Bolts || item.Type == ItemObject.ItemTypeEnum.SlingStones || item.Type == ItemObject.ItemTypeEnum.Bow || item.Type == ItemObject.ItemTypeEnum.Bullets || item.Type == ItemObject.ItemTypeEnum.Cape || item.Type == ItemObject.ItemTypeEnum.ChestArmor || item.Type == ItemObject.ItemTypeEnum.Crossbow || item.Type == ItemObject.ItemTypeEnum.Sling || item.Type == ItemObject.ItemTypeEnum.HandArmor || item.Type == ItemObject.ItemTypeEnum.HeadArmor || item.Type == ItemObject.ItemTypeEnum.HorseHarness || item.Type == ItemObject.ItemTypeEnum.LegArmor || item.Type == ItemObject.ItemTypeEnum.Musket || item.Type == ItemObject.ItemTypeEnum.OneHandedWeapon || item.Type == ItemObject.ItemTypeEnum.Pistol || item.Type == ItemObject.ItemTypeEnum.Polearm || item.Type == ItemObject.ItemTypeEnum.Shield || item.Type == ItemObject.ItemTypeEnum.Thrown || item.Type == ItemObject.ItemTypeEnum.TwoHandedWeapon;
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0006346F File Offset: 0x0006166F
		public void SetInventoryListener(InventoryListener inventoryListener)
		{
			this.InventoryListener = inventoryListener;
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x00063478 File Offset: 0x00061678
		public int GetItemPrice(EquipmentElement equipmentElement, bool isBuying = false)
		{
			bool flag = !isBuying;
			bool flag2 = false;
			int result = 0;
			int num;
			bool flag3;
			if (this._transactionHistory.GetLastTransfer(equipmentElement, out num, out flag3) && flag3 != flag)
			{
				flag2 = true;
				result = num;
			}
			if (this._useBasePrices)
			{
				return equipmentElement.GetBaseValue();
			}
			if (flag2)
			{
				return result;
			}
			return this.MarketData.GetPrice(equipmentElement, this.OwnerParty, flag, this.OtherParty);
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x000634D8 File Offset: 0x000616D8
		public int GetCostOfItemRosterElement(ItemRosterElement itemRosterElement, InventoryLogic.InventorySide side)
		{
			bool isBuying = side == InventoryLogic.InventorySide.OtherInventory && this.IsTrading;
			return this.GetItemPrice(itemRosterElement.EquipmentElement, isBuying);
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x00063500 File Offset: 0x00061700
		private void OnAfterTransfer(List<TransferCommandResult> resultList)
		{
			InventoryLogic.ProcessResultListDelegate afterTransfer = this.AfterTransfer;
			if (afterTransfer != null)
			{
				afterTransfer(this, resultList);
			}
			foreach (TransferCommandResult transferCommandResult in resultList)
			{
				if (transferCommandResult.EffectedNumber > 0)
				{
					Game.Current.EventManager.TriggerEvent<InventoryTransferItemEvent>(new InventoryTransferItemEvent(transferCommandResult.EffectedItemRosterElement.EquipmentElement.Item, transferCommandResult.ResultSide == InventoryLogic.InventorySide.PlayerInventory));
				}
			}
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x00063598 File Offset: 0x00061798
		public void AddTransferCommand(TransferCommand command)
		{
			this.ProcessTransferCommand(command);
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000635A4 File Offset: 0x000617A4
		public void AddTransferCommands(IEnumerable<TransferCommand> commands)
		{
			foreach (TransferCommand command in commands)
			{
				this.ProcessTransferCommand(command);
			}
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x000635EC File Offset: 0x000617EC
		public bool CheckItemRosterHasElement(InventoryLogic.InventorySide side, ItemRosterElement rosterElement, int number)
		{
			int num = this._rosters[(int)side].FindIndexOfElement(rosterElement.EquipmentElement);
			return num != -1 && this._rosters[(int)side].GetElementCopyAtIndex(num).Amount >= number;
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00063630 File Offset: 0x00061830
		private void ProcessTransferCommand(TransferCommand command)
		{
			List<TransferCommandResult> resultList = this.TransferItem(ref command);
			this.OnAfterTransfer(resultList);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x00063650 File Offset: 0x00061850
		private List<TransferCommandResult> TransferItem(ref TransferCommand transferCommand)
		{
			List<TransferCommandResult> list = new List<TransferCommandResult>();
			string format = "TransferItem Name: {0} | From: {1} To: {2} | Amount: {3}";
			object[] array = new object[4];
			int num = 0;
			ItemObject item = transferCommand.ElementToTransfer.EquipmentElement.Item;
			array[num] = (((item != null) ? item.Name.ToString() : null) ?? "null");
			array[1] = transferCommand.FromSide;
			array[2] = transferCommand.ToSide;
			array[3] = transferCommand.Amount;
			Debug.Print(string.Format(format, array), 0, Debug.DebugColor.White, 17592186044416UL);
			if (transferCommand.ElementToTransfer.EquipmentElement.Item != null && InventoryLogic.TransferIsMovementValid(ref transferCommand) && this.DoesTransferItemExist(ref transferCommand))
			{
				int num2 = 0;
				bool flag = false;
				if (!InventoryLogic.IsEquipmentSide(transferCommand.FromSide) && transferCommand.FromSide != InventoryLogic.InventorySide.None)
				{
					int index = this._rosters[(int)transferCommand.FromSide].FindIndexOfElement(transferCommand.ElementToTransfer.EquipmentElement);
					ItemRosterElement elementCopyAtIndex = this._rosters[(int)transferCommand.FromSide].GetElementCopyAtIndex(index);
					flag = (transferCommand.Amount == elementCopyAtIndex.Amount);
				}
				bool flag2 = this.IsSell(transferCommand.FromSide, transferCommand.ToSide);
				bool flag3 = this.IsBuy(transferCommand.FromSide, transferCommand.ToSide);
				for (int i = 0; i < transferCommand.Amount; i++)
				{
					if (InventoryLogic.IsEquipmentSide(transferCommand.ToSide) && transferCommand.ToSideEquipment[(int)transferCommand.ToEquipmentIndex].Item != null)
					{
						TransferCommand transferCommand2 = TransferCommand.Transfer(1, transferCommand.ToSide, InventoryLogic.InventorySide.PlayerInventory, new ItemRosterElement(transferCommand.ToSideEquipment[(int)transferCommand.ToEquipmentIndex], 1), transferCommand.ToEquipmentIndex, EquipmentIndex.None, transferCommand.Character);
						list.AddRange(this.TransferItem(ref transferCommand2));
					}
					EquipmentElement equipmentElement = transferCommand.ElementToTransfer.EquipmentElement;
					int itemPrice = this.GetItemPrice(equipmentElement, flag3);
					if (flag3 || flag2)
					{
						this._transactionHistory.RecordTransaction(equipmentElement, flag2, itemPrice);
					}
					if (this.IsTrading)
					{
						if (flag3)
						{
							num2 += itemPrice;
						}
						else if (flag2)
						{
							num2 -= itemPrice;
						}
					}
					if (InventoryLogic.IsEquipmentSide(transferCommand.FromSide))
					{
						ItemRosterElement itemRosterElement = new ItemRosterElement(transferCommand.FromSideEquipment[(int)transferCommand.FromEquipmentIndex], transferCommand.Amount);
						itemRosterElement.Amount--;
						transferCommand.FromSideEquipment[(int)transferCommand.FromEquipmentIndex] = itemRosterElement.EquipmentElement;
					}
					else if (transferCommand.FromSide == InventoryLogic.InventorySide.PlayerInventory || transferCommand.FromSide == InventoryLogic.InventorySide.OtherInventory)
					{
						this._rosters[(int)transferCommand.FromSide].AddToCounts(transferCommand.ElementToTransfer.EquipmentElement, -1);
					}
					if (InventoryLogic.IsEquipmentSide(transferCommand.ToSide))
					{
						ItemRosterElement elementToTransfer = transferCommand.ElementToTransfer;
						elementToTransfer.Amount = 1;
						transferCommand.ToSideEquipment[(int)transferCommand.ToEquipmentIndex] = elementToTransfer.EquipmentElement;
					}
					else if (transferCommand.ToSide == InventoryLogic.InventorySide.PlayerInventory || transferCommand.ToSide == InventoryLogic.InventorySide.OtherInventory)
					{
						this._rosters[(int)transferCommand.ToSide].AddToCounts(transferCommand.ElementToTransfer.EquipmentElement, 1);
					}
				}
				if (InventoryLogic.IsEquipmentSide(transferCommand.FromSide))
				{
					ItemRosterElement effectedItemRosterElement = new ItemRosterElement(transferCommand.FromSideEquipment[(int)transferCommand.FromEquipmentIndex], transferCommand.Amount);
					int amount = effectedItemRosterElement.Amount;
					effectedItemRosterElement.Amount = amount - 1;
					list.Add(new TransferCommandResult(transferCommand.FromSide, effectedItemRosterElement, -transferCommand.Amount, effectedItemRosterElement.Amount, transferCommand.FromEquipmentIndex, transferCommand.Character));
				}
				else if (transferCommand.FromSide == InventoryLogic.InventorySide.PlayerInventory || transferCommand.FromSide == InventoryLogic.InventorySide.OtherInventory)
				{
					if (flag)
					{
						list.Add(new TransferCommandResult(transferCommand.FromSide, new ItemRosterElement(transferCommand.ElementToTransfer.EquipmentElement, 0), -transferCommand.Amount, 0, transferCommand.FromEquipmentIndex, transferCommand.Character));
					}
					else
					{
						int index2 = this._rosters[(int)transferCommand.FromSide].FindIndexOfElement(transferCommand.ElementToTransfer.EquipmentElement);
						ItemRosterElement elementCopyAtIndex2 = this._rosters[(int)transferCommand.FromSide].GetElementCopyAtIndex(index2);
						list.Add(new TransferCommandResult(transferCommand.FromSide, elementCopyAtIndex2, -transferCommand.Amount, elementCopyAtIndex2.Amount, transferCommand.FromEquipmentIndex, transferCommand.Character));
					}
				}
				if (InventoryLogic.IsEquipmentSide(transferCommand.ToSide))
				{
					ItemRosterElement elementToTransfer2 = transferCommand.ElementToTransfer;
					elementToTransfer2.Amount = 1;
					list.Add(new TransferCommandResult(transferCommand.ToSide, elementToTransfer2, 1, 1, transferCommand.ToEquipmentIndex, transferCommand.Character));
				}
				else if (transferCommand.ToSide == InventoryLogic.InventorySide.PlayerInventory || transferCommand.ToSide == InventoryLogic.InventorySide.OtherInventory)
				{
					int index3 = this._rosters[(int)transferCommand.ToSide].FindIndexOfElement(transferCommand.ElementToTransfer.EquipmentElement);
					ItemRosterElement elementCopyAtIndex3 = this._rosters[(int)transferCommand.ToSide].GetElementCopyAtIndex(index3);
					list.Add(new TransferCommandResult(transferCommand.ToSide, elementCopyAtIndex3, transferCommand.Amount, elementCopyAtIndex3.Amount, transferCommand.ToEquipmentIndex, transferCommand.Character));
				}
				this.HandleDonationOnTransferItem(transferCommand.ElementToTransfer, transferCommand.Amount, flag3, flag2);
				this.TransactionDebt += num2;
			}
			return list;
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00063B66 File Offset: 0x00061D66
		public static bool IsEquipmentSide(InventoryLogic.InventorySide side)
		{
			return side == InventoryLogic.InventorySide.CivilianEquipment || side == InventoryLogic.InventorySide.BattleEquipment || side == InventoryLogic.InventorySide.StealthEquipment;
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x00063B76 File Offset: 0x00061D76
		private bool IsSell(InventoryLogic.InventorySide fromSide, InventoryLogic.InventorySide toSide)
		{
			return toSide == InventoryLogic.InventorySide.OtherInventory && (InventoryLogic.IsEquipmentSide(fromSide) || fromSide == InventoryLogic.InventorySide.PlayerInventory);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x00063B8B File Offset: 0x00061D8B
		private bool IsBuy(InventoryLogic.InventorySide fromSide, InventoryLogic.InventorySide toSide)
		{
			return fromSide == InventoryLogic.InventorySide.OtherInventory && (InventoryLogic.IsEquipmentSide(toSide) || toSide == InventoryLogic.InventorySide.PlayerInventory);
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00063BA0 File Offset: 0x00061DA0
		public void SlaughterItem(ItemRosterElement itemRosterElement)
		{
			List<TransferCommandResult> list = new List<TransferCommandResult>();
			EquipmentElement equipmentElement = itemRosterElement.EquipmentElement;
			int meatCount = equipmentElement.Item.HorseComponent.MeatCount;
			int hideCount = equipmentElement.Item.HorseComponent.HideCount;
			int index = this._rosters[1].AddToCounts(DefaultItems.Meat, meatCount);
			ItemRosterElement elementCopyAtIndex = this._rosters[1].GetElementCopyAtIndex(index);
			bool flag = itemRosterElement.Amount == 1;
			int index2 = this._rosters[1].AddToCounts(itemRosterElement.EquipmentElement, -1);
			if (flag)
			{
				list.Add(new TransferCommandResult(InventoryLogic.InventorySide.PlayerInventory, new ItemRosterElement(equipmentElement, 0), -1, 0, EquipmentIndex.None, null));
			}
			else
			{
				ItemRosterElement elementCopyAtIndex2 = this._rosters[1].GetElementCopyAtIndex(index2);
				list.Add(new TransferCommandResult(InventoryLogic.InventorySide.PlayerInventory, elementCopyAtIndex2, -1, elementCopyAtIndex2.Amount, EquipmentIndex.None, null));
			}
			list.Add(new TransferCommandResult(InventoryLogic.InventorySide.PlayerInventory, elementCopyAtIndex, meatCount, elementCopyAtIndex.Amount, EquipmentIndex.None, null));
			if (hideCount > 0)
			{
				int index3 = this._rosters[1].AddToCounts(DefaultItems.Hides, hideCount);
				ItemRosterElement elementCopyAtIndex3 = this._rosters[1].GetElementCopyAtIndex(index3);
				list.Add(new TransferCommandResult(InventoryLogic.InventorySide.PlayerInventory, elementCopyAtIndex3, hideCount, elementCopyAtIndex3.Amount, EquipmentIndex.None, null));
			}
			this.SetCurrentStateAsInitial();
			this.OnAfterTransfer(list);
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x00063CD4 File Offset: 0x00061ED4
		public void DonateItem(ItemRosterElement itemRosterElement)
		{
			List<TransferCommandResult> list = new List<TransferCommandResult>();
			int tier = (int)itemRosterElement.EquipmentElement.Item.Tier;
			int num = 100 * (tier + 1);
			InventoryLogic.InventorySide inventorySide = InventoryLogic.InventorySide.PlayerInventory;
			int index = this._rosters[(int)inventorySide].AddToCounts(itemRosterElement.EquipmentElement, -1);
			ItemRosterElement elementCopyAtIndex = this._rosters[(int)inventorySide].GetElementCopyAtIndex(index);
			list.Add(new TransferCommandResult(InventoryLogic.InventorySide.PlayerInventory, elementCopyAtIndex, -1, elementCopyAtIndex.Amount, EquipmentIndex.None, null));
			if (num > 0)
			{
				TroopRosterElement randomElementWithPredicate = PartyBase.MainParty.MemberRoster.GetTroopRoster().GetRandomElementWithPredicate((TroopRosterElement m) => !m.Character.IsHero && m.Character.UpgradeTargets.Length != 0);
				if (randomElementWithPredicate.Character != null)
				{
					PartyBase.MainParty.MemberRoster.AddXpToTroop(randomElementWithPredicate.Character, num);
					TextObject textObject = new TextObject("{=Kwja0a4s}Added {XPAMOUNT} amount of xp to {TROOPNAME}", null);
					textObject.SetTextVariable("XPAMOUNT", num);
					textObject.SetTextVariable("TROOPNAME", randomElementWithPredicate.Character.Name.ToString());
					Debug.Print(textObject.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
					MBInformationManager.AddQuickInformation(textObject, 0, null, null, "");
				}
			}
			this.SetCurrentStateAsInitial();
			this.OnAfterTransfer(list);
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x00063E08 File Offset: 0x00062008
		private static bool TransferIsMovementValid(ref TransferCommand transferCommand)
		{
			if (transferCommand.ElementToTransfer.EquipmentElement.IsQuestItem)
			{
				BannerComponent bannerComponent = transferCommand.ElementToTransfer.EquipmentElement.Item.BannerComponent;
				if (((bannerComponent != null) ? bannerComponent.BannerEffect : null) == null || ((transferCommand.FromSide != InventoryLogic.InventorySide.PlayerInventory || !InventoryLogic.IsEquipmentSide(transferCommand.ToSide)) && (!InventoryLogic.IsEquipmentSide(transferCommand.FromSide) || transferCommand.ToSide != InventoryLogic.InventorySide.PlayerInventory)))
				{
					return false;
				}
			}
			bool result = false;
			if (InventoryLogic.IsEquipmentSide(transferCommand.ToSide))
			{
				InventoryScreenHelper.InventoryItemType inventoryItemTypeOfItem = InventoryScreenHelper.GetInventoryItemTypeOfItem(transferCommand.ElementToTransfer.EquipmentElement.Item);
				switch (transferCommand.ToEquipmentIndex)
				{
				case EquipmentIndex.WeaponItemBeginSlot:
				case EquipmentIndex.Weapon1:
				case EquipmentIndex.Weapon2:
				case EquipmentIndex.Weapon3:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.Weapon || inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.Shield);
					break;
				case EquipmentIndex.ExtraWeaponSlot:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.Banner);
					break;
				case EquipmentIndex.NumAllWeaponSlots:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.HeadArmor);
					break;
				case EquipmentIndex.Body:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.BodyArmor);
					break;
				case EquipmentIndex.Leg:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.LegArmor);
					break;
				case EquipmentIndex.Gloves:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.HandArmor);
					break;
				case EquipmentIndex.Cape:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.Cape);
					break;
				case EquipmentIndex.ArmorItemEndSlot:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.Horse);
					break;
				case EquipmentIndex.HorseHarness:
					result = (inventoryItemTypeOfItem == InventoryScreenHelper.InventoryItemType.HorseHarness);
					break;
				}
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x00063F4C File Offset: 0x0006214C
		private bool DoesTransferItemExist(ref TransferCommand transferCommand)
		{
			if (transferCommand.FromSide == InventoryLogic.InventorySide.OtherInventory || transferCommand.FromSide == InventoryLogic.InventorySide.PlayerInventory)
			{
				return this.CheckItemRosterHasElement(transferCommand.FromSide, transferCommand.ElementToTransfer, transferCommand.Amount);
			}
			return transferCommand.FromSide != InventoryLogic.InventorySide.None && transferCommand.FromSideEquipment[(int)transferCommand.FromEquipmentIndex].Item != null && transferCommand.ElementToTransfer.EquipmentElement.IsEqualTo(transferCommand.FromSideEquipment[(int)transferCommand.FromEquipmentIndex]);
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x00063FD2 File Offset: 0x000621D2
		public void TransferOne(ItemRosterElement itemRosterElement)
		{
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00063FD4 File Offset: 0x000621D4
		public int GetElementCountOnSide(InventoryLogic.InventorySide side)
		{
			return this._rosters[(int)side].Count;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00063FE3 File Offset: 0x000621E3
		public IReadOnlyList<ItemRosterElement> GetElementsInInitialRoster(InventoryLogic.InventorySide side)
		{
			return this._rostersBackup[(int)side];
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00063FED File Offset: 0x000621ED
		public IReadOnlyList<ItemRosterElement> GetElementsInRoster(InventoryLogic.InventorySide side)
		{
			return this._rosters[(int)side];
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00063FF8 File Offset: 0x000621F8
		private void SetCurrentStateAsInitial()
		{
			for (int i = 0; i < this._rostersBackup.Length; i++)
			{
				this._rostersBackup[i] = new ItemRoster(this._rosters[i]);
			}
			this._partyInitialEquipment = new InventoryLogic.PartyEquipment(this.OwnerParty);
			if (this.IsOtherPartyFromPlayerClan && this.LeftMemberRoster != null)
			{
				this._otherPartyInitialEquipment = new InventoryLogic.PartyEquipment(this.OtherParty.MobileParty);
			}
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x00064064 File Offset: 0x00062264
		public ItemRosterElement? FindItemFromSide(InventoryLogic.InventorySide side, EquipmentElement item)
		{
			int num = this._rosters[(int)side].FindIndexOfElement(item);
			if (num >= 0)
			{
				return new ItemRosterElement?(this._rosters[(int)side].ElementAt(num));
			}
			return null;
		}

		// Token: 0x040006F4 RID: 1780
		private ItemRoster[] _rosters;

		// Token: 0x040006F5 RID: 1781
		private ItemRoster[] _rostersBackup;

		// Token: 0x040006F6 RID: 1782
		private IWorkshopWarehouseCampaignBehavior _workshopWarehouseBehavior;

		// Token: 0x040006FC RID: 1788
		public bool IsPreviewingItem;

		// Token: 0x040006FD RID: 1789
		private InventoryLogic.PartyEquipment _partyInitialEquipment;

		// Token: 0x040006FE RID: 1790
		private InventoryLogic.PartyEquipment _otherPartyInitialEquipment;

		// Token: 0x04000704 RID: 1796
		private float _xpGainFromDonations;

		// Token: 0x04000705 RID: 1797
		private int _transactionDebt;

		// Token: 0x04000706 RID: 1798
		private bool _playerAcceptsTraderOffer;

		// Token: 0x04000707 RID: 1799
		private InventoryLogic.TransactionHistory _transactionHistory = new InventoryLogic.TransactionHistory();

		// Token: 0x04000708 RID: 1800
		private Dictionary<ItemCategory, float> _itemCategoryAverages = new Dictionary<ItemCategory, float>();

		// Token: 0x04000709 RID: 1801
		private bool _useBasePrices;

		// Token: 0x0400070A RID: 1802
		public InventoryScreenHelper.InventoryCategoryType MerchantItemType = InventoryScreenHelper.InventoryCategoryType.None;

		// Token: 0x0400070B RID: 1803
		private InventoryScreenHelper.InventoryMode _inventoryMode;

		// Token: 0x02000581 RID: 1409
		public enum TransferType
		{
			// Token: 0x04001801 RID: 6145
			Neutral,
			// Token: 0x04001802 RID: 6146
			Sell,
			// Token: 0x04001803 RID: 6147
			Buy
		}

		// Token: 0x02000582 RID: 1410
		public enum InventorySide
		{
			// Token: 0x04001805 RID: 6149
			OtherInventory,
			// Token: 0x04001806 RID: 6150
			PlayerInventory,
			// Token: 0x04001807 RID: 6151
			CivilianEquipment,
			// Token: 0x04001808 RID: 6152
			BattleEquipment,
			// Token: 0x04001809 RID: 6153
			StealthEquipment,
			// Token: 0x0400180A RID: 6154
			None = -1
		}

		// Token: 0x02000583 RID: 1411
		// (Invoke) Token: 0x0600508D RID: 20621
		public delegate void AfterResetDelegate(InventoryLogic inventoryLogic, bool fromCancel);

		// Token: 0x02000584 RID: 1412
		// (Invoke) Token: 0x06005091 RID: 20625
		public delegate void TotalAmountChangeDelegate(int newTotalAmount);

		// Token: 0x02000585 RID: 1413
		// (Invoke) Token: 0x06005095 RID: 20629
		public delegate void ProcessResultListDelegate(InventoryLogic inventoryLogic, List<TransferCommandResult> results);

		// Token: 0x02000586 RID: 1414
		private class PartyEquipment
		{
			// Token: 0x17000F78 RID: 3960
			// (get) Token: 0x06005098 RID: 20632 RVA: 0x0018F040 File Offset: 0x0018D240
			// (set) Token: 0x06005099 RID: 20633 RVA: 0x0018F048 File Offset: 0x0018D248
			public Dictionary<CharacterObject, Equipment[]> CharacterEquipments { get; private set; }

			// Token: 0x0600509A RID: 20634 RVA: 0x0018F051 File Offset: 0x0018D251
			public PartyEquipment(MobileParty party)
			{
				this.CharacterEquipments = new Dictionary<CharacterObject, Equipment[]>();
				this.InitializeCopyFrom(party);
			}

			// Token: 0x0600509B RID: 20635 RVA: 0x0018F06C File Offset: 0x0018D26C
			public void InitializeCopyFrom(MobileParty party)
			{
				this.CharacterEquipments = new Dictionary<CharacterObject, Equipment[]>();
				for (int i = 0; i < party.MemberRoster.Count; i++)
				{
					CharacterObject character = party.MemberRoster.GetElementCopyAtIndex(i).Character;
					if (character.IsHero)
					{
						this.CharacterEquipments.Add(character, new Equipment[]
						{
							new Equipment(character.FirstBattleEquipment),
							new Equipment(character.FirstCivilianEquipment),
							new Equipment(character.FirstStealthEquipment)
						});
					}
				}
			}

			// Token: 0x0600509C RID: 20636 RVA: 0x0018F0F0 File Offset: 0x0018D2F0
			internal void ResetEquipment()
			{
				foreach (KeyValuePair<CharacterObject, Equipment[]> keyValuePair in this.CharacterEquipments)
				{
					foreach (Equipment equipment in keyValuePair.Value)
					{
						if (equipment.IsBattle)
						{
							keyValuePair.Key.FirstBattleEquipment.FillFrom(equipment, true);
						}
						else if (equipment.IsCivilian)
						{
							keyValuePair.Key.FirstCivilianEquipment.FillFrom(equipment, true);
						}
						else if (equipment.IsStealth)
						{
							keyValuePair.Key.FirstStealthEquipment.FillFrom(equipment, true);
						}
						else
						{
							Debug.FailedAssert("Equipment type cannot be found!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Inventory\\InventoryLogic.cs", "ResetEquipment", 1206);
						}
					}
				}
			}

			// Token: 0x0600509D RID: 20637 RVA: 0x0018F1D8 File Offset: 0x0018D3D8
			public void SetReference(InventoryLogic.PartyEquipment partyEquipment)
			{
				this.CharacterEquipments.Clear();
				this.CharacterEquipments = partyEquipment.CharacterEquipments;
			}

			// Token: 0x0600509E RID: 20638 RVA: 0x0018F1F4 File Offset: 0x0018D3F4
			public bool IsEqual(InventoryLogic.PartyEquipment partyEquipment)
			{
				if (partyEquipment.CharacterEquipments.Keys.Count != this.CharacterEquipments.Keys.Count)
				{
					return false;
				}
				foreach (CharacterObject characterObject in partyEquipment.CharacterEquipments.Keys)
				{
					if (!this.CharacterEquipments.Keys.Contains(characterObject))
					{
						return false;
					}
					Equipment[] array;
					if (!this.CharacterEquipments.TryGetValue(characterObject, out array))
					{
						return false;
					}
					Equipment[] array2;
					if (!partyEquipment.CharacterEquipments.TryGetValue(characterObject, out array2) || array2.Length != array.Length)
					{
						return false;
					}
					for (int i = 0; i < array.Length; i++)
					{
						if (!array[i].IsEquipmentEqualTo(array2[i]))
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x02000587 RID: 1415
		private class ItemLog : IReadOnlyCollection<int>, IEnumerable<int>, IEnumerable
		{
			// Token: 0x17000F79 RID: 3961
			// (get) Token: 0x0600509F RID: 20639 RVA: 0x0018F2E0 File Offset: 0x0018D4E0
			public bool IsSelling
			{
				get
				{
					return this._isSelling;
				}
			}

			// Token: 0x17000F7A RID: 3962
			// (get) Token: 0x060050A0 RID: 20640 RVA: 0x0018F2E8 File Offset: 0x0018D4E8
			public int Count
			{
				get
				{
					return ((IReadOnlyCollection<int>)this._transactions).Count;
				}
			}

			// Token: 0x060050A1 RID: 20641 RVA: 0x0018F2F5 File Offset: 0x0018D4F5
			private void AddTransaction(int price, bool isSelling)
			{
				if (this._transactions.IsEmpty<int>())
				{
					this._isSelling = isSelling;
				}
				this._transactions.Add(price);
			}

			// Token: 0x060050A2 RID: 20642 RVA: 0x0018F318 File Offset: 0x0018D518
			private void RemoveLastTransaction()
			{
				if (!this._transactions.IsEmpty<int>())
				{
					this._transactions.RemoveAt(this._transactions.Count - 1);
					return;
				}
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Inventory\\InventoryLogic.cs", "RemoveLastTransaction", 1286);
			}

			// Token: 0x060050A3 RID: 20643 RVA: 0x0018F364 File Offset: 0x0018D564
			public void RecordTransaction(int price, bool isSelling)
			{
				if (!this._transactions.IsEmpty<int>() && isSelling != this._isSelling)
				{
					this.RemoveLastTransaction();
					return;
				}
				this.AddTransaction(price, isSelling);
			}

			// Token: 0x060050A4 RID: 20644 RVA: 0x0018F38B File Offset: 0x0018D58B
			public bool GetLastTransaction(out int price, out bool isSelling)
			{
				if (this._transactions.IsEmpty<int>())
				{
					price = 0;
					isSelling = false;
					return false;
				}
				price = this._transactions[this._transactions.Count - 1];
				isSelling = this._isSelling;
				return true;
			}

			// Token: 0x060050A5 RID: 20645 RVA: 0x0018F3C5 File Offset: 0x0018D5C5
			public IEnumerator<int> GetEnumerator()
			{
				return ((IEnumerable<int>)this._transactions).GetEnumerator();
			}

			// Token: 0x060050A6 RID: 20646 RVA: 0x0018F3D2 File Offset: 0x0018D5D2
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<int>)this._transactions).GetEnumerator();
			}

			// Token: 0x0400180C RID: 6156
			private List<int> _transactions = new List<int>();

			// Token: 0x0400180D RID: 6157
			private bool _isSelling;
		}

		// Token: 0x02000588 RID: 1416
		public class CapacityData
		{
			// Token: 0x060050A8 RID: 20648 RVA: 0x0018F3F2 File Offset: 0x0018D5F2
			public CapacityData(Func<int> getCapacity, Func<TextObject> getCapacityExceededWarningText, Func<TextObject> getCapacityExceededHintText, bool forceTransaction = false)
			{
				this._getCapacity = getCapacity;
				this._getCapacityExceededWarningText = getCapacityExceededWarningText;
				this._getCapacityExceededHintText = getCapacityExceededHintText;
				this._forceTransaction = forceTransaction;
			}

			// Token: 0x060050A9 RID: 20649 RVA: 0x0018F417 File Offset: 0x0018D617
			public int GetCapacity()
			{
				Func<int> getCapacity = this._getCapacity;
				if (getCapacity == null)
				{
					return -1;
				}
				return getCapacity();
			}

			// Token: 0x060050AA RID: 20650 RVA: 0x0018F42A File Offset: 0x0018D62A
			public bool CanForceTransaction()
			{
				return this._forceTransaction;
			}

			// Token: 0x060050AB RID: 20651 RVA: 0x0018F432 File Offset: 0x0018D632
			public TextObject GetCapacityExceededWarningText()
			{
				Func<TextObject> getCapacityExceededWarningText = this._getCapacityExceededWarningText;
				if (getCapacityExceededWarningText == null)
				{
					return null;
				}
				return getCapacityExceededWarningText();
			}

			// Token: 0x060050AC RID: 20652 RVA: 0x0018F445 File Offset: 0x0018D645
			public TextObject GetCapacityExceededHintText()
			{
				Func<TextObject> getCapacityExceededHintText = this._getCapacityExceededHintText;
				if (getCapacityExceededHintText == null)
				{
					return null;
				}
				return getCapacityExceededHintText();
			}

			// Token: 0x0400180E RID: 6158
			private readonly Func<int> _getCapacity;

			// Token: 0x0400180F RID: 6159
			private readonly Func<TextObject> _getCapacityExceededWarningText;

			// Token: 0x04001810 RID: 6160
			private readonly Func<TextObject> _getCapacityExceededHintText;

			// Token: 0x04001811 RID: 6161
			private readonly bool _forceTransaction;
		}

		// Token: 0x02000589 RID: 1417
		private class TransactionHistory
		{
			// Token: 0x060050AD RID: 20653 RVA: 0x0018F458 File Offset: 0x0018D658
			internal void RecordTransaction(EquipmentElement elementToTransfer, bool isSelling, int price)
			{
				InventoryLogic.ItemLog itemLog;
				if (!this._transactionLogs.TryGetValue(elementToTransfer, out itemLog))
				{
					itemLog = new InventoryLogic.ItemLog();
					this._transactionLogs[elementToTransfer] = itemLog;
				}
				itemLog.RecordTransaction(price, isSelling);
			}

			// Token: 0x17000F7B RID: 3963
			// (get) Token: 0x060050AE RID: 20654 RVA: 0x0018F490 File Offset: 0x0018D690
			public bool IsEmpty
			{
				get
				{
					return this._transactionLogs.IsEmpty<KeyValuePair<EquipmentElement, InventoryLogic.ItemLog>>();
				}
			}

			// Token: 0x060050AF RID: 20655 RVA: 0x0018F49D File Offset: 0x0018D69D
			public void Clear()
			{
				this._transactionLogs.Clear();
			}

			// Token: 0x060050B0 RID: 20656 RVA: 0x0018F4AC File Offset: 0x0018D6AC
			public bool GetLastTransfer(EquipmentElement equipmentElement, out int lastPrice, out bool lastIsSelling)
			{
				InventoryLogic.ItemLog itemLog;
				bool flag = this._transactionLogs.TryGetValue(equipmentElement, out itemLog);
				lastPrice = 0;
				lastIsSelling = false;
				return flag && itemLog.GetLastTransaction(out lastPrice, out lastIsSelling);
			}

			// Token: 0x060050B1 RID: 20657 RVA: 0x0018F4DC File Offset: 0x0018D6DC
			internal List<ValueTuple<ItemRosterElement, int>> GetTransferredItems(bool isSelling)
			{
				List<ValueTuple<ItemRosterElement, int>> list = new List<ValueTuple<ItemRosterElement, int>>();
				foreach (KeyValuePair<EquipmentElement, InventoryLogic.ItemLog> keyValuePair in this._transactionLogs)
				{
					if (keyValuePair.Value.Count > 0 && !keyValuePair.Value.IsSelling == isSelling)
					{
						int item = keyValuePair.Value.Sum();
						list.Add(new ValueTuple<ItemRosterElement, int>(new ItemRosterElement(keyValuePair.Key.Item, keyValuePair.Value.Count, keyValuePair.Key.ItemModifier), item));
					}
				}
				return list;
			}

			// Token: 0x060050B2 RID: 20658 RVA: 0x0018F59C File Offset: 0x0018D79C
			internal List<ValueTuple<ItemRosterElement, int>> GetBoughtItems()
			{
				return this.GetTransferredItems(true);
			}

			// Token: 0x060050B3 RID: 20659 RVA: 0x0018F5A5 File Offset: 0x0018D7A5
			internal List<ValueTuple<ItemRosterElement, int>> GetSoldItems()
			{
				return this.GetTransferredItems(false);
			}

			// Token: 0x04001812 RID: 6162
			private Dictionary<EquipmentElement, InventoryLogic.ItemLog> _transactionLogs = new Dictionary<EquipmentElement, InventoryLogic.ItemLog>();
		}
	}
}
