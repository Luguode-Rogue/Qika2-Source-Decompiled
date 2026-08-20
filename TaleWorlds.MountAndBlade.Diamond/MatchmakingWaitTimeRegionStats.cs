using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000138 RID: 312
	[Serializable]
	public class MatchmakingWaitTimeRegionStats
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0000C5CC File Offset: 0x0000A7CC
		public string Region { get; private set; }

		// Token: 0x0600086F RID: 2159 RVA: 0x0000C5D5 File Offset: 0x0000A7D5
		public MatchmakingWaitTimeRegionStats(string region)
		{
			this.Region = region;
			this._gameTypeAverageWaitTimes = new Dictionary<string, Dictionary<WaitTimeStatType, int>>();
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		public void SetGameTypeAverage(string gameType, WaitTimeStatType statType, int average)
		{
			Dictionary<WaitTimeStatType, int> value;
			if (!this._gameTypeAverageWaitTimes.TryGetValue(gameType, out value))
			{
				value = new Dictionary<WaitTimeStatType, int>();
				this._gameTypeAverageWaitTimes.Add(gameType, value);
			}
			this._gameTypeAverageWaitTimes[gameType][statType] = average;
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0000C633 File Offset: 0x0000A833
		public bool HasStatsForGameType(string gameType)
		{
			return gameType != null && this._gameTypeAverageWaitTimes.ContainsKey(gameType);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0000C648 File Offset: 0x0000A848
		public int GetWaitTime(string gameType, WaitTimeStatType statType)
		{
			Dictionary<WaitTimeStatType, int> dictionary;
			int result;
			if (this._gameTypeAverageWaitTimes.TryGetValue(gameType, out dictionary) && dictionary.TryGetValue(statType, out result))
			{
				return result;
			}
			return int.MaxValue;
		}

		// Token: 0x0400037C RID: 892
		private Dictionary<string, Dictionary<WaitTimeStatType, int>> _gameTypeAverageWaitTimes;
	}
}
