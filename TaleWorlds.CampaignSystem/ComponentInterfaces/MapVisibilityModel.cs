using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000195 RID: 405
	public abstract class MapVisibilityModel : MBGameModel<MapVisibilityModel>
	{
		// Token: 0x06001CC1 RID: 7361
		public abstract float MaximumSeeingRange();

		// Token: 0x06001CC2 RID: 7362
		public abstract float GetPartySeeingRangeBase(MobileParty party);

		// Token: 0x06001CC3 RID: 7363
		public abstract ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false);

		// Token: 0x06001CC4 RID: 7364
		public abstract float GetPartySpottingRatioForMainPartySeeingRange(MobileParty party);

		// Token: 0x06001CC5 RID: 7365
		public abstract float GetHideoutSpottingDistance();
	}
}
