using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F1 RID: 241
	[Serializable]
	public class BattlePlayerEntry
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0000554C File Offset: 0x0000374C
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x00005554 File Offset: 0x00003754
		public PlayerId PlayerId { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000555D File Offset: 0x0000375D
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00005565 File Offset: 0x00003765
		public int TeamNo { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0000556E File Offset: 0x0000376E
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00005576 File Offset: 0x00003776
		public Guid Party { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0000557F File Offset: 0x0000377F
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00005587 File Offset: 0x00003787
		public BattlePlayerStatsBase PlayerStats { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00005590 File Offset: 0x00003790
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00005598 File Offset: 0x00003798
		public int PlayTime { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x000055A1 File Offset: 0x000037A1
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x000055A9 File Offset: 0x000037A9
		public DateTime LastJoinTime { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x000055B2 File Offset: 0x000037B2
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x000055BA File Offset: 0x000037BA
		public bool Disconnected { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x000055C3 File Offset: 0x000037C3
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x000055CB File Offset: 0x000037CB
		public string GameType { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x000055D4 File Offset: 0x000037D4
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x000055DC File Offset: 0x000037DC
		public bool Won { get; set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x000055E5 File Offset: 0x000037E5
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x000055ED File Offset: 0x000037ED
		public BattleJoinType BattleJoinType { get; set; }
	}
}
