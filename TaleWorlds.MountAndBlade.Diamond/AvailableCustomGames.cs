using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000EC RID: 236
	[Serializable]
	public class AvailableCustomGames
	{
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x000051C4 File Offset: 0x000033C4
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x000051CC File Offset: 0x000033CC
		[JsonProperty]
		public List<GameServerEntry> CustomGameServerInfos { get; private set; }

		// Token: 0x06000481 RID: 1153 RVA: 0x000051D5 File Offset: 0x000033D5
		public AvailableCustomGames()
		{
			this.CustomGameServerInfos = new List<GameServerEntry>();
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000051E8 File Offset: 0x000033E8
		public AvailableCustomGames GetCustomGamesByPermission(int playerPermission)
		{
			AvailableCustomGames availableCustomGames = new AvailableCustomGames();
			foreach (GameServerEntry gameServerEntry in this.CustomGameServerInfos)
			{
				if (gameServerEntry.Permission <= playerPermission)
				{
					availableCustomGames.CustomGameServerInfos.Add(gameServerEntry);
				}
			}
			return availableCustomGames;
		}
	}
}
