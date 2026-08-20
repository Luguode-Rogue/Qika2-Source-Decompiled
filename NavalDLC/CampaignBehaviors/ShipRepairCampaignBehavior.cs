using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200017E RID: 382
	public class ShipRepairCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001933 RID: 6451 RVA: 0x000B22E0 File Offset: 0x000B04E0
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.AfterSessionLaunched));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.SettlementOwnerChanged));
			CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnAfterSettlementEnter));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x000B2378 File Offset: 0x000B0578
		private void OnShipDestroyed(PartyBase party, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			Hero hero = null;
			if (detail == DestroyShipAction.ShipDestroyDetail.ApplyByDiscard && party.IsMobile && party.MobileParty.HasPerk(NavalPerks.Boatswain.ShipwrightsHand, out hero, false))
			{
				float num = ship.HitPoints * 0.5f;
				foreach (Ship ship2 in party.Ships)
				{
					if (num <= 0f)
					{
						break;
					}
					float b = ship2.MaxHitPoints - ship2.HitPoints;
					float num2 = MathF.Min(num, b);
					ship2.HitPoints += num2;
					num -= num2;
				}
			}
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000B2434 File Offset: 0x000B0634
		private void AfterSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			foreach (Clan clan in Clan.All)
			{
				if (!clan.IsBanditFaction && !this._factionsThatDoNotHavePort.Contains(clan.MapFaction))
				{
					bool flag = false;
					using (List<Settlement>.Enumerator enumerator2 = clan.MapFaction.Settlements.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.HasPort)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						this._factionsThatDoNotHavePort.Add(clan.MapFaction);
					}
				}
			}
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x000B24FC File Offset: 0x000B06FC
		private void SettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			if (settlement.HasPort)
			{
				if (this._factionsThatDoNotHavePort.Contains(newOwner.MapFaction))
				{
					this._factionsThatDoNotHavePort.Remove(newOwner.MapFaction);
				}
				bool flag = false;
				using (List<Settlement>.Enumerator enumerator = oldOwner.MapFaction.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					this._factionsThatDoNotHavePort.Add(oldOwner.MapFaction);
				}
			}
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x000B259C File Offset: 0x000B079C
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification = true)
		{
			if (oldKingdom != null)
			{
				bool flag = false;
				using (List<Settlement>.Enumerator enumerator = oldKingdom.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					this._factionsThatDoNotHavePort.Remove(oldKingdom);
				}
			}
			else if (newKingdom != null)
			{
				this._factionsThatDoNotHavePort.Remove(clan);
			}
			if (newKingdom != null)
			{
				bool flag2 = false;
				using (List<Settlement>.Enumerator enumerator = newKingdom.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					this._factionsThatDoNotHavePort.Remove(newKingdom);
					return;
				}
			}
			else
			{
				bool flag3 = false;
				using (List<Settlement>.Enumerator enumerator = clan.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasPort)
						{
							flag3 = true;
							break;
						}
					}
				}
				if (!flag3)
				{
					this._factionsThatDoNotHavePort.Add(clan);
				}
			}
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x000B26CC File Offset: 0x000B08CC
		private void DailyTickParty(MobileParty mobileParty)
		{
			if ((mobileParty.IsBandit || this._factionsThatDoNotHavePort.Contains(mobileParty.MapFaction)) && !mobileParty.IsMainParty && mobileParty.Ships.Any<Ship>() && mobileParty.IsCurrentlyAtSea && !mobileParty.IsInRaftState && mobileParty.MapEvent == null && MBRandom.RandomFloat < 0.1f)
			{
				if (mobileParty.IsBandit)
				{
					this.RepairBanditPartyShips(mobileParty);
					return;
				}
				this.RepairPortlessFactionPartyShips(mobileParty);
			}
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x000B2744 File Offset: 0x000B0944
		private void OnAfterSettlementEnter(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && !mobileParty.IsMainParty && settlement.HasPort && settlement.IsFortification)
			{
				if (mobileParty.IsCaravan)
				{
					this.RepairCaravanPartyShips(mobileParty);
					return;
				}
				Hero leaderHero = mobileParty.LeaderHero;
				if (leaderHero != null && leaderHero.IsMinorFactionHero)
				{
					this.RepairMinorFactionLordPartyShips(mobileParty);
					return;
				}
				if (mobileParty.IsLordParty)
				{
					this.RepairLordPartyShips(mobileParty, settlement);
				}
			}
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x000B27A8 File Offset: 0x000B09A8
		private void RepairPortlessFactionPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.ApplyForFree(ship);
				}
			}
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x000B2808 File Offset: 0x000B0A08
		private void RepairCaravanPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints && (float)mobileParty.PartyTradeGold > Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, null))
				{
					RepairShipAction.ApplyForFree(ship);
				}
			}
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x000B2888 File Offset: 0x000B0A88
		private void RepairBanditPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.ApplyForBanditShip(ship);
				}
			}
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x000B28E8 File Offset: 0x000B0AE8
		private void RepairMinorFactionLordPartyShips(MobileParty mobileParty)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.ApplyForFree(ship);
				}
			}
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x000B2948 File Offset: 0x000B0B48
		private void RepairLordPartyShips(MobileParty mobileParty, Settlement settlement)
		{
			if (mobileParty.LeaderHero != null)
			{
				foreach (Ship ship in mobileParty.Ships)
				{
					if (ship.HitPoints < ship.MaxHitPoints && (float)mobileParty.PartyTradeGold > Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, mobileParty.Party))
					{
						RepairShipAction.Apply(ship, settlement);
					}
				}
			}
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x000B29D8 File Offset: 0x000B0BD8
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000C83 RID: 3203
		private List<IFaction> _factionsThatDoNotHavePort = new List<IFaction>();
	}
}
