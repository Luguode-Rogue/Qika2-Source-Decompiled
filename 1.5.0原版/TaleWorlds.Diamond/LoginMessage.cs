using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000019 RID: 25
	[DataContract]
	[Serializable]
	public abstract class LoginMessage : Message
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002A9C File Offset: 0x00000C9C
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00002AA4 File Offset: 0x00000CA4
		[DataMember]
		public PeerId PeerId { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002AAD File Offset: 0x00000CAD
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00002AB5 File Offset: 0x00000CB5
		[JsonProperty]
		public AccessObject AccessObject { get; private set; }

		// Token: 0x0600008B RID: 139 RVA: 0x00002ABE File Offset: 0x00000CBE
		public LoginMessage()
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002AC6 File Offset: 0x00000CC6
		protected LoginMessage(PeerId peerId, AccessObject accessObject)
		{
			this.PeerId = peerId;
			this.AccessObject = accessObject;
		}
	}
}
