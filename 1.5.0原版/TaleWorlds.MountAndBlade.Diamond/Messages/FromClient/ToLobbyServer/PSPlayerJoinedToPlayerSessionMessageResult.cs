using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000CF RID: 207
	[Serializable]
	public class PSPlayerJoinedToPlayerSessionMessageResult : FunctionResult
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003BA RID: 954 RVA: 0x000048AE File Offset: 0x00002AAE
		// (set) Token: 0x060003BB RID: 955 RVA: 0x000048B6 File Offset: 0x00002AB6
		[JsonProperty]
		public bool Successful { get; private set; }

		// Token: 0x060003BC RID: 956 RVA: 0x000048BF File Offset: 0x00002ABF
		public PSPlayerJoinedToPlayerSessionMessageResult()
		{
		}

		// Token: 0x060003BD RID: 957 RVA: 0x000048C7 File Offset: 0x00002AC7
		public PSPlayerJoinedToPlayerSessionMessageResult(bool successful)
		{
			this.Successful = successful;
		}
	}
}
