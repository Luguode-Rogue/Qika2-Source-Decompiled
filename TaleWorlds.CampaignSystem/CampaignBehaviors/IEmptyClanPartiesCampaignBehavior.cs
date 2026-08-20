using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200041E RID: 1054
	public interface IEmptyClanPartiesCampaignBehavior
	{
		// Token: 0x06004337 RID: 17207
		void TransferCachedLordPartyToNewPartyForPlayerClan(Hero cachedPartyLeader, PartyBase newParty);

		// Token: 0x06004338 RID: 17208
		void DisbandCachedLordPartyForPlayerClan(Hero hero);

		// Token: 0x06004339 RID: 17209
		int GetShipCountForCachedLordPartyForPlayerClan(Hero hero);

		// Token: 0x0600433A RID: 17210
		MBReadOnlyList<Ship> GetShipsForCachedLordPartyForPlayerClan(Hero hero);

		// Token: 0x0600433B RID: 17211
		MBReadOnlyList<Hero> GetEmptyClanPartyLeaders();
	}
}
