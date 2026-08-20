using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000077 RID: 119
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class AddFriendByUsernameAndIdMessage : Message
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600024E RID: 590 RVA: 0x000039C9 File Offset: 0x00001BC9
		// (set) Token: 0x0600024F RID: 591 RVA: 0x000039D1 File Offset: 0x00001BD1
		[JsonProperty]
		public string Username { get; private set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000250 RID: 592 RVA: 0x000039DA File Offset: 0x00001BDA
		// (set) Token: 0x06000251 RID: 593 RVA: 0x000039E2 File Offset: 0x00001BE2
		[JsonProperty]
		public int UserId { get; private set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000252 RID: 594 RVA: 0x000039EB File Offset: 0x00001BEB
		// (set) Token: 0x06000253 RID: 595 RVA: 0x000039F3 File Offset: 0x00001BF3
		[JsonProperty]
		public bool DontUseNameForUnknownPlayer { get; private set; }

		// Token: 0x06000254 RID: 596 RVA: 0x000039FC File Offset: 0x00001BFC
		public AddFriendByUsernameAndIdMessage()
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00003A04 File Offset: 0x00001C04
		public AddFriendByUsernameAndIdMessage(string username, int userId, bool dontUseNameForUnknownPlayer)
		{
			this.Username = username;
			this.UserId = userId;
			this.DontUseNameForUnknownPlayer = dontUseNameForUnknownPlayer;
		}
	}
}
