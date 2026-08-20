using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges
{
	// Token: 0x0200016C RID: 364
	public struct KillData
	{
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00010310 File Offset: 0x0000E510
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x00010318 File Offset: 0x0000E518
		public PlayerId KillerId { get; set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x00010321 File Offset: 0x0000E521
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x00010329 File Offset: 0x0000E529
		public PlayerId VictimId { get; set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00010332 File Offset: 0x0000E532
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x0001033A File Offset: 0x0000E53A
		public string KillerFaction { get; set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00010343 File Offset: 0x0000E543
		// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0001034B File Offset: 0x0000E54B
		public string VictimFaction { get; set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00010354 File Offset: 0x0000E554
		// (set) Token: 0x06000A15 RID: 2581 RVA: 0x0001035C File Offset: 0x0000E55C
		public string KillerTroop { get; set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00010365 File Offset: 0x0000E565
		// (set) Token: 0x06000A17 RID: 2583 RVA: 0x0001036D File Offset: 0x0000E56D
		public string VictimTroop { get; set; }
	}
}
