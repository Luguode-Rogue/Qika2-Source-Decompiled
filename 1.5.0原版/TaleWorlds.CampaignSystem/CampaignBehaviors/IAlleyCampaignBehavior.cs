using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000418 RID: 1048
	public interface IAlleyCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x06004302 RID: 17154
		bool GetIsPlayerAlleyUnderAttack(Alley alley);

		// Token: 0x06004303 RID: 17155
		int GetPlayerOwnedAlleyTroopCount(Alley alley);

		// Token: 0x06004304 RID: 17156
		int GetResponseTimeLeftForAttackInDays(Alley alley);

		// Token: 0x06004305 RID: 17157
		void AbandonAlleyFromClanMenu(Alley alley);

		// Token: 0x06004306 RID: 17158
		Hero GetAssignedClanMemberOfAlley(Alley alley);

		// Token: 0x06004307 RID: 17159
		bool IsHeroAlleyLeaderOfAnyPlayerAlley(Hero hero);

		// Token: 0x06004308 RID: 17160
		List<Hero> GetAllAssignedClanMembersForOwnedAlleys();

		// Token: 0x06004309 RID: 17161
		void ChangeAlleyMember(Alley alley, Hero newAlleyLead);

		// Token: 0x0600430A RID: 17162
		void OnPlayerRetreatedFromMission();

		// Token: 0x0600430B RID: 17163
		void OnPlayerDiedInMission();
	}
}
