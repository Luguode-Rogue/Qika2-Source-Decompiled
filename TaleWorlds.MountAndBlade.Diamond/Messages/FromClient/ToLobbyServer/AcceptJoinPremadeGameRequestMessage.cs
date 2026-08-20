using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000073 RID: 115
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class AcceptJoinPremadeGameRequestMessage : Message
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00003949 File Offset: 0x00001B49
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00003951 File Offset: 0x00001B51
		[JsonProperty]
		public Guid PartyId { get; private set; }

		// Token: 0x06000243 RID: 579 RVA: 0x0000395A File Offset: 0x00001B5A
		public AcceptJoinPremadeGameRequestMessage()
		{
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00003962 File Offset: 0x00001B62
		public AcceptJoinPremadeGameRequestMessage(Guid partyId)
		{
			this.PartyId = partyId;
		}
	}
}
