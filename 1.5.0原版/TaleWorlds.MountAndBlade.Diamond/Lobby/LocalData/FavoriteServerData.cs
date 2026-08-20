using System;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x02000173 RID: 371
	public class FavoriteServerData : MultiplayerLocalData
	{
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00010AEF File Offset: 0x0000ECEF
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x00010AF7 File Offset: 0x0000ECF7
		public string Address { get; set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00010B00 File Offset: 0x0000ED00
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x00010B08 File Offset: 0x0000ED08
		public int Port { get; set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00010B11 File Offset: 0x0000ED11
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x00010B19 File Offset: 0x0000ED19
		public string GameType { get; set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00010B22 File Offset: 0x0000ED22
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x00010B2A File Offset: 0x0000ED2A
		public string Name { get; set; }

		// Token: 0x06000A4E RID: 2638 RVA: 0x00010B33 File Offset: 0x0000ED33
		private FavoriteServerData()
		{
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00010B3B File Offset: 0x0000ED3B
		public static FavoriteServerData CreateFrom(GameServerEntry serverEntry)
		{
			if (serverEntry == null)
			{
				return null;
			}
			return new FavoriteServerData
			{
				Address = serverEntry.Address,
				Port = serverEntry.Port,
				GameType = serverEntry.GameType,
				Name = serverEntry.ServerName
			};
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00010B78 File Offset: 0x0000ED78
		public override bool HasSameContentWith(MultiplayerLocalData other)
		{
			FavoriteServerData favoriteServerData;
			return (favoriteServerData = (other as FavoriteServerData)) != null && (this.Address == favoriteServerData.Address && this.Port == favoriteServerData.Port && this.GameType == favoriteServerData.GameType) && this.Name == favoriteServerData.Name;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00010BD8 File Offset: 0x0000EDD8
		public bool HasSameContentWith(GameServerEntry serverEntry)
		{
			return this.Address == serverEntry.Address && this.Port == serverEntry.Port && this.GameType == serverEntry.GameType && this.Name == serverEntry.ServerName;
		}
	}
}
