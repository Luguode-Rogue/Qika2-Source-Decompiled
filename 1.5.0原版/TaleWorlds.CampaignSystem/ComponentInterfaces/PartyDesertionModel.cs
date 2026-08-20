using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C9 RID: 457
	public abstract class PartyDesertionModel : MBGameModel<PartyDesertionModel>
	{
		// Token: 0x06001E7F RID: 7807
		public abstract TroopRoster GetTroopsToDesert(MobileParty mobileParty);

		// Token: 0x06001E80 RID: 7808
		public abstract float GetDesertionChanceForTroop(MobileParty mobileParty, in TroopRosterElement troopRosterElement);

		// Token: 0x06001E81 RID: 7809
		public abstract int GetMoraleThresholdForTroopDesertion();
	}
}
