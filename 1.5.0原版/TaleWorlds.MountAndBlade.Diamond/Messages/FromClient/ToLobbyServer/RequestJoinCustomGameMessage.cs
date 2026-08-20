using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;

namespace Messages.FromClient.ToLobbyServer
{
	// Token: 0x020000C1 RID: 193
	[MessageDescription("Client", "LobbyServer", false)]
	[Serializable]
	public class RequestJoinCustomGameMessage : Message
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000375 RID: 885 RVA: 0x000045DE File Offset: 0x000027DE
		// (set) Token: 0x06000376 RID: 886 RVA: 0x000045E6 File Offset: 0x000027E6
		[JsonProperty]
		public CustomBattleId CustomBattleId { get; private set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000377 RID: 887 RVA: 0x000045EF File Offset: 0x000027EF
		// (set) Token: 0x06000378 RID: 888 RVA: 0x000045F7 File Offset: 0x000027F7
		[JsonProperty]
		public string Password { get; private set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00004600 File Offset: 0x00002800
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00004608 File Offset: 0x00002808
		[JsonProperty]
		public bool IsJoinAsAdminOnly { get; private set; }

		// Token: 0x0600037B RID: 891 RVA: 0x00004611 File Offset: 0x00002811
		public RequestJoinCustomGameMessage()
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00004619 File Offset: 0x00002819
		public RequestJoinCustomGameMessage(CustomBattleId customBattleId, string password = "", bool isJoinAsAdminOnly = false)
		{
			this.CustomBattleId = customBattleId;
			this.Password = password;
			this.IsJoinAsAdminOnly = isJoinAsAdminOnly;
		}
	}
}
