using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x020000A1 RID: 161
	public static class EngineExtensions
	{
		// Token: 0x06000F2C RID: 3884 RVA: 0x00011F89 File Offset: 0x00010189
		public static WorldPosition ToWorldPosition(this Vec3 vec3, Scene scene)
		{
			return new WorldPosition(scene, UIntPtr.Zero, vec3, false);
		}
	}
}
