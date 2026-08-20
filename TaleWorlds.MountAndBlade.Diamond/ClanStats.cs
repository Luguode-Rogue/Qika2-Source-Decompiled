using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000110 RID: 272
	[Serializable]
	public class ClanStats
	{
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x000073FA File Offset: 0x000055FA
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00007402 File Offset: 0x00005602
		public int WinCount { get; private set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0000740B File Offset: 0x0000560B
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00007413 File Offset: 0x00005613
		public int LossCount { get; private set; }

		// Token: 0x060005D9 RID: 1497 RVA: 0x0000741C File Offset: 0x0000561C
		public ClanStats(int winCount, int lossCount)
		{
			this.WinCount = winCount;
			this.LossCount = lossCount;
		}
	}
}
