using System;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003B5 RID: 949
	public class MultiplayerBallistaSpawner : BallistaSpawner
	{
		// Token: 0x060035C4 RID: 13764 RVA: 0x000DD90C File Offset: 0x000DBB0C
		protected internal override void OnPreInit()
		{
			this._spawnerMissionHelper = new SpawnerEntityMissionHelper(this, false);
		}
	}
}
