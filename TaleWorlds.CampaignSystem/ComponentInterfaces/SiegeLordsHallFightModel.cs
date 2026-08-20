using System;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001F1 RID: 497
	public abstract class SiegeLordsHallFightModel : MBGameModel<SiegeLordsHallFightModel>
	{
		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001F9E RID: 8094
		public abstract float AreaLostRatio { get; }

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001F9F RID: 8095
		public abstract float AttackerDefenderTroopCountRatio { get; }

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001FA0 RID: 8096
		public abstract int DefenderTroopNumberForSuccessfulPullBack { get; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001FA1 RID: 8097
		public abstract float DefenderMaxArcherRatio { get; }

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001FA2 RID: 8098
		public abstract int MaxDefenderSideTroopCount { get; }

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001FA3 RID: 8099
		public abstract int MaxDefenderArcherCount { get; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001FA4 RID: 8100
		public abstract int MaxAttackerSideTroopCount { get; }

		// Token: 0x06001FA5 RID: 8101
		public abstract FlattenedTroopRoster GetPriorityListForLordsHallFightMission(MapEvent playerMapEvent, BattleSideEnum side, int troopCount);
	}
}
