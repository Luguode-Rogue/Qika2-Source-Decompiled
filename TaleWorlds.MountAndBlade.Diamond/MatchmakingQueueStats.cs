using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public class MatchmakingQueueStats
	{
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0000C071 File Offset: 0x0000A271
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x0000C078 File Offset: 0x0000A278
		public static MatchmakingQueueStats Empty { get; private set; } = new MatchmakingQueueStats();

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0000C080 File Offset: 0x0000A280
		[JsonIgnore]
		public int TotalCount
		{
			get
			{
				int num = 0;
				foreach (MatchmakingQueueRegionStats matchmakingQueueRegionStats in this.RegionStats)
				{
					num += matchmakingQueueRegionStats.TotalCount;
				}
				return num;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x0000C0D8 File Offset: 0x0000A2D8
		[JsonIgnore]
		public int AverageWaitTime
		{
			get
			{
				int result = 0;
				int num = 0;
				if (this.RegionStats.Count > 0)
				{
					foreach (MatchmakingQueueRegionStats matchmakingQueueRegionStats in this.RegionStats)
					{
						num += matchmakingQueueRegionStats.AverageWaitTime;
					}
					result = num / this.RegionStats.Count;
				}
				return result;
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0000C15C File Offset: 0x0000A35C
		public MatchmakingQueueStats()
		{
			this.RegionStats = new List<MatchmakingQueueRegionStats>();
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0000C16F File Offset: 0x0000A36F
		public void AddRegionStats(MatchmakingQueueRegionStats matchmakingQueueRegionStats)
		{
			this.RegionStats.Add(matchmakingQueueRegionStats);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0000C180 File Offset: 0x0000A380
		public MatchmakingQueueRegionStats GetRegionStats(string region)
		{
			foreach (MatchmakingQueueRegionStats matchmakingQueueRegionStats in this.RegionStats)
			{
				if (matchmakingQueueRegionStats.Region.ToLower() == region.ToLower())
				{
					return matchmakingQueueRegionStats;
				}
			}
			return null;
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0000C1EC File Offset: 0x0000A3EC
		public int GetQueueCountOf(string region, string[] gameTypes)
		{
			int result = 0;
			if (!string.IsNullOrEmpty(region) && gameTypes != null)
			{
				MatchmakingQueueRegionStats regionStats = this.GetRegionStats(region);
				if (regionStats != null)
				{
					result = regionStats.GetQueueCountOf(gameTypes);
				}
			}
			return result;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0000C21C File Offset: 0x0000A41C
		public string[] GetRegionNames()
		{
			string[] array = new string[this.RegionStats.Count];
			for (int i = 0; i < this.RegionStats.Count; i++)
			{
				array[i] = this.RegionStats[i].Region;
			}
			return array;
		}

		// Token: 0x0400036B RID: 875
		[JsonProperty]
		public List<MatchmakingQueueRegionStats> RegionStats;
	}
}
