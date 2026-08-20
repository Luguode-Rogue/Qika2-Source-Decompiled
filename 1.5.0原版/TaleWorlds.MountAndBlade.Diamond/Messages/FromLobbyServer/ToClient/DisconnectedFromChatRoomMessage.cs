using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace TaleWorlds.MountAndBlade.Diamond.Messages.FromLobbyServer.ToClient
{
	// Token: 0x0200016F RID: 367
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class DisconnectedFromChatRoomMessage : Message
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x000104D1 File Offset: 0x0000E6D1
		// (set) Token: 0x06000A1F RID: 2591 RVA: 0x000104D9 File Offset: 0x0000E6D9
		[JsonProperty]
		public Guid RoomId { get; private set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x000104E2 File Offset: 0x0000E6E2
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x000104EA File Offset: 0x0000E6EA
		[JsonProperty]
		public string RoomName { get; private set; }

		// Token: 0x06000A22 RID: 2594 RVA: 0x000104F3 File Offset: 0x0000E6F3
		public DisconnectedFromChatRoomMessage()
		{
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000104FB File Offset: 0x0000E6FB
		public DisconnectedFromChatRoomMessage(Guid roomId, string roomName)
		{
			this.RoomId = roomId;
			this.RoomName = roomName;
		}
	}
}
