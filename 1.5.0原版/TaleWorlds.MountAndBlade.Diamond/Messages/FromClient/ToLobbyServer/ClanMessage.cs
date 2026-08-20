using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000086 RID: 134
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class ClanMessage : Message
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00003C21 File Offset: 0x00001E21
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00003C29 File Offset: 0x00001E29
		[JsonProperty]
		public string Message { get; private set; }

		// Token: 0x0600028B RID: 651 RVA: 0x00003C32 File Offset: 0x00001E32
		public ClanMessage()
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00003C3A File Offset: 0x00001E3A
		public ClanMessage(string message)
		{
			this.Message = message;
		}
	}
}
