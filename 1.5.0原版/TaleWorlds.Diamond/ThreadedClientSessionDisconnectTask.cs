using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200002E RID: 46
	internal sealed class ThreadedClientSessionDisconnectTask : ThreadedClientSessionTask
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00003B96 File Offset: 0x00001D96
		public ThreadedClientSessionDisconnectTask(IClientSession session) : base(session)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00003B9F File Offset: 0x00001D9F
		public override void BeginJob()
		{
			base.Session.Disconnect();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00003BAC File Offset: 0x00001DAC
		public override void DoMainThreadJob()
		{
			base.Finished = true;
		}
	}
}
