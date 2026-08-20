using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000DC RID: 220
	[MessageDescription("BattleServer", "BattleServerManager", false)]
	[Serializable]
	public class PlayerFledBattleAnswerMessage : Message
	{
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00004CB7 File Offset: 0x00002EB7
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x00004CBF File Offset: 0x00002EBF
		[JsonProperty]
		public BattleResult BattleResult { get; private set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00004CC8 File Offset: 0x00002EC8
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00004CD0 File Offset: 0x00002ED0
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00004CD9 File Offset: 0x00002ED9
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x00004CE1 File Offset: 0x00002EE1
		[JsonProperty]
		public bool IsAllowedLeave { get; private set; }

		// Token: 0x06000414 RID: 1044 RVA: 0x00004CEA File Offset: 0x00002EEA
		public PlayerFledBattleAnswerMessage()
		{
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00004CF2 File Offset: 0x00002EF2
		public PlayerFledBattleAnswerMessage(PlayerId playerId, BattleResult battleResult, bool isAllowedLeave)
		{
			this.PlayerId = playerId;
			this.BattleResult = battleResult;
			this.IsAllowedLeave = isAllowedLeave;
		}
	}
}
