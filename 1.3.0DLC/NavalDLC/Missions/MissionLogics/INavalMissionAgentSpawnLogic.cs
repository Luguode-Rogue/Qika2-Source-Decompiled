using System;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CC RID: 204
	internal interface INavalMissionAgentSpawnLogic
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000F5B RID: 3931
		int DeployablePlayerShipCount { get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000F5C RID: 3932
		bool ReassignCaptainsOfRemovedShips { get; }

		// Token: 0x06000F5D RID: 3933
		void SetReassignCaptainsOfRemovedShips(bool value);

		// Token: 0x06000F5E RID: 3934
		void OnPlayerShipsUpdated();
	}
}
