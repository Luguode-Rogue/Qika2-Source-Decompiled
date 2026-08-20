using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C6 RID: 454
	public abstract class PartyShipLimitModel : MBGameModel<PartyShipLimitModel>
	{
		// Token: 0x06001E6B RID: 7787
		public abstract int GetIdealShipNumber(MobileParty mobileParty);

		// Token: 0x06001E6C RID: 7788
		public abstract int GetIdealShipNumber(Clan clan);

		// Token: 0x06001E6D RID: 7789
		public abstract float GetShipPriority(MobileParty mobileParty, Ship ship, bool isSelling);
	}
}
