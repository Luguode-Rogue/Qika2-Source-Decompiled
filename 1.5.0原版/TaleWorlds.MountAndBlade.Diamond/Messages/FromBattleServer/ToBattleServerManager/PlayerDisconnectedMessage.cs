using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000DB RID: 219
	[MessageDescription("BattleServer", "BattleServerManager", false)]
	[Serializable]
	public class PlayerDisconnectedMessage : Message
	{
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00004C46 File Offset: 0x00002E46
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00004C4E File Offset: 0x00002E4E
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00004C57 File Offset: 0x00002E57
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x00004C5F File Offset: 0x00002E5F
		[JsonProperty]
		public DisconnectType Type { get; private set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00004C68 File Offset: 0x00002E68
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00004C70 File Offset: 0x00002E70
		[JsonProperty]
		public bool IsAllowedLeave { get; private set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00004C79 File Offset: 0x00002E79
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00004C81 File Offset: 0x00002E81
		[JsonProperty]
		public BattleResult BattleResult { get; private set; }

		// Token: 0x0600040C RID: 1036 RVA: 0x00004C8A File Offset: 0x00002E8A
		public PlayerDisconnectedMessage()
		{
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00004C92 File Offset: 0x00002E92
		public PlayerDisconnectedMessage(PlayerId playerId, DisconnectType type, bool isAllowedLeave, BattleResult battleResult)
		{
			this.PlayerId = playerId;
			this.Type = type;
			this.IsAllowedLeave = isAllowedLeave;
			this.BattleResult = battleResult;
		}
	}
}
