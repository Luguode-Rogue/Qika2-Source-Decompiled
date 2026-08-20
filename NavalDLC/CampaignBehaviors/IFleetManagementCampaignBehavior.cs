using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000166 RID: 358
	public interface IFleetManagementCampaignBehavior
	{
		// Token: 0x06001771 RID: 6001
		void SendShipToClan(Ship ship, Clan clan);
	}
}
