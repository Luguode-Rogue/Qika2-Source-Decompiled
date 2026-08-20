using System;
using System.Linq;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004CA RID: 1226
	public static class ChangeShipOwnerAction
	{
		// Token: 0x06004D3D RID: 19773 RVA: 0x001868D0 File Offset: 0x00184AD0
		private static void ApplyInternal(PartyBase newOwner, Ship ship, Settlement stashSettlement, ChangeShipOwnerAction.ShipOwnerChangeDetail changeDetail)
		{
			PartyBase owner = ship.Owner;
			if (changeDetail == ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTrade)
			{
				float shipTradeValue = Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, owner, newOwner);
				if (owner.IsSettlement)
				{
					if (newOwner.MobileParty.IsCaravan || newOwner.MobileParty.IsVillager)
					{
						GiveGoldAction.ApplyForPartyToCharacter(newOwner, null, (int)shipTradeValue, false);
					}
					else
					{
						Clan actualClan = newOwner.MobileParty.ActualClan;
						if (((actualClan != null) ? actualClan.Leader : null) != null)
						{
							GiveGoldAction.ApplyBetweenCharacters(newOwner.MobileParty.ActualClan.Leader, null, (int)shipTradeValue, false);
						}
						else if (newOwner.MobileParty.LeaderHero != null)
						{
							GiveGoldAction.ApplyBetweenCharacters(newOwner.MobileParty.LeaderHero, null, (int)shipTradeValue, false);
						}
						else
						{
							Debug.FailedAssert("Unhandled case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Actions\\ChangeShipOwnerAction.cs", "ApplyInternal", 50);
							GiveGoldAction.ApplyForPartyToCharacter(newOwner, null, (int)shipTradeValue, false);
						}
					}
					if (newOwner.Ships.Any<Ship>() && !newOwner.MobileParty.Anchor.IsValid)
					{
						newOwner.MobileParty.Anchor.Settlement = ship.Owner.Settlement;
					}
				}
				else if (owner.MobileParty.IsCaravan || owner.MobileParty.IsVillager)
				{
					GiveGoldAction.ApplyForCharacterToParty(null, owner, (int)shipTradeValue, false);
				}
				else
				{
					Clan actualClan2 = owner.MobileParty.ActualClan;
					if (((actualClan2 != null) ? actualClan2.Leader : null) != null)
					{
						GiveGoldAction.ApplyBetweenCharacters(null, owner.MobileParty.ActualClan.Leader, (int)shipTradeValue, false);
					}
					else if (owner.LeaderHero != null)
					{
						GiveGoldAction.ApplyBetweenCharacters(null, owner.LeaderHero, (int)shipTradeValue, false);
					}
					else
					{
						Debug.FailedAssert("Unhandled case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Actions\\ChangeShipOwnerAction.cs", "ApplyInternal", 75);
						GiveGoldAction.ApplyForCharacterToParty(null, owner, (int)shipTradeValue, false);
					}
				}
			}
			else if (changeDetail == ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByStashing && stashSettlement != null)
			{
				if (!stashSettlement.ShipStash.Contains(ship))
				{
					stashSettlement.ShipStash.Add(ship);
				}
			}
			else if (changeDetail == ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByUnstashing && stashSettlement != null)
			{
				stashSettlement.ShipStash.Remove(ship);
			}
			ship.Owner = newOwner;
			if (owner != null)
			{
				MobileParty mobileParty = owner.MobileParty;
				if (mobileParty != null)
				{
					mobileParty.SetNavalVisualAsDirty();
				}
			}
			if (newOwner != null)
			{
				MobileParty mobileParty2 = newOwner.MobileParty;
				if (mobileParty2 != null)
				{
					mobileParty2.SetNavalVisualAsDirty();
				}
			}
			bool flag = false;
			CampaignEventDispatcher.Instance.CanHaveUnlockedUpgradePiece(ship, changeDetail, ref flag);
			if (ship.CanHaveUnlockedPieces != flag)
			{
				ship.CanHaveUnlockedPieces = flag;
			}
			CampaignEventDispatcher.Instance.OnShipOwnerChanged(ship, owner, changeDetail);
		}

		// Token: 0x06004D3E RID: 19774 RVA: 0x00186B1D File Offset: 0x00184D1D
		public static void ApplyByTransferring(PartyBase newOwner, Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(newOwner, ship, null, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTransferring);
		}

		// Token: 0x06004D3F RID: 19775 RVA: 0x00186B28 File Offset: 0x00184D28
		public static void ApplyByTrade(PartyBase newOwner, Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(newOwner, ship, null, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTrade);
		}

		// Token: 0x06004D40 RID: 19776 RVA: 0x00186B33 File Offset: 0x00184D33
		public static void ApplyByLooting(PartyBase newOwner, Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(newOwner, ship, null, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByLooting);
		}

		// Token: 0x06004D41 RID: 19777 RVA: 0x00186B3E File Offset: 0x00184D3E
		public static void ApplyByProduction(PartyBase newOwner, Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(newOwner, ship, null, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByProduction);
		}

		// Token: 0x06004D42 RID: 19778 RVA: 0x00186B49 File Offset: 0x00184D49
		public static void ApplyByMobilePartyCreation(PartyBase newOwner, Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(newOwner, ship, null, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByMobilePartyCreation);
		}

		// Token: 0x06004D43 RID: 19779 RVA: 0x00186B54 File Offset: 0x00184D54
		public static void ApplyByStashingShipIntoSettlement(Settlement stashSettlement, Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(null, ship, stashSettlement, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByStashing);
		}

		// Token: 0x06004D44 RID: 19780 RVA: 0x00186B5F File Offset: 0x00184D5F
		public static void ApplyByUnstashingShipFromSettlement(PartyBase newOwner, Settlement stashSettlement, Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(newOwner, ship, stashSettlement, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByUnstashing);
		}

		// Token: 0x06004D45 RID: 19781 RVA: 0x00186B6A File Offset: 0x00184D6A
		public static void ApplyByTemporarilyRemovingShipsFromPlayer(Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(null, ship, null, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTemporarilyRemovingShipsFromPlayer);
		}

		// Token: 0x06004D46 RID: 19782 RVA: 0x00186B75 File Offset: 0x00184D75
		public static void ApplyByGivingBackShipsToPlayer(Ship ship)
		{
			ChangeShipOwnerAction.ApplyInternal(PartyBase.MainParty, ship, null, ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByGivingBackShipsToPlayer);
		}

		// Token: 0x020008DD RID: 2269
		public enum ShipOwnerChangeDetail
		{
			// Token: 0x04002658 RID: 9816
			ApplyByTrade,
			// Token: 0x04002659 RID: 9817
			ApplyByTransferring,
			// Token: 0x0400265A RID: 9818
			ApplyByLooting,
			// Token: 0x0400265B RID: 9819
			ApplyByMobilePartyCreation,
			// Token: 0x0400265C RID: 9820
			ApplyByProduction,
			// Token: 0x0400265D RID: 9821
			ApplyByStashing,
			// Token: 0x0400265E RID: 9822
			ApplyByUnstashing,
			// Token: 0x0400265F RID: 9823
			ApplyByTemporarilyRemovingShipsFromPlayer,
			// Token: 0x04002660 RID: 9824
			ApplyByGivingBackShipsToPlayer
		}
	}
}
