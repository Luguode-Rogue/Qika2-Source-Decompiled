using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F8 RID: 248
	[Serializable]
	public class BattlePlayerStatsSiege : BattlePlayerStatsBase
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x0000580F File Offset: 0x00003A0F
		public BattlePlayerStatsSiege()
		{
			base.GameType = "Siege";
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00005822 File Offset: 0x00003A22
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0000582A File Offset: 0x00003A2A
		public int WallsBreached { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00005833 File Offset: 0x00003A33
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000583B File Offset: 0x00003A3B
		public int SiegeEngineKills { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x00005844 File Offset: 0x00003A44
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0000584C File Offset: 0x00003A4C
		public int SiegeEnginesDestroyed { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00005855 File Offset: 0x00003A55
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x0000585D File Offset: 0x00003A5D
		public int ObjectiveGoldGained { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00005866 File Offset: 0x00003A66
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x0000586E File Offset: 0x00003A6E
		public int Score { get; set; }
	}
}
