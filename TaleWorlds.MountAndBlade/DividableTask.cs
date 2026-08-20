using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200013B RID: 315
	public class DividableTask
	{
		// Token: 0x06000F2E RID: 3886 RVA: 0x00028FD2 File Offset: 0x000271D2
		public DividableTask(DividableTask continueToTask = null)
		{
			this._continueToTask = continueToTask;
			this.ResetTaskStatus();
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00028FE7 File Offset: 0x000271E7
		public void ResetTaskStatus()
		{
			this._isMainTaskFinished = false;
			this._isTaskCompletelyFinished = false;
			this._lastActionCalled = false;
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00028FFE File Offset: 0x000271FE
		public void SetTaskFinished(bool callLastAction = false)
		{
			if (callLastAction)
			{
				Action lastAction = this._lastAction;
				if (lastAction != null)
				{
					lastAction();
				}
				this._lastActionCalled = true;
			}
			this._isTaskCompletelyFinished = true;
			this._isMainTaskFinished = true;
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0002902C File Offset: 0x0002722C
		public bool Update()
		{
			if (!this._isTaskCompletelyFinished)
			{
				if (!this._isMainTaskFinished && this.UpdateExtra())
				{
					this._isMainTaskFinished = true;
				}
				if (this._isMainTaskFinished)
				{
					DividableTask continueToTask = this._continueToTask;
					this._isTaskCompletelyFinished = (continueToTask == null || continueToTask.Update());
				}
			}
			if (this._isTaskCompletelyFinished && !this._lastActionCalled)
			{
				Action lastAction = this._lastAction;
				if (lastAction != null)
				{
					lastAction();
				}
				this._lastActionCalled = true;
			}
			return this._isTaskCompletelyFinished;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x000290A6 File Offset: 0x000272A6
		public void SetLastAction(Action action)
		{
			this._lastAction = action;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x000290AF File Offset: 0x000272AF
		protected virtual bool UpdateExtra()
		{
			return true;
		}

		// Token: 0x040003BC RID: 956
		private bool _isTaskCompletelyFinished;

		// Token: 0x040003BD RID: 957
		private bool _isMainTaskFinished;

		// Token: 0x040003BE RID: 958
		private bool _lastActionCalled;

		// Token: 0x040003BF RID: 959
		private DividableTask _continueToTask;

		// Token: 0x040003C0 RID: 960
		private Action _lastAction;
	}
}
