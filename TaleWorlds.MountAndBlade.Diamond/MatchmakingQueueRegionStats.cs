using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000134 RID: 308
	[Serializable]
	public class MatchmakingQueueRegionStats
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0000C265 File Offset: 0x0000A465
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x0000C26D File Offset: 0x0000A46D
		[JsonProperty]
		public string Region { get; set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x0000C278 File Offset: 0x0000A478
		[JsonIgnore]
		public int TotalCount
		{
			get
			{
				int num = 0;
				foreach (MatchmakingQueueGameTypeStats matchmakingQueueGameTypeStats in this.GameTypeStats)
				{
					num += matchmakingQueueGameTypeStats.Count;
				}
				return num;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
		[JsonProperty]
		public int MaxWaitTime { get; set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x0000C2E1 File Offset: 0x0000A4E1
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x0000C2E9 File Offset: 0x0000A4E9
		[JsonProperty]
		public int MinWaitTime { get; set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x0000C2F2 File Offset: 0x0000A4F2
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x0000C2FA File Offset: 0x0000A4FA
		[JsonProperty]
		public int MedianWaitTime { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x0000C303 File Offset: 0x0000A503
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x0000C30B File Offset: 0x0000A50B
		[JsonProperty]
		public int AverageWaitTime { get; set; }

		// Token: 0x06000856 RID: 2134 RVA: 0x0000C314 File Offset: 0x0000A514
		public MatchmakingQueueRegionStats(string region)
		{
			this.Region = region;
			this.GameTypeStats = new List<MatchmakingQueueGameTypeStats>();
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0000C330 File Offset: 0x0000A530
		public MatchmakingQueueGameTypeStats GetQueueCountObjectOf(string[] gameTypes)
		{
			if (gameTypes != null)
			{
				foreach (MatchmakingQueueGameTypeStats matchmakingQueueGameTypeStats in this.GameTypeStats)
				{
					if (matchmakingQueueGameTypeStats.EqualWith(gameTypes))
					{
						return matchmakingQueueGameTypeStats;
					}
				}
			}
			return null;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0000C390 File Offset: 0x0000A590
		public void AddStats(MatchmakingQueueGameTypeStats matchmakingQueueGameTypeStats)
		{
			this.GameTypeStats.Add(matchmakingQueueGameTypeStats);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0000C3A0 File Offset: 0x0000A5A0
		public int GetQueueCountOf(string[] gameTypes)
		{
			int num = 0;
			if (gameTypes != null)
			{
				foreach (MatchmakingQueueGameTypeStats matchmakingQueueGameTypeStats in this.GameTypeStats)
				{
					if (matchmakingQueueGameTypeStats.HasAnyGameType(gameTypes))
					{
						num += matchmakingQueueGameTypeStats.Count;
					}
				}
			}
			return num;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0000C404 File Offset: 0x0000A604
		public void SetWaitTimeStats(int averageWaitTime, int maxWaitTime, int minWaitTime, int medianWaitTime)
		{
			this.AverageWaitTime = averageWaitTime;
			this.MaxWaitTime = maxWaitTime;
			this.MinWaitTime = minWaitTime;
			this.MedianWaitTime = medianWaitTime;
		}

		// Token: 0x0400036D RID: 877
		[JsonProperty]
		public List<MatchmakingQueueGameTypeStats> GameTypeStats;
	}
}
