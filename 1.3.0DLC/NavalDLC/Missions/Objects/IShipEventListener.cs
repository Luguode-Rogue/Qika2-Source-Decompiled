using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009C RID: 156
	internal interface IShipEventListener
	{
		// Token: 0x06000AF8 RID: 2808
		void OnShipSpawned(MissionShip ship);

		// Token: 0x06000AF9 RID: 2809
		void OnShipRemoved(MissionShip ship);

		// Token: 0x06000AFA RID: 2810
		void OnShipTransferred(MissionShip ship, Formation oldFormation);
	}
}
