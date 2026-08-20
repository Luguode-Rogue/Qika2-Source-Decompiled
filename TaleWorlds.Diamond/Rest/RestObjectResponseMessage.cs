using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000036 RID: 54
	[DataContract]
	[Serializable]
	public class RestObjectResponseMessage : RestResponseMessage
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00003EFF File Offset: 0x000020FF
		public override Message GetMessage()
		{
			return this._message;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00003F07 File Offset: 0x00002107
		public RestObjectResponseMessage()
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00003F0F File Offset: 0x0000210F
		public RestObjectResponseMessage(Message message)
		{
			this._message = message;
		}

		// Token: 0x04000064 RID: 100
		[DataMember]
		private Message _message;
	}
}
