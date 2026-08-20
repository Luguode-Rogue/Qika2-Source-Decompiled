using System;
using TaleWorlds.CampaignSystem.Map;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200042C RID: 1068
	public interface ITeleportationCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x060043E5 RID: 17381
		bool GetTargetOfTeleportingHero(Hero teleportingHero, out bool isGovernor, out bool isPartyLeader, out IMapPoint target);

		// Token: 0x060043E6 RID: 17382
		CampaignTime GetHeroArrivalTimeToDestination(Hero teleportingHero);
	}
}
