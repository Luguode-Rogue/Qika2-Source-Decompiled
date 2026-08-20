using System;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200014C RID: 332
	[Serializable]
	public class PlayerStatsCaptain : PlayerStatsRanked
	{
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0000D854 File Offset: 0x0000BA54
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0000D85C File Offset: 0x0000BA5C
		public int CaptainsKilled { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0000D865 File Offset: 0x0000BA65
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x0000D86D File Offset: 0x0000BA6D
		public int MVPs { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0000D876 File Offset: 0x0000BA76
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0000D87E File Offset: 0x0000BA7E
		public int Score { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0000D887 File Offset: 0x0000BA87
		[JsonIgnore]
		public int AverageScore
		{
			get
			{
				if (this.Score / (base.WinCount + base.LoseCount) == 0)
				{
					return 1;
				}
				return base.WinCount + base.LoseCount;
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0000D8AE File Offset: 0x0000BAAE
		public PlayerStatsCaptain()
		{
			base.GameType = "Captain";
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0000D8C4 File Offset: 0x0000BAC4
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount, int rating, int ratingDeviation, string rank, bool evaluating, int evaluationMatchesPlayedCount, int captainsKilled, int mvps, int score)
		{
			base.FillWith(playerId, killCount, deathCount, assistCount, winCount, loseCount, forfeitCount, rating, ratingDeviation, rank, evaluating, evaluationMatchesPlayedCount);
			this.CaptainsKilled = captainsKilled;
			this.MVPs = mvps;
			this.Score = score;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0000D904 File Offset: 0x0000BB04
		public void FillWithNewPlayer(PlayerId playerId, int defaultRating, int defaultRatingDeviation)
		{
			this.FillWith(playerId, 0, 0, 0, 0, 0, 0, defaultRating, defaultRatingDeviation, "", true, 0, 0, 0, 0);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0000D92C File Offset: 0x0000BB2C
		public void Update(BattlePlayerStatsCaptain stats, bool won)
		{
			base.Update(stats, won);
			this.CaptainsKilled += stats.CaptainsKilled;
			this.MVPs += stats.MVPs;
			this.Score += stats.Score;
		}
	}
}
