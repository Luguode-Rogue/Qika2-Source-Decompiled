using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000F2 RID: 242
	[AttributeUsage(AttributeTargets.Parameter)]
	public sealed class AspMvcAreaAttribute : PathReferenceAttribute
	{
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0000F8C8 File Offset: 0x0000DAC8
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
		[UsedImplicitly]
		public string AnonymousProperty { get; private set; }

		// Token: 0x0600093A RID: 2362 RVA: 0x0000F8D9 File Offset: 0x0000DAD9
		[UsedImplicitly]
		public AspMvcAreaAttribute()
		{
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0000F8E1 File Offset: 0x0000DAE1
		public AspMvcAreaAttribute(string anonymousProperty)
		{
			this.AnonymousProperty = anonymousProperty;
		}
	}
}
