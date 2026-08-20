using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200002B RID: 43
	public class ThreadedClientSession : IClientSession
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000ED RID: 237 RVA: 0x00003598 File Offset: 0x00001798
		// (remove) Token: 0x060000EE RID: 238 RVA: 0x000035D0 File Offset: 0x000017D0
		public event MessageHandledDelegate MessageReceived;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000EF RID: 239 RVA: 0x00003608 File Offset: 0x00001808
		// (remove) Token: 0x060000F0 RID: 240 RVA: 0x00003640 File Offset: 0x00001840
		public event ConnectedDelegate Connected;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000F1 RID: 241 RVA: 0x00003678 File Offset: 0x00001878
		// (remove) Token: 0x060000F2 RID: 242 RVA: 0x000036B0 File Offset: 0x000018B0
		public event DisconnectedDelegate Disconnected;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000F3 RID: 243 RVA: 0x000036E8 File Offset: 0x000018E8
		// (remove) Token: 0x060000F4 RID: 244 RVA: 0x00003720 File Offset: 0x00001920
		public event OnCantConnectDelegate ConnectionFailed;

		// Token: 0x17000035 RID: 53
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00003755 File Offset: 0x00001955
		public int AliveCheckInterval
		{
			set
			{
				this._session.AliveCheckInterval = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00003763 File Offset: 0x00001963
		public int MaxConsecutiveFailuresBeforeDisconnect
		{
			set
			{
				this._session.MaxConsecutiveFailuresBeforeDisconnect = value;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003774 File Offset: 0x00001974
		public ThreadedClientSession(IClientSession session, int threadSleepTime)
		{
			this._session = session;
			this._session.Connected += this.SessionConnected;
			this._session.Disconnected += this.SessionDisconnected;
			this._session.ConnectionFailed += this.SessionConnectionFailed;
			this._session.MessageReceived += this.SessionMessageReceived;
			this._task = null;
			this._taskBegunJob = false;
			this._threadSleepTime = threadSleepTime;
			this.RefreshTask(null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000381E File Offset: 0x00001A1E
		private void SessionConnected()
		{
			this._eventQueue.Enqueue(delegate
			{
				ConnectedDelegate connected = this.Connected;
				if (connected == null)
				{
					return;
				}
				connected();
			});
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00003837 File Offset: 0x00001A37
		private void SessionDisconnected()
		{
			this._eventQueue.Enqueue(delegate
			{
				DisconnectedDelegate disconnected = this.Disconnected;
				if (disconnected == null)
				{
					return;
				}
				disconnected();
			});
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00003850 File Offset: 0x00001A50
		private void SessionConnectionFailed()
		{
			this._eventQueue.Enqueue(delegate
			{
				OnCantConnectDelegate connectionFailed = this.ConnectionFailed;
				if (connectionFailed == null)
				{
					return;
				}
				connectionFailed();
			});
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000386C File Offset: 0x00001A6C
		private void SessionMessageReceived(Message message)
		{
			this._eventQueue.Enqueue(delegate
			{
				MessageHandledDelegate messageReceived = this.MessageReceived;
				if (messageReceived == null)
				{
					return;
				}
				messageReceived(message);
			});
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000038A4 File Offset: 0x00001AA4
		private void RefreshTask(Task previousTask)
		{
			if (previousTask == null || previousTask.IsCompleted)
			{
				Task.Run(async delegate()
				{
					this.ThreadMain();
					await Task.Delay(this._threadSleepTime);
				}).ContinueWith(delegate(Task t)
				{
					this.RefreshTask(t);
				}, TaskContinuationOptions.ExecuteSynchronously);
				return;
			}
			if (previousTask.IsFaulted)
			{
				throw new Exception("ThreadedClientSession.ThreadMain Task is faulted", previousTask.Exception);
			}
			throw new Exception("RefreshTask is called before task is completed");
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00003908 File Offset: 0x00001B08
		private void ThreadMain()
		{
			this._session.Tick();
			if (!this._taskBegunJob && this._tasks.TryDequeue(out this._task))
			{
				this._task.BeginJob();
				this._taskBegunJob = true;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003948 File Offset: 0x00001B48
		void IClientSession.Connect()
		{
			ThreadedClientSessionConnectTask item = new ThreadedClientSessionConnectTask(this._session);
			this._tasks.Enqueue(item);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00003970 File Offset: 0x00001B70
		void IClientSession.Disconnect()
		{
			ThreadedClientSessionDisconnectTask item = new ThreadedClientSessionDisconnectTask(this._session);
			this._tasks.Enqueue(item);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00003998 File Offset: 0x00001B98
		void IClientSession.Tick()
		{
			if (this._taskBegunJob)
			{
				this._task.DoMainThreadJob();
				if (this._task.Finished)
				{
					this._task = null;
					this._taskBegunJob = false;
				}
			}
			Action action;
			while (this._eventQueue.TryDequeue(out action))
			{
				action();
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000039F0 File Offset: 0x00001BF0
		async Task<LoginResult> IClientSession.Login(LoginMessage message)
		{
			ThreadedClientSessionLoginTask task = new ThreadedClientSessionLoginTask(this._session, message);
			this._tasks.Enqueue(task);
			await task.Wait();
			return task.LoginResult;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00003A40 File Offset: 0x00001C40
		void IClientSession.SendMessage(Message message)
		{
			ThreadedClientSessionMessageTask item = new ThreadedClientSessionMessageTask(this._session, message);
			this._tasks.Enqueue(item);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00003A68 File Offset: 0x00001C68
		async Task<CallResult> IClientSession.CallFunction<TReturn>(Message message)
		{
			ThreadedClientSessionFunctionTask task = new ThreadedClientSessionFunctionTask(this._session, message);
			this._tasks.Enqueue(task);
			await task.Wait();
			return task.CallResult;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00003AB5 File Offset: 0x00001CB5
		Task<bool> IClientSession.CheckConnection()
		{
			return this._session.CheckConnection();
		}

		// Token: 0x0400004D RID: 77
		private IClientSession _session;

		// Token: 0x0400004E RID: 78
		private ThreadedClientSessionTask _task;

		// Token: 0x0400004F RID: 79
		private volatile bool _taskBegunJob;

		// Token: 0x04000050 RID: 80
		private readonly int _threadSleepTime;

		// Token: 0x04000055 RID: 85
		private ConcurrentQueue<Action> _eventQueue = new ConcurrentQueue<Action>();

		// Token: 0x04000056 RID: 86
		private ConcurrentQueue<ThreadedClientSessionTask> _tasks = new ConcurrentQueue<ThreadedClientSessionTask>();
	}
}
