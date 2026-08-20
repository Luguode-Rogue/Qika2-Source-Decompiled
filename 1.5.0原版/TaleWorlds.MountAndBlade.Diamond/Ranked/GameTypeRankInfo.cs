using System;

namespace TaleWorlds.MountAndBlade.Diamond.Ranked
{
	// Token: 0x02000160 RID: 352
	[Serializable]
	public class GameTypeRankInfo
	{
		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0000F246 File Offset: 0x0000D446
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x0000F24E File Offset: 0x0000D44E
		public string GameType { get; private set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0000F257 File Offset: 0x0000D457
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0000F25F File Offset: 0x0000D45F
		public RankBarInfo RankBarInfo { get; private set; }

		// Token: 0x060009C0 RID: 2496 RVA: 0x0000F268 File Offset: 0x0000D468
		public GameTypeRankInfo(string gameType, RankBarInfo rankBarInfo)
		{
			this.GameType = gameType;
			this.RankBarInfo = rankBarInfo;
		}
	}
}
