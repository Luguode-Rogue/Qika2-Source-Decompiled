using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000027 RID: 39
	[DataContract]
	[Serializable]
	public sealed class SessionCredentials
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000033B6 File Offset: 0x000015B6
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000033BE File Offset: 0x000015BE
		[DataMember]
		public PeerId PeerId { get; private set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000033C7 File Offset: 0x000015C7
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000033CF File Offset: 0x000015CF
		[DataMember]
		public SessionKey SessionKey { get; private set; }

		// Token: 0x060000D3 RID: 211 RVA: 0x000033D8 File Offset: 0x000015D8
		[JsonConstructor]
		public SessionCredentials(PeerId peerId, SessionKey sessionKey)
		{
			this.PeerId = peerId;
			this.SessionKey = sessionKey;
		}
	}
}
