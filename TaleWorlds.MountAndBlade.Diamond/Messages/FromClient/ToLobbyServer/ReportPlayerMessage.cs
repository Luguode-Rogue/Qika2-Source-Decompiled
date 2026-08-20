using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000BF RID: 191
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class ReportPlayerMessage : Message
	{
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000454C File Offset: 0x0000274C
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00004554 File Offset: 0x00002754
		[JsonProperty]
		public Guid GameId { get; private set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000455D File Offset: 0x0000275D
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00004565 File Offset: 0x00002765
		[JsonProperty]
		public PlayerId ReportedPlayerId { get; private set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000456E File Offset: 0x0000276E
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00004576 File Offset: 0x00002776
		[JsonProperty]
		public string ReportedPlayerName { get; private set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000457F File Offset: 0x0000277F
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00004587 File Offset: 0x00002787
		[JsonProperty]
		public PlayerReportType Type { get; private set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00004590 File Offset: 0x00002790
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00004598 File Offset: 0x00002798
		[JsonProperty]
		public string Message { get; private set; }

		// Token: 0x06000372 RID: 882 RVA: 0x000045A1 File Offset: 0x000027A1
		public ReportPlayerMessage()
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000045A9 File Offset: 0x000027A9
		public ReportPlayerMessage(Guid gameId, PlayerId reportedPlayerId, string reportedPlayerName, PlayerReportType type, string message)
		{
			this.GameId = gameId;
			this.ReportedPlayerId = reportedPlayerId;
			this.ReportedPlayerName = reportedPlayerName;
			this.Type = type;
			this.Message = message;
		}
	}
}
