using System;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000064 RID: 100
	internal class InterfaceDefinition : TypeDefinitionBase
	{
		// Token: 0x06000357 RID: 855 RVA: 0x0000EC80 File Offset: 0x0000CE80
		public InterfaceDefinition(Type type, SaveId saveId) : base(type, saveId)
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000EC8A File Offset: 0x0000CE8A
		public InterfaceDefinition(Type type, int saveId) : base(type, new TypeSaveId(saveId))
		{
		}
	}
}
