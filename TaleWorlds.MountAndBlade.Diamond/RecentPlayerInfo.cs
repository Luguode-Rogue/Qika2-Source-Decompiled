using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000157 RID: 343
	public class RecentPlayerInfo
	{
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0000E574 File Offset: 0x0000C774
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0000E57C File Offset: 0x0000C77C
		public string PlayerId { get; set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0000E585 File Offset: 0x0000C785
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x0000E58D File Offset: 0x0000C78D
		public string PlayerName { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0000E596 File Offset: 0x0000C796
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x0000E59E File Offset: 0x0000C79E
		public int ImportanceScore { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0000E5A7 File Offset: 0x0000C7A7
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0000E5AF File Offset: 0x0000C7AF
		public DateTime InteractionTime { get; set; }
	}
}
