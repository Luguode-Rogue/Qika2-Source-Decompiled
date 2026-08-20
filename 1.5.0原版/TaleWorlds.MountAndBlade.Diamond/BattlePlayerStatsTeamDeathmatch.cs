using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000FA RID: 250
	[Serializable]
	public class BattlePlayerStatsTeamDeathmatch : BattlePlayerStatsBase
	{
		// Token: 0x060004F8 RID: 1272 RVA: 0x000058AC File Offset: 0x00003AAC
		public BattlePlayerStatsTeamDeathmatch()
		{
			base.GameType = "TeamDeathmatch";
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000058BF File Offset: 0x00003ABF
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x000058C7 File Offset: 0x00003AC7
		public int Score { get; set; }
	}
}
