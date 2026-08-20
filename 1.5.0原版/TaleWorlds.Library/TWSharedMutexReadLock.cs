using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200009D RID: 157
	public struct TWSharedMutexReadLock : IDisposable
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x00013970 File Offset: 0x00011B70
		public TWSharedMutexReadLock(TWSharedMutex mtx)
		{
			mtx.EnterReadLock();
			this._mtx = mtx;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001397F File Offset: 0x00011B7F
		public void Dispose()
		{
			this._mtx.ExitReadLock();
		}

		// Token: 0x040001B6 RID: 438
		private readonly TWSharedMutex _mtx;
	}
}
