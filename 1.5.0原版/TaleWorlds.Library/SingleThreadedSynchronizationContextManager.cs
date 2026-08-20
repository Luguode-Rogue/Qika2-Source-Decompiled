using System;
using System.Threading;

namespace TaleWorlds.Library
{
	// Token: 0x0200008F RID: 143
	public static class SingleThreadedSynchronizationContextManager
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x00012620 File Offset: 0x00010820
		public static void Initialize()
		{
			if (SingleThreadedSynchronizationContextManager._synchronizationContext == null)
			{
				SingleThreadedSynchronizationContextManager._synchronizationContext = new SingleThreadedSynchronizationContext();
				SynchronizationContext.SetSynchronizationContext(SingleThreadedSynchronizationContextManager._synchronizationContext);
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001263D File Offset: 0x0001083D
		public static void Tick()
		{
			SingleThreadedSynchronizationContextManager._synchronizationContext.Tick();
		}

		// Token: 0x04000197 RID: 407
		private static SingleThreadedSynchronizationContext _synchronizationContext;
	}
}
