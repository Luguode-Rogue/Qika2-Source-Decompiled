using System;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001DB RID: 475
	public abstract class VassalRewardsModel : MBGameModel<VassalRewardsModel>
	{
		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001F02 RID: 7938
		public abstract float InfluenceReward { get; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001F03 RID: 7939
		public abstract int RelationRewardWithLeader { get; }

		// Token: 0x06001F04 RID: 7940
		public abstract TroopRoster GetTroopRewardsForJoiningKingdom(Kingdom kingdom);

		// Token: 0x06001F05 RID: 7941
		public abstract ItemRoster GetEquipmentRewardsForJoiningKingdom(Kingdom kingdom);
	}
}
