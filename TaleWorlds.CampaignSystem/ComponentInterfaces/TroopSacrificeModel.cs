using System;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001E8 RID: 488
	public abstract class TroopSacrificeModel : MBGameModel<TroopSacrificeModel>
	{
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001F53 RID: 8019
		public abstract int BreakOutArmyLeaderRelationPenalty { get; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001F54 RID: 8020
		public abstract int BreakOutArmyMemberRelationPenalty { get; }

		// Token: 0x06001F55 RID: 8021
		public abstract ExplainedNumber GetLostTroopCountForBreakingInBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent);

		// Token: 0x06001F56 RID: 8022
		public abstract ExplainedNumber GetLostTroopCountForBreakingOutOfBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent, bool isBreakingOutFromPort);

		// Token: 0x06001F57 RID: 8023
		public abstract int GetNumberOfTroopsSacrificedForTryingToGetAway(BattleSideEnum playerBattleSide, MapEvent mapEvent);

		// Token: 0x06001F58 RID: 8024
		public abstract void GetShipsToSacrificeForTryingToGetAway(BattleSideEnum playerBattleSide, MapEvent mapEvent, out MBList<Ship> shipsToCapture, out Ship shipToTakeDamage, out float damageToApplyForLastShip);

		// Token: 0x06001F59 RID: 8025
		public abstract bool CanPlayerGetAwayFromEncounter(out TextObject explanation);
	}
}
