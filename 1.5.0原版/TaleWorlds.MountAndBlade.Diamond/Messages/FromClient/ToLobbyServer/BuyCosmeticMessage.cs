using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x0200007B RID: 123
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class BuyCosmeticMessage : Message
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00003AA9 File Offset: 0x00001CA9
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00003AB1 File Offset: 0x00001CB1
		[JsonProperty]
		public string CosmeticId { get; private set; }

		// Token: 0x06000265 RID: 613 RVA: 0x00003ABA File Offset: 0x00001CBA
		public BuyCosmeticMessage()
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00003AC2 File Offset: 0x00001CC2
		public BuyCosmeticMessage(string cosmeticId)
		{
			this.CosmeticId = cosmeticId;
		}
	}
}
