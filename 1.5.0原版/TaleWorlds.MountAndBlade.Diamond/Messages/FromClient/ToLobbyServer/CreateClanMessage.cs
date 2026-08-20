using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000088 RID: 136
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class CreateClanMessage : Message
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00003C51 File Offset: 0x00001E51
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00003C59 File Offset: 0x00001E59
		[JsonProperty]
		public string ClanName { get; private set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00003C62 File Offset: 0x00001E62
		// (set) Token: 0x06000291 RID: 657 RVA: 0x00003C6A File Offset: 0x00001E6A
		[JsonProperty]
		public string ClanTag { get; private set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00003C73 File Offset: 0x00001E73
		// (set) Token: 0x06000293 RID: 659 RVA: 0x00003C7B File Offset: 0x00001E7B
		[JsonProperty]
		public string ClanFaction { get; private set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00003C84 File Offset: 0x00001E84
		// (set) Token: 0x06000295 RID: 661 RVA: 0x00003C8C File Offset: 0x00001E8C
		[JsonProperty]
		public string ClanSigil { get; private set; }

		// Token: 0x06000296 RID: 662 RVA: 0x00003C95 File Offset: 0x00001E95
		public CreateClanMessage()
		{
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00003C9D File Offset: 0x00001E9D
		public CreateClanMessage(string clanName, string clanTag, string clanFaction, string clanSigil)
		{
			this.ClanName = clanName;
			this.ClanTag = clanTag;
			this.ClanFaction = clanFaction;
			this.ClanSigil = clanSigil;
		}
	}
}
