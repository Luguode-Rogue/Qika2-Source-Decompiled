using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000A9 RID: 169
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetRankedLeaderboardMessage : Message
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002FA RID: 762 RVA: 0x000040A7 File Offset: 0x000022A7
		// (set) Token: 0x060002FB RID: 763 RVA: 0x000040AF File Offset: 0x000022AF
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002FC RID: 764 RVA: 0x000040B8 File Offset: 0x000022B8
		// (set) Token: 0x060002FD RID: 765 RVA: 0x000040C0 File Offset: 0x000022C0
		[JsonProperty]
		public int StartIndex { get; private set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002FE RID: 766 RVA: 0x000040C9 File Offset: 0x000022C9
		// (set) Token: 0x060002FF RID: 767 RVA: 0x000040D1 File Offset: 0x000022D1
		[JsonProperty]
		public int Count { get; private set; }

		// Token: 0x06000300 RID: 768 RVA: 0x000040DA File Offset: 0x000022DA
		public GetRankedLeaderboardMessage()
		{
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000040E2 File Offset: 0x000022E2
		public GetRankedLeaderboardMessage(string gameType, int startIndex, int count)
		{
			this.GameType = gameType;
			this.StartIndex = startIndex;
			this.Count = count;
		}
	}
}
