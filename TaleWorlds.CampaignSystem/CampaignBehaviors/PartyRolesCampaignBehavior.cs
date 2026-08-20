using System;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200044A RID: 1098
	public class PartyRolesCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600466A RID: 18026 RVA: 0x00157390 File Offset: 0x00155590
		public override void RegisterEvents()
		{
			CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnHeroKilled));
			CampaignEvents.OnGovernorChangedEvent.AddNonSerializedListener(this, new Action<Town, Hero, Hero>(this.OnGovernorChanged));
			CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartySpawned));
			CampaignEvents.CompanionRemoved.AddNonSerializedListener(this, new Action<Hero, RemoveCompanionAction.RemoveCompanionDetail>(this.OnCompanionRemoved));
			CampaignEvents.OnHeroGetsBusyEvent.AddNonSerializedListener(this, new Action<Hero, HeroGetsBusyReasons>(this.OnHeroGetsBusy));
			CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, new Action<PartyBase, Hero>(this.OnHeroPrisonerTaken));
			CampaignEvents.OnHeroChangedClanEvent.AddNonSerializedListener(this, new Action<Hero, Clan>(this.OnHeroChangedClan));
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x0015743E File Offset: 0x0015563E
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x00157440 File Offset: 0x00155640
		private void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification = true)
		{
			if (victim.Clan == Clan.PlayerClan)
			{
				this.RemoveAllPartyRolesOfHeroIfExist(victim);
			}
		}

		// Token: 0x0600466D RID: 18029 RVA: 0x00157456 File Offset: 0x00155656
		private void OnHeroPrisonerTaken(PartyBase party, Hero prisoner)
		{
			if (prisoner.Clan == Clan.PlayerClan)
			{
				this.RemoveAllPartyRolesOfHeroIfExist(prisoner);
			}
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x0015746C File Offset: 0x0015566C
		private void OnGovernorChanged(Town fortification, Hero oldGovernor, Hero newGovernor)
		{
			if (((newGovernor != null) ? newGovernor.Clan : null) == Clan.PlayerClan)
			{
				this.RemoveAllPartyRolesOfHeroIfExist(newGovernor);
			}
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x00157488 File Offset: 0x00155688
		private void OnPartySpawned(MobileParty spawnedParty)
		{
			if (spawnedParty.IsLordParty && spawnedParty.ActualClan == Clan.PlayerClan)
			{
				foreach (TroopRosterElement troopRosterElement in spawnedParty.MemberRoster.GetTroopRoster())
				{
					if (troopRosterElement.Character.IsHero)
					{
						this.RemoveAllPartyRolesOfHeroIfExist(troopRosterElement.Character.HeroObject);
					}
				}
			}
		}

		// Token: 0x06004670 RID: 18032 RVA: 0x0015750C File Offset: 0x0015570C
		private void OnCompanionRemoved(Hero companion, RemoveCompanionAction.RemoveCompanionDetail detail)
		{
			this.RemoveAllPartyRolesOfHeroIfExist(companion);
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x00157515 File Offset: 0x00155715
		private void OnHeroGetsBusy(Hero hero, HeroGetsBusyReasons heroGetsBusyReason)
		{
			if (hero.Clan == Clan.PlayerClan)
			{
				this.RemoveAllPartyRolesOfHeroIfExist(hero);
			}
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x0015752B File Offset: 0x0015572B
		private void OnHeroChangedClan(Hero hero, Clan oldClan)
		{
			if (oldClan == Clan.PlayerClan)
			{
				this.RemoveAllPartyRolesOfHeroIfExist(hero);
			}
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x0015753C File Offset: 0x0015573C
		private void RemoveAllPartyRolesOfHeroIfExist(Hero hero)
		{
			foreach (WarPartyComponent warPartyComponent in Clan.PlayerClan.WarPartyComponents)
			{
				warPartyComponent.MobileParty.RemoveAllPartyRolesOfHero(hero);
			}
		}
	}
}
