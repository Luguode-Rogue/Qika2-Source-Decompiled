using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200015D RID: 349
	[Serializable]
	public class ServerStatus
	{
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0000F135 File Offset: 0x0000D335
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0000F13D File Offset: 0x0000D33D
		public bool IsMatchmakingEnabled { get; set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0000F146 File Offset: 0x0000D346
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0000F14E File Offset: 0x0000D34E
		public bool IsCustomBattleEnabled { get; set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0000F157 File Offset: 0x0000D357
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x0000F15F File Offset: 0x0000D35F
		public bool IsPlayerBasedCustomBattleEnabled { get; set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0000F168 File Offset: 0x0000D368
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0000F170 File Offset: 0x0000D370
		public bool IsPremadeGameEnabled { get; set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0000F179 File Offset: 0x0000D379
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0000F181 File Offset: 0x0000D381
		public bool IsTestRegionEnabled { get; set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x0000F18A File Offset: 0x0000D38A
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x0000F192 File Offset: 0x0000D392
		public Announcement Announcement { get; set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0000F19B File Offset: 0x0000D39B
		public ServerNotification[] ServerNotifications { get; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x0000F1A3 File Offset: 0x0000D3A3
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x0000F1AB File Offset: 0x0000D3AB
		public int FriendListUpdatePeriod { get; set; }

		// Token: 0x060009B7 RID: 2487 RVA: 0x0000F1B4 File Offset: 0x0000D3B4
		public ServerStatus()
		{
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0000F1BC File Offset: 0x0000D3BC
		public ServerStatus(bool isMatchmakingEnabled, bool isCustomBattleEnabled, bool isPlayerBasedCustomBattleEnabled, bool isPremadeGameEnabled, bool isTestRegionEnabled, Announcement announcement, ServerNotification[] serverNotifications, int friendListUpdatePeriod)
		{
			this.IsMatchmakingEnabled = isMatchmakingEnabled;
			this.IsCustomBattleEnabled = isCustomBattleEnabled;
			this.IsPlayerBasedCustomBattleEnabled = isPlayerBasedCustomBattleEnabled;
			this.IsPremadeGameEnabled = isPremadeGameEnabled;
			this.IsTestRegionEnabled = isTestRegionEnabled;
			this.Announcement = announcement;
			this.ServerNotifications = serverNotifications;
			this.FriendListUpdatePeriod = friendListUpdatePeriod;
		}
	}
}
