using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200002D RID: 45
	internal sealed class ThreadedClientSessionConnectTask : ThreadedClientSessionTask
	{
		// Token: 0x06000111 RID: 273 RVA: 0x00003B77 File Offset: 0x00001D77
		public ThreadedClientSessionConnectTask(IClientSession session) : base(session)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00003B80 File Offset: 0x00001D80
		public override void BeginJob()
		{
			base.Session.Connect();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00003B8D File Offset: 0x00001D8D
		public override void DoMainThreadJob()
		{
			base.Finished = true;
		}
	}
}
