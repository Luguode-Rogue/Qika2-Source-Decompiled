using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.Source.Missions
{
	// Token: 0x020003D3 RID: 979
	public class BattleSpawnLogic : MissionLogic
	{
		// Token: 0x060036D2 RID: 14034 RVA: 0x000E2E60 File Offset: 0x000E1060
		public BattleSpawnLogic(string selectedSpawnPointSetTag)
		{
			this._selectedSpawnPointSetTag = selectedSpawnPointSetTag;
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x000E2E70 File Offset: 0x000E1070
		public override void OnPreMissionTick(float dt)
		{
			if (this._isScenePrepared)
			{
				return;
			}
			WeakGameEntity weakGameEntity = base.Mission.Scene.FindWeakEntityWithTag(this._selectedSpawnPointSetTag);
			if (weakGameEntity != null)
			{
				List<WeakGameEntity> list = base.Mission.Scene.FindWeakEntitiesWithTag("spawnpoint_set").ToList<WeakGameEntity>();
				list.Remove(weakGameEntity);
				foreach (WeakGameEntity weakGameEntity2 in list)
				{
					weakGameEntity2.Remove(76);
				}
			}
			this._isScenePrepared = true;
		}

		// Token: 0x04001787 RID: 6023
		public const string BattleTag = "battle_set";

		// Token: 0x04001788 RID: 6024
		public const string SallyOutTag = "sally_out_set";

		// Token: 0x04001789 RID: 6025
		public const string ReliefForceAttackTag = "relief_force_attack_set";

		// Token: 0x0400178A RID: 6026
		private const string SpawnPointSetCommonTag = "spawnpoint_set";

		// Token: 0x0400178B RID: 6027
		private readonly string _selectedSpawnPointSetTag;

		// Token: 0x0400178C RID: 6028
		private bool _isScenePrepared;
	}
}
