using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000AA RID: 170
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetRecentPlayersStatusMessage : Message
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000040FF File Offset: 0x000022FF
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00004107 File Offset: 0x00002307
		[JsonProperty]
		public PlayerId[] RecentPlayers { get; private set; }

		// Token: 0x06000304 RID: 772 RVA: 0x00004110 File Offset: 0x00002310
		public GetRecentPlayersStatusMessage()
		{
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00004118 File Offset: 0x00002318
		public GetRecentPlayersStatusMessage(PlayerId[] recentPlayers)
		{
			this.RecentPlayers = recentPlayers;
		}
	}
}
