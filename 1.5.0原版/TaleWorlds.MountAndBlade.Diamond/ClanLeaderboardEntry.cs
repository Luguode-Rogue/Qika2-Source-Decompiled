using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200010D RID: 269
	[Serializable]
	public class ClanLeaderboardEntry
	{
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x000072F6 File Offset: 0x000054F6
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x000072FE File Offset: 0x000054FE
		public Guid ClanId { get; private set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00007307 File Offset: 0x00005507
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0000730F File Offset: 0x0000550F
		public string Name { get; private set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00007318 File Offset: 0x00005518
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x00007320 File Offset: 0x00005520
		public string Tag { get; private set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00007329 File Offset: 0x00005529
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x00007331 File Offset: 0x00005531
		public string Sigil { get; private set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0000733A File Offset: 0x0000553A
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00007342 File Offset: 0x00005542
		public int WinCount { get; private set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0000734B File Offset: 0x0000554B
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x00007353 File Offset: 0x00005553
		public int LossCount { get; private set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0000735C File Offset: 0x0000555C
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x00007364 File Offset: 0x00005564
		public float Score { get; private set; }

		// Token: 0x060005CD RID: 1485 RVA: 0x0000736D File Offset: 0x0000556D
		[JsonConstructor]
		public ClanLeaderboardEntry(Guid clanId, string name, string tag, string sigil, int winCount, int lossCount, float score)
		{
			this.ClanId = clanId;
			this.Name = name;
			this.Tag = tag;
			this.Sigil = sigil;
			this.WinCount = winCount;
			this.LossCount = lossCount;
			this.Score = score;
		}
	}
}
