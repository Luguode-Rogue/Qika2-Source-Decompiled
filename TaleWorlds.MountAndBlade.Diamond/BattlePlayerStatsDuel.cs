using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F7 RID: 247
	[Serializable]
	public class BattlePlayerStatsDuel : BattlePlayerStatsBase
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x000057B8 File Offset: 0x000039B8
		public BattlePlayerStatsDuel()
		{
			base.GameType = "Duel";
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x000057CB File Offset: 0x000039CB
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x000057D3 File Offset: 0x000039D3
		public int DuelsWon { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x000057DC File Offset: 0x000039DC
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x000057E4 File Offset: 0x000039E4
		public int InfantryWins { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x000057ED File Offset: 0x000039ED
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x000057F5 File Offset: 0x000039F5
		public int ArcherWins { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x000057FE File Offset: 0x000039FE
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00005806 File Offset: 0x00003A06
		public int CavalryWins { get; set; }
	}
}
