using System;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000029 RID: 41
	[Serializable]
	public class SteamAccessObject : AccessObject
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000034E9 File Offset: 0x000016E9
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000034F1 File Offset: 0x000016F1
		[JsonProperty]
		public string UserName { get; private set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000034FA File Offset: 0x000016FA
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00003502 File Offset: 0x00001702
		[JsonProperty]
		public string ExternalAccessToken { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000350B File Offset: 0x0000170B
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00003513 File Offset: 0x00001713
		[JsonProperty]
		public int AppId { get; private set; }

		// Token: 0x060000E5 RID: 229 RVA: 0x0000351C File Offset: 0x0000171C
		public SteamAccessObject()
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003524 File Offset: 0x00001724
		public SteamAccessObject(string userName, string externalAccessToken, int appId)
		{
			base.Type = "Steam";
			this.UserName = userName;
			this.ExternalAccessToken = externalAccessToken;
			this.AppId = appId;
		}
	}
}
