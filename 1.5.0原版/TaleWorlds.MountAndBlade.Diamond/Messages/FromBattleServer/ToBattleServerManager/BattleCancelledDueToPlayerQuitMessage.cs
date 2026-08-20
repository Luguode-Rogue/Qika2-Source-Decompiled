using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServer.ToBattleServerManager
{
	// Token: 0x020000D0 RID: 208
	[MessageDescription("BattleServer", "BattleServerManager", true)]
	[Serializable]
	public class BattleCancelledDueToPlayerQuitMessage : Message
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003BE RID: 958 RVA: 0x000048D6 File Offset: 0x00002AD6
		// (set) Token: 0x060003BF RID: 959 RVA: 0x000048DE File Offset: 0x00002ADE
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x000048E7 File Offset: 0x00002AE7
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x000048EF File Offset: 0x00002AEF
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x060003C2 RID: 962 RVA: 0x000048F8 File Offset: 0x00002AF8
		public BattleCancelledDueToPlayerQuitMessage()
		{
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00004900 File Offset: 0x00002B00
		public BattleCancelledDueToPlayerQuitMessage(PlayerId playerId, string gameType)
		{
			this.PlayerId = playerId;
			this.GameType = gameType;
		}
	}
}
