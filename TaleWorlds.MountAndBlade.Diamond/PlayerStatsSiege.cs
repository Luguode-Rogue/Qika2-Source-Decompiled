using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class PlayerStatsSiege : PlayerStatsBase
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x0000DB28 File Offset: 0x0000BD28
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x0000DB30 File Offset: 0x0000BD30
		public int WallsBreached { get; set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0000DB39 File Offset: 0x0000BD39
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x0000DB41 File Offset: 0x0000BD41
		public int SiegeEngineKills { get; set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0000DB4A File Offset: 0x0000BD4A
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x0000DB52 File Offset: 0x0000BD52
		public int SiegeEnginesDestroyed { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0000DB5B File Offset: 0x0000BD5B
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x0000DB63 File Offset: 0x0000BD63
		public int ObjectiveGoldGained { get; set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x0000DB6C File Offset: 0x0000BD6C
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x0000DB74 File Offset: 0x0000BD74
		public int Score { get; set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x0000DB7D File Offset: 0x0000BD7D
		public int AverageScore
		{
			get
			{
				return this.Score / ((base.WinCount + base.LoseCount != 0) ? (base.WinCount + base.LoseCount) : 1);
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x0000DBA5 File Offset: 0x0000BDA5
		public int AverageKillCount
		{
			get
			{
				return base.KillCount / ((base.WinCount + base.LoseCount != 0) ? (base.WinCount + base.LoseCount) : 1);
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0000DBCD File Offset: 0x0000BDCD
		public PlayerStatsSiege()
		{
			base.GameType = "Siege";
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount, int wallsBreached, int siegeEngineKills, int siegeEnginesDestroyed, int objectiveGoldGained, int score)
		{
			base.FillWith(playerId, killCount, deathCount, assistCount, winCount, loseCount, forfeitCount);
			this.WallsBreached = wallsBreached;
			this.SiegeEngineKills = siegeEngineKills;
			this.SiegeEnginesDestroyed = siegeEnginesDestroyed;
			this.ObjectiveGoldGained = objectiveGoldGained;
			this.Score = score;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0000DC1C File Offset: 0x0000BE1C
		public void FillWithNewPlayer(PlayerId playerId)
		{
			this.FillWith(playerId, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		public void Update(BattlePlayerStatsSiege stats, bool won)
		{
			base.Update(stats, won);
			this.WallsBreached += stats.WallsBreached;
			this.SiegeEngineKills += stats.SiegeEngineKills;
			this.SiegeEnginesDestroyed += stats.SiegeEnginesDestroyed;
			this.ObjectiveGoldGained += stats.ObjectiveGoldGained;
			this.Score += stats.Score;
		}
	}
}
