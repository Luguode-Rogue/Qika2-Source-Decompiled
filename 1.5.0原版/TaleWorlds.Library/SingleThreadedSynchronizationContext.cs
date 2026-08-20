using System;
using System.Collections.Generic;
using System.Threading;

namespace TaleWorlds.Library
{
	// Token: 0x0200008E RID: 142
	public sealed class SingleThreadedSynchronizationContext : SynchronizationContext
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x00012456 File Offset: 0x00010656
		public SingleThreadedSynchronizationContext()
		{
			this._worksLock = new object();
			this._futureWorks = new List<SingleThreadedSynchronizationContext.WorkRequest>(100);
			this._currentWorks = new List<SingleThreadedSynchronizationContext.WorkRequest>(100);
			this._mainThreadId = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00012494 File Offset: 0x00010694
		public override void Send(SendOrPostCallback callback, object state)
		{
			if (this._mainThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				callback.DynamicInvokeWithLog(new object[]
				{
					state
				});
				return;
			}
			using (ManualResetEvent manualResetEvent = new ManualResetEvent(false))
			{
				object worksLock = this._worksLock;
				lock (worksLock)
				{
					this._futureWorks.Add(new SingleThreadedSynchronizationContext.WorkRequest(callback, state, manualResetEvent));
				}
				manualResetEvent.WaitOne();
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001252C File Offset: 0x0001072C
		public override void Post(SendOrPostCallback callback, object state)
		{
			SingleThreadedSynchronizationContext.WorkRequest item = new SingleThreadedSynchronizationContext.WorkRequest(callback, state, null);
			object worksLock = this._worksLock;
			lock (worksLock)
			{
				this._futureWorks.Add(item);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001257C File Offset: 0x0001077C
		public void Tick()
		{
			object worksLock = this._worksLock;
			lock (worksLock)
			{
				List<SingleThreadedSynchronizationContext.WorkRequest> currentWorks = this._currentWorks;
				this._currentWorks = this._futureWorks;
				this._futureWorks = currentWorks;
			}
			foreach (SingleThreadedSynchronizationContext.WorkRequest workRequest in this._currentWorks)
			{
				workRequest.Invoke();
			}
			this._currentWorks.Clear();
		}

		// Token: 0x04000193 RID: 403
		private List<SingleThreadedSynchronizationContext.WorkRequest> _futureWorks;

		// Token: 0x04000194 RID: 404
		private List<SingleThreadedSynchronizationContext.WorkRequest> _currentWorks;

		// Token: 0x04000195 RID: 405
		private readonly object _worksLock;

		// Token: 0x04000196 RID: 406
		private readonly int _mainThreadId;

		// Token: 0x020000E4 RID: 228
		private struct WorkRequest
		{
			// Token: 0x060007A6 RID: 1958 RVA: 0x00019433 File Offset: 0x00017633
			public WorkRequest(SendOrPostCallback callback, object state, ManualResetEvent waitHandle = null)
			{
				this._callback = callback;
				this._state = state;
				this._waitHandle = waitHandle;
			}

			// Token: 0x060007A7 RID: 1959 RVA: 0x0001944A File Offset: 0x0001764A
			public void Invoke()
			{
				this._callback.DynamicInvoke(new object[]
				{
					this._state
				});
				ManualResetEvent waitHandle = this._waitHandle;
				if (waitHandle == null)
				{
					return;
				}
				waitHandle.Set();
			}

			// Token: 0x040002F3 RID: 755
			private readonly SendOrPostCallback _callback;

			// Token: 0x040002F4 RID: 756
			private readonly object _state;

			// Token: 0x040002F5 RID: 757
			private readonly ManualResetEvent _waitHandle;
		}
	}
}
