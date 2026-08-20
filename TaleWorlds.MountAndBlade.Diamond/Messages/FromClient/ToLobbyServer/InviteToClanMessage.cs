using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000AE RID: 174
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class InviteToClanMessage : Message
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000314 RID: 788 RVA: 0x000041C9 File Offset: 0x000023C9
		// (set) Token: 0x06000315 RID: 789 RVA: 0x000041D1 File Offset: 0x000023D1
		[JsonProperty]
		public PlayerId InvitedPlayerId { get; private set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000316 RID: 790 RVA: 0x000041DA File Offset: 0x000023DA
		// (set) Token: 0x06000317 RID: 791 RVA: 0x000041E2 File Offset: 0x000023E2
		[JsonProperty]
		public bool DontUseNameForUnknownPlayer { get; private set; }

		// Token: 0x06000318 RID: 792 RVA: 0x000041EB File Offset: 0x000023EB
		public InviteToClanMessage()
		{
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000041F3 File Offset: 0x000023F3
		public InviteToClanMessage(PlayerId invitedPlayerId, bool dontUseNameForUnknownPlayer)
		{
			this.InvitedPlayerId = invitedPlayerId;
			this.DontUseNameForUnknownPlayer = dontUseNameForUnknownPlayer;
		}
	}
}
