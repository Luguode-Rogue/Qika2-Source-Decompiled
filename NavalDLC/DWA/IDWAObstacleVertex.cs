using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000157 RID: 343
	public interface IDWAObstacleVertex
	{
		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060016AD RID: 5805
		int Id { get; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060016AE RID: 5806
		Vec2 Point { get; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060016AF RID: 5807
		float PointZ { get; }
	}
}
