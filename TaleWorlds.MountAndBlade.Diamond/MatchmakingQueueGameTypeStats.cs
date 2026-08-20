using System;
using System.Linq;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000135 RID: 309
	[Serializable]
	public class MatchmakingQueueGameTypeStats
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0000C423 File Offset: 0x0000A623
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0000C42B File Offset: 0x0000A62B
		[JsonProperty]
		public string[] GameTypes { get; set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0000C434 File Offset: 0x0000A634
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x0000C43C File Offset: 0x0000A63C
		[JsonProperty]
		public int Count { get; set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x0000C445 File Offset: 0x0000A645
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x0000C44D File Offset: 0x0000A64D
		[JsonProperty]
		public int TotalWaitTime { get; set; }

		// Token: 0x06000861 RID: 2145 RVA: 0x0000C456 File Offset: 0x0000A656
		public MatchmakingQueueGameTypeStats()
		{
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0000C45E File Offset: 0x0000A65E
		public MatchmakingQueueGameTypeStats(string[] gameTypes)
		{
			this.GameTypes = gameTypes;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0000C46D File Offset: 0x0000A66D
		public bool HasGameType(string gameType)
		{
			return this.GameTypes.Contains(gameType);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0000C47C File Offset: 0x0000A67C
		public bool EqualWith(string[] gameTypes)
		{
			if (this.GameTypes.Length == gameTypes.Length)
			{
				foreach (string gameType in gameTypes)
				{
					if (!this.HasGameType(gameType))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		internal bool HasAnyGameType(string[] gameTypes)
		{
			foreach (string gameType in gameTypes)
			{
				if (this.HasGameType(gameType))
				{
					return true;
				}
			}
			return false;
		}
	}
}
