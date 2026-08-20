using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000D8 RID: 216
	[MessageDescription("BattleServer", "BattleServerManager", false)]
	[Serializable]
	public class FriendlyDamageKickPlayerMessage : Message
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00004BBE File Offset: 0x00002DBE
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00004BC6 File Offset: 0x00002DC6
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00004BCF File Offset: 0x00002DCF
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00004BD7 File Offset: 0x00002DD7
		[TupleElementNames(new string[]
		{
			"killCount",
			"damage"
		})]
		[JsonProperty]
		public Dictionary<int, ValueTuple<int, float>> RoundDamageMap { [return: TupleElementNames(new string[]
		{
			"killCount",
			"damage"
		})] get; [param: TupleElementNames(new string[]
		{
			"killCount",
			"damage"
		})] private set; }

		// Token: 0x060003FB RID: 1019 RVA: 0x00004BE0 File Offset: 0x00002DE0
		public FriendlyDamageKickPlayerMessage()
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00004BE8 File Offset: 0x00002DE8
		public FriendlyDamageKickPlayerMessage(PlayerId playerId, [TupleElementNames(new string[]
		{
			"killCount",
			"damage"
		})] Dictionary<int, ValueTuple<int, float>> roundDamageMap)
		{
			this.PlayerId = playerId;
			this.RoundDamageMap = roundDamageMap;
		}
	}
}
