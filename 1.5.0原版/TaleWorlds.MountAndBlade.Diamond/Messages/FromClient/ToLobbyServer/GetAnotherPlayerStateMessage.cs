using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000096 RID: 150
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetAnotherPlayerStateMessage : Message
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00003EF7 File Offset: 0x000020F7
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00003EFF File Offset: 0x000020FF
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x060002CF RID: 719 RVA: 0x00003F08 File Offset: 0x00002108
		public GetAnotherPlayerStateMessage()
		{
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00003F10 File Offset: 0x00002110
		public GetAnotherPlayerStateMessage(PlayerId playerId)
		{
			this.PlayerId = playerId;
		}
	}
}
