using System;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000149 RID: 329
	[JsonConverter(typeof(PlayerStatsBaseJsonConverter))]
	[Serializable]
	public class PlayerStatsBase
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0000D578 File Offset: 0x0000B778
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x0000D580 File Offset: 0x0000B780
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0000D589 File Offset: 0x0000B789
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x0000D591 File Offset: 0x0000B791
		[JsonProperty]
		public int KillCount { get; set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0000D59A File Offset: 0x0000B79A
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x0000D5A2 File Offset: 0x0000B7A2
		[JsonProperty]
		public int DeathCount { get; set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0000D5AB File Offset: 0x0000B7AB
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x0000D5B3 File Offset: 0x0000B7B3
		[JsonProperty]
		public int AssistCount { get; set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		[JsonProperty]
		public int WinCount { get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0000D5CD File Offset: 0x0000B7CD
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0000D5D5 File Offset: 0x0000B7D5
		[JsonProperty]
		public int LoseCount { get; set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0000D5DE File Offset: 0x0000B7DE
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0000D5E6 File Offset: 0x0000B7E6
		[JsonProperty]
		public int ForfeitCount { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0000D5EF File Offset: 0x0000B7EF
		[JsonIgnore]
		public float AverageKillPerDeath
		{
			get
			{
				return (float)this.KillCount / (float)((this.DeathCount != 0) ? this.DeathCount : 1);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0000D60B File Offset: 0x0000B80B
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0000D613 File Offset: 0x0000B813
		[JsonProperty]
		public string GameType { get; set; }

		// Token: 0x06000913 RID: 2323 RVA: 0x0000D624 File Offset: 0x0000B824
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount)
		{
			this.PlayerId = playerId;
			this.KillCount = killCount;
			this.DeathCount = deathCount;
			this.AssistCount = assistCount;
			this.WinCount = winCount;
			this.LoseCount = loseCount;
			this.ForfeitCount = forfeitCount;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0000D65C File Offset: 0x0000B85C
		public virtual void Update(BattlePlayerStatsBase battleStats, bool won)
		{
			this.KillCount += battleStats.Kills;
			this.DeathCount += battleStats.Deaths;
			this.AssistCount += battleStats.Assists;
			int num;
			if (won)
			{
				num = this.WinCount;
				this.WinCount = num + 1;
				return;
			}
			num = this.LoseCount;
			this.LoseCount = num + 1;
		}
	}
}
