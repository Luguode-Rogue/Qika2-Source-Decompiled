using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200015C RID: 348
	public class DefaultShipDistributionModel : ShipDistributionModel
	{
		// Token: 0x06001B01 RID: 6913 RVA: 0x0008928F File Offset: 0x0008748F
		public override bool CanPartyTakeShip(PartyBase party, Ship ship)
		{
			return false;
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x00089292 File Offset: 0x00087492
		public override bool CanSendShipToParty(Ship ship, MobileParty mobileParty)
		{
			return false;
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x00089295 File Offset: 0x00087495
		public override float GetScoreForPartyShipComposition(MobileParty party, MBReadOnlyList<Ship> shipsToConsider)
		{
			return 0f;
		}
	}
}
