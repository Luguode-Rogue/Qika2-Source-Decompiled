using System;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000177 RID: 375
	public class NavalVeteransWisdomCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x060018BA RID: 6330 RVA: 0x000AC4BA File Offset: 0x000AA6BA
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnDailyTickParty));
			CampaignEvents.PerkOpenedEvent.AddNonSerializedListener(this, new Action<Hero, PerkObject>(this.OnPerkOpened));
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x000AC4EA File Offset: 0x000AA6EA
		private void OnPerkOpened(Hero hero, PerkObject perk)
		{
			if (hero == Hero.MainHero && (perk == NavalPerks.Boatswain.NavalHorde || perk == NavalPerks.Boatswain.Optimization || perk == NavalPerks.Boatswain.GildedPurse))
			{
				MobileParty.MainParty.ItemRoster.UpdateVersion();
			}
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x000AC51C File Offset: 0x000AA71C
		private void OnDailyTickParty(MobileParty party)
		{
			Hero hero = null;
			if (party.HasPerk(NavalPerks.Boatswain.VeteransWisdom, out hero, false))
			{
				int level = party.GetEffectiveRoleHolder(PartyRole.PartyLeader).Level;
				foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
				{
					if (troopRosterElement.Character.IsHero && troopRosterElement.Character.HeroObject.CompanionOf == party.ActualClan)
					{
						float randomFloat = MBRandom.RandomFloat;
						SkillObject skill;
						if (randomFloat < 0.33f)
						{
							skill = NavalSkills.Mariner;
						}
						else if (randomFloat < 0.66f)
						{
							skill = NavalSkills.Boatswain;
						}
						else
						{
							skill = NavalSkills.Shipmaster;
						}
						troopRosterElement.Character.HeroObject.AddSkillXp(skill, NavalPerks.Boatswain.VeteransWisdom.PrimaryBonus * (float)level);
					}
				}
			}
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x000AC608 File Offset: 0x000AA808
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
