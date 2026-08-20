using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x0200008C RID: 140
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class DeclineJoinPremadeGameRequestMessage : Message
	{
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00003D8E File Offset: 0x00001F8E
		// (set) Token: 0x060002AB RID: 683 RVA: 0x00003D96 File Offset: 0x00001F96
		[JsonProperty]
		public Guid PartyId { get; private set; }

		// Token: 0x060002AC RID: 684 RVA: 0x00003D9F File Offset: 0x00001F9F
		public DeclineJoinPremadeGameRequestMessage()
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00003DA7 File Offset: 0x00001FA7
		public DeclineJoinPremadeGameRequestMessage(Guid partyId)
		{
			this.PartyId = partyId;
		}
	}
}
