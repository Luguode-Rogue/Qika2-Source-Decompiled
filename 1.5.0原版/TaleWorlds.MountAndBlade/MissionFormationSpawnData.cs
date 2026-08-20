using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200028C RID: 652
	public struct MissionFormationSpawnData
	{
		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x0008463E File Offset: 0x0008283E
		public int NumTroops
		{
			get
			{
				return this.FootTroopCount + this.MountedTroopCount;
			}
		}

		// Token: 0x04000E11 RID: 3601
		public int FootTroopCount;

		// Token: 0x04000E12 RID: 3602
		public int MountedTroopCount;
	}
}
