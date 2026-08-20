using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000F0 RID: 240
	[AttributeUsage(AttributeTargets.Parameter)]
	public class PathReferenceAttribute : Attribute
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x0000F878 File Offset: 0x0000DA78
		public PathReferenceAttribute()
		{
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0000F880 File Offset: 0x0000DA80
		[UsedImplicitly]
		public PathReferenceAttribute([PathReference] string basePath)
		{
			this.BasePath = basePath;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0000F88F File Offset: 0x0000DA8F
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x0000F897 File Offset: 0x0000DA97
		[UsedImplicitly]
		public string BasePath { get; private set; }
	}
}
