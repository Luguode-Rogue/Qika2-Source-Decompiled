using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000200 RID: 512
	public abstract class AlleyModel : MBGameModel<AlleyModel>
	{
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001FF9 RID: 8185
		public abstract CampaignTime DestroyAlleyAfterDaysWhenLeaderIsDeath { get; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001FFA RID: 8186
		public abstract int MinimumTroopCountInPlayerOwnedAlley { get; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001FFB RID: 8187
		public abstract int MaximumTroopCountInPlayerOwnedAlley { get; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001FFC RID: 8188
		public abstract float GetDailyCrimeRatingOfAlley { get; }

		// Token: 0x06001FFD RID: 8189
		public abstract float GetDailyXpGainForAssignedClanMember(Hero assignedHero);

		// Token: 0x06001FFE RID: 8190
		public abstract float GetDailyXpGainForMainHero();

		// Token: 0x06001FFF RID: 8191
		public abstract float GetInitialXpGainForMainHero();

		// Token: 0x06002000 RID: 8192
		public abstract float GetXpGainAfterSuccessfulAlleyDefenseForMainHero();

		// Token: 0x06002001 RID: 8193
		public abstract TroopRoster GetTroopsOfAIOwnedAlley(Alley alley);

		// Token: 0x06002002 RID: 8194
		public abstract TroopRoster GetTroopsOfAlleyForBattleMission(Alley alley);

		// Token: 0x06002003 RID: 8195
		public abstract int GetDailyIncomeOfAlley(Alley alley);

		// Token: 0x06002004 RID: 8196
		public abstract List<ValueTuple<Hero, DefaultAlleyModel.AlleyMemberAvailabilityDetail>> GetClanMembersAndAvailabilityDetailsForLeadingAnAlley(Alley alley);

		// Token: 0x06002005 RID: 8197
		public abstract TroopRoster GetTroopsToRecruitFromAlleyDependingOnAlleyRandom(Alley alley, float random);

		// Token: 0x06002006 RID: 8198
		public abstract TextObject GetDisabledReasonTextForHero(Hero hero, Alley alley, DefaultAlleyModel.AlleyMemberAvailabilityDetail detail);

		// Token: 0x06002007 RID: 8199
		public abstract float GetAlleyAttackResponseTimeInDays(TroopRoster troopRoster);
	}
}
