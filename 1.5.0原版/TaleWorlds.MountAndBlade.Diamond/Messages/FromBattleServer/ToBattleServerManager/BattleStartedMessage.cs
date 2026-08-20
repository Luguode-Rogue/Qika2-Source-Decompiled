using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000D7 RID: 215
	[MessageDescription("BattleServer", "BattleServerManager", true)]
	[Serializable]
	public class BattleStartedMessage : Message
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00004B68 File Offset: 0x00002D68
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00004B70 File Offset: 0x00002D70
		[JsonProperty]
		public bool Report { get; private set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00004B79 File Offset: 0x00002D79
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00004B81 File Offset: 0x00002D81
		[JsonProperty]
		public Dictionary<string, int> PlayerTeams { get; private set; }

		// Token: 0x060003F4 RID: 1012 RVA: 0x00004B8A File Offset: 0x00002D8A
		public BattleStartedMessage()
		{
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00004B92 File Offset: 0x00002D92
		public BattleStartedMessage(bool report)
		{
			this.Report = report;
			this.PlayerTeams = null;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00004BA8 File Offset: 0x00002DA8
		public BattleStartedMessage(bool report, Dictionary<string, int> playerTeams)
		{
			this.Report = report;
			this.PlayerTeams = playerTeams;
		}
	}
}
