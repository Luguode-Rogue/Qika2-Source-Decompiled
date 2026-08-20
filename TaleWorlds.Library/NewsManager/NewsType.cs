using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace TaleWorlds.Library.NewsManager
{
	// Token: 0x020000AC RID: 172
	public struct NewsType
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00016C96 File Offset: 0x00014E96
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x00016C9E File Offset: 0x00014E9E
		[JsonConverter(typeof(StringEnumConverter))]
		public NewsItem.NewsTypes Type { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00016CA7 File Offset: 0x00014EA7
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x00016CAF File Offset: 0x00014EAF
		public int Index { get; set; }
	}
}
