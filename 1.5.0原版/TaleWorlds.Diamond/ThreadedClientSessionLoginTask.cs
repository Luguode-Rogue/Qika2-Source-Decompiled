using System;
using System.Threading.Tasks;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200002F RID: 47
	internal sealed class ThreadedClientSessionLoginTask : ThreadedClientSessionTask
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00003BB5 File Offset: 0x00001DB5
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00003BBD File Offset: 0x00001DBD
		public LoginResult LoginResult { get; private set; }

		// Token: 0x06000119 RID: 281 RVA: 0x00003BC6 File Offset: 0x00001DC6
		public ThreadedClientSessionLoginTask(IClientSession session, LoginMessage message) : base(session)
		{
			this._message = message;
			this._taskCompletionSource = new TaskCompletionSource<bool>();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00003BE1 File Offset: 0x00001DE1
		public override void BeginJob()
		{
			this._task = this.Login();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00003BF0 File Offset: 0x00001DF0
		private async Task Login()
		{
			LoginResult loginResult = await base.Session.Login(this._message);
			this.LoginResult = loginResult;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00003C35 File Offset: 0x00001E35
		public override void DoMainThreadJob()
		{
			if (this._task.IsCompleted)
			{
				this._taskCompletionSource.SetResult(true);
				base.Finished = true;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00003C58 File Offset: 0x00001E58
		public async Task Wait()
		{
			await this._taskCompletionSource.Task;
		}

		// Token: 0x04000059 RID: 89
		private TaskCompletionSource<bool> _taskCompletionSource;

		// Token: 0x0400005A RID: 90
		private LoginMessage _message;

		// Token: 0x0400005C RID: 92
		private Task _task;
	}
}
