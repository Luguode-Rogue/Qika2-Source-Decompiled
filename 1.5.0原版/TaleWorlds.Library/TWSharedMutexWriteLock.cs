using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200009E RID: 158
	public struct TWSharedMutexWriteLock : IDisposable
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x0001398C File Offset: 0x00011B8C
		public TWSharedMutexWriteLock(TWSharedMutex mtx)
		{
			mtx.EnterWriteLock();
			this._mtx = mtx;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001399B File Offset: 0x00011B9B
		public void Dispose()
		{
			this._mtx.ExitWriteLock();
		}

		// Token: 0x040001B7 RID: 439
		private readonly TWSharedMutex _mtx;
	}
}
