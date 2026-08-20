using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000078 RID: 120
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class AddFriendMessage : Message
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00003A21 File Offset: 0x00001C21
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00003A29 File Offset: 0x00001C29
		[JsonProperty]
		public PlayerId FriendId { get; private set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00003A32 File Offset: 0x00001C32
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00003A3A File Offset: 0x00001C3A
		[JsonProperty]
		public bool DontUseNameForUnknownPlayer { get; private set; }

		// Token: 0x0600025A RID: 602 RVA: 0x00003A43 File Offset: 0x00001C43
		public AddFriendMessage()
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00003A4B File Offset: 0x00001C4B
		public AddFriendMessage(PlayerId friendId, bool dontUseNameForUnknownPlayer)
		{
			this.FriendId = friendId;
			this.DontUseNameForUnknownPlayer = dontUseNameForUnknownPlayer;
		}
	}
}
