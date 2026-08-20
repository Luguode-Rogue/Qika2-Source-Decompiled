using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F6 RID: 246
	[Serializable]
	public class BattlePlayerStatsCaptain : BattlePlayerStatsBase
	{
		// Token: 0x060004D8 RID: 1240 RVA: 0x00005772 File Offset: 0x00003972
		public BattlePlayerStatsCaptain()
		{
			base.GameType = "Captain";
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00005785 File Offset: 0x00003985
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0000578D File Offset: 0x0000398D
		public int CaptainsKilled { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00005796 File Offset: 0x00003996
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0000579E File Offset: 0x0000399E
		public int MVPs { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x000057A7 File Offset: 0x000039A7
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x000057AF File Offset: 0x000039AF
		public int Score { get; set; }
	}
}
