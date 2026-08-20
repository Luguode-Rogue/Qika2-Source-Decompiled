using System;

namespace TaleWorlds.MountAndBlade.View
{
	// Token: 0x02000026 RID: 38
	public class OverrideView : Attribute
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00008184 File Offset: 0x00006384
		// (set) Token: 0x06000115 RID: 277 RVA: 0x0000818C File Offset: 0x0000638C
		public Type BaseType { get; private set; }

		// Token: 0x06000116 RID: 278 RVA: 0x00008195 File Offset: 0x00006395
		public OverrideView(Type baseType)
		{
			this.BaseType = baseType;
		}
	}
}
