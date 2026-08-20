using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200012C RID: 300
	[Serializable]
	public class PlayerJoinGameResponseDataFromHost
	{
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0000BC28 File Offset: 0x00009E28
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x0000BC30 File Offset: 0x00009E30
		public PlayerId PlayerId { get; set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0000BC39 File Offset: 0x00009E39
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x0000BC41 File Offset: 0x00009E41
		public int PeerIndex { get; set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0000BC4A File Offset: 0x00009E4A
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x0000BC52 File Offset: 0x00009E52
		public int SessionKey { get; set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0000BC5B File Offset: 0x00009E5B
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x0000BC63 File Offset: 0x00009E63
		public bool IsAdmin { get; set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0000BC6C File Offset: 0x00009E6C
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x0000BC74 File Offset: 0x00009E74
		public CustomGameJoinResponse CustomGameJoinResponse { get; set; }
	}
}
