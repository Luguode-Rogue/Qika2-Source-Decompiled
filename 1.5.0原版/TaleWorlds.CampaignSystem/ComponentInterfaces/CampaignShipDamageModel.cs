using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000198 RID: 408
	public abstract class CampaignShipDamageModel : MBGameModel<CampaignShipDamageModel>
	{
		// Token: 0x06001CD0 RID: 7376
		public abstract int GetHourlyShipDamage(MobileParty owner, Ship ship);

		// Token: 0x06001CD1 RID: 7377
		public abstract float GetEstimatedSafeSailDuration(MobileParty mobileParty);

		// Token: 0x06001CD2 RID: 7378
		public abstract float GetShipDamage(Ship ship, Ship rammingShip, float rawDamage);
	}
}
