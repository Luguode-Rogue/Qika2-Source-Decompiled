using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200013E RID: 318
	public class DefaultPartyShipLimitModel : PartyShipLimitModel
	{
		// Token: 0x060019D2 RID: 6610 RVA: 0x00080AEA File Offset: 0x0007ECEA
		public override int GetIdealShipNumber(MobileParty mobileParty)
		{
			return 0;
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x00080AED File Offset: 0x0007ECED
		public override int GetIdealShipNumber(Clan clan)
		{
			return 0;
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x00080AF0 File Offset: 0x0007ECF0
		public override float GetShipPriority(MobileParty mobileParty, Ship ship, bool isSelling)
		{
			return 0f;
		}
	}
}
