using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x0200003F RID: 63
	[DataContract]
	[Serializable]
	public abstract class RestRequestMessage : RestData
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000535F File Offset: 0x0000355F
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00005367 File Offset: 0x00003567
		[DataMember]
		public byte[] UserCertificate { get; set; }
	}
}
