using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000CB RID: 203
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class UpdateUsingClanSigil : Message
	{
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00004816 File Offset: 0x00002A16
		// (set) Token: 0x060003AC RID: 940 RVA: 0x0000481E File Offset: 0x00002A1E
		[JsonProperty]
		public bool IsUsed { get; private set; }

		// Token: 0x060003AD RID: 941 RVA: 0x00004827 File Offset: 0x00002A27
		public UpdateUsingClanSigil()
		{
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000482F File Offset: 0x00002A2F
		public UpdateUsingClanSigil(bool isUsed)
		{
			this.IsUsed = isUsed;
		}
	}
}
