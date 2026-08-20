using System;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A7 RID: 167
	public class ShipFireBallistaSpawner : ShipBallistaSpawner
	{
		// Token: 0x06000D01 RID: 3329 RVA: 0x0006363A File Offset: 0x0006183A
		protected override void OnPreInit()
		{
			this._spawnerMissionHelper = new ShipSpawnerEntityMissionHelper(this, true);
		}
	}
}
