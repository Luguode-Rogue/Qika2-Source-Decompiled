using System;

namespace TaleWorlds.MountAndBlade.Missions.Objectives
{
	// Token: 0x020003E9 RID: 1001
	public struct MissionObjectiveProgressInfo
	{
		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06003779 RID: 14201 RVA: 0x000E5EB1 File Offset: 0x000E40B1
		public bool HasProgress
		{
			get
			{
				return this.RequiredProgressAmount > 0;
			}
		}

		// Token: 0x040017DD RID: 6109
		public int RequiredProgressAmount;

		// Token: 0x040017DE RID: 6110
		public int CurrentProgressAmount;
	}
}
