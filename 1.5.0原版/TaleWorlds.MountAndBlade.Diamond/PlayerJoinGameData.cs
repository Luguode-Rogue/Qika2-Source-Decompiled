using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200012B RID: 299
	[Serializable]
	public class PlayerJoinGameData
	{
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0000BB0B File Offset: 0x00009D0B
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x0000BB13 File Offset: 0x00009D13
		public PlayerData PlayerData { get; set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x0000BB1C File Offset: 0x00009D1C
		public PlayerId PlayerId
		{
			get
			{
				return this.PlayerData.PlayerId;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x0000BB29 File Offset: 0x00009D29
		// (set) Token: 0x060007AD RID: 1965 RVA: 0x0000BB31 File Offset: 0x00009D31
		public string Name { get; set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x0000BB3A File Offset: 0x00009D3A
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x0000BB42 File Offset: 0x00009D42
		public Guid? PartyId { get; set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0000BB4B File Offset: 0x00009D4B
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x0000BB53 File Offset: 0x00009D53
		public Dictionary<string, List<string>> UsedCosmetics { get; set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0000BB5C File Offset: 0x00009D5C
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0000BB64 File Offset: 0x00009D64
		[JsonProperty]
		public string IpAddress { get; private set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0000BB6D File Offset: 0x00009D6D
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0000BB75 File Offset: 0x00009D75
		[JsonProperty]
		public bool IsAdmin { get; private set; }

		// Token: 0x060007B6 RID: 1974 RVA: 0x0000BB7E File Offset: 0x00009D7E
		public PlayerJoinGameData()
		{
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0000BB86 File Offset: 0x00009D86
		public PlayerJoinGameData(PlayerData playerData, string name, Guid? partyId, Dictionary<string, List<string>> usedCosmetics, string ipAddress, bool isAdmin)
		{
			this.PlayerData = playerData;
			this.Name = name;
			this.PartyId = partyId;
			this.UsedCosmetics = usedCosmetics;
			this.IpAddress = ipAddress;
			this.IsAdmin = isAdmin;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0000BBBC File Offset: 0x00009DBC
		public override string ToString()
		{
			return string.Format("Player Join Game Data: {0}, name={1}, party={2}, cosmetics={3}, ip={4}, isAdmin={5}", new object[]
			{
				this.PlayerId,
				this.Name,
				this.PartyId,
				this.UsedCosmetics.Count,
				this.IpAddress,
				this.IsAdmin
			});
		}
	}
}
