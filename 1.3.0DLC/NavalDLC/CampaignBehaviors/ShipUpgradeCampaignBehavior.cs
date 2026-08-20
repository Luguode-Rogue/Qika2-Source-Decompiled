using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000180 RID: 384
	public class ShipUpgradeCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600195A RID: 6490 RVA: 0x000B3CAC File Offset: 0x000B1EAC
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickPartyEvent));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.CanHaveUnlockedUpgradePieceEvent.AddNonSerializedListener(this, new ReferenceAction<Ship, ChangeShipOwnerAction.ShipOwnerChangeDetail, bool>(this.CanHaveUnlockedUpgradePiece));
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x000B3D18 File Offset: 0x000B1F18
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsCaravan && settlement.HasPort && settlement.IsTown && this.CanPartyUpgradeShips(mobileParty) && settlement.Town.GetShipyard().CurrentLevel > 0)
			{
				List<ShipUpgradePiece> availableShipUpgradePieces = settlement.Town.GetAvailableShipUpgradePieces();
				foreach (Ship ship in mobileParty.Ships)
				{
					if (MBRandom.RandomFloat < 0.4f)
					{
						KeyValuePair<string, ShipSlot> randomSlot = ship.ShipHull.AvailableSlots.GetRandomElementInefficiently<KeyValuePair<string, ShipSlot>>();
						ShipUpgradePiece randomElementWithPredicate = availableShipUpgradePieces.GetRandomElementWithPredicate((ShipUpgradePiece x) => x.DoesPieceMatchSlot(randomSlot.Value));
						if (randomElementWithPredicate != null)
						{
							int shipUpgradePieceCost = Campaign.Current.Models.ShipCostModel.GetShipUpgradePieceCost(ship, randomElementWithPredicate, ship.Owner);
							if ((float)mobileParty.PartyTradeGold * 0.2f > (float)shipUpgradePieceCost)
							{
								this.UpgradeShip(ship, randomSlot.Key, randomElementWithPredicate);
								GiveGoldAction.ApplyForPartyToSettlement(mobileParty.Party, settlement, shipUpgradePieceCost, false);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x000B3E58 File Offset: 0x000B2058
		private float GetChanceToUpgradeShipForLord(Hero hero)
		{
			float num = (float)(hero.Clan.Tier + 1 - Campaign.Current.Models.ClanTierModel.MinClanTier) / (float)(1 + Campaign.Current.Models.ClanTierModel.MaxClanTier - Campaign.Current.Models.ClanTierModel.MinClanTier);
			float num2 = hero.IsKingdomLeader ? 0.6f : (hero.IsClanLeader ? 0.4f : 0.2f);
			return num * num2;
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x000B3EDC File Offset: 0x000B20DC
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			if (index % 2 == 0)
			{
				foreach (MobileParty party in MobileParty.All)
				{
					this.DailyTickPartyEvent(party);
				}
			}
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x000B3F34 File Offset: 0x000B2134
		private void CanHaveUnlockedUpgradePiece(Ship ship, ChangeShipOwnerAction.ShipOwnerChangeDetail detail, ref bool result)
		{
			if (detail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByStashing && detail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByUnstashing && detail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTemporarilyRemovingShipsFromPlayer && detail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByGivingBackShipsToPlayer)
			{
				if (ship.Owner == PartyBase.MainParty)
				{
					result = true;
					return;
				}
			}
			else
			{
				result = true;
			}
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x000B3F5C File Offset: 0x000B215C
		private void DailyTickPartyEvent(MobileParty party)
		{
			if (party.LeaderHero != null && !party.IsCurrentlyAtSea && this.CanPartyUpgradeShips(party))
			{
				float chanceToUpgradeShipForLord = this.GetChanceToUpgradeShipForLord(party.LeaderHero);
				foreach (Ship ship in party.Ships)
				{
					if (MBRandom.RandomFloat < chanceToUpgradeShipForLord)
					{
						KeyValuePair<string, ShipSlot> randomElementInefficiently = ship.ShipHull.AvailableSlots.GetRandomElementInefficiently<KeyValuePair<string, ShipSlot>>();
						ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(randomElementInefficiently.Key);
						int upgradePieceLevelToLook = (pieceAtSlot == null) ? 1 : (pieceAtSlot.RequiredPortLevel + 1);
						ShipUpgradePiece randomElementWithPredicate = randomElementInefficiently.Value.MatchingPieces.GetRandomElementWithPredicate((ShipUpgradePiece x) => !x.NotMerchandise && x.RequiredPortLevel == upgradePieceLevelToLook);
						if (randomElementWithPredicate != null)
						{
							this.UpgradeShip(ship, randomElementInefficiently.Key, randomElementWithPredicate);
						}
					}
				}
			}
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x000B4058 File Offset: 0x000B2258
		private void UpgradeShip(Ship ship, string slotId, ShipUpgradePiece upgradePiece)
		{
			ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(slotId);
			ShipSlot shipSlot = ship.ShipHull.AvailableSlots[slotId];
			if (pieceAtSlot == null || pieceAtSlot.RequiredPortLevel != 3)
			{
				ship.EquipUpgradePiece(slotId, upgradePiece);
			}
			PartyBase owner = ship.Owner;
			if (owner == null)
			{
				return;
			}
			MobileParty mobileParty = owner.MobileParty;
			if (mobileParty == null)
			{
				return;
			}
			mobileParty.SetNavalVisualAsDirty();
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x000B40B0 File Offset: 0x000B22B0
		private bool CanPartyUpgradeShips(MobileParty party)
		{
			return party.ActualClan != Clan.PlayerClan && party.Ships.Count > 0 && !party.IsCurrentlyUsedByAQuest && party.IsActive && party.MapEvent == null && party.SiegeEvent == null && !party.IsInRaftState && !party.IsDisbanding;
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x000B410B File Offset: 0x000B230B
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000C89 RID: 3209
		private const float CaravanShipUpgradeChance = 0.4f;
	}
}
