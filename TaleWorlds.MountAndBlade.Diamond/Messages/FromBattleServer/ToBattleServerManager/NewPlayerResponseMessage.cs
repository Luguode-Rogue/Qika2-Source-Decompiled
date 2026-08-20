using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000DA RID: 218
	[MessageDescription("BattleServer", "BattleServerManager", false)]
	[Serializable]
	public class NewPlayerResponseMessage : Message
	{
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00004C06 File Offset: 0x00002E06
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00004C0E File Offset: 0x00002E0E
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00004C17 File Offset: 0x00002E17
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00004C1F File Offset: 0x00002E1F
		[JsonProperty]
		public PlayerBattleServerInformation PlayerBattleInformation { get; private set; }

		// Token: 0x06000402 RID: 1026 RVA: 0x00004C28 File Offset: 0x00002E28
		public NewPlayerResponseMessage()
		{
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00004C30 File Offset: 0x00002E30
		public NewPlayerResponseMessage(PlayerId playerId, PlayerBattleServerInformation playerBattleInformation)
		{
			this.PlayerId = playerId;
			this.PlayerBattleInformation = playerBattleInformation;
		}
	}
}
