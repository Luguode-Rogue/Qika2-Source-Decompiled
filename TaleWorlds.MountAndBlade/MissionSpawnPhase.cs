using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200028B RID: 651
	public class MissionSpawnPhase
	{
		// Token: 0x0600246E RID: 9326 RVA: 0x00084621 File Offset: 0x00082821
		public void OnInitialTroopsSpawned()
		{
			this.InitialSpawnedNumber = this.InitialSpawnNumber;
			this.InitialSpawnNumber = 0;
		}

		// Token: 0x04000E0C RID: 3596
		public int TotalSpawnNumber;

		// Token: 0x04000E0D RID: 3597
		public int InitialSpawnedNumber;

		// Token: 0x04000E0E RID: 3598
		public int InitialSpawnNumber;

		// Token: 0x04000E0F RID: 3599
		public int RemainingSpawnNumber;

		// Token: 0x04000E10 RID: 3600
		public int NumberActiveTroops;
	}
}
