using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000148 RID: 328
	[Serializable]
	public class PlayerLeaderboardData
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0000D50F File Offset: 0x0000B70F
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0000D517 File Offset: 0x0000B717
		public PlayerId PlayerId { get; set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0000D520 File Offset: 0x0000B720
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0000D528 File Offset: 0x0000B728
		public string RankId { get; set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0000D531 File Offset: 0x0000B731
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0000D539 File Offset: 0x0000B739
		public int Rating { get; set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0000D542 File Offset: 0x0000B742
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0000D54A File Offset: 0x0000B74A
		public string Name { get; set; }

		// Token: 0x06000900 RID: 2304 RVA: 0x0000D553 File Offset: 0x0000B753
		public PlayerLeaderboardData(PlayerId playerId, string rankId, int rating, string name)
		{
			this.PlayerId = playerId;
			this.RankId = rankId;
			this.Rating = rating;
			this.Name = name;
		}
	}
}
