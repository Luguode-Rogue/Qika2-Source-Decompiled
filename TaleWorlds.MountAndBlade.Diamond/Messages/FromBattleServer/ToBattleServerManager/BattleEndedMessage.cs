using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000D1 RID: 209
	[MessageDescription("BattleServer", "BattleServerManager", true)]
	[Serializable]
	public class BattleEndedMessage : Message
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00004916 File Offset: 0x00002B16
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0000491E File Offset: 0x00002B1E
		[JsonProperty]
		public BattleResult BattleResult { get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00004927 File Offset: 0x00002B27
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000492F File Offset: 0x00002B2F
		[JsonProperty]
		public GameLog[] GameLogs { get; set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00004938 File Offset: 0x00002B38
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00004940 File Offset: 0x00002B40
		[JsonProperty]
		public List<BadgeDataEntry> BadgeDataEntries { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00004949 File Offset: 0x00002B49
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00004951 File Offset: 0x00002B51
		[JsonProperty]
		public Dictionary<int, int> TeamScores { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000495A File Offset: 0x00002B5A
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00004962 File Offset: 0x00002B62
		[JsonProperty]
		public Dictionary<string, int> PlayerScores { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000496B File Offset: 0x00002B6B
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00004973 File Offset: 0x00002B73
		[JsonProperty]
		public int GameTime { get; set; }

		// Token: 0x060003D0 RID: 976 RVA: 0x0000497C File Offset: 0x00002B7C
		public BattleEndedMessage()
		{
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00004984 File Offset: 0x00002B84
		public BattleEndedMessage(BattleResult battleResult, GameLog[] gameLogs, Dictionary<ValueTuple<PlayerId, string, string>, int> badgeDataDictionary, int gameTime, Dictionary<int, int> teamScores, Dictionary<PlayerId, int> playerScores)
		{
			this.BattleResult = battleResult;
			this.GameLogs = gameLogs;
			this.BadgeDataEntries = BadgeDataEntry.ToList(badgeDataDictionary);
			this.TeamScores = teamScores;
			this.PlayerScores = playerScores.ToDictionary((KeyValuePair<PlayerId, int> kvp) => kvp.Key.ToString(), (KeyValuePair<PlayerId, int> kvp) => kvp.Value);
			this.GameTime = gameTime;
		}
	}
}
