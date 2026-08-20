using System;

namespace TaleWorlds.MountAndBlade.Diamond.Ranked
{
	// Token: 0x02000161 RID: 353
	[Serializable]
	public class RankBarInfo
	{
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0000F27E File Offset: 0x0000D47E
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x0000F286 File Offset: 0x0000D486
		public string RankId { get; set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0000F28F File Offset: 0x0000D48F
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x0000F297 File Offset: 0x0000D497
		public string PreviousRankId { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0000F2A0 File Offset: 0x0000D4A0
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x0000F2A8 File Offset: 0x0000D4A8
		public string NextRankId { get; set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0000F2B1 File Offset: 0x0000D4B1
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x0000F2B9 File Offset: 0x0000D4B9
		public float ProgressPercentage { get; set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0000F2C2 File Offset: 0x0000D4C2
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x0000F2CA File Offset: 0x0000D4CA
		public int Rating { get; set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0000F2D3 File Offset: 0x0000D4D3
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x0000F2DB File Offset: 0x0000D4DB
		public int RatingToNextRank { get; set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x0000F2E4 File Offset: 0x0000D4E4
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x0000F2EC File Offset: 0x0000D4EC
		public bool IsEvaluating { get; set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x0000F2F5 File Offset: 0x0000D4F5
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x0000F2FD File Offset: 0x0000D4FD
		public int EvaluationMatchesPlayed { get; set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0000F306 File Offset: 0x0000D506
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x0000F30E File Offset: 0x0000D50E
		public int TotalEvaluationMatchesRequired { get; set; }

		// Token: 0x060009D3 RID: 2515 RVA: 0x0000F317 File Offset: 0x0000D517
		public RankBarInfo()
		{
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0000F320 File Offset: 0x0000D520
		public RankBarInfo(string rankId, string previousRankId, string nextRankId, float progressPercentage, int rating, int ratingToNextRank, bool isEvaluating, int evaluationMatchesPlayed, int totalEvaluationMatchesRequired)
		{
			this.RankId = rankId;
			this.PreviousRankId = previousRankId;
			this.NextRankId = nextRankId;
			this.ProgressPercentage = progressPercentage;
			this.Rating = rating;
			this.RatingToNextRank = ratingToNextRank;
			this.IsEvaluating = isEvaluating;
			this.EvaluationMatchesPlayed = evaluationMatchesPlayed;
			this.TotalEvaluationMatchesRequired = totalEvaluationMatchesRequired;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0000F378 File Offset: 0x0000D578
		public static RankBarInfo CreateBarInfo(string rankId, string previousRankId, string nextRankId, float progressPercentage, int rating, int ratingToNextRank)
		{
			return new RankBarInfo(rankId, previousRankId, nextRankId, progressPercentage, rating, ratingToNextRank, false, 0, 0);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0000F398 File Offset: 0x0000D598
		public static RankBarInfo CreateUnrankedInfo(int matchesPlayed, int totalMatchesRequired)
		{
			return new RankBarInfo("", "", "", 0f, 0, 0, true, matchesPlayed, totalMatchesRequired);
		}
	}
}
