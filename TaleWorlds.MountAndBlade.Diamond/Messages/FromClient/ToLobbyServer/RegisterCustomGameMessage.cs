using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000BA RID: 186
	[MessageDescription("Client", "LobbyServer", true)]
	[Serializable]
	public class RegisterCustomGameMessage : Message
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000344 RID: 836 RVA: 0x000043B1 File Offset: 0x000025B1
		// (set) Token: 0x06000345 RID: 837 RVA: 0x000043B9 File Offset: 0x000025B9
		[JsonProperty]
		public string GameModule { get; private set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000346 RID: 838 RVA: 0x000043C2 File Offset: 0x000025C2
		// (set) Token: 0x06000347 RID: 839 RVA: 0x000043CA File Offset: 0x000025CA
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000348 RID: 840 RVA: 0x000043D3 File Offset: 0x000025D3
		// (set) Token: 0x06000349 RID: 841 RVA: 0x000043DB File Offset: 0x000025DB
		[JsonProperty]
		public string ServerName { get; private set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600034A RID: 842 RVA: 0x000043E4 File Offset: 0x000025E4
		// (set) Token: 0x0600034B RID: 843 RVA: 0x000043EC File Offset: 0x000025EC
		[JsonProperty]
		public int MaxPlayerCount { get; private set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600034C RID: 844 RVA: 0x000043F5 File Offset: 0x000025F5
		// (set) Token: 0x0600034D RID: 845 RVA: 0x000043FD File Offset: 0x000025FD
		[JsonProperty]
		public string Map { get; private set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00004406 File Offset: 0x00002606
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000440E File Offset: 0x0000260E
		[JsonProperty]
		public string UniqueMapId { get; private set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00004417 File Offset: 0x00002617
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000441F File Offset: 0x0000261F
		[JsonProperty]
		public int Port { get; private set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00004428 File Offset: 0x00002628
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00004430 File Offset: 0x00002630
		[JsonProperty]
		public string GamePassword { get; private set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00004439 File Offset: 0x00002639
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00004441 File Offset: 0x00002641
		[JsonProperty]
		public string AdminPassword { get; private set; }

		// Token: 0x06000356 RID: 854 RVA: 0x0000444A File Offset: 0x0000264A
		public RegisterCustomGameMessage()
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00004454 File Offset: 0x00002654
		public RegisterCustomGameMessage(string gameModule, string gameType, string serverName, int maxPlayerCount, string map, string uniqueMapId, string gamePassword, string adminPassword, int port)
		{
			this.GameModule = gameModule;
			this.GameType = gameType;
			this.ServerName = serverName;
			this.MaxPlayerCount = maxPlayerCount;
			this.Map = map;
			this.UniqueMapId = uniqueMapId;
			this.GamePassword = gamePassword;
			this.AdminPassword = adminPassword;
			this.Port = port;
		}
	}
}
