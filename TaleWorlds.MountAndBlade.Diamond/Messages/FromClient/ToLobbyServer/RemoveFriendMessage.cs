using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000BE RID: 190
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class RemoveFriendMessage : Message
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00004524 File Offset: 0x00002724
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0000452C File Offset: 0x0000272C
		[JsonProperty]
		public PlayerId FriendId { get; private set; }

		// Token: 0x06000366 RID: 870 RVA: 0x00004535 File Offset: 0x00002735
		public RemoveFriendMessage()
		{
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000453D File Offset: 0x0000273D
		public RemoveFriendMessage(PlayerId friendId)
		{
			this.FriendId = friendId;
		}
	}
}
