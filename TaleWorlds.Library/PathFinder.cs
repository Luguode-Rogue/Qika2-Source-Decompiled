using System;
using System.Collections.Generic;

namespace TaleWorlds.Library
{
	// Token: 0x0200007A RID: 122
	public abstract class PathFinder
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		public PathFinder()
		{
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000F700 File Offset: 0x0000D900
		public virtual void Destroy()
		{
		}

		// Token: 0x0600045B RID: 1115
		public abstract void Initialize(Vec3 bbSize);

		// Token: 0x0600045C RID: 1116
		public abstract bool FindPath(Vec3 wSource, Vec3 wDestination, List<Vec3> path, float craftWidth = 5f);

		// Token: 0x04000159 RID: 345
		public static float BuildingCost = 5000f;

		// Token: 0x0400015A RID: 346
		public static float WaterCost = 400f;

		// Token: 0x0400015B RID: 347
		public static float ShallowWaterCost = 100f;
	}
}
