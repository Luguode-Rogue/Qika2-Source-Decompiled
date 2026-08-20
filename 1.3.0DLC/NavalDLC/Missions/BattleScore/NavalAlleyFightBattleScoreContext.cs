using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.BattleScore;

namespace NavalDLC.Missions.BattleScore
{
	// Token: 0x020000E5 RID: 229
	public class NavalAlleyFightBattleScoreContext : BattleScoreContext
	{
		// Token: 0x0600123D RID: 4669 RVA: 0x00085227 File Offset: 0x00083427
		public NavalAlleyFightBattleScoreContext(Mission mission)
		{
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x0008522F File Offset: 0x0008342F
		public override bool IsPowerComparisonRelevant
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00085232 File Offset: 0x00083432
		public override Banner GetAttackerBanner()
		{
			return null;
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x00085235 File Offset: 0x00083435
		public override Banner GetDefenderBanner()
		{
			return null;
		}
	}
}
