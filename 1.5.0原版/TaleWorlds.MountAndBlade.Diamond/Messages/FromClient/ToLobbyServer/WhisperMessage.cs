using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000CC RID: 204
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class WhisperMessage : Message
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0000483E File Offset: 0x00002A3E
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00004846 File Offset: 0x00002A46
		[JsonProperty]
		public string TargetPlayerName { get; private set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000484F File Offset: 0x00002A4F
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00004857 File Offset: 0x00002A57
		[JsonProperty]
		public string Message { get; private set; }

		// Token: 0x060003B3 RID: 947 RVA: 0x00004860 File Offset: 0x00002A60
		public WhisperMessage()
		{
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00004868 File Offset: 0x00002A68
		public WhisperMessage(string targetPlayerName, string message)
		{
			this.TargetPlayerName = targetPlayerName;
			this.Message = message;
		}
	}
}
