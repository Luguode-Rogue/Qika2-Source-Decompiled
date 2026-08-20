using System;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x020003F9 RID: 1017
	public class CharacterDevelopmentCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06003F63 RID: 16227 RVA: 0x001105EC File Offset: 0x0010E7EC
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickHeroEvent.AddNonSerializedListener(this, new Action<Hero>(this.DailyTickHero));
			CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this, new Action<int>(this.OnCharacterCreationIsOver));
			CampaignEvents.OnHeroActivatedEvent.AddNonSerializedListener(this, new Action<Hero, Hero.CharacterStates>(this.OnHeroActivated));
		}

		// Token: 0x06003F64 RID: 16228 RVA: 0x0011063E File Offset: 0x0010E83E
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06003F65 RID: 16229 RVA: 0x00110640 File Offset: 0x0010E840
		private void DailyTickHero(Hero hero)
		{
			if (this.ShouldDevelopCharacterStats(hero))
			{
				hero.HeroDeveloper.DevelopCharacterStats();
			}
		}

		// Token: 0x06003F66 RID: 16230 RVA: 0x00110658 File Offset: 0x0010E858
		private void OnCharacterCreationIsOver(int index)
		{
			if (index == 1 && CampaignOptions.AutoAllocateClanMemberPerks)
			{
				foreach (Hero hero in Campaign.Current.AliveHeroes)
				{
					if (!hero.IsChild && hero.Clan == Clan.PlayerClan && hero != Hero.MainHero)
					{
						hero.HeroDeveloper.DevelopCharacterStats();
					}
				}
			}
		}

		// Token: 0x06003F67 RID: 16231 RVA: 0x001106DC File Offset: 0x0010E8DC
		private void OnHeroActivated(Hero hero, Hero.CharacterStates previousState)
		{
			if (this.ShouldDevelopCharacterStats(hero))
			{
				hero.HeroDeveloper.DevelopCharacterStats();
			}
		}

		// Token: 0x06003F68 RID: 16232 RVA: 0x001106F4 File Offset: 0x0010E8F4
		private bool ShouldDevelopCharacterStats(Hero hero)
		{
			if (!hero.IsChild && hero.IsAlive && (hero.Clan != Clan.PlayerClan || (hero != Hero.MainHero && CampaignOptions.AutoAllocateClanMemberPerks)))
			{
				MobileParty partyBelongedTo = hero.PartyBelongedTo;
				return ((partyBelongedTo != null) ? partyBelongedTo.MapEvent : null) == null;
			}
			return false;
		}
	}
}
