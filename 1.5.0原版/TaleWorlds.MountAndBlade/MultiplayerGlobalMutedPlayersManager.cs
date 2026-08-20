using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200031F RID: 799
	public static class MultiplayerGlobalMutedPlayersManager
	{
		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x000B1A34 File Offset: 0x000AFC34
		private static List<PlayerId> _mutedPlayers
		{
			get
			{
				if (MultiplayerGlobalMutedPlayersManager._mutedPlayersInternal == null)
				{
					MultiplayerGlobalMutedPlayersManager._mutedPlayersInternal = new List<PlayerId>();
				}
				return MultiplayerGlobalMutedPlayersManager._mutedPlayersInternal;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x000B1A4C File Offset: 0x000AFC4C
		public static List<PlayerId> MutedPlayers
		{
			get
			{
				return MultiplayerGlobalMutedPlayersManager._mutedPlayers;
			}
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x000B1A53 File Offset: 0x000AFC53
		public static void MutePlayer(PlayerId playerId)
		{
			MultiplayerGlobalMutedPlayersManager._mutedPlayers.Add(playerId);
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000B1A60 File Offset: 0x000AFC60
		public static void UnmutePlayer(PlayerId playerId)
		{
			MultiplayerGlobalMutedPlayersManager._mutedPlayers.Remove(playerId);
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000B1A6E File Offset: 0x000AFC6E
		public static bool IsUserMuted(PlayerId playerId)
		{
			return MultiplayerGlobalMutedPlayersManager._mutedPlayers.Contains(playerId);
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000B1A7B File Offset: 0x000AFC7B
		public static void ClearMutedPlayers()
		{
			MultiplayerGlobalMutedPlayersManager._mutedPlayers.Clear();
		}

		// Token: 0x040011FF RID: 4607
		private static List<PlayerId> _mutedPlayersInternal;
	}
}
