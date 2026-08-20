using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000C7 RID: 199
	public static class ShipPhysicsInitializer
	{
		// Token: 0x06000F17 RID: 3863 RVA: 0x000757D4 File Offset: 0x000739D4
		public static Vec3 GetDefaultInertia(float mass, in Vec3 draftVolume)
		{
			float x = 0.08333f * mass * (draftVolume.y * draftVolume.y + draftVolume.z * draftVolume.z);
			float y = 0.08333f * mass * (draftVolume.x * draftVolume.x + draftVolume.z * draftVolume.z);
			float z = 0.08333f * mass * (draftVolume.x * draftVolume.x + draftVolume.y * draftVolume.y);
			return new Vec3(x, y, z, -1f);
		}
	}
}
