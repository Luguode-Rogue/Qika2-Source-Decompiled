using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C5 RID: 453
	public abstract class ValuationModel : MBGameModel<ValuationModel>
	{
		// Token: 0x06001E67 RID: 7783
		public abstract float GetValueOfTroop(CharacterObject troop);

		// Token: 0x06001E68 RID: 7784
		public abstract float GetMilitaryValueOfParty(MobileParty party);

		// Token: 0x06001E69 RID: 7785
		public abstract float GetValueOfHero(Hero hero);
	}
}
