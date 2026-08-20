using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromLobbyServer.ToLobbyServer
{
	// Token: 0x02000070 RID: 112
	[MessageDescription("LobbyServer", "LobbyServer", true)]
	[Serializable]
	public class RefreshClanInfoMessage : Message
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00003911 File Offset: 0x00001B11
		// (set) Token: 0x0600023C RID: 572 RVA: 0x00003919 File Offset: 0x00001B19
		[JsonProperty]
		public Guid ClanId { get; private set; }

		// Token: 0x0600023D RID: 573 RVA: 0x00003922 File Offset: 0x00001B22
		public RefreshClanInfoMessage()
		{
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000392A File Offset: 0x00001B2A
		public RefreshClanInfoMessage(Guid clanId)
		{
			this.ClanId = clanId;
		}
	}
}
