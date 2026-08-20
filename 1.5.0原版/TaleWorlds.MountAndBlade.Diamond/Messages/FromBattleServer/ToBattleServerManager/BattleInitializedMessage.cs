using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000D3 RID: 211
	[MessageDescription("BattleServer", "BattleServerManager", true)]
	[Serializable]
	public class BattleInitializedMessage : Message
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00004A14 File Offset: 0x00002C14
		[JsonProperty]
		public string GameType { get; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00004A1C File Offset: 0x00002C1C
		[JsonProperty]
		public List<PlayerId> AssignedPlayers { get; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00004A24 File Offset: 0x00002C24
		[JsonProperty]
		public string Faction1 { get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00004A2C File Offset: 0x00002C2C
		[JsonProperty]
		public string Faction2 { get; }

		// Token: 0x060003D7 RID: 983 RVA: 0x00004A34 File Offset: 0x00002C34
		public BattleInitializedMessage()
		{
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00004A3C File Offset: 0x00002C3C
		public BattleInitializedMessage(string gameType, List<PlayerId> assignedPlayers, string faction1, string faction2)
		{
			this.GameType = gameType;
			this.AssignedPlayers = assignedPlayers;
			this.Faction1 = faction1;
			this.Faction2 = faction2;
		}
	}
}
