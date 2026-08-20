using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000B7 RID: 183
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class PSPlayerJoinedToPlayerSessionMessage : Message
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00004379 File Offset: 0x00002579
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00004381 File Offset: 0x00002581
		[JsonProperty]
		public ulong InviterPlayerAccountId { get; private set; }

		// Token: 0x06000340 RID: 832 RVA: 0x0000438A File Offset: 0x0000258A
		public PSPlayerJoinedToPlayerSessionMessage()
		{
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00004392 File Offset: 0x00002592
		public PSPlayerJoinedToPlayerSessionMessage(ulong inviterPlayerAccountId)
		{
			this.InviterPlayerAccountId = inviterPlayerAccountId;
		}
	}
}
