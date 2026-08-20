using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x0200003D RID: 61
	[DataContract]
	[Serializable]
	public class RestObjectRequestMessage : RestRequestMessage
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00005307 File Offset: 0x00003507
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000530F File Offset: 0x0000350F
		[DataMember]
		public MessageType MessageType { get; private set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00005318 File Offset: 0x00003518
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00005320 File Offset: 0x00003520
		[DataMember]
		public SessionCredentials SessionCredentials { get; private set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00005329 File Offset: 0x00003529
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00005331 File Offset: 0x00003531
		[DataMember]
		public Message Message { get; private set; }

		// Token: 0x0600018F RID: 399 RVA: 0x0000533A File Offset: 0x0000353A
		public RestObjectRequestMessage()
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00005342 File Offset: 0x00003542
		public RestObjectRequestMessage(SessionCredentials sessionCredentials, Message message, MessageType messageType)
		{
			this.Message = message;
			this.MessageType = messageType;
			this.SessionCredentials = sessionCredentials;
		}
	}
}
