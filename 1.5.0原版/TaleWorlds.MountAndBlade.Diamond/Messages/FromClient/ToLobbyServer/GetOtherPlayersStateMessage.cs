using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x0200009F RID: 159
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetOtherPlayersStateMessage : Message
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00003F7F File Offset: 0x0000217F
		// (set) Token: 0x060002DD RID: 733 RVA: 0x00003F87 File Offset: 0x00002187
		[JsonProperty]
		public List<PlayerId> Players { get; private set; }

		// Token: 0x060002DE RID: 734 RVA: 0x00003F90 File Offset: 0x00002190
		public GetOtherPlayersStateMessage()
		{
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00003F98 File Offset: 0x00002198
		public GetOtherPlayersStateMessage(List<PlayerId> players)
		{
			this.Players = players;
		}
	}
}
