using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200010C RID: 268
	[Serializable]
	public class ClanLeaderboardInfo
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x000072B5 File Offset: 0x000054B5
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x000072BC File Offset: 0x000054BC
		public static ClanLeaderboardInfo Empty { get; private set; } = new ClanLeaderboardInfo(new ClanLeaderboardEntry[0]);

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x000072D6 File Offset: 0x000054D6
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x000072DE File Offset: 0x000054DE
		[JsonProperty]
		public ClanLeaderboardEntry[] ClanEntries { get; private set; }

		// Token: 0x060005BE RID: 1470 RVA: 0x000072E7 File Offset: 0x000054E7
		public ClanLeaderboardInfo(ClanLeaderboardEntry[] entries)
		{
			this.ClanEntries = entries;
		}
	}
}
