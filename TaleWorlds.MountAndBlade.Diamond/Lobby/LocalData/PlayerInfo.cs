using System;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x02000176 RID: 374
	public class PlayerInfo
	{
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00010FCD File Offset: 0x0000F1CD
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x00010FD5 File Offset: 0x0000F1D5
		public string PlayerId { get; set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00010FDE File Offset: 0x0000F1DE
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x00010FE6 File Offset: 0x0000F1E6
		public string Username { get; set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00010FEF File Offset: 0x0000F1EF
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x00010FF7 File Offset: 0x0000F1F7
		public int ForcedIndex { get; set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00011000 File Offset: 0x0000F200
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00011008 File Offset: 0x0000F208
		public int TeamNo { get; set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00011011 File Offset: 0x0000F211
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00011019 File Offset: 0x0000F219
		public int Kill { get; set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00011022 File Offset: 0x0000F222
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x0001102A File Offset: 0x0000F22A
		public int Death { get; set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00011033 File Offset: 0x0000F233
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x0001103B File Offset: 0x0000F23B
		public int Assist { get; set; }

		// Token: 0x06000A7F RID: 2687 RVA: 0x00011044 File Offset: 0x0000F244
		public bool HasSameContentWith(PlayerInfo other)
		{
			return this.PlayerId == other.PlayerId && this.Username == other.Username && this.ForcedIndex == other.ForcedIndex && this.TeamNo == other.TeamNo && this.Kill == other.Kill && this.Death == other.Death && this.Assist == other.Assist;
		}
	}
}
