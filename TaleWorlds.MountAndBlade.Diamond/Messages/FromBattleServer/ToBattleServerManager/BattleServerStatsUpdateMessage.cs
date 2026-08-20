using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000D6 RID: 214
	[MessageDescription("BattleServer", "BattleServerManager", false)]
	[Serializable]
	public class BattleServerStatsUpdateMessage : Message
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00004B28 File Offset: 0x00002D28
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00004B30 File Offset: 0x00002D30
		[JsonProperty]
		public BattleResult BattleResult { get; private set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00004B39 File Offset: 0x00002D39
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00004B41 File Offset: 0x00002D41
		[JsonProperty]
		public Dictionary<int, int> TeamScores { get; private set; }

		// Token: 0x060003EE RID: 1006 RVA: 0x00004B4A File Offset: 0x00002D4A
		public BattleServerStatsUpdateMessage()
		{
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00004B52 File Offset: 0x00002D52
		public BattleServerStatsUpdateMessage(BattleResult battleResult, Dictionary<int, int> teamScores)
		{
			this.BattleResult = battleResult;
			this.TeamScores = teamScores;
		}
	}
}
