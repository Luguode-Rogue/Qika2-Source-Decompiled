using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200019B RID: 411
	public abstract class ShipDistributionModel : MBGameModel<ShipDistributionModel>
	{
		// Token: 0x06001CDB RID: 7387
		public abstract float GetScoreForPartyShipComposition(MobileParty party, MBReadOnlyList<Ship> shipsToConsider);

		// Token: 0x06001CDC RID: 7388
		public abstract bool CanSendShipToParty(Ship ship, MobileParty mobileParty);

		// Token: 0x06001CDD RID: 7389
		public abstract bool CanPartyTakeShip(PartyBase party, Ship ship);
	}
}
