using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.MountAndBlade;

namespace SandBox.CampaignBehaviors
{
	// Token: 0x020000D3 RID: 211
	public class CampaignPermanentOptionsBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000947 RID: 2375 RVA: 0x00043930 File Offset: 0x00041B30
		public override void RegisterEvents()
		{
			CampaignEvents.RulingClanChanged.AddNonSerializedListener(this, new Action<Kingdom, Clan>(this.OnRulingClanChanged));
			CampaignEvents.KingdomCreatedEvent.AddNonSerializedListener(this, new Action<Kingdom>(this.OnKingdomCreated));
			CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, new Action<MobileParty>(this.OnMobilePartyCreated));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.OnMercenaryServiceEndedEvent.AddNonSerializedListener(this, new Action<Clan, EndMercenaryServiceAction.EndMercenaryServiceActionDetails>(this.OnMercenaryServiceEnded));
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x000439C7 File Offset: 0x00041BC7
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x000439CC File Offset: 0x00041BCC
		private void OnGameLoaded(CampaignGameStarter starter)
		{
			bool flag = this.CheckKingPlaythroughIsCompleted() || this.CheckVassalPlaythroughIsCompleted() || this.CheckMercenaryPlaythroughIsCompleted();
			if (this.CheckTraderPlaythroughIsCompleted() || flag)
			{
				BannerlordConfig.Save();
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00043A03 File Offset: 0x00041C03
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification)
		{
			if (newKingdom != null && (this.CheckVassalPlaythroughIsCompleted() || this.CheckMercenaryPlaythroughIsCompleted()))
			{
				BannerlordConfig.Save();
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00043A1E File Offset: 0x00041C1E
		private void OnRulingClanChanged(Kingdom kingdom, Clan oldRulingClan)
		{
			if (this.CheckKingPlaythroughIsCompleted())
			{
				BannerlordConfig.Save();
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00043A2E File Offset: 0x00041C2E
		private void OnMercenaryServiceEnded(Clan clan, EndMercenaryServiceAction.EndMercenaryServiceActionDetails details)
		{
			if (clan == Clan.PlayerClan && this.CheckVassalPlaythroughIsCompleted())
			{
				BannerlordConfig.Save();
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00043A46 File Offset: 0x00041C46
		private void OnKingdomCreated(Kingdom kingdom)
		{
			if (this.CheckKingPlaythroughIsCompleted())
			{
				BannerlordConfig.Save();
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00043A56 File Offset: 0x00041C56
		private void OnMobilePartyCreated(MobileParty party)
		{
			if (this.CheckTraderPlaythroughIsCompleted())
			{
				BannerlordConfig.Save();
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00043A66 File Offset: 0x00041C66
		private bool CheckTraderPlaythroughIsCompleted()
		{
			return Hero.MainHero.OwnedCaravans.Count > 0 && this.TryUnlockTraderPlaythrough();
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00043A82 File Offset: 0x00041C82
		private bool CheckKingPlaythroughIsCompleted()
		{
			return Clan.PlayerClan.Kingdom != null && Clan.PlayerClan.Kingdom.RulingClan == Clan.PlayerClan && this.TryUnlockKingPlaythrough();
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00043AAE File Offset: 0x00041CAE
		private bool CheckVassalPlaythroughIsCompleted()
		{
			return Clan.PlayerClan.Kingdom != null && Clan.PlayerClan.Kingdom.RulingClan != Clan.PlayerClan && !Clan.PlayerClan.IsUnderMercenaryService && this.TryUnlockVassalPlaythrough();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00043AE6 File Offset: 0x00041CE6
		private bool CheckMercenaryPlaythroughIsCompleted()
		{
			return Clan.PlayerClan.Kingdom != null && Clan.PlayerClan.Kingdom.RulingClan != Clan.PlayerClan && Clan.PlayerClan.IsUnderMercenaryService && this.TryUnlockMercenaryPlaythrough();
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00043B20 File Offset: 0x00041D20
		private bool TryUnlockKingPlaythrough()
		{
			bool flag = !BannerlordConfig.CompletedKingPlaythrough;
			BannerlordConfig.CompletedKingPlaythrough = true;
			bool flag2 = this.TryUnlockVassalPlaythrough();
			return flag || flag2;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00043B44 File Offset: 0x00041D44
		private bool TryUnlockVassalPlaythrough()
		{
			bool flag = !BannerlordConfig.CompletedVassalPlaythrough;
			BannerlordConfig.CompletedVassalPlaythrough = true;
			bool flag2 = this.TryUnlockMercenaryPlaythrough();
			return flag || flag2;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00043B68 File Offset: 0x00041D68
		private bool TryUnlockMercenaryPlaythrough()
		{
			bool result = !BannerlordConfig.CompletedMercenaryPlaythrough;
			BannerlordConfig.CompletedMercenaryPlaythrough = true;
			return result;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00043B78 File Offset: 0x00041D78
		private bool TryUnlockTraderPlaythrough()
		{
			bool result = !BannerlordConfig.CompletedTraderPlaythrough;
			BannerlordConfig.CompletedTraderPlaythrough = true;
			return result;
		}
	}
}
