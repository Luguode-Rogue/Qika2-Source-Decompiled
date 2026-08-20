using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000A1 RID: 161
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetPlayerByUsernameAndIdMessage : Message
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00003FAF File Offset: 0x000021AF
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x00003FB7 File Offset: 0x000021B7
		[JsonProperty]
		public string Username { get; private set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00003FC0 File Offset: 0x000021C0
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x00003FC8 File Offset: 0x000021C8
		[JsonProperty]
		public int UserId { get; private set; }

		// Token: 0x060002E5 RID: 741 RVA: 0x00003FD1 File Offset: 0x000021D1
		public GetPlayerByUsernameAndIdMessage()
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00003FD9 File Offset: 0x000021D9
		public GetPlayerByUsernameAndIdMessage(string username, int userId)
		{
			this.Username = username;
			this.UserId = userId;
		}
	}
}
