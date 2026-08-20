using System;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000436 RID: 1078
	public class MapTrackerCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600458A RID: 17802 RVA: 0x00150FDC File Offset: 0x0014F1DC
		public override void RegisterEvents()
		{
			CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, new Action<MobileParty>(this.OnMobilePartyCreated));
			CampaignEvents.OnPartyRemovedEvent.AddNonSerializedListener(this, new Action<PartyBase>(this.OnPartyRemoved));
			CampaignEvents.MobilePartyQuestStatusChanged.AddNonSerializedListener(this, new Action<MobileParty, bool>(this.OnPartyQuestStatusChanged));
			CampaignEvents.ArmyCreated.AddNonSerializedListener(this, new Action<Army>(this.OnArmyCreated));
			CampaignEvents.ArmyDispersed.AddNonSerializedListener(this, new Action<Army, Army.ArmyDispersionReason, bool>(this.OnArmyDispersed));
			CampaignEvents.OnPartyJoinedArmyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyJoinedArmy));
			CampaignEvents.PartyRemovedFromArmyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyRemovedFromArmy));
			CampaignEvents.OnHeroChangedClanEvent.AddNonSerializedListener(this, new Action<Hero, Clan>(this.OnHeroChangedClan));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.OnClanCreatedEvent.AddNonSerializedListener(this, new Action<Clan, bool>(this.OnCompanionClanCreated));
			CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, new Action<Hero, Hero, MobileParty, bool>(this.OnPlayerCharacterChanged));
		}

		// Token: 0x0600458B RID: 17803 RVA: 0x001510E6 File Offset: 0x0014F2E6
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600458C RID: 17804 RVA: 0x001510E8 File Offset: 0x0014F2E8
		private void OnMobilePartyCreated(MobileParty mobileParty)
		{
			Campaign.Current.MapTrackerManager.Refresh(mobileParty);
		}

		// Token: 0x0600458D RID: 17805 RVA: 0x001510FA File Offset: 0x0014F2FA
		private void OnPartyRemoved(PartyBase partyBase)
		{
			if (partyBase.IsMobile)
			{
				Campaign.Current.MapTrackerManager.RemoveMapTracker(partyBase.MobileParty);
				Campaign.Current.MapTrackerManager.Refresh(partyBase.MobileParty);
			}
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x0015112E File Offset: 0x0014F32E
		private void OnPartyQuestStatusChanged(MobileParty mobileParty, bool isUsedByQuest)
		{
			Campaign.Current.MapTrackerManager.Refresh(mobileParty);
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x00151140 File Offset: 0x0014F340
		private void OnArmyCreated(Army army)
		{
			Campaign.Current.MapTrackerManager.Refresh(army);
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x00151152 File Offset: 0x0014F352
		private void OnArmyDispersed(Army army, Army.ArmyDispersionReason reason, bool isPlayerJoining)
		{
			Campaign.Current.MapTrackerManager.ForceRemoveTracker(army);
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x00151164 File Offset: 0x0014F364
		private void OnPartyJoinedArmy(MobileParty mobileParty)
		{
			if (mobileParty == MobileParty.MainParty && mobileParty.Army != null)
			{
				Campaign.Current.MapTrackerManager.Refresh(mobileParty.Army);
			}
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x0015118C File Offset: 0x0014F38C
		private void OnPartyRemovedFromArmy(MobileParty mobileParty)
		{
			if (mobileParty == MobileParty.MainParty)
			{
				for (int i = 0; i < Kingdom.All.Count; i++)
				{
					Kingdom kingdom = Kingdom.All[i];
					for (int j = 0; j < kingdom.Armies.Count; j++)
					{
						Campaign.Current.MapTrackerManager.Refresh(kingdom.Armies[j]);
					}
				}
			}
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x001511F4 File Offset: 0x0014F3F4
		private void OnHeroChangedClan(Hero hero, Clan oldClan)
		{
			if (hero.PartyBelongedTo != null)
			{
				Campaign.Current.MapTrackerManager.Refresh(hero.PartyBelongedTo);
			}
			for (int i = 0; i < hero.OwnedCaravans.Count; i++)
			{
				Campaign.Current.MapTrackerManager.Refresh(hero.OwnedCaravans[i].MobileParty);
			}
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x00151254 File Offset: 0x0014F454
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification)
		{
			if (clan == Clan.PlayerClan)
			{
				Campaign.Current.MapTrackerManager.ResetTrackers();
			}
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x0015126D File Offset: 0x0014F46D
		private void OnCompanionClanCreated(Clan clan, bool isCompanion)
		{
			if (isCompanion && clan.Leader.PartyBelongedTo != null)
			{
				Campaign.Current.MapTrackerManager.Refresh(clan.Leader.PartyBelongedTo);
			}
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x00151299 File Offset: 0x0014F499
		private void OnPlayerCharacterChanged(Hero oldPlayer, Hero newPlayer, MobileParty newMainParty, bool isMainPartyChanged)
		{
			Campaign.Current.MapTrackerManager.ResetTrackers();
		}
	}
}
