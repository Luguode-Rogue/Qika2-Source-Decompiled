using System;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001D2 RID: 466
	public class MBMultiplayerData
	{
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001C07 RID: 7175 RVA: 0x00061298 File Offset: 0x0005F498
		// (set) Token: 0x06001C08 RID: 7176 RVA: 0x0006129F File Offset: 0x0005F49F
		public static Guid ServerId { get; set; }

		// Token: 0x06001C09 RID: 7177 RVA: 0x000612A8 File Offset: 0x0005F4A8
		[MBCallback(null, false)]
		public static string GetServerId()
		{
			return MBMultiplayerData.ServerId.ToString();
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x000612C8 File Offset: 0x0005F4C8
		[MBCallback(null, false)]
		public static string GetServerName()
		{
			return MBMultiplayerData.ServerName;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x000612CF File Offset: 0x0005F4CF
		[MBCallback(null, false)]
		public static string GetGameModule()
		{
			return MBMultiplayerData.GameModule;
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x000612D6 File Offset: 0x0005F4D6
		[MBCallback(null, false)]
		public static string GetGameType()
		{
			return MBMultiplayerData.GameType;
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x000612DD File Offset: 0x0005F4DD
		[MBCallback(null, false)]
		public static string GetMap()
		{
			return MBMultiplayerData.Map;
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x000612E4 File Offset: 0x0005F4E4
		[MBCallback(null, false)]
		public static int GetCurrentPlayerCount()
		{
			return GameNetwork.NetworkPeerCount;
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x000612EB File Offset: 0x0005F4EB
		[MBCallback(null, false)]
		public static int GetPlayerCountLimit()
		{
			return MBMultiplayerData.PlayerCountLimit;
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001C10 RID: 7184 RVA: 0x000612F4 File Offset: 0x0005F4F4
		// (remove) Token: 0x06001C11 RID: 7185 RVA: 0x00061328 File Offset: 0x0005F528
		public static event MBMultiplayerData.GameServerInfoReceivedDelegate GameServerInfoReceived;

		// Token: 0x06001C12 RID: 7186 RVA: 0x0006135C File Offset: 0x0005F55C
		[MBCallback(null, false)]
		public static void UpdateGameServerInfo(string id, string gameServer, string gameModule, string gameType, string map, int currentPlayerCount, int maxPlayerCount, string address, int port)
		{
			if (MBMultiplayerData.GameServerInfoReceived != null)
			{
				MBMultiplayerData.GameServerInfoReceived(new CustomBattleId(Guid.Parse(id)), gameServer, gameModule, gameType, map, currentPlayerCount, maxPlayerCount, address, port);
			}
		}

		// Token: 0x04000932 RID: 2354
		public static string ServerName;

		// Token: 0x04000933 RID: 2355
		public static string GameModule;

		// Token: 0x04000934 RID: 2356
		public static string GameType;

		// Token: 0x04000935 RID: 2357
		public static string Map;

		// Token: 0x04000936 RID: 2358
		public static int PlayerCountLimit;

		// Token: 0x0200050E RID: 1294
		// (Invoke) Token: 0x06003C39 RID: 15417
		public delegate void GameServerInfoReceivedDelegate(CustomBattleId id, string gameServer, string gameModule, string gameType, string map, int currentPlayerCount, int maxPlayerCount, string address, int port);
	}
}
