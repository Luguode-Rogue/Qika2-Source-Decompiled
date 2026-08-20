using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000F3 RID: 243
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter)]
	public sealed class AspMvcControllerAttribute : Attribute
	{
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0000F8F0 File Offset: 0x0000DAF0
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		[UsedImplicitly]
		public string AnonymousProperty { get; private set; }

		// Token: 0x0600093E RID: 2366 RVA: 0x0000F901 File Offset: 0x0000DB01
		public AspMvcControllerAttribute()
		{
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0000F909 File Offset: 0x0000DB09
		public AspMvcControllerAttribute(string anonymousProperty)
		{
			this.AnonymousProperty = anonymousProperty;
		}
	}
}
