using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x02000076 RID: 118
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class AddClanAnnouncementMessage : Message
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600024A RID: 586 RVA: 0x000039A1 File Offset: 0x00001BA1
		// (set) Token: 0x0600024B RID: 587 RVA: 0x000039A9 File Offset: 0x00001BA9
		[JsonProperty]
		public string Announcement { get; private set; }

		// Token: 0x0600024C RID: 588 RVA: 0x000039B2 File Offset: 0x00001BB2
		public AddClanAnnouncementMessage()
		{
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000039BA File Offset: 0x00001BBA
		public AddClanAnnouncementMessage(string announcement)
		{
			this.Announcement = announcement;
		}
	}
}
