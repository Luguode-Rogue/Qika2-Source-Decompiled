using System;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003BA RID: 954
	public class MultiplayerMangonelSpawner : MangonelSpawner
	{
		// Token: 0x060035CE RID: 13774 RVA: 0x000DD9C8 File Offset: 0x000DBBC8
		protected internal override void OnPreInit()
		{
			this._spawnerMissionHelper = new SpawnerEntityMissionHelper(this, false);
		}
	}
}
