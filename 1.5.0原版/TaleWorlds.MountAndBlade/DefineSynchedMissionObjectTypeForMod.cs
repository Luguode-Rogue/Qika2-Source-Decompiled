using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F2 RID: 754
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public sealed class DefineSynchedMissionObjectTypeForMod : Attribute
	{
		// Token: 0x06002B4B RID: 11083 RVA: 0x000A72AB File Offset: 0x000A54AB
		public DefineSynchedMissionObjectTypeForMod(Type type)
		{
			this.Type = type;
		}

		// Token: 0x040010E8 RID: 4328
		public readonly Type Type;
	}
}
