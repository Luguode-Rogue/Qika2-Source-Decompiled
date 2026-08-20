using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000217 RID: 535
	public struct FormationSceneSpawnEntry
	{
		// Token: 0x06001F55 RID: 8021 RVA: 0x0006D422 File Offset: 0x0006B622
		public FormationSceneSpawnEntry(FormationClass formationClass, GameEntity spawnEntity, GameEntity reinforcementSpawnEntity)
		{
			this.FormationClass = formationClass;
			this.SpawnEntity = spawnEntity;
			this.ReinforcementSpawnEntity = reinforcementSpawnEntity;
		}

		// Token: 0x04000AC0 RID: 2752
		public readonly FormationClass FormationClass;

		// Token: 0x04000AC1 RID: 2753
		public readonly GameEntity SpawnEntity;

		// Token: 0x04000AC2 RID: 2754
		public readonly GameEntity ReinforcementSpawnEntity;
	}
}
