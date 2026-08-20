using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000171 RID: 369
	public class NavalKingdomPolicyCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x06001869 RID: 6249 RVA: 0x000AA454 File Offset: 0x000A8654
		public override void RegisterEvents()
		{
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, new Action<BattleSideEnum, RaidEventComponent>(this.OnRaidCompleted));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			CampaignEvents.OnBarterAcceptedEvent.AddNonSerializedListener(this, new Action<Hero, Hero, List<Barterable>>(this.OnBarterAccepted));
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000AA504 File Offset: 0x000A8704
		private void OnBarterAccepted(Hero offererHero, Hero otherHero, List<Barterable> barters)
		{
			Clan clan = offererHero.Clan;
			Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
			if (kingdom != null && kingdom.RulingClan != clan && kingdom.HasPolicy(NavalPolicies.RoyalRansomClaim))
			{
				IEnumerable<SetPrisonerFreeBarterable> enumerable = (from x in barters
				where x is SetPrisonerFreeBarterable
				select x).Cast<SetPrisonerFreeBarterable>();
				float num = 0f;
				foreach (SetPrisonerFreeBarterable setPrisonerFreeBarterable in enumerable)
				{
					num = (float)setPrisonerFreeBarterable.GetUnitValueForFaction(otherHero.MapFaction);
				}
				int amount = MathF.Round(num * 0.15f);
				GiveGoldAction.ApplyBetweenCharacters(offererHero, kingdom.Leader, amount, false);
			}
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000AA5D4 File Offset: 0x000A87D4
		private void OnDailyTick()
		{
			foreach (Kingdom kingdom in Kingdom.All)
			{
				if (kingdom.HasPolicy(NavalPolicies.KingsPardonForPirates))
				{
					foreach (Settlement settlement in kingdom.Settlements)
					{
						if (MBRandom.RandomFloat <= 0.05f && settlement.IsTown && settlement.HasPort)
						{
							MobileParty availableNearbyPirateParty = this.GetAvailableNearbyPirateParty(settlement);
							if (availableNearbyPirateParty != null)
							{
								availableNearbyPirateParty.SetMoveGoToPoint(settlement.PortPosition, MobileParty.NavigationType.Naval);
								availableNearbyPirateParty.Ai.SetDoNotMakeNewDecisions(true);
								this._settlementToSurrenderByParty.Add(availableNearbyPirateParty, settlement);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x000AA6C4 File Offset: 0x000A88C4
		private void OnHourlyTickParty(MobileParty party)
		{
			Settlement settlement;
			float num;
			if (this._settlementToSurrenderByParty.TryGetValue(party, out settlement) && Campaign.Current.Models.MapDistanceModel.GetDistance(party, settlement, true, MobileParty.NavigationType.Naval, out num) <= 5f)
			{
				MobileParty garrisonParty = settlement.Town.GarrisonParty;
				if (garrisonParty != null)
				{
					foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
					{
						int num2 = Math.Min(garrisonParty.GetAvailableWageBudget() / Campaign.Current.Models.PartyWageModel.GetCharacterWage(troopRosterElement.Character), MathF.Round((float)troopRosterElement.Number * 0.25f));
						if (num2 > 0)
						{
							garrisonParty.MemberRoster.AddToCounts(troopRosterElement.Character, num2, false, 0, 0, true, -1);
						}
					}
				}
				settlement.Town.Security -= 5f;
				for (int i = party.Ships.Count - 1; i >= 0; i--)
				{
					ChangeShipOwnerAction.ApplyByTransferring(settlement.Party, party.Ships[i]);
				}
				if (party.MapEvent != null)
				{
					party.MapEventSide = null;
				}
				DestroyPartyAction.Apply(null, party);
			}
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x000AA81C File Offset: 0x000A8A1C
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
		{
			this._settlementToSurrenderByParty.Remove(mobileParty);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x000AA82C File Offset: 0x000A8A2C
		private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			KeyValuePair<MobileParty, Settlement> keyValuePair = this._settlementToSurrenderByParty.FirstOrDefault((KeyValuePair<MobileParty, Settlement> x) => x.Value == settlement);
			Clan clan = newOwner.Clan;
			Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
			MobileParty key = keyValuePair.Key;
			if (key != null && (kingdom == null || !kingdom.HasPolicy(NavalPolicies.KingsPardonForPirates)))
			{
				if (key.MapEvent != null)
				{
					key.MapEventSide = null;
				}
				DestroyPartyAction.Apply(null, key);
			}
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x000AA8A4 File Offset: 0x000A8AA4
		private void OnRaidCompleted(BattleSideEnum winnerSide, RaidEventComponent raidEvent)
		{
			if (winnerSide == BattleSideEnum.Attacker)
			{
				Hero owner = raidEvent.AttackerSide.LeaderParty.Owner;
				Clan clan = (owner != null) ? owner.Clan : null;
				Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
				if (kingdom != null && kingdom.HasPolicy(NavalPolicies.RaidersSpoils))
				{
					foreach (MapEventParty mapEventParty in raidEvent.AttackerSide.Parties)
					{
						GainKingdomInfluenceAction.ApplyForDefault(mapEventParty.Party.LeaderHero, 5f);
					}
				}
			}
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x000AA948 File Offset: 0x000A8B48
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail details)
		{
			if (details == ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTrade && oldOwner.IsSettlement)
			{
				Clan ownerClan = oldOwner.Settlement.OwnerClan;
				Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
				if (kingdom != null && kingdom.RulingClan != ownerClan && kingdom.HasPolicy(NavalPolicies.KingsTitheOnKeels))
				{
					int amount = MathF.Round(Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, oldOwner, ship.Owner) * 0.15f);
					GiveGoldAction.ApplyForPartyToCharacter(oldOwner, kingdom.Leader, amount, false);
				}
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x000AA9C8 File Offset: 0x000A8BC8
		private MobileParty GetAvailableNearbyPirateParty(Settlement settlement)
		{
			LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(settlement.PortPosition.ToVec2(), 50f);
			for (MobileParty mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData); mobileParty != null; mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData))
			{
				if (mobileParty.IsBandit && mobileParty.MapEvent == null && mobileParty.HasNavalNavigationCapability && !this._settlementToSurrenderByParty.ContainsKey(mobileParty))
				{
					return mobileParty;
				}
			}
			return null;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x000AAA2C File Offset: 0x000A8C2C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<MobileParty, Settlement>>("_settlementsToSurrenderByParties", ref this._settlementToSurrenderByParty);
		}

		// Token: 0x04000C64 RID: 3172
		private const float KingsPardonForPiratesSearchRadius = 50f;

		// Token: 0x04000C65 RID: 3173
		private const float KingsPardonForPiratesArriveDistance = 5f;

		// Token: 0x04000C66 RID: 3174
		private const float KingsPardonDailyCheckChance = 0.05f;

		// Token: 0x04000C67 RID: 3175
		private const float KingsPardonRecruitPercentage = 0.25f;

		// Token: 0x04000C68 RID: 3176
		private Dictionary<MobileParty, Settlement> _settlementToSurrenderByParty = new Dictionary<MobileParty, Settlement>();
	}
}
