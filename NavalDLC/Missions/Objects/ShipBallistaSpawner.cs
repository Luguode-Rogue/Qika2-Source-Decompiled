using System;
using NavalDLC.Missions.AI.UsableMachineAIs;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A4 RID: 164
	public class ShipBallistaSpawner : BallistaSpawner
	{
		// Token: 0x06000CD3 RID: 3283 RVA: 0x000627F5 File Offset: 0x000609F5
		protected override void OnPreInit()
		{
			this._spawnerMissionHelper = new ShipSpawnerEntityMissionHelper(this, false);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00062804 File Offset: 0x00060A04
		public override void AssignParameters(SpawnerEntityMissionHelper _spawnerMissionHelper)
		{
			base.AssignParameters(_spawnerMissionHelper);
			if (Mission.Current != null)
			{
				Ballista firstScriptOfType = _spawnerMissionHelper.SpawnedEntity.GetFirstScriptOfType<Ballista>();
				firstScriptOfType.SetAI(new ShipBallistaAI(firstScriptOfType));
			}
		}
	}
}
