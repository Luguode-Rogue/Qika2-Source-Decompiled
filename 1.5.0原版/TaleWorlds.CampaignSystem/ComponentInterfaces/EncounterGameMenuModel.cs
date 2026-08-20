using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C4 RID: 452
	public abstract class EncounterGameMenuModel : MBGameModel<EncounterGameMenuModel>
	{
		// Token: 0x06001E61 RID: 7777
		public abstract string GetEncounterMenu(PartyBase attackerParty, PartyBase defenderParty, out bool startBattle, out bool joinBattle);

		// Token: 0x06001E62 RID: 7778
		public abstract string GetRaidCompleteMenu();

		// Token: 0x06001E63 RID: 7779
		public abstract string GetNewPartyJoinMenu(MobileParty newParty);

		// Token: 0x06001E64 RID: 7780
		public abstract string GetGenericStateMenu();

		// Token: 0x06001E65 RID: 7781
		public abstract bool IsPlunderMenu(string menuId);
	}
}
