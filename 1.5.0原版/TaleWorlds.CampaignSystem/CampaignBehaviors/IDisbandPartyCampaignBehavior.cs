using System;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200041C RID: 1052
	public interface IDisbandPartyCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x06004331 RID: 17201
		bool IsPartyWaitingForDisband(MobileParty party);
	}
}
