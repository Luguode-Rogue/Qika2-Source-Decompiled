using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001D9 RID: 473
	public abstract class HeroAgentLocationModel : MBGameModel<HeroAgentLocationModel>
	{
		// Token: 0x06001EFC RID: 7932
		public abstract bool WillBeListedInOverlay(LocationCharacter locationCharacter);

		// Token: 0x06001EFD RID: 7933
		public abstract Location GetLocationForHero(Hero hero, Settlement settlement, out HeroAgentLocationModel.HeroLocationDetail heroSpawnDetail);

		// Token: 0x02000630 RID: 1584
		public enum HeroLocationDetail
		{
			// Token: 0x04001A36 RID: 6710
			None,
			// Token: 0x04001A37 RID: 6711
			SettlementKingQueen,
			// Token: 0x04001A38 RID: 6712
			NobleBelongingToNoParty,
			// Token: 0x04001A39 RID: 6713
			Prisoner,
			// Token: 0x04001A3A RID: 6714
			PlayerClanMember,
			// Token: 0x04001A3B RID: 6715
			MainPartyCompanion,
			// Token: 0x04001A3C RID: 6716
			Notable,
			// Token: 0x04001A3D RID: 6717
			Wanderer,
			// Token: 0x04001A3E RID: 6718
			PartyLeader,
			// Token: 0x04001A3F RID: 6719
			PartylessHeroInsideVillage
		}
	}
}
