using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000030 RID: 48
	internal sealed class ThreadedClientSessionMessageTask : ThreadedClientSessionTask
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00003C9D File Offset: 0x00001E9D
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00003CA5 File Offset: 0x00001EA5
		public Message Message { get; private set; }

		// Token: 0x06000120 RID: 288 RVA: 0x00003CAE File Offset: 0x00001EAE
		public ThreadedClientSessionMessageTask(IClientSession session, Message message) : base(session)
		{
			this.Message = message;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00003CBE File Offset: 0x00001EBE
		public override void BeginJob()
		{
			base.Session.SendMessage(this.Message);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00003CD1 File Offset: 0x00001ED1
		public override void DoMainThreadJob()
		{
			base.Finished = true;
		}
	}
}
