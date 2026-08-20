using System;
using System.Collections.Generic;

namespace TaleWorlds.Engine
{
	// Token: 0x02000053 RID: 83
	public class JobManager
	{
		// Token: 0x060008A4 RID: 2212 RVA: 0x00006D38 File Offset: 0x00004F38
		public JobManager()
		{
			this._jobs = new List<Job>();
			this._locker = new object();
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00006D58 File Offset: 0x00004F58
		public void AddJob(Job job)
		{
			object locker = this._locker;
			lock (locker)
			{
				this._jobs.Add(job);
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00006DA0 File Offset: 0x00004FA0
		internal void OnTick(float dt)
		{
			object locker = this._locker;
			lock (locker)
			{
				for (int i = 0; i < this._jobs.Count; i++)
				{
					Job job = this._jobs[i];
					job.DoJob(dt);
					if (job.Finished)
					{
						this._jobs.RemoveAt(i);
						i--;
					}
				}
			}
		}

		// Token: 0x040000B6 RID: 182
		private List<Job> _jobs;

		// Token: 0x040000B7 RID: 183
		private object _locker;
	}
}
