using System;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003B7 RID: 951
	public class MultiplayerFireBallistaSpawner : BallistaSpawner
	{
		// Token: 0x060035C8 RID: 13768 RVA: 0x000DD983 File Offset: 0x000DBB83
		protected internal override void OnPreInit()
		{
			this._spawnerMissionHelperFire = new SpawnerEntityMissionHelper(this, true);
		}
	}
}
