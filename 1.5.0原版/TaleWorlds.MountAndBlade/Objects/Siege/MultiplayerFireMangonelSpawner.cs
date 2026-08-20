using System;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003B8 RID: 952
	public class MultiplayerFireMangonelSpawner : MangonelSpawner
	{
		// Token: 0x060035CA RID: 13770 RVA: 0x000DD99A File Offset: 0x000DBB9A
		protected internal override void OnPreInit()
		{
			this._spawnerMissionHelperFire = new SpawnerEntityMissionHelper(this, true);
		}
	}
}
