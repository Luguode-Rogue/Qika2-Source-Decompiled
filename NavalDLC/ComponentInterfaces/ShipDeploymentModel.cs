using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200015A RID: 346
	public abstract class ShipDeploymentModel : MBGameModel<ShipDeploymentModel>
	{
		// Token: 0x060016B5 RID: 5813
		public abstract int GetShipDeploymentLimit(MobileParty party);

		// Token: 0x060016B6 RID: 5814
		public abstract void GetMapEventPartiesOfPlayerTeams(MBReadOnlyList<MapEventParty> playerSideMapEventParties, bool isPlayerSergeant, out MapEventParty playerMapEventParty, out MBList<MapEventParty> playerTeamMapEventParties, out MBList<MapEventParty> playerAllyTeamMapEventParties);

		// Token: 0x060016B7 RID: 5815
		public abstract void GetShipDeploymentLimitsOfPlayerTeams(MBList<MapEventParty> playerTeamMapEventParties, MBList<MapEventParty> playerAllyTeamMapEventParties, out NavalShipDeploymentLimit playerTeamDeploymentLimit, out NavalShipDeploymentLimit playerAllyTeamDeploymentLimit);

		// Token: 0x060016B8 RID: 5816
		public abstract NavalShipDeploymentLimit GetTeamShipDeploymentLimit(MBReadOnlyList<MapEventParty> teamMapEventParties);

		// Token: 0x060016B9 RID: 5817
		public abstract Ship GetSuitablePlayerShip(MapEventParty playerMapEventParty, MBList<MapEventParty> playerTeamMapEventParties);

		// Token: 0x060016BA RID: 5818
		public abstract void FillShipsOfTeamParties(MBReadOnlyList<MapEventParty> teamMapEventParties, NavalShipDeploymentLimit shipDeploymentLimit, MBList<IShipOrigin> teamShips);

		// Token: 0x060016BB RID: 5819
		public abstract void GetOrderedCaptainsForPlayerTeamShips(MBReadOnlyList<MapEventParty> playerTeamMapEventParties, MBReadOnlyList<IShipOrigin> playerTeamShips, out List<string> playerTeamCaptainsByPriority);

		// Token: 0x060016BC RID: 5820
		public abstract int GetMaximumDeployableTroopCountForTeam(MBList<IShipOrigin> teamShips, bool isPlayerTeam = false);

		// Token: 0x04000BC9 RID: 3017
		internal static bool IgnoreDeploymentLimits;
	}
}
