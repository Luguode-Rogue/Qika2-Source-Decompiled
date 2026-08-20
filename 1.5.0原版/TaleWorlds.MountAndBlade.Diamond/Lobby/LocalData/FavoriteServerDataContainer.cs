using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x02000174 RID: 372
	public class FavoriteServerDataContainer : MultiplayerLocalDataContainer<FavoriteServerData>
	{
		// Token: 0x06000A52 RID: 2642 RVA: 0x00010C2C File Offset: 0x0000EE2C
		protected override string GetSaveDirectoryName()
		{
			return "Data";
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00010C33 File Offset: 0x0000EE33
		protected override string GetSaveFileName()
		{
			return "FavoriteServers.json";
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00010C3C File Offset: 0x0000EE3C
		public bool TryGetServerData(GameServerEntry serverEntry, out FavoriteServerData favoriteServerData)
		{
			favoriteServerData = null;
			MBReadOnlyList<FavoriteServerData> entries = base.GetEntries();
			for (int i = 0; i < entries.Count; i++)
			{
				FavoriteServerData favoriteServerData2 = entries[i];
				if (favoriteServerData2.HasSameContentWith(serverEntry))
				{
					favoriteServerData = favoriteServerData2;
					return true;
				}
			}
			return false;
		}
	}
}
