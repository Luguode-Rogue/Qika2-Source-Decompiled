using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002EC RID: 748
	public static class CustomGameBannedPlayerManager
	{
		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06002B3D RID: 11069 RVA: 0x000A70B1 File Offset: 0x000A52B1
		private static Dictionary<PlayerId, CustomGameBannedPlayerManager.BannedPlayer> _bannedPlayers
		{
			get
			{
				if (CustomGameBannedPlayerManager._bannedPlayersInternal == null)
				{
					CustomGameBannedPlayerManager._bannedPlayersInternal = new Dictionary<PlayerId, CustomGameBannedPlayerManager.BannedPlayer>();
				}
				return CustomGameBannedPlayerManager._bannedPlayersInternal;
			}
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x000A70CC File Offset: 0x000A52CC
		public static void AddBannedPlayer(PlayerId playerId, int banDueTime)
		{
			CustomGameBannedPlayerManager._bannedPlayers[playerId] = new CustomGameBannedPlayerManager.BannedPlayer
			{
				PlayerId = playerId,
				BanDueTime = banDueTime
			};
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x000A7100 File Offset: 0x000A5300
		public static bool IsUserBanned(PlayerId playerId)
		{
			return CustomGameBannedPlayerManager._bannedPlayers.ContainsKey(playerId) && CustomGameBannedPlayerManager._bannedPlayers[playerId].BanDueTime > Environment.TickCount;
		}

		// Token: 0x040010C2 RID: 4290
		private static Dictionary<PlayerId, CustomGameBannedPlayerManager.BannedPlayer> _bannedPlayersInternal;

		// Token: 0x020005D1 RID: 1489
		private struct BannedPlayer
		{
			// Token: 0x17000A98 RID: 2712
			// (get) Token: 0x06003EFC RID: 16124 RVA: 0x000F7CF8 File Offset: 0x000F5EF8
			// (set) Token: 0x06003EFD RID: 16125 RVA: 0x000F7D00 File Offset: 0x000F5F00
			public PlayerId PlayerId { get; set; }

			// Token: 0x17000A99 RID: 2713
			// (get) Token: 0x06003EFE RID: 16126 RVA: 0x000F7D09 File Offset: 0x000F5F09
			// (set) Token: 0x06003EFF RID: 16127 RVA: 0x000F7D11 File Offset: 0x000F5F11
			public int BanDueTime { get; set; }
		}
	}
}
