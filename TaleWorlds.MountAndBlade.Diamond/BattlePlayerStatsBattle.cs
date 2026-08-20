using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F5 RID: 245
	[Serializable]
	public class BattlePlayerStatsBattle : BattlePlayerStatsBase
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x0000573D File Offset: 0x0000393D
		public BattlePlayerStatsBattle()
		{
			base.GameType = "Battle";
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00005750 File Offset: 0x00003950
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00005758 File Offset: 0x00003958
		public int RoundsWon { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00005761 File Offset: 0x00003961
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00005769 File Offset: 0x00003969
		public int RoundsLost { get; set; }
	}
}
