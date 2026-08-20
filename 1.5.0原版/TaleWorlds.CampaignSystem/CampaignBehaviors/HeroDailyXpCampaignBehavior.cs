using System;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000414 RID: 1044
	public class HeroDailyXpCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004295 RID: 17045 RVA: 0x0012FD8C File Offset: 0x0012DF8C
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickHeroEvent.AddNonSerializedListener(this, new Action<Hero>(HeroDailyXpCampaignBehavior.DailyTickHero));
		}

		// Token: 0x06004296 RID: 17046 RVA: 0x0012FDA5 File Offset: 0x0012DFA5
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x0012FDA8 File Offset: 0x0012DFA8
		private static void DailyTickHero(Hero hero)
		{
			if (!HeroDailyXpCampaignBehavior.IsEligibleForDailyXp(hero))
			{
				return;
			}
			float rawXp = hero.IsWanderer ? 100f : 200f;
			foreach (SkillObject skill in Skills.All)
			{
				if (hero.HeroDeveloper.GetFocus(skill) > 0)
				{
					hero.HeroDeveloper.AddSkillXp(skill, rawXp, true, false);
				}
			}
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x0012FE30 File Offset: 0x0012E030
		private static bool IsEligibleForDailyXp(Hero hero)
		{
			if (hero != Hero.MainHero && hero.IsActive && !hero.IsChild && !hero.IsTemplate)
			{
				MobileParty partyBelongedTo = hero.PartyBelongedTo;
				if (((partyBelongedTo != null) ? partyBelongedTo.MapEvent : null) == null)
				{
					Settlement currentSettlement = hero.CurrentSettlement;
					return (currentSettlement == null || !currentSettlement.IsFortification || hero.GovernorOf == hero.CurrentSettlement.Town) && (hero.IsLord || hero.IsWanderer || hero.IsPlayerCompanion);
				}
			}
			return false;
		}

		// Token: 0x040013D4 RID: 5076
		private const float XpPerFocusPointForLords = 200f;

		// Token: 0x040013D5 RID: 5077
		private const float XpPerFocusPointForWanderers = 100f;
	}
}
