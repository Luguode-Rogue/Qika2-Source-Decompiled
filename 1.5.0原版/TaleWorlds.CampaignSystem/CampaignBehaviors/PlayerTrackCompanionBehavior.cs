using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000453 RID: 1107
	public class PlayerTrackCompanionBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600478B RID: 18315 RVA: 0x0015F614 File Offset: 0x0015D814
		public override void RegisterEvents()
		{
			CampaignEvents.CharacterBecameFugitiveEvent.AddNonSerializedListener(this, new Action<Hero, bool>(this.HeroBecameFugitive));
			CampaignEvents.CompanionRemoved.AddNonSerializedListener(this, new Action<Hero, RemoveCompanionAction.RemoveCompanionDetail>(this.CompanionRemoved));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.SettlementEntered));
			CampaignEvents.NewCompanionAdded.AddNonSerializedListener(this, new Action<Hero>(this.CompanionAdded));
			CampaignEvents.HeroPrisonerReleased.AddNonSerializedListener(this, new Action<Hero, PartyBase, IFaction, EndCaptivityDetail, bool>(this.OnHeroPrisonerReleased));
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
			CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, new Action<MobileParty>(this.OnMobilePartyCreated));
			CampaignEvents.OnHeroTeleportationRequestedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, MobileParty, TeleportHeroAction.TeleportationDetail>(this.OnHeroTeleportationRequested));
			CampaignEvents.OnHeroJoinedPartyEvent.AddNonSerializedListener(this, new Action<Hero, MobileParty>(this.OnHeroJoinedParty));
		}

		// Token: 0x0600478C RID: 18316 RVA: 0x0015F6F0 File Offset: 0x0015D8F0
		private void OnHeroJoinedParty(Hero hero, MobileParty party)
		{
			if (party == MobileParty.MainParty && this._scatteredCompanions.ContainsKey(hero))
			{
				this._scatteredCompanions.Remove(hero);
			}
		}

		// Token: 0x0600478D RID: 18317 RVA: 0x0015F715 File Offset: 0x0015D915
		private void OnHeroTeleportationRequested(Hero hero, Settlement settlement, MobileParty party, TeleportHeroAction.TeleportationDetail detail)
		{
			if (hero.IsPlayerCompanion && party == MobileParty.MainParty && detail == TeleportHeroAction.TeleportationDetail.DelayedTeleportToParty && this._scatteredCompanions.ContainsKey(hero))
			{
				this._scatteredCompanions.Remove(hero);
			}
		}

		// Token: 0x0600478E RID: 18318 RVA: 0x0015F748 File Offset: 0x0015D948
		private void OnGameLoadFinished()
		{
			if (MBSaveLoad.IsUpdatingGameVersion && MBSaveLoad.LastLoadedGameVersion.IsOlderThan(ApplicationVersion.FromString("v1.3.0", 0)))
			{
				foreach (Hero hero in this._scatteredCompanions.Keys.ToList<Hero>())
				{
					if (hero.PartyBelongedTo != null || hero.GovernorOf != null || Campaign.Current.IssueManager.IssueSolvingCompanionList.Contains(hero))
					{
						this._scatteredCompanions.Remove(hero);
					}
				}
			}
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x0015F7F8 File Offset: 0x0015D9F8
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, CampaignTime>>("ScatteredCompanions", ref this._scatteredCompanions);
		}

		// Token: 0x06004790 RID: 18320 RVA: 0x0015F80C File Offset: 0x0015DA0C
		private void AddHeroToScatteredCompanions(Hero hero)
		{
			if (hero.IsPlayerCompanion)
			{
				if (!this._scatteredCompanions.ContainsKey(hero))
				{
					this._scatteredCompanions.Add(hero, CampaignTime.Now);
					return;
				}
				this._scatteredCompanions[hero] = CampaignTime.Now;
			}
		}

		// Token: 0x06004791 RID: 18321 RVA: 0x0015F847 File Offset: 0x0015DA47
		private void HeroBecameFugitive(Hero hero, bool showNotification)
		{
			this.AddHeroToScatteredCompanions(hero);
		}

		// Token: 0x06004792 RID: 18322 RVA: 0x0015F850 File Offset: 0x0015DA50
		private void OnHeroPrisonerReleased(Hero releasedHero, PartyBase party, IFaction capturerFaction, EndCaptivityDetail detail, bool showNotification)
		{
			this.AddHeroToScatteredCompanions(releasedHero);
		}

		// Token: 0x06004793 RID: 18323 RVA: 0x0015F85C File Offset: 0x0015DA5C
		private void SettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (party == MobileParty.MainParty)
			{
				foreach (Hero hero2 in this._scatteredCompanions.Keys.ToMBList<Hero>())
				{
					if (hero2.CurrentSettlement == settlement)
					{
						TextObject textObject = new TextObject("{=ahpSGaow}You hear that your companion {COMPANION.LINK}, who was separated from you after a battle, is currently in this settlement.", null);
						StringHelpers.SetCharacterProperties("COMPANION", hero2.CharacterObject, textObject, false);
						InformationManager.ShowInquiry(new InquiryData(new TextObject("{=dx0hmeH6}Tracking", null).ToString(), textObject.ToString(), true, false, new TextObject("{=yS7PvrTD}OK", null).ToString(), "", null, null, "", 0f, null, null, null), false, false);
						this._scatteredCompanions.Remove(hero2);
					}
				}
			}
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x0015F940 File Offset: 0x0015DB40
		private void CompanionAdded(Hero companion)
		{
			if (this._scatteredCompanions.ContainsKey(companion))
			{
				this._scatteredCompanions.Remove(companion);
			}
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x0015F95D File Offset: 0x0015DB5D
		private void CompanionRemoved(Hero companion, RemoveCompanionAction.RemoveCompanionDetail detail)
		{
			if (this._scatteredCompanions.ContainsKey(companion))
			{
				this._scatteredCompanions.Remove(companion);
			}
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x0015F97A File Offset: 0x0015DB7A
		private void OnMobilePartyCreated(MobileParty mobileParty)
		{
			if (mobileParty.LeaderHero != null && mobileParty.LeaderHero.IsPlayerCompanion && this._scatteredCompanions.ContainsKey(mobileParty.LeaderHero))
			{
				this._scatteredCompanions.Remove(mobileParty.LeaderHero);
			}
		}

		// Token: 0x04001448 RID: 5192
		private Dictionary<Hero, CampaignTime> _scatteredCompanions = new Dictionary<Hero, CampaignTime>();
	}
}
