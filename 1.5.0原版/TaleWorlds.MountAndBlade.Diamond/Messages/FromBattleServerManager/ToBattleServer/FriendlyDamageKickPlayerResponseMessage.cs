using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServerManager.ToBattleServer
{
	// Token: 0x020000E2 RID: 226
	[MessageDescription("BattleServerManager", "BattleServer", true)]
	[Serializable]
	public class FriendlyDamageKickPlayerResponseMessage : Message
	{
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00004D57 File Offset: 0x00002F57
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00004D5F File Offset: 0x00002F5F
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x06000420 RID: 1056 RVA: 0x00004D68 File Offset: 0x00002F68
		public FriendlyDamageKickPlayerResponseMessage()
		{
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00004D70 File Offset: 0x00002F70
		public FriendlyDamageKickPlayerResponseMessage(PlayerId playerId)
		{
			this.PlayerId = playerId;
		}
	}
}
