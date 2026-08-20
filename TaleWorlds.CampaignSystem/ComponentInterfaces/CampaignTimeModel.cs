using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000203 RID: 515
	public abstract class CampaignTimeModel : MBGameModel<CampaignTimeModel>
	{
		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06002013 RID: 8211
		public abstract CampaignTime CampaignStartTime { get; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06002014 RID: 8212
		public abstract int SunRise { get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002015 RID: 8213
		public abstract int SunSet { get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06002016 RID: 8214
		public abstract long TimeTicksPerMillisecond { get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06002017 RID: 8215
		public abstract int MillisecondInSecond { get; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06002018 RID: 8216
		public abstract int SecondsInMinute { get; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002019 RID: 8217
		public abstract int MinutesInHour { get; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x0600201A RID: 8218
		public abstract int HoursInDay { get; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x0600201B RID: 8219
		public abstract int DaysInWeek { get; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x0600201C RID: 8220
		public abstract int WeeksInSeason { get; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x0600201D RID: 8221
		public abstract int SeasonsInYear { get; }
	}
}
