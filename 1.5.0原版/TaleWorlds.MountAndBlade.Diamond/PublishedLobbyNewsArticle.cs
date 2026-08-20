using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000155 RID: 341
	public class PublishedLobbyNewsArticle
	{
		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0000DF7C File Offset: 0x0000C17C
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0000DF84 File Offset: 0x0000C184
		public string Title { get; set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0000DF8D File Offset: 0x0000C18D
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x0000DF95 File Offset: 0x0000C195
		public int Type { get; set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x0000DF9E File Offset: 0x0000C19E
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x0000DFA6 File Offset: 0x0000C1A6
		public string Description { get; set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0000DFAF File Offset: 0x0000C1AF
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x0000DFB7 File Offset: 0x0000C1B7
		public string DateStart { get; set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0000DFC0 File Offset: 0x0000C1C0
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x0000DFC8 File Offset: 0x0000C1C8
		public string DateEnd { get; set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0000DFD1 File Offset: 0x0000C1D1
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x0000DFD9 File Offset: 0x0000C1D9
		public bool Pinned { get; set; }
	}
}
