using System;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200017F RID: 383
	public class ShipTradeCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001941 RID: 6465 RVA: 0x000B29F0 File Offset: 0x000B0BF0
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.OnShipRepairedEvent.AddNonSerializedListener(this, new Action<Ship, Settlement>(this.OnShipRepaired));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x000B2AA0 File Offset: 0x000B0CA0
		private void OnGameLoadFinished()
		{
			if (MBSaveLoad.IsUpdatingGameVersion && MBSaveLoad.LastLoadedGameVersion.IsOlderThan(ApplicationVersion.FromString("v1.3.9.103828", 0)))
			{
				foreach (MobileParty mobileParty in MobileParty.AllLordParties)
				{
					if (mobileParty != MobileParty.MainParty && mobileParty.MapEvent == null && mobileParty.SiegeEvent == null && mobileParty.ActualClan != null && mobileParty.LeaderHero != null && mobileParty.Ships.Count > 0 && mobileParty.IsActive && !mobileParty.IsCurrentlyUsedByAQuest && mobileParty.LeaderHero.IsActive)
					{
						int num = 0;
						Ship ship;
						while (this.TryGetShipToSell(mobileParty, out ship))
						{
							num += (int)Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, mobileParty.Party, null);
							DestroyShipAction.Apply(ship);
						}
						if (num > 0)
						{
							GiveGoldAction.ApplyBetweenCharacters(null, mobileParty.ActualClan.Leader, num, false);
						}
					}
				}
				foreach (MobileParty mobileParty2 in MobileParty.AllBanditParties)
				{
					if (mobileParty2.MapEvent == null && mobileParty2.ActualClan != null && mobileParty2.Ships.Count > 0 && mobileParty2.IsActive && !mobileParty2.IsCurrentlyUsedByAQuest && mobileParty2.Ships.Count > Campaign.Current.Models.PartyShipLimitModel.GetIdealShipNumber(mobileParty2))
					{
						for (int i = mobileParty2.Ships.Count - 1; i > Campaign.Current.Models.PartyShipLimitModel.GetIdealShipNumber(mobileParty2) - 1; i--)
						{
							DestroyShipAction.Apply(mobileParty2.Ships[i]);
						}
					}
				}
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x000B2CAC File Offset: 0x000B0EAC
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			foreach (Clan clan in Clan.All)
			{
				this.DailyTickClan(clan);
			}
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x000B2D00 File Offset: 0x000B0F00
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x000B2D04 File Offset: 0x000B0F04
		private void DailyTickClan(Clan clan)
		{
			if (!clan.IsBanditFaction && !clan.IsEliminated && clan != Clan.PlayerClan)
			{
				this.ConsiderPurchasingShip(clan);
				this.ConsiderSwappingClanLeaderShips(clan);
				this.ConsiderSwappingShipsBetweenClanParties(clan);
				if (this.GetTotalNumberOfWarShipsInClan(clan) > NavalDLCManager.Instance.GameModels.ClanShipOwnershipModel.GetIdealShipNumberForClan(clan))
				{
					this.ConsiderSellingShips(clan);
				}
			}
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x000B2D64 File Offset: 0x000B0F64
		private void ConsiderPurchasingShip(Clan clan)
		{
			if (MBRandom.RandomFloat < this.GetClanShipPurchaseChance(clan))
			{
				MobileParty partyToGiveShipTo = this.GetPartyToGiveShipTo(clan);
				if (partyToGiveShipTo != null)
				{
					Town townToBuyShipFrom = this.GetTownToBuyShipFrom(clan);
					if (townToBuyShipFrom != null)
					{
						this.TryPurchasingShipFromTown(partyToGiveShipTo, townToBuyShipFrom);
					}
				}
			}
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x000B2D9D File Offset: 0x000B0F9D
		private float GetClanShipPurchaseChance(Clan clan)
		{
			return 0.5f;
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x000B2DA4 File Offset: 0x000B0FA4
		private void TryPurchasingShipFromTown(MobileParty mobileParty, Town town)
		{
			Ship ship = null;
			MBList<Ship> mblist = mobileParty.Ships.ToMBList<Ship>();
			float num = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
			foreach (Ship ship2 in town.AvailableShips)
			{
				if (Campaign.Current.Models.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship2) && Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship2, town.Settlement.Party, mobileParty.Party) < (float)mobileParty.ActualClan.Gold * 0.2f)
				{
					mblist.Add(ship2);
					float scoreForPartyShipComposition = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
					mblist.Remove(ship2);
					if (scoreForPartyShipComposition > num)
					{
						num = scoreForPartyShipComposition;
						ship = ship2;
					}
				}
			}
			Ship ship3 = null;
			foreach (Ship ship4 in town.AvailableShips)
			{
				if (Campaign.Current.Models.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship4))
				{
					for (int i = 0; i < mblist.Count; i++)
					{
						if (Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship4, town.Settlement.Party, mobileParty.Party) < (float)mobileParty.ActualClan.Gold * 0.2f)
						{
							Ship ship5 = mblist[i];
							mblist[i] = ship4;
							float scoreForPartyShipComposition2 = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
							if (scoreForPartyShipComposition2 > num)
							{
								num = scoreForPartyShipComposition2;
								ship = ship4;
								ship3 = ship5;
							}
							mblist[i] = ship5;
						}
					}
				}
			}
			if (ship != null)
			{
				if (ship3 != null)
				{
					ChangeShipOwnerAction.ApplyByTrade(town.Settlement.Party, ship3);
				}
				ChangeShipOwnerAction.ApplyByTrade(mobileParty.Party, ship);
			}
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x000B2FD0 File Offset: 0x000B11D0
		private MobileParty GetPartyToGiveShipTo(Clan clan)
		{
			MobileParty result = null;
			float num = float.MaxValue;
			foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
			{
				if (this.CanPartyTradeShip(warPartyComponent.MobileParty))
				{
					float scoreForPartyShipComposition = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(warPartyComponent.MobileParty, warPartyComponent.MobileParty.Ships);
					if (scoreForPartyShipComposition < num)
					{
						num = scoreForPartyShipComposition;
						result = warPartyComponent.MobileParty;
					}
				}
			}
			return result;
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x000B306C File Offset: 0x000B126C
		private Town GetTownToBuyShipFrom(Clan clan)
		{
			Town town = null;
			if (clan.MapFaction.Fiefs.Count > 0)
			{
				town = clan.MapFaction.Fiefs.GetRandomElementWithPredicate((Town x) => this.CanClanBuyShipFromTown(clan, x));
			}
			if (town == null && MBRandom.RandomFloat < 0.2f)
			{
				town = Town.AllTowns.GetRandomElementWithPredicate((Town x) => this.CanClanBuyShipFromTown(clan, x) && !x.MapFaction.IsAtWarWith(clan));
			}
			return town;
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x000B30F0 File Offset: 0x000B12F0
		private bool CanClanBuyShipFromTown(Clan clan, Town town)
		{
			return !town.IsUnderSiege && town.AvailableShips.Count > 0;
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x000B310C File Offset: 0x000B130C
		private void ConsiderSwappingClanLeaderShips(Clan clan)
		{
			if (MBRandom.RandomFloat < 0.75f && clan.WarPartyComponents.Count > 2 && this.CanPartyTradeShip(clan.Leader.PartyBelongedTo))
			{
				MobileParty mobileParty = clan.WarPartyComponents.GetRandomElementWithPredicate((WarPartyComponent x) => x.MobileParty != clan.Leader.PartyBelongedTo).MobileParty;
				if (mobileParty != null && this.CanPartyTradeShip(mobileParty))
				{
					MBList<Ship> mblist = clan.Leader.PartyBelongedTo.Ships.ToMBList<Ship>();
					float num = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(clan.Leader.PartyBelongedTo, mblist);
					Tuple<Ship, Ship> tuple = new Tuple<Ship, Ship>(null, null);
					for (int i = mblist.Count - 1; i >= 0; i--)
					{
						Ship ship = mblist[i];
						if (ship.IsTradeable && Campaign.Current.Models.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship))
						{
							MBList<Ship> mblist2 = mobileParty.Ships.ToMBList<Ship>();
							if (mblist2.Any<Ship>())
							{
								mblist.RemoveAt(i);
								for (int j = 0; j < mblist2.Count; j++)
								{
									Ship ship2 = mblist2[j];
									if (ship2.IsTradeable && Campaign.Current.Models.ShipDistributionModel.CanPartyTakeShip(clan.Leader.PartyBelongedTo.Party, ship2))
									{
										mblist.Add(ship2);
										float scoreForPartyShipComposition = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(clan.Leader.PartyBelongedTo, mblist);
										if (scoreForPartyShipComposition > num)
										{
											num = scoreForPartyShipComposition;
											tuple = new Tuple<Ship, Ship>(ship, ship2);
										}
										mblist.Remove(ship2);
									}
								}
								mblist.Add(ship);
							}
						}
					}
					if (tuple.Item1 != null)
					{
						ChangeShipOwnerAction.ApplyByTransferring(tuple.Item2.Owner, tuple.Item1);
						ChangeShipOwnerAction.ApplyByTransferring(clan.Leader.PartyBelongedTo.Party, tuple.Item2);
					}
				}
			}
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x000B334C File Offset: 0x000B154C
		private void ConsiderSwappingShipsBetweenClanParties(Clan clan)
		{
			if (MBRandom.RandomFloat < 0.75f && clan.WarPartyComponents.Count > 2)
			{
				ShipTradeCampaignBehavior.<>c__DisplayClass17_0 CS$<>8__locals1 = new ShipTradeCampaignBehavior.<>c__DisplayClass17_0();
				CS$<>8__locals1.<>4__this = this;
				ShipTradeCampaignBehavior.<>c__DisplayClass17_0 CS$<>8__locals2 = CS$<>8__locals1;
				WarPartyComponent randomElementWithPredicate = clan.WarPartyComponents.GetRandomElementWithPredicate((WarPartyComponent x) => this.CanPartyTradeShip(x.MobileParty));
				CS$<>8__locals2.party1 = ((randomElementWithPredicate != null) ? randomElementWithPredicate.MobileParty : null);
				WarPartyComponent randomElementWithPredicate2 = clan.WarPartyComponents.GetRandomElementWithPredicate((WarPartyComponent x) => x.MobileParty != CS$<>8__locals1.party1 && CS$<>8__locals1.<>4__this.CanPartyTradeShip(x.MobileParty));
				MobileParty mobileParty = (randomElementWithPredicate2 != null) ? randomElementWithPredicate2.MobileParty : null;
				if (CS$<>8__locals1.party1 != null && mobileParty != null && !CS$<>8__locals1.party1.IsDisbanding && !mobileParty.IsDisbanding)
				{
					MBList<Ship> mblist = CS$<>8__locals1.party1.Ships.ToMBList<Ship>();
					MBList<Ship> mblist2 = mobileParty.Ships.ToMBList<Ship>();
					float scoreForPartyShipComposition = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(CS$<>8__locals1.party1, mblist);
					float scoreForPartyShipComposition2 = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist2);
					float num = scoreForPartyShipComposition + scoreForPartyShipComposition2;
					Tuple<Ship, Ship> tuple = new Tuple<Ship, Ship>(null, null);
					for (int i = mblist.Count - 1; i >= 0; i--)
					{
						Ship ship = mblist[i];
						if (ship.IsTradeable && Campaign.Current.Models.ShipDistributionModel.CanPartyTakeShip(mobileParty.Party, ship))
						{
							mblist.RemoveAt(i);
							float scoreForPartyShipComposition3 = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(CS$<>8__locals1.party1, mblist);
							mblist2.Add(ship);
							float scoreForPartyShipComposition4 = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist2);
							mblist2.Remove(ship);
							if (scoreForPartyShipComposition3 + scoreForPartyShipComposition4 > num && CS$<>8__locals1.party1.Ships.Count > 1 && (clan.Leader.PartyBelongedTo != CS$<>8__locals1.party1 || scoreForPartyShipComposition3 > scoreForPartyShipComposition) && (clan.Leader.PartyBelongedTo != mobileParty || scoreForPartyShipComposition4 > scoreForPartyShipComposition2))
							{
								num = scoreForPartyShipComposition3 + scoreForPartyShipComposition4;
								tuple = new Tuple<Ship, Ship>(ship, null);
							}
							for (int j = mblist2.Count - 1; j >= 0; j--)
							{
								Ship ship2 = mblist2[j];
								if (ship2.IsTradeable && Campaign.Current.Models.ShipDistributionModel.CanPartyTakeShip(CS$<>8__locals1.party1.Party, ship2))
								{
									mblist.Add(ship2);
									mblist2.Add(ship);
									mblist2.RemoveAt(j);
									scoreForPartyShipComposition3 = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(CS$<>8__locals1.party1, mblist);
									scoreForPartyShipComposition4 = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist2);
									if (scoreForPartyShipComposition3 + scoreForPartyShipComposition4 > num && (clan.Leader.PartyBelongedTo != CS$<>8__locals1.party1 || scoreForPartyShipComposition3 > scoreForPartyShipComposition) && (clan.Leader.PartyBelongedTo != mobileParty || scoreForPartyShipComposition4 > scoreForPartyShipComposition2))
									{
										num = scoreForPartyShipComposition3 + scoreForPartyShipComposition4;
										tuple = new Tuple<Ship, Ship>(ship, ship2);
									}
									mblist2.Remove(ship);
									mblist2.Add(ship2);
								}
							}
							mblist.Add(ship);
						}
					}
					if (tuple.Item1 != null)
					{
						if (tuple.Item2 != null)
						{
							ChangeShipOwnerAction.ApplyByTransferring(CS$<>8__locals1.party1.Party, tuple.Item2);
						}
						ChangeShipOwnerAction.ApplyByTransferring(mobileParty.Party, tuple.Item1);
					}
				}
			}
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x000B36A0 File Offset: 0x000B18A0
		private void ConsiderSellingShips(Clan clan)
		{
			if (MBRandom.RandomFloat < 0.1f && clan.WarPartyComponents.Any<WarPartyComponent>())
			{
				MobileParty mobileParty = clan.WarPartyComponents.GetRandomElement<WarPartyComponent>().MobileParty;
				Ship ship;
				if (!mobileParty.IsDisbanding && this.CanPartyTradeShip(mobileParty) && this.TryGetShipToSell(mobileParty, out ship))
				{
					Town townToSellShip = this.GetTownToSellShip(clan);
					if (townToSellShip != null)
					{
						ChangeShipOwnerAction.ApplyByTrade(townToSellShip.Settlement.Party, ship);
					}
				}
			}
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x000B3710 File Offset: 0x000B1910
		private bool TryGetShipToSell(MobileParty mobileParty, out Ship shipToSell)
		{
			shipToSell = null;
			MBList<Ship> mblist = mobileParty.Ships.ToMBList<Ship>();
			float num = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
			for (int i = mblist.Count - 1; i >= 0; i--)
			{
				Ship ship = mblist[i];
				if (ship.IsTradeable)
				{
					mblist.RemoveAt(i);
					float scoreForPartyShipComposition = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(mobileParty, mblist);
					if (scoreForPartyShipComposition > num)
					{
						num = scoreForPartyShipComposition;
						shipToSell = ship;
					}
					mblist.Add(ship);
				}
			}
			return shipToSell != null;
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x000B379C File Offset: 0x000B199C
		private Town GetTownToSellShip(Clan clan)
		{
			return clan.MapFaction.Fiefs.GetRandomElementWithPredicate((Town x) => x.IsTown && x.GetShipyard() != null && x.GetShipyard().CurrentLevel > 0);
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x000B37D0 File Offset: 0x000B19D0
		private int GetTotalNumberOfWarShipsInClan(Clan clan)
		{
			int num = 0;
			for (int i = 0; i < clan.WarPartyComponents.Count; i++)
			{
				num += clan.WarPartyComponents[i].MobileParty.Ships.Count;
			}
			return num;
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x000B3814 File Offset: 0x000B1A14
		private bool CanPartyTradeShip(MobileParty party)
		{
			return party != null && party.MapEvent == null && party.SiegeEvent == null && !party.IsCurrentlyAtSea && party.LeaderHero != null && party.IsActive;
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x000B3844 File Offset: 0x000B1A44
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail details)
		{
			if (details == ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTrade)
			{
				Hero hero = null;
				if (oldOwner.IsSettlement)
				{
					hero = oldOwner.Settlement.Town.Governor;
				}
				else if (ship.Owner.IsSettlement)
				{
					hero = ship.Owner.Settlement.Town.Governor;
				}
				if (hero != null && (hero != Hero.MainHero || ship.Owner.LeaderHero != Hero.MainHero))
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.MerchantPrince, hero.CurrentSettlement.Town, false, ref explainedNumber);
					GiveGoldAction.ApplyBetweenCharacters(null, hero, explainedNumber.RoundedResultNumber, false);
				}
			}
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x000B38EC File Offset: 0x000B1AEC
		private void OnShipRepaired(Ship ship, Settlement repairPort)
		{
			if (repairPort != null && repairPort.IsTown)
			{
				Hero governor = repairPort.Town.Governor;
				if (governor != null && (governor != Hero.MainHero || ship.Owner.LeaderHero != Hero.MainHero))
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
					PerkHelper.AddPerkBonusForTown(NavalPerks.Boatswain.MasterShipwright, repairPort.Town, false, ref explainedNumber);
					GiveGoldAction.ApplyBetweenCharacters(null, governor, explainedNumber.RoundedResultNumber, false);
				}
			}
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x000B3960 File Offset: 0x000B1B60
		public void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsCaravan && mobileParty.HasNavalNavigationCapability && settlement.IsTown && settlement.Town.Governor != null)
			{
				if (settlement.Town.Governor.GetPerkValue(NavalPerks.Boatswain.Salvage))
				{
					int num = MathF.Round(NavalPerks.Boatswain.Salvage.SecondaryBonus);
					settlement.Town.TradeTaxAccumulated += num;
				}
				if (settlement.Town.Governor.GetPerkValue(NavalPerks.Boatswain.ShipwrightsHand))
				{
					CharacterObject basicTroop = settlement.MapFaction.BasicTroop;
					int characterWage = Campaign.Current.Models.PartyWageModel.GetCharacterWage(basicTroop);
					MobileParty garrisonParty = settlement.Town.GarrisonParty;
					int num2 = (garrisonParty != null) ? garrisonParty.TotalWage : 0;
					int num3 = settlement.GarrisonWagePaymentLimit - num2 - 5;
					if (num3 >= characterWage)
					{
						if (garrisonParty == null)
						{
							settlement.AddGarrisonParty();
							garrisonParty = settlement.Town.GarrisonParty;
						}
						int count = Math.Min(num3 / characterWage, MathF.Round(NavalPerks.Boatswain.ShipwrightsHand.SecondaryBonus));
						garrisonParty.MemberRoster.AddToCounts(basicTroop, count, false, 0, 0, true, -1);
					}
				}
			}
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x000B3A8C File Offset: 0x000B1C8C
		private void Tick(float dt)
		{
			if (ShipTradeCampaignBehavior.DebugNavalLordParties || ShipTradeCampaignBehavior.DebugLordParties)
			{
				foreach (MobileParty mobileParty in MobileParty.AllLordParties)
				{
					if ((ShipTradeCampaignBehavior.DebugLordParties || (mobileParty.IsCurrentlyAtSea && ShipTradeCampaignBehavior.DebugNavalLordParties)) && (mobileParty.Army == null || mobileParty.Army.LeaderParty == mobileParty) && mobileParty.CurrentSettlement == null && !mobileParty.IsInRaftState && mobileParty != MobileParty.MainParty)
					{
						(mobileParty.Position.AsVec3() + Vec3.Up * 3.75f).x -= 1f;
						if (mobileParty.Army != null)
						{
							string.Format("Army Ship Count: {0}", mobileParty.Ships.Count + mobileParty.AttachedParties.Sum((MobileParty x) => x.Ships.Count));
						}
						else
						{
							string.Format("Ship Count: {0}", mobileParty.Ships.Count);
						}
					}
				}
				int num = 0;
				foreach (Kingdom kingdom in Kingdom.All)
				{
					kingdom.WarPartyComponents.Count((WarPartyComponent x) => x.MobileParty.IsCurrentlyAtSea && !x.MobileParty.IsInRaftState);
					kingdom.WarPartyComponents.Count((WarPartyComponent x) => !x.MobileParty.IsCurrentlyAtSea);
					num++;
				}
			}
		}

		// Token: 0x04000C84 RID: 3204
		private const float ShipSellingChance = 0.1f;

		// Token: 0x04000C85 RID: 3205
		private const float ShipTransferringChance = 0.75f;

		// Token: 0x04000C86 RID: 3206
		private const float ClanGoldRatioToBuyShip = 0.2f;

		// Token: 0x04000C87 RID: 3207
		public static bool DebugNavalLordParties;

		// Token: 0x04000C88 RID: 3208
		public static bool DebugLordParties;
	}
}
