using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200002C RID: 44
	internal abstract class ThreadedClientSessionTask
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00003B46 File Offset: 0x00001D46
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00003B4E File Offset: 0x00001D4E
		public IClientSession Session { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00003B57 File Offset: 0x00001D57
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00003B5F File Offset: 0x00001D5F
		public bool Finished { get; protected set; }

		// Token: 0x0600010E RID: 270 RVA: 0x00003B68 File Offset: 0x00001D68
		protected ThreadedClientSessionTask(IClientSession session)
		{
			this.Session = session;
		}

		// Token: 0x0600010F RID: 271
		public abstract void BeginJob();

		// Token: 0x06000110 RID: 272
		public abstract void DoMainThreadJob();
	}
}
