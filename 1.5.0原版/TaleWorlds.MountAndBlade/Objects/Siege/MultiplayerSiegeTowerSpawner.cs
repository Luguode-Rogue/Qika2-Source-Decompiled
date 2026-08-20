using System;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003BB RID: 955
	public class MultiplayerSiegeTowerSpawner : SiegeTowerSpawner
	{
		// Token: 0x060035D0 RID: 13776 RVA: 0x000DD9DF File Offset: 0x000DBBDF
		public override void AssignParameters(SpawnerEntityMissionHelper _spawnerMissionHelper)
		{
			base.AssignParameters(_spawnerMissionHelper);
			_spawnerMissionHelper.SpawnedEntity.GetFirstScriptOfType<DestructableComponent>().MaxHitPoint = 15000f;
			SiegeTower firstScriptOfType = _spawnerMissionHelper.SpawnedEntity.GetFirstScriptOfType<SiegeTower>();
			firstScriptOfType.MaxSpeed = 1f;
			firstScriptOfType.MinSpeed = 0.5f;
		}

		// Token: 0x040016EC RID: 5868
		private const float MaxHitPoint = 15000f;

		// Token: 0x040016ED RID: 5869
		private const float MinimumSpeed = 0.5f;

		// Token: 0x040016EE RID: 5870
		private const float MaximumSpeed = 1f;
	}
}
