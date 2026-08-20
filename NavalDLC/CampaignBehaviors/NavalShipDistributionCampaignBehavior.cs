using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000174 RID: 372
	public class NavalShipDistributionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001881 RID: 6273 RVA: 0x000AAF9D File Offset: 0x000A919D
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x000AAF9F File Offset: 0x000A919F
		public override void RegisterEvents()
		{
			CampaignEvents.OnPartyDisbandedEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnPartyDisbanded));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x000AAFCF File Offset: 0x000A91CF
		private void OnMobilePartyDestroyed(MobileParty party, PartyBase destroyerParty)
		{
			if (party.ActualClan != null && !party.IsCurrentlyAtSea && (party.ActualClan != Clan.PlayerClan || party.IsCaravan))
			{
				this.DistributePartyShipsAndRecoverGold(party);
			}
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x000AAFFD File Offset: 0x000A91FD
		private void DistributePartyShipsAndRecoverGold(MobileParty mobileParty)
		{
			this.DistributeShips(mobileParty);
			this.RecoverGoldFromRemainingShipsAfterDistribution(mobileParty);
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x000AB00D File Offset: 0x000A920D
		private void OnPartyDisbanded(MobileParty disbandParty, Settlement relatedSettlement)
		{
			if (disbandParty.ActualClan != null && !disbandParty.ActualClan.IsBanditFaction)
			{
				this.DistributePartyShipsAndRecoverGold(disbandParty);
			}
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x000AB02C File Offset: 0x000A922C
		private void RecoverGoldFromRemainingShipsAfterDistribution(MobileParty party)
		{
			if (party.ActualClan != null && !party.ActualClan.IsBanditFaction && party.ActualClan.Leader != null && party.ActualClan.Leader.IsActive && party.Ships.Count > 0)
			{
				int amountToRecoverFromRemainingShipsAfterDistribution = ShipHelper.GetAmountToRecoverFromRemainingShipsAfterDistribution(party.Ships, party);
				if (party.ActualClan == Clan.PlayerClan && party.Owner != null)
				{
					MBTextManager.SetTextVariable("GOLD_AMOUNT", amountToRecoverFromRemainingShipsAfterDistribution);
					MBTextManager.SetTextVariable("LEADER_NAME", party.Owner.Name, false);
					MBTextManager.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">", false);
					MBInformationManager.AddQuickInformation(new TextObject("{=YaSnA9j0}{LEADER_NAME}'s party has disbanded. You recovered {GOLD_AMOUNT}{GOLD_ICON} from its ships.", null), 0, null, null, "");
				}
				GiveGoldAction.ApplyBetweenCharacters(null, party.ActualClan.Leader, amountToRecoverFromRemainingShipsAfterDistribution, false);
			}
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x000AB10C File Offset: 0x000A930C
		private void DistributeShips(MobileParty party)
		{
			for (int i = party.Ships.Count - 1; i >= 0; i--)
			{
				Ship shipToSend = party.Ships[i];
				if (party.ActualClan.WarPartyComponents.AnyQ((WarPartyComponent x) => x.MobileParty != party && Campaign.Current.Models.ShipDistributionModel.CanSendShipToParty(shipToSend, x.MobileParty)))
				{
					bool flag;
					MobileParty clanPartyToGetAvailableShip = ShipHelper.GetClanPartyToGetAvailableShip(shipToSend, party.ActualClan, out flag);
					if (clanPartyToGetAvailableShip != null && clanPartyToGetAvailableShip != party && flag)
					{
						ChangeShipOwnerAction.ApplyByTransferring(clanPartyToGetAvailableShip.Party, shipToSend);
					}
				}
			}
		}
	}
}
