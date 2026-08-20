using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000A8 RID: 168
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetRankedLeaderboardCountMessage : Message
	{
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000407F File Offset: 0x0000227F
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x00004087 File Offset: 0x00002287
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x060002F8 RID: 760 RVA: 0x00004090 File Offset: 0x00002290
		public GetRankedLeaderboardCountMessage()
		{
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00004098 File Offset: 0x00002298
		public GetRankedLeaderboardCountMessage(string gameType)
		{
			this.GameType = gameType;
		}
	}
}
