using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000C2 RID: 194
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class RequestJoinPlayerPartyMessage : Message
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00004636 File Offset: 0x00002836
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0000463E File Offset: 0x0000283E
		[JsonProperty]
		public PlayerId TargetPlayer { get; private set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00004647 File Offset: 0x00002847
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0000464F File Offset: 0x0000284F
		[JsonProperty]
		public bool InviteRequest { get; private set; }

		// Token: 0x06000381 RID: 897 RVA: 0x00004658 File Offset: 0x00002858
		public RequestJoinPlayerPartyMessage()
		{
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00004660 File Offset: 0x00002860
		public RequestJoinPlayerPartyMessage(PlayerId targetPlayer, bool inviteRequest)
		{
			this.TargetPlayer = targetPlayer;
			this.InviteRequest = inviteRequest;
		}
	}
}
