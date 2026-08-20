using System;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004DB RID: 1243
	public static class GatherArmyAction
	{
		// Token: 0x06004D97 RID: 19863 RVA: 0x00187D18 File Offset: 0x00185F18
		private static void ApplyInternal(MobileParty leaderParty, IMapPoint gatheringPoint, float playerInvolvement = 0f)
		{
			Army army = leaderParty.Army;
			CampaignEventDispatcher.Instance.OnArmyGathered(army, gatheringPoint);
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x00187D38 File Offset: 0x00185F38
		public static void Apply(MobileParty leaderParty, IMapPoint gatheringPoint)
		{
			GatherArmyAction.ApplyInternal(leaderParty, gatheringPoint, (leaderParty == MobileParty.MainParty) ? 1f : 0f);
		}
	}
}
