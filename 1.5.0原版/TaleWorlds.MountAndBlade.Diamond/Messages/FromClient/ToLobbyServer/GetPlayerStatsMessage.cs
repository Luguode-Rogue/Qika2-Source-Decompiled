using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000A5 RID: 165
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetPlayerStatsMessage : Message
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00004047 File Offset: 0x00002247
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000404F File Offset: 0x0000224F
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x060002F2 RID: 754 RVA: 0x00004058 File Offset: 0x00002258
		public GetPlayerStatsMessage()
		{
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00004060 File Offset: 0x00002260
		public GetPlayerStatsMessage(PlayerId playerId)
		{
			this.PlayerId = playerId;
		}
	}
}
