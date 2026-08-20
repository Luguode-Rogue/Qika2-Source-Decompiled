using System;
using Newtonsoft.Json;
using TaleWorlds.Core;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000C6 RID: 198
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class UpdateCharacterMessage : Message
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00004706 File Offset: 0x00002906
		// (set) Token: 0x06000392 RID: 914 RVA: 0x0000470E File Offset: 0x0000290E
		[JsonProperty]
		public BodyProperties BodyProperties { get; private set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00004717 File Offset: 0x00002917
		// (set) Token: 0x06000394 RID: 916 RVA: 0x0000471F File Offset: 0x0000291F
		[JsonProperty]
		public bool IsFemale { get; private set; }

		// Token: 0x06000395 RID: 917 RVA: 0x00004728 File Offset: 0x00002928
		public UpdateCharacterMessage()
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00004730 File Offset: 0x00002930
		public UpdateCharacterMessage(BodyProperties bodyProperties, bool isFemale)
		{
			this.BodyProperties = bodyProperties;
			this.IsFemale = isFemale;
		}
	}
}
