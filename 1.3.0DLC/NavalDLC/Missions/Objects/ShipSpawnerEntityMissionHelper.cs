using System;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000AA RID: 170
	internal class ShipSpawnerEntityMissionHelper : SpawnerEntityMissionHelper
	{
		// Token: 0x06000D1E RID: 3358 RVA: 0x000657F5 File Offset: 0x000639F5
		public ShipSpawnerEntityMissionHelper(SpawnerBase spawner, bool fireVersion = false) : base(spawner, fireVersion)
		{
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x000657FF File Offset: 0x000639FF
		protected override void InstantiateEntity(GameEntity parent, string entityName)
		{
			this.SpawnedEntity = GameEntity.Instantiate(parent.Scene, entityName, true, true, "");
		}
	}
}
