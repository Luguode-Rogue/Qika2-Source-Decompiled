using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Missions.BattleScore
{
	// Token: 0x020003F3 RID: 1011
	public abstract class BattleScoreContext
	{
		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x060037BB RID: 14267
		public abstract bool IsPowerComparisonRelevant { get; }

		// Token: 0x060037BC RID: 14268
		public abstract Banner GetAttackerBanner();

		// Token: 0x060037BD RID: 14269
		public abstract Banner GetDefenderBanner();
	}
}
