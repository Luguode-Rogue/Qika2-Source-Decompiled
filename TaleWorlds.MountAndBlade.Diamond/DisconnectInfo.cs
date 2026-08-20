using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000115 RID: 277
	public class DisconnectInfo
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00007F9D File Offset: 0x0000619D
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x00007FA5 File Offset: 0x000061A5
		public DisconnectType Type { get; set; }

		// Token: 0x0600061C RID: 1564 RVA: 0x00007FAE File Offset: 0x000061AE
		public DisconnectInfo()
		{
			this.Type = DisconnectType.Unknown;
		}
	}
}
