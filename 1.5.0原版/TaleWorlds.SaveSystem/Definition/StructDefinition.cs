using System;
using TaleWorlds.SaveSystem.Resolvers;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200006B RID: 107
	internal class StructDefinition : TypeDefinition
	{
		// Token: 0x0600039F RID: 927 RVA: 0x00010EBB File Offset: 0x0000F0BB
		public StructDefinition(Type type, int saveId) : this(type, saveId, null)
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00010EC6 File Offset: 0x0000F0C6
		public StructDefinition(Type type, int saveId, IObjectResolver objectResolver) : base(type, saveId, objectResolver)
		{
		}
	}
}
