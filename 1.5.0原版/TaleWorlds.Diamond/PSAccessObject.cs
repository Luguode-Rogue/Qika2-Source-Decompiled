using System;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class PSAccessObject : AccessObject
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000336B File Offset: 0x0000156B
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00003373 File Offset: 0x00001573
		[JsonProperty]
		public int IssuerId { get; private set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000337C File Offset: 0x0000157C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00003384 File Offset: 0x00001584
		[JsonProperty]
		public string AuthCode { get; private set; }

		// Token: 0x060000CD RID: 205 RVA: 0x0000338D File Offset: 0x0000158D
		public PSAccessObject()
		{
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003395 File Offset: 0x00001595
		public PSAccessObject(int issuerId, string authCode)
		{
			base.Type = "PS";
			this.IssuerId = issuerId;
			this.AuthCode = authCode;
		}
	}
}
