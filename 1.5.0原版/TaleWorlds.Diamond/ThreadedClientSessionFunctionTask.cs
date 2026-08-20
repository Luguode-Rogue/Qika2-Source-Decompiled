using System;
using System.Threading.Tasks;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000031 RID: 49
	internal sealed class ThreadedClientSessionFunctionTask : ThreadedClientSessionTask
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00003CDA File Offset: 0x00001EDA
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00003CE2 File Offset: 0x00001EE2
		public CallResult CallResult { get; private set; }

		// Token: 0x06000125 RID: 293 RVA: 0x00003CEB File Offset: 0x00001EEB
		public ThreadedClientSessionFunctionTask(IClientSession session, Message message) : base(session)
		{
			this._message = message;
			this._taskCompletionSource = new TaskCompletionSource<bool>();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00003D06 File Offset: 0x00001F06
		public override void BeginJob()
		{
			this._task = this.CallFunction();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00003D14 File Offset: 0x00001F14
		private async Task CallFunction()
		{
			CallResult callResult = await base.Session.CallFunction<FunctionResult>(this._message);
			this.CallResult = callResult;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00003D59 File Offset: 0x00001F59
		public override void DoMainThreadJob()
		{
			if (this._task.IsCompleted)
			{
				this._taskCompletionSource.SetResult(true);
				base.Finished = true;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00003D7C File Offset: 0x00001F7C
		public async Task Wait()
		{
			await this._taskCompletionSource.Task;
		}

		// Token: 0x0400005E RID: 94
		private TaskCompletionSource<bool> _taskCompletionSource;

		// Token: 0x0400005F RID: 95
		private Message _message;

		// Token: 0x04000061 RID: 97
		private Task _task;
	}
}
