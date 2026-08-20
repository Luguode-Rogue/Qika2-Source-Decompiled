using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000094 RID: 148
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class FriendRequestResponseMessage : Message
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00003E5E File Offset: 0x0000205E
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x00003E66 File Offset: 0x00002066
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00003E6F File Offset: 0x0000206F
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x00003E77 File Offset: 0x00002077
		[JsonProperty]
		public bool DontUseNameForUnknownPlayer { get; private set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x00003E80 File Offset: 0x00002080
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x00003E88 File Offset: 0x00002088
		[JsonProperty]
		public bool IsAccepted { get; private set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00003E91 File Offset: 0x00002091
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x00003E99 File Offset: 0x00002099
		[JsonProperty]
		public bool IsBlocked { get; private set; }

		// Token: 0x060002C7 RID: 711 RVA: 0x00003EA2 File Offset: 0x000020A2
		public FriendRequestResponseMessage()
		{
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00003EAA File Offset: 0x000020AA
		public FriendRequestResponseMessage(PlayerId playerId, bool dontUseNameForUnknownPlayer, bool isAccepted, bool isBlocked)
		{
			this.PlayerId = playerId;
			this.DontUseNameForUnknownPlayer = dontUseNameForUnknownPlayer;
			this.IsAccepted = isAccepted;
			this.IsBlocked = isBlocked;
		}
	}
}
