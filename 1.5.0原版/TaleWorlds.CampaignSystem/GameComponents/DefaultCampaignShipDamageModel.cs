using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000104 RID: 260
	public class DefaultCampaignShipDamageModel : CampaignShipDamageModel
	{
		// Token: 0x06001739 RID: 5945 RVA: 0x0006C5BF File Offset: 0x0006A7BF
		public override int GetHourlyShipDamage(MobileParty owner, Ship ship)
		{
			return 0;
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x0006C5C2 File Offset: 0x0006A7C2
		public override float GetEstimatedSafeSailDuration(MobileParty mobileParty)
		{
			return 0f;
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x0006C5C9 File Offset: 0x0006A7C9
		public override float GetShipDamage(Ship ship, Ship rammingShip, float rawDamage)
		{
			return rawDamage;
		}
	}
}
