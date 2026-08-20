using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002E9 RID: 745
	public class CommunityGameJoinData
	{
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06002B36 RID: 11062 RVA: 0x000A6B53 File Offset: 0x000A4D53
		// (set) Token: 0x06002B37 RID: 11063 RVA: 0x000A6B5B File Offset: 0x000A4D5B
		public string Name { get; set; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x000A6B64 File Offset: 0x000A4D64
		// (set) Token: 0x06002B39 RID: 11065 RVA: 0x000A6B6C File Offset: 0x000A4D6C
		public PlayerId PlayerId { get; set; }
	}
}
