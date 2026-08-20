using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;

namespace Messages.FromBattleServerManager.ToBattleServer
{
	// Token: 0x020000E3 RID: 227
	[MessageDescription("BattleServerManager", "BattleServer", true)]
	[Serializable]
	public class NewPlayerMessage : Message
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00004D7F File Offset: 0x00002F7F
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00004D87 File Offset: 0x00002F87
		[JsonProperty]
		public PlayerBattleInfo PlayerBattleInfo { get; private set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00004D90 File Offset: 0x00002F90
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x00004D98 File Offset: 0x00002F98
		[JsonProperty]
		public PlayerData PlayerData { get; private set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00004DA1 File Offset: 0x00002FA1
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x00004DA9 File Offset: 0x00002FA9
		[JsonProperty]
		public Guid PlayerParty { get; private set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00004DB2 File Offset: 0x00002FB2
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00004DBA File Offset: 0x00002FBA
		[JsonProperty]
		public Dictionary<string, List<string>> UsedCosmetics { get; private set; }

		// Token: 0x0600042A RID: 1066 RVA: 0x00004DC3 File Offset: 0x00002FC3
		public NewPlayerMessage()
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00004DCB File Offset: 0x00002FCB
		public NewPlayerMessage(PlayerData playerData, PlayerBattleInfo playerBattleInfo, Guid playerParty, Dictionary<string, List<string>> usedCosmetics)
		{
			this.PlayerBattleInfo = playerBattleInfo;
			this.PlayerData = playerData;
			this.PlayerParty = playerParty;
			this.UsedCosmetics = usedCosmetics;
		}
	}
}
