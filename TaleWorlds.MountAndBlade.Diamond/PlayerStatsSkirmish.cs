using System;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000150 RID: 336
	[Serializable]
	public class PlayerStatsSkirmish : PlayerStatsRanked
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0000DCB0 File Offset: 0x0000BEB0
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0000DCB8 File Offset: 0x0000BEB8
		public int MVPs { get; set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0000DCC1 File Offset: 0x0000BEC1
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0000DCC9 File Offset: 0x0000BEC9
		public int Score { get; set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0000DCD2 File Offset: 0x0000BED2
		[JsonIgnore]
		public int AverageScore
		{
			get
			{
				return this.Score / ((base.WinCount + base.LoseCount != 0) ? (base.WinCount + base.LoseCount) : 1);
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0000DCFA File Offset: 0x0000BEFA
		public PlayerStatsSkirmish()
		{
			base.GameType = "Skirmish";
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0000DD10 File Offset: 0x0000BF10
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount, int rating, int ratingDeviation, string rank, bool evaluating, int evaluationMatchesPlayedCount, int mvps, int score)
		{
			base.FillWith(playerId, killCount, deathCount, assistCount, winCount, loseCount, forfeitCount, rating, ratingDeviation, rank, evaluating, evaluationMatchesPlayedCount);
			this.MVPs = mvps;
			this.Score = score;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0000DD48 File Offset: 0x0000BF48
		public void FillWithNewPlayer(PlayerId playerId, int defaultRating, int defaultRatingDeviation)
		{
			this.FillWith(playerId, 0, 0, 0, 0, 0, 0, defaultRating, defaultRatingDeviation, "", true, 0, 0, 0);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0000DD6D File Offset: 0x0000BF6D
		public void Update(BattlePlayerStatsSkirmish stats, bool won)
		{
			base.Update(stats, won);
			this.MVPs += stats.MVPs;
			this.Score += stats.Score;
		}
	}
}
