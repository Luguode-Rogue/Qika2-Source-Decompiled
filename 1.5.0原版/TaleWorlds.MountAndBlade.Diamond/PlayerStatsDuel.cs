using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200014D RID: 333
	[Serializable]
	public class PlayerStatsDuel : PlayerStatsBase
	{
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0000D97A File Offset: 0x0000BB7A
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0000D982 File Offset: 0x0000BB82
		public int DuelsWon { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0000D98B File Offset: 0x0000BB8B
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0000D993 File Offset: 0x0000BB93
		public int InfantryWins { get; set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0000D99C File Offset: 0x0000BB9C
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0000D9A4 File Offset: 0x0000BBA4
		public int ArcherWins { get; set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0000D9AD File Offset: 0x0000BBAD
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x0000D9B5 File Offset: 0x0000BBB5
		public int CavalryWins { get; set; }

		// Token: 0x06000935 RID: 2357 RVA: 0x0000D9BE File Offset: 0x0000BBBE
		public PlayerStatsDuel()
		{
			base.GameType = "Duel";
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0000D9D1 File Offset: 0x0000BBD1
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount, int duelsWon, int infantryWins, int archerWins, int cavalryWins)
		{
			base.FillWith(playerId, killCount, deathCount, assistCount, winCount, loseCount, forfeitCount);
			this.DuelsWon = duelsWon;
			this.InfantryWins = infantryWins;
			this.ArcherWins = archerWins;
			this.CavalryWins = cavalryWins;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0000DA04 File Offset: 0x0000BC04
		public void FillWithNewPlayer(PlayerId playerId)
		{
			this.FillWith(playerId, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0000DA24 File Offset: 0x0000BC24
		public void Update(BattlePlayerStatsDuel stats, bool won)
		{
			base.Update(stats, won);
			this.DuelsWon += stats.DuelsWon;
			this.InfantryWins += stats.InfantryWins;
			this.ArcherWins += stats.ArcherWins;
			this.CavalryWins += stats.CavalryWins;
		}
	}
}
