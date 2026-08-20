using System;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003BC RID: 956
	public class MultiplayerTrebuchetSpawner : TrebuchetSpawner
	{
		// Token: 0x060035D2 RID: 13778 RVA: 0x000DDA25 File Offset: 0x000DBC25
		protected internal override void OnPreInit()
		{
			this._spawnerMissionHelper = new SpawnerEntityMissionHelper(this, false);
		}
	}
}
