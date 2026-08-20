using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000038 RID: 56
	[DataContract]
	[Serializable]
	public class AliveMessage : RestRequestMessage
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00003F26 File Offset: 0x00002126
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00003F2E File Offset: 0x0000212E
		[DataMember]
		public SessionCredentials SessionCredentials { get; private set; }

		// Token: 0x06000141 RID: 321 RVA: 0x00003F37 File Offset: 0x00002137
		public AliveMessage()
		{
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00003F3F File Offset: 0x0000213F
		[JsonConstructor]
		public AliveMessage(SessionCredentials sessionCredentials)
		{
			this.SessionCredentials = sessionCredentials;
		}
	}
}
