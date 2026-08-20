using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F9 RID: 249
	[Serializable]
	public class BattlePlayerStatsSkirmish : BattlePlayerStatsBase
	{
		// Token: 0x060004F3 RID: 1267 RVA: 0x00005877 File Offset: 0x00003A77
		public BattlePlayerStatsSkirmish()
		{
			base.GameType = "Skirmish";
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0000588A File Offset: 0x00003A8A
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00005892 File Offset: 0x00003A92
		public int MVPs { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0000589B File Offset: 0x00003A9B
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x000058A3 File Offset: 0x00003AA3
		public int Score { get; set; }
	}
}
