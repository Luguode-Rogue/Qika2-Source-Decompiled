using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public class MatchmakingWaitTimeStats
	{
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0000C4E5 File Offset: 0x0000A6E5
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x0000C4EC File Offset: 0x0000A6EC
		public static MatchmakingWaitTimeStats Empty { get; private set; } = new MatchmakingWaitTimeStats();

		// Token: 0x06000869 RID: 2153 RVA: 0x0000C500 File Offset: 0x0000A700
		public MatchmakingWaitTimeStats()
		{
			this._regionStats = new List<MatchmakingWaitTimeRegionStats>();
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0000C513 File Offset: 0x0000A713
		public void AddRegionStats(MatchmakingWaitTimeRegionStats regionStats)
		{
			this._regionStats.Add(regionStats);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0000C524 File Offset: 0x0000A724
		public MatchmakingWaitTimeRegionStats GetRegionStats(string region)
		{
			foreach (MatchmakingWaitTimeRegionStats matchmakingWaitTimeRegionStats in this._regionStats)
			{
				if (matchmakingWaitTimeRegionStats.Region.ToLower() == region.ToLower())
				{
					return matchmakingWaitTimeRegionStats;
				}
			}
			return null;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0000C590 File Offset: 0x0000A790
		public int GetWaitTime(string region, string gameType, WaitTimeStatType statType)
		{
			int result = 0;
			if (!string.IsNullOrEmpty(region) && !string.IsNullOrEmpty(gameType))
			{
				MatchmakingWaitTimeRegionStats regionStats = this.GetRegionStats(region);
				if (regionStats != null)
				{
					result = regionStats.GetWaitTime(gameType, statType);
				}
			}
			return result;
		}

		// Token: 0x04000376 RID: 886
		private List<MatchmakingWaitTimeRegionStats> _regionStats;
	}
}
