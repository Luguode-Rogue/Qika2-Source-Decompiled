using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000079 RID: 121
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class AssignAsClanOfficerMessage : Message
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00003A61 File Offset: 0x00001C61
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00003A69 File Offset: 0x00001C69
		[JsonProperty]
		public PlayerId AssignedPlayerId { get; private set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00003A72 File Offset: 0x00001C72
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00003A7A File Offset: 0x00001C7A
		[JsonProperty]
		public bool DontUseNameForUnknownPlayer { get; private set; }

		// Token: 0x06000260 RID: 608 RVA: 0x00003A83 File Offset: 0x00001C83
		public AssignAsClanOfficerMessage()
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00003A8B File Offset: 0x00001C8B
		public AssignAsClanOfficerMessage(PlayerId assignedPlayerId, bool dontUseNameForUnknownPlayer)
		{
			this.AssignedPlayerId = assignedPlayerId;
			this.DontUseNameForUnknownPlayer = dontUseNameForUnknownPlayer;
		}
	}
}
