using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000F1 RID: 241
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter)]
	public sealed class AspMvcActionAttribute : Attribute
	{
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0000F8A0 File Offset: 0x0000DAA0
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x0000F8A8 File Offset: 0x0000DAA8
		[UsedImplicitly]
		public string AnonymousProperty { get; private set; }

		// Token: 0x06000936 RID: 2358 RVA: 0x0000F8B1 File Offset: 0x0000DAB1
		public AspMvcActionAttribute()
		{
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0000F8B9 File Offset: 0x0000DAB9
		public AspMvcActionAttribute(string anonymousProperty)
		{
			this.AnonymousProperty = anonymousProperty;
		}
	}
}
