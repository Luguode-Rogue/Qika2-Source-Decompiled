using System;

namespace TaleWorlds.MountAndBlade.Missions.Objectives
{
	// Token: 0x020003EB RID: 1003
	public abstract class MissionObjectiveTarget<T> : MissionObjectiveTarget
	{
		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600377E RID: 14206 RVA: 0x000E5EC4 File Offset: 0x000E40C4
		public T Target { get; }

		// Token: 0x0600377F RID: 14207 RVA: 0x000E5ECC File Offset: 0x000E40CC
		public MissionObjectiveTarget(T target)
		{
			this.Target = target;
		}
	}
}
