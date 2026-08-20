using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000091 RID: 145
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class EditClanAnnouncementMessage : Message
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00003E0E File Offset: 0x0000200E
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00003E16 File Offset: 0x00002016
		[JsonProperty]
		public int AnnouncementId { get; private set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00003E1F File Offset: 0x0000201F
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00003E27 File Offset: 0x00002027
		[JsonProperty]
		public string Text { get; private set; }

		// Token: 0x060002BB RID: 699 RVA: 0x00003E30 File Offset: 0x00002030
		public EditClanAnnouncementMessage()
		{
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00003E38 File Offset: 0x00002038
		public EditClanAnnouncementMessage(int announcementId, string text)
		{
			this.AnnouncementId = announcementId;
			this.Text = text;
		}
	}
}
