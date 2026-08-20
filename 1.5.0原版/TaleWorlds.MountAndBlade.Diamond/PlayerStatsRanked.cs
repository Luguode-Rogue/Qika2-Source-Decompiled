using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200014E RID: 334
	[Serializable]
	public class PlayerStatsRanked : PlayerStatsBase
	{
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0000DA85 File Offset: 0x0000BC85
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x0000DA8D File Offset: 0x0000BC8D
		public int Rating { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0000DA96 File Offset: 0x0000BC96
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x0000DA9E File Offset: 0x0000BC9E
		public string Rank { get; set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0000DAA7 File Offset: 0x0000BCA7
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x0000DAAF File Offset: 0x0000BCAF
		public bool Evaluating { get; set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0000DAB8 File Offset: 0x0000BCB8
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0000DAC0 File Offset: 0x0000BCC0
		public int EvaluationMatchesPlayedCount { get; set; }

		// Token: 0x06000941 RID: 2369 RVA: 0x0000DAC9 File Offset: 0x0000BCC9
		public void FillWith(PlayerId playerId, int killCount, int deathCount, int assistCount, int winCount, int loseCount, int forfeitCount, int rating, int ratingDeviation, string rank, bool evaluating, int evaluationMatchesPlayedCount)
		{
			base.FillWith(playerId, killCount, deathCount, assistCount, winCount, loseCount, forfeitCount);
			this.Rating = rating;
			this.Rank = rank;
			this.Evaluating = evaluating;
			this.EvaluationMatchesPlayedCount = evaluationMatchesPlayedCount;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public virtual void FillWithNewPlayer(PlayerId playerId, string gameType, int defaultRating, int defaultRatingDeviation)
		{
			this.FillWith(playerId, 0, 0, 0, 0, 0, 0, defaultRating, defaultRatingDeviation, "", true, 0);
		}
	}
}
