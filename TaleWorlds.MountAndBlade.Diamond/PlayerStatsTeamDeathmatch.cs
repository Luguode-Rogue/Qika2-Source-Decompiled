using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000151 RID: 337
	[Serializable]
	public class PlayerStatsTeamDeathmatch : PlayerStatsBase
	{
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0000DD9D File Offset: 0x0000BF9D
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x0000DDA5 File Offset: 0x0000BFA5
		public int Score { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0000DDAE File Offset: 0x0000BFAE
		public float AverageScore
		{
			get
			{
				return (float)this.Score / (float)((base.WinCount + base.LoseCount != 0) ? (base.WinCount + base.LoseCount) : 1);
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0000DDD8 File Offset: 0x0000BFD8
		public PlayerStatsTeamDeathmatch()
		{
			base.GameType = "TeamDeathmatch";
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0000DDEB File Offset: 0x0000BFEB
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount, int score)
		{
			base.FillWith(playerId, killCount, deathCount, assistCount, winCount, loseCount, forfeitCount);
			this.Score = score;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0000DE08 File Offset: 0x0000C008
		public void FillWithNewPlayer(PlayerId playerId)
		{
			this.FillWith(playerId, 0, 0, 0, 0, 0, 0, 0);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0000DE23 File Offset: 0x0000C023
		public void Update(BattlePlayerStatsTeamDeathmatch stats, bool won)
		{
			base.Update(stats, won);
			this.Score += stats.Score;
		}
	}
}
