using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000119 RID: 281
	[Serializable]
	public class FriendInfo
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00007FDE File Offset: 0x000061DE
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00007FE6 File Offset: 0x000061E6
		public PlayerId Id { get; set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00007FEF File Offset: 0x000061EF
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x00007FF7 File Offset: 0x000061F7
		public FriendStatus Status { get; set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00008000 File Offset: 0x00006200
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x00008008 File Offset: 0x00006208
		public string Name { get; set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00008011 File Offset: 0x00006211
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x00008019 File Offset: 0x00006219
		public bool IsOnline { get; set; }
	}
}
