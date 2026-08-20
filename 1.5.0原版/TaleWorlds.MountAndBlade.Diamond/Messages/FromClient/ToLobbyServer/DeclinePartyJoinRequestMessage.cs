using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x0200008E RID: 142
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class DeclinePartyJoinRequestMessage : Message
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00003DBE File Offset: 0x00001FBE
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00003DC6 File Offset: 0x00001FC6
		[JsonProperty]
		public PlayerId RequesterPlayerId { get; private set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00003DCF File Offset: 0x00001FCF
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00003DD7 File Offset: 0x00001FD7
		[JsonProperty]
		public PartyJoinDeclineReason Reason { get; private set; }

		// Token: 0x060002B3 RID: 691 RVA: 0x00003DE0 File Offset: 0x00001FE0
		public DeclinePartyJoinRequestMessage()
		{
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00003DE8 File Offset: 0x00001FE8
		public DeclinePartyJoinRequestMessage(PlayerId requesterPlayerId, PartyJoinDeclineReason reason)
		{
			this.RequesterPlayerId = requesterPlayerId;
			this.Reason = reason;
		}
	}
}
