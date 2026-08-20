using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F3 RID: 755
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	internal sealed class DefineSynchedMissionObjectType : Attribute
	{
		// Token: 0x06002B4C RID: 11084 RVA: 0x000A72BA File Offset: 0x000A54BA
		public DefineSynchedMissionObjectType(Type type)
		{
			this.Type = type;
		}

		// Token: 0x040010E9 RID: 4329
		public readonly Type Type;
	}
}
