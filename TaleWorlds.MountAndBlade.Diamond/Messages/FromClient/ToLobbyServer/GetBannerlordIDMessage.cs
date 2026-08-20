using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000099 RID: 153
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class GetBannerlordIDMessage : Message
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00003F2F File Offset: 0x0000212F
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x00003F37 File Offset: 0x00002137
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x060002D5 RID: 725 RVA: 0x00003F40 File Offset: 0x00002140
		public GetBannerlordIDMessage()
		{
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00003F48 File Offset: 0x00002148
		public GetBannerlordIDMessage(PlayerId playerId)
		{
			this.PlayerId = playerId;
		}
	}
}
