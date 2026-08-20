using System;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CF RID: 207
	public class NavalCustomBattleWindConfig
	{
		// Token: 0x040009A3 RID: 2467
		public static NavalCustomBattleWindConfig.Direction WindDirection;

		// Token: 0x02000260 RID: 608
		public enum Direction
		{
			// Token: 0x040010E6 RID: 4326
			TowardsDefender,
			// Token: 0x040010E7 RID: 4327
			TowardsAttacker,
			// Token: 0x040010E8 RID: 4328
			Side,
			// Token: 0x040010E9 RID: 4329
			Random
		}
	}
}
