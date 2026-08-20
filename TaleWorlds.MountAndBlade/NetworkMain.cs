using System;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000321 RID: 801
	public static class NetworkMain
	{
		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06002DE1 RID: 11745 RVA: 0x000B20C6 File Offset: 0x000B02C6
		// (set) Token: 0x06002DE2 RID: 11746 RVA: 0x000B20CD File Offset: 0x000B02CD
		public static LobbyClient GameClient { get; private set; }

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06002DE3 RID: 11747 RVA: 0x000B20D5 File Offset: 0x000B02D5
		// (set) Token: 0x06002DE4 RID: 11748 RVA: 0x000B20DC File Offset: 0x000B02DC
		public static CommunityClient CommunityClient { get; private set; }

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x000B20E4 File Offset: 0x000B02E4
		// (set) Token: 0x06002DE6 RID: 11750 RVA: 0x000B20EB File Offset: 0x000B02EB
		public static CustomBattleServer CustomBattleServer { get; private set; }

		// Token: 0x06002DE7 RID: 11751 RVA: 0x000B20F3 File Offset: 0x000B02F3
		public static void SetPeers(LobbyClient gameClient, CommunityClient communityClient, CustomBattleServer customBattleServer)
		{
			NetworkMain.GameClient = gameClient;
			NetworkMain.CommunityClient = communityClient;
			NetworkMain.CustomBattleServer = customBattleServer;
		}
	}
}
