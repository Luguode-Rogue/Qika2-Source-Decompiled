using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;

namespace Messages.BattleServerManager.BattleServerManager
{
	// Token: 0x020000E9 RID: 233
	[MessageDescription("BattleServerManager", "BattleServerManager", true)]
	[Serializable]
	public class BattleEndedProcessResultsMessage : Message
	{
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x000050B0 File Offset: 0x000032B0
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x000050B8 File Offset: 0x000032B8
		[JsonProperty]
		public BattleResult BattleResult { get; private set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000050C1 File Offset: 0x000032C1
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x000050C9 File Offset: 0x000032C9
		[JsonProperty]
		public List<BadgeDataEntry> BadgeDateEntries { get; private set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x000050D2 File Offset: 0x000032D2
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x000050DA File Offset: 0x000032DA
		[JsonProperty]
		public string BattleGameType { get; private set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x000050E3 File Offset: 0x000032E3
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x000050EB File Offset: 0x000032EB
		[JsonProperty]
		public string Region { get; private set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x000050F4 File Offset: 0x000032F4
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x000050FC File Offset: 0x000032FC
		[TupleElementNames(new string[]
		{
			"playerBattleInfo",
			"shouldSendMessage",
			"hasLeftGame"
		})]
		[JsonProperty]
		public List<ValueTuple<PlayerBattleInfo, bool, bool>> PlayersForResults { [return: TupleElementNames(new string[]
		{
			"playerBattleInfo",
			"shouldSendMessage",
			"hasLeftGame"
		})] get; [param: TupleElementNames(new string[]
		{
			"playerBattleInfo",
			"shouldSendMessage",
			"hasLeftGame"
		})] private set; }

		// Token: 0x06000471 RID: 1137 RVA: 0x00005105 File Offset: 0x00003305
		public BattleEndedProcessResultsMessage()
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000510D File Offset: 0x0000330D
		public BattleEndedProcessResultsMessage(BattleResult battleResult, List<BadgeDataEntry> badgeDateEntries, string battleGameType, string region, [TupleElementNames(new string[]
		{
			"playerBattleInfo",
			"shouldSendMessage",
			"hasLeftGame"
		})] List<ValueTuple<PlayerBattleInfo, bool, bool>> playersForResults)
		{
			this.BattleResult = battleResult;
			this.BadgeDateEntries = badgeDateEntries;
			this.BattleGameType = battleGameType;
			this.Region = region;
			this.PlayersForResults = playersForResults;
		}
	}
}
