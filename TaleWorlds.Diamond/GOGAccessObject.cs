using System;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class GOGAccessObject : AccessObject
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002952 File Offset: 0x00000B52
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000295A File Offset: 0x00000B5A
		[JsonProperty]
		public ulong GogId { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002963 File Offset: 0x00000B63
		// (set) Token: 0x0600003E RID: 62 RVA: 0x0000296B File Offset: 0x00000B6B
		[JsonProperty]
		public ulong OldId { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002974 File Offset: 0x00000B74
		// (set) Token: 0x06000040 RID: 64 RVA: 0x0000297C File Offset: 0x00000B7C
		[JsonProperty]
		public string UserName { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002985 File Offset: 0x00000B85
		// (set) Token: 0x06000042 RID: 66 RVA: 0x0000298D File Offset: 0x00000B8D
		[JsonProperty]
		public string Ticket { get; set; }

		// Token: 0x06000043 RID: 67 RVA: 0x00002996 File Offset: 0x00000B96
		public GOGAccessObject()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000299E File Offset: 0x00000B9E
		public GOGAccessObject(string userName, ulong gogId, ulong oldId, string ticket)
		{
			base.Type = "GOG";
			this.UserName = userName;
			this.GogId = gogId;
			this.Ticket = ticket;
			this.OldId = oldId;
		}
	}
}
