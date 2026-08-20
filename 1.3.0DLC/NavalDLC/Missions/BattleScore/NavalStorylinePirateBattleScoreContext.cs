using System;
using SandBox.Missions.BattleScore;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.BattleScore
{
	// Token: 0x020000E8 RID: 232
	public class NavalStorylinePirateBattleScoreContext : SandboxMissionBattleScoreContext
	{
		// Token: 0x06001243 RID: 4675 RVA: 0x0008524A File Offset: 0x0008344A
		public NavalStorylinePirateBattleScoreContext(Mission mission) : base(mission)
		{
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x00085253 File Offset: 0x00083453
		public override bool IsPowerComparisonRelevant
		{
			get
			{
				return false;
			}
		}
	}
}
