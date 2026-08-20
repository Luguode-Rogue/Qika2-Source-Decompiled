using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000332 RID: 818
	[Obsolete]
	public class DestructedPrefabInfoMissionObject : MissionObject
	{
		// Token: 0x04001257 RID: 4695
		public string DestructedPrefabName;

		// Token: 0x04001258 RID: 4696
		public Vec3 Translate = new Vec3(0f, 0f, 0f, -1f);

		// Token: 0x04001259 RID: 4697
		public Vec3 Rotation = new Vec3(0f, 0f, 0f, -1f);

		// Token: 0x0400125A RID: 4698
		public Vec3 Scale = new Vec3(1f, 1f, 1f, -1f);
	}
}
