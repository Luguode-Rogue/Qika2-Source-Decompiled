using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000152 RID: 338
	[Serializable]
	public class PremadeGameList
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0000DE40 File Offset: 0x0000C040
		// (set) Token: 0x06000965 RID: 2405 RVA: 0x0000DE47 File Offset: 0x0000C047
		public static PremadeGameList Empty { get; private set; } = new PremadeGameList(new PremadeGameEntry[0]);

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0000DE61 File Offset: 0x0000C061
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x0000DE69 File Offset: 0x0000C069
		[JsonProperty]
		public PremadeGameEntry[] PremadeGameEntries { get; private set; }

		// Token: 0x06000969 RID: 2409 RVA: 0x0000DE72 File Offset: 0x0000C072
		public PremadeGameList(PremadeGameEntry[] entries)
		{
			this.PremadeGameEntries = entries;
		}
	}
}
