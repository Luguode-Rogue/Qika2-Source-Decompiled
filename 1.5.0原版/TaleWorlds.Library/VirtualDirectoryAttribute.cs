using System;

namespace TaleWorlds.Library
{
	// Token: 0x020000A7 RID: 167
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class VirtualDirectoryAttribute : Attribute
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x000165D8 File Offset: 0x000147D8
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x000165E0 File Offset: 0x000147E0
		public string Name { get; private set; }

		// Token: 0x06000665 RID: 1637 RVA: 0x000165E9 File Offset: 0x000147E9
		public VirtualDirectoryAttribute(string name)
		{
			this.Name = name;
		}
	}
}
