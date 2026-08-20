using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000FE RID: 254
	[Serializable]
	public struct BattleServerInformationForClient
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00006DE9 File Offset: 0x00004FE9
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00006DF1 File Offset: 0x00004FF1
		public string MatchId { get; set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00006DFA File Offset: 0x00004FFA
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00006E02 File Offset: 0x00005002
		public string ServerAddress { get; set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00006E0B File Offset: 0x0000500B
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00006E13 File Offset: 0x00005013
		public ushort ServerPort { get; set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00006E1C File Offset: 0x0000501C
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00006E24 File Offset: 0x00005024
		public int PeerIndex { get; set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00006E2D File Offset: 0x0000502D
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00006E35 File Offset: 0x00005035
		public int TeamNo { get; set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00006E3E File Offset: 0x0000503E
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00006E46 File Offset: 0x00005046
		public int SessionKey { get; set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00006E4F File Offset: 0x0000504F
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00006E57 File Offset: 0x00005057
		public string SceneName { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00006E60 File Offset: 0x00005060
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00006E68 File Offset: 0x00005068
		public string GameType { get; set; }
	}
}
