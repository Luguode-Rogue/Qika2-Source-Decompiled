using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000054 RID: 84
	public class Job
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00006E1C File Offset: 0x0000501C
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00006E24 File Offset: 0x00005024
		public bool Finished { get; protected set; }

		// Token: 0x060008A9 RID: 2217 RVA: 0x00006E2D File Offset: 0x0000502D
		public virtual void DoJob(float dt)
		{
		}
	}
}
