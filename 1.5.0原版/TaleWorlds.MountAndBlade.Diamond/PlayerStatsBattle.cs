using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class PlayerStatsBattle : PlayerStatsBase
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0000D7AD File Offset: 0x0000B9AD
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0000D7B5 File Offset: 0x0000B9B5
		public int RoundsWon { get; private set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0000D7BE File Offset: 0x0000B9BE
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0000D7C6 File Offset: 0x0000B9C6
		public int RoundsLost { get; private set; }

		// Token: 0x0600091E RID: 2334 RVA: 0x0000D7CF File Offset: 0x0000B9CF
		public PlayerStatsBattle()
		{
			base.GameType = "Battle";
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0000D7E2 File Offset: 0x0000B9E2
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount, int roundsWon, int roundsLost)
		{
			base.FillWith(playerId, killCount, deathCount, assistCount, winCount, loseCount, forfeitCount);
			this.RoundsWon = roundsWon;
			this.RoundsLost = roundsLost;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0000D808 File Offset: 0x0000BA08
		public void FillWithNewPlayer(PlayerId playerId)
		{
			this.FillWith(playerId, 0, 0, 0, 0, 0, 0, 0, 0);
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0000D824 File Offset: 0x0000BA24
		public void Update(BattlePlayerStatsBattle stats, bool won)
		{
			base.Update(stats, won);
			this.RoundsWon += stats.RoundsWon;
			this.RoundsLost += stats.RoundsLost;
		}
	}
}
