using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000B6 RID: 182
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class PromoteToClanLeaderMessage : Message
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00004339 File Offset: 0x00002539
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00004341 File Offset: 0x00002541
		[JsonProperty]
		public PlayerId PromotedPlayerId { get; private set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000434A File Offset: 0x0000254A
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00004352 File Offset: 0x00002552
		[JsonProperty]
		public bool DontUseNameForUnknownPlayer { get; private set; }

		// Token: 0x0600033C RID: 828 RVA: 0x0000435B File Offset: 0x0000255B
		public PromoteToClanLeaderMessage()
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00004363 File Offset: 0x00002563
		public PromoteToClanLeaderMessage(PlayerId promotedPlayerId, bool dontUseNameForUnknownPlayer)
		{
			this.PromotedPlayerId = promotedPlayerId;
			this.DontUseNameForUnknownPlayer = dontUseNameForUnknownPlayer;
		}
	}
}
